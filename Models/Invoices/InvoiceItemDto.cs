namespace BanGachApp.Models.Invoices;

public class InvoiceItemDto
{
    public int Id { get; set; }
    public string InvoiceCode { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public int StockBefore { get; set; }
    public int StockAfter { get; set; }
    public decimal Total => Quantity * Price;
}
