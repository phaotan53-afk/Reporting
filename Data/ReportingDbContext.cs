
using Microsoft.EntityFrameworkCore;
using Reporting.API.Models;

namespace Reporting.API.Data
{
    public class ReportingDbContext : DbContext
    {
        public ReportingDbContext(
            DbContextOptions<ReportingDbContext> options
        ) : base(options)
        {
        }

        public DbSet<OrderReport> OrderReports { get; set; }
        public DbSet<ProductReport> ProductReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OrderReport>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.TotalRevenue)
                    .HasPrecision(10, 2);

                entity.Property(e => e.TotalCost)
                    .HasPrecision(10, 2);

                entity.Property(e => e.TotalProfit)
                    .HasPrecision(10, 2);

                entity.HasMany(e => e.ProductReports)
                    .WithOne(e => e.OrderReport)
                    .HasForeignKey(e => e.OrderReportId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ProductReport>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Revenue)
                    .HasPrecision(10, 2);

                entity.Property(e => e.Cost)
                    .HasPrecision(10, 2);

                entity.Property(e => e.Profit)
                    .HasPrecision(10, 2);
            });
        }
    }
}
