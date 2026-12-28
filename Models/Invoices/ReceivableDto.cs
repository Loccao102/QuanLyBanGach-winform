namespace BanGachApp.Models.Invoices;

public class ReceivableDto
{
    public string InvoiceCode { get; set; } = "";
    public DateTime InvoiceDate { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal InvoiceTotal { get; set; }
    public decimal PaidTotal { get; set; }
    public decimal Outstanding => Math.Max(0, InvoiceTotal - PaidTotal);
    public List<ReceivablePaymentDto> Payments { get; set; } = new();
}

public class ReceivablePaymentDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string Note { get; set; } = "";
}