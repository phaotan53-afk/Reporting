using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Reporting.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentStockToProductReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "current_stock",
                table: "product_reports",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "current_stock",
                table: "product_reports");
        }
    }
}
