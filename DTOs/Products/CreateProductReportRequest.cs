
using System.ComponentModel.DataAnnotations;

namespace Reporting.API.DTOs.Products
{
    public class CreateProductReportRequest
    {
        [Range(1, int.MaxValue)]
        public int OrderReportId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }
    }
}
