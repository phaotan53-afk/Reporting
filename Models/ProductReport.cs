
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reporting.API.Models
{
    [Table("product_reports")]
    public class ProductReport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("order_report_id")]
        public int OrderReportId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [Column("total_sold")]
        public int TotalSold { get; set; }

        [Required]
        [Column("current_stock")]
        public int CurrentStock { get; set; }

        [Column("revenue", TypeName = "decimal(10,2)")]
        public decimal Revenue { get; set; }

        [Column("cost", TypeName = "decimal(10,2)")]
        public decimal Cost { get; set; }

        [Column("profit", TypeName = "decimal(10,2)")]
        public decimal Profit { get; set; }

        [ForeignKey(nameof(OrderReportId))]
        public OrderReport? OrderReport { get; set; }
    }
}
