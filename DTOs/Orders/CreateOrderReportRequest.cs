
using System.ComponentModel.DataAnnotations;

namespace Reporting.API.DTOs.Orders
{
    public class CreateOrderReportRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }
    }
}
