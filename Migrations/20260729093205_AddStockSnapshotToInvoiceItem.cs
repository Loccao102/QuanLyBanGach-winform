using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BanGachApp.Migrations
{
    /// <inheritdoc />
    public partial class AddStockSnapshotToInvoiceItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StockAfter",
                table: "InvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockBefore",
                table: "InvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockAfter",
                table: "InvoiceItems");

            migrationBuilder.DropColumn(
                name: "StockBefore",
                table: "InvoiceItems");
        }
    }
}
