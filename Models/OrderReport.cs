
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reporting.API.Models
{
    [Table("orders_reports")]
    public class OrderReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("total_revenue", TypeName = "decimal(10,2)")]
        public decimal TotalRevenue { get; set; }

        [Column("total_cost", TypeName = "decimal(10,2)")]
        public decimal TotalCost { get; set; }

        [Column("total_profit", TypeName = "decimal(10,2)")]
        public decimal TotalProfit { get; set; }

        public ICollection<ProductReport> ProductReports { get; set; }
            = new List<ProductReport>();
    }
}
