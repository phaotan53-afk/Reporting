
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reporting.API.Data;
using Reporting.API.DTOs.Orders;
using Reporting.API.DTOs.Products;
using Reporting.API.Models;
using Reporting.API.Services;

namespace Reporting.API.Controllers
{
    [ApiController]
    [Route("reports/orders")]
    public class OrderReportsController : ControllerBase
    {
        private readonly ReportingDbContext _context;
        private readonly OrderManagementClient _orderClient;
        private readonly ProductServiceClient _productClient;

        public OrderReportsController(
            ReportingDbContext context,
            OrderManagementClient orderClient,
            ProductServiceClient productClient)
        {
            _context = context;
            _orderClient = orderClient;
            _productClient = productClient;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderReport>>> GetAll()
        {
            var reports = await _context.OrderReports
                .AsNoTracking()
                .Include(report => report.ProductReports)
                .OrderByDescending(report => report.Id)
                .ToListAsync();

            return Ok(reports);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderReport>> GetById(int id)
        {
            var report = await _context.OrderReports
                .AsNoTracking()
                .Include(report => report.ProductReports)
                .FirstOrDefaultAsync(report => report.Id == id);

            if (report == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy báo cáo đơn hàng ID = {id}."
                });
            }

            return Ok(report);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateOrderReportRequest request)
        {
            var exists = await _context.OrderReports
                .AnyAsync(report => report.OrderId == request.OrderId);

            if (exists)
            {
                return Conflict(new
                {
                    message = "Đơn hàng này đã có báo cáo."
                });
            }

            OrderResponseDto? order;

            try
            {
                order = await _orderClient.GetOrderByIdAsync(
                    request.OrderId);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "Không thể kết nối Order Management Service."
                });
            }

            if (order == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy đơn hàng ID = {request.OrderId}."
                });
            }

            var orderItems = order.AllItems;

            if (orderItems.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Đơn hàng không có sản phẩm."
                });
            }

            var groupedItems = orderItems
                .GroupBy(item => item.ProductId)
                .ToList();

            var productReports = new List<ProductReport>();

            decimal totalRevenue = 0;
            decimal totalCost = 0;

            foreach (var group in groupedItems)
            {
                ProductResponseDto? product;

                try
                {
                    product = await _productClient.GetProductByIdAsync(
                        group.Key);
                }
                catch (HttpRequestException)
                {
                    return StatusCode(503, new
                    {
                        message = "Không thể kết nối Product Service."
                    });
                }

                if (product == null)
                {
                    return BadRequest(new
                    {
                        message = $"Không tìm thấy sản phẩm ID = {group.Key}."
                    });
                }

                int quantitySold = group.Sum(item => item.Quantity);
                decimal revenue = group.Sum(item => item.TotalPrice);
                decimal cost = product.CostPrice * quantitySold;
                decimal profit = revenue - cost;

                totalRevenue += revenue;
                totalCost += cost;

                productReports.Add(new ProductReport
                {
                    ProductId = product.Id,
                    TotalSold = quantitySold,
                    CurrentStock = product.StockQuantity,
                    Revenue = revenue,
                    Cost = cost,
                    Profit = profit
                });
            }

            var orderReport = new OrderReport
            {
                OrderId = order.Id,
                TotalRevenue = totalRevenue,
                TotalCost = totalCost,
                TotalProfit = totalRevenue - totalCost,
                ProductReports = productReports
            };

            _context.OrderReports.Add(orderReport);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = orderReport.Id },
                new
                {
                    message = "Tạo báo cáo đơn hàng thành công.",
                    report = orderReport
                });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var report = await _context.OrderReports
                .FirstOrDefaultAsync(report => report.Id == id);

            if (report == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy báo cáo đơn hàng ID = {id}."
                });
            }

            _context.OrderReports.Remove(report);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xóa báo cáo đơn hàng thành công."
            });
        }
    }
}
