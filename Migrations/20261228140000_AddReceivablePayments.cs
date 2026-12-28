using BanGachApp.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BanGachApp.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261228140000_AddReceivablePayments")]
public partial class AddReceivablePayments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ReceivablePayments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                InvoiceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReceivablePayments", x => x.Id);
                table.ForeignKey(
                    name: "FK_ReceivablePayments_Invoices_InvoiceCode",
                    column: x => x.InvoiceCode,
                    principalTable: "Invoices",
                    principalColumn: "Code",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ReceivablePayments_InvoiceCode",
            table: "ReceivablePayments",
            column: "InvoiceCode");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ReceivablePayments");
    }
}