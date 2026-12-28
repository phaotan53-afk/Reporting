
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reporting.API.Data;
using Reporting.API.DTOs.Products;
using Reporting.API.Models;
using Reporting.API.Services;

namespace Reporting.API.Controllers
{
    [ApiController]
    [Route("reports/products")]
    public class ProductReportsController : ControllerBase
    {
        private readonly ReportingDbContext _context;
        private readonly OrderManagementClient _orderClient;
        private readonly ProductServiceClient _productClient;

        public ProductReportsController(
            ReportingDbContext context,
            OrderManagementClient orderClient,
            ProductServiceClient productClient)
        {
            _context = context;
            _orderClient = orderClient;
            _productClient = productClient;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductReport>>> GetAll()
        {
            var reports = await _context.ProductReports
                .AsNoTracking()
                .OrderByDescending(report => report.Id)
                .ToListAsync();

            return Ok(reports);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductReport>> GetById(int id)
        {
            var report = await _context.ProductReports
                .AsNoTracking()
                .FirstOrDefaultAsync(report => report.Id == id);

            if (report == null)
                return NotFound(new
                {
                    message = $"Không tìm thấy báo cáo sản phẩm ID = {id}."
                });

            return Ok(report);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateProductReportRequest request)
        {
            var orderReport = await _context.OrderReports
                .FirstOrDefaultAsync(report => report.Id == request.OrderReportId);

            if (orderReport == null)
                return NotFound(new
                {
                    message = $"Không tìm thấy báo cáo đơn hàng ID = {request.OrderReportId}."
                });

            var exists = await _context.ProductReports
                .AnyAsync(report =>
                    report.OrderReportId == request.OrderReportId &&
                    report.ProductId == request.ProductId);

            if (exists)
                return Conflict(new
                {
                    message = "Sản phẩm này đã có trong báo cáo đơn hàng."
                });

            Reporting.API.DTOs.Orders.OrderResponseDto? order;

            try
            {
                order = await _orderClient.GetOrderByIdAsync(orderReport.OrderId);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Không thể kết nối Order Management Service."
                });
            }

            if (order == null)
                return NotFound(new
                {
                    message = $"Không tìm thấy đơn hàng ID = {orderReport.OrderId} trong TH4."
                });

            var matchingItems = order.AllItems
                .Where(item => item.ProductId == request.ProductId)
                .ToList();

            if (matchingItems.Count == 0)
                return BadRequest(new
                {
                    message = "Sản phẩm không tồn tại trong đơn hàng này."
                });

            ProductResponseDto? product;

            try
            {
                product = await _productClient.GetProductByIdAsync(request.ProductId);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Không thể kết nối Product Service."
                });
            }

            if (product == null)
                return NotFound(new
                {
                    message = $"Không tìm thấy sản phẩm ID = {request.ProductId} trong TH3."
                });

            int quantitySold = matchingItems.Sum(item => item.Quantity);
            decimal revenue = matchingItems.Sum(item => item.TotalPrice);
            decimal cost = product.CostPrice * quantitySold;
            decimal profit = revenue - cost;

            var productReport = new ProductReport
            {
                OrderReportId = orderReport.Id,
                ProductId = product.Id,
                TotalSold = quantitySold,
                CurrentStock = product.StockQuantity,
                Revenue = revenue,
                Cost = cost,
                Profit = profit
            };

            _context.ProductReports.Add(productReport);

            orderReport.TotalRevenue += revenue;
            orderReport.TotalCost += cost;
            orderReport.TotalProfit += profit;

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = productReport.Id },
                new
                {
                    message = "Tạo báo cáo sản phẩm thành công.",
                    report = productReport
                });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var productReport = await _context.ProductReports
                .FirstOrDefaultAsync(report => report.Id == id);

            if (productReport == null)
                return NotFound(new
                {
                    message = $"Không tìm thấy báo cáo sản phẩm ID = {id}."
                });

            var orderReport = await _context.OrderReports
                .FirstOrDefaultAsync(report => report.Id == productReport.OrderReportId);

            if (orderReport != null)
            {
                orderReport.TotalRevenue -= productReport.Revenue;
                orderReport.TotalCost -= productReport.Cost;
                orderReport.TotalProfit -= productReport.Profit;
            }

            _context.ProductReports.Remove(productReport);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa báo cáo sản phẩm và cập nhật tổng hợp đơn hàng thành công."
            });
        }
    }
}
