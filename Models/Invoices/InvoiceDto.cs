namespace BanGachApp.Models.Invoices;

public class InvoiceDto
{
    public string Code { get; set; } = "";
    public DateTime Date { get; set; }
    public InvoiceType Type { get; set; } = InvoiceType.XuatHang;
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal Total { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.DaThanhToan;
    public List<InvoiceItemDto> Items { get; set; } = new();
}
