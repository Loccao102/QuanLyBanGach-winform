using System.Drawing;

namespace BanGachApp.Models.Dashboard;

public class DashboardSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TotalXuat { get; set; }
    public decimal TotalNhap { get; set; }
    public int InvoiceCount { get; set; }
    public int ProductCount { get; set; }
    public int CustomerCount { get; set; }
    public List<(string Label, float Value)> ChartPoints { get; set; } = new();
    public List<RecentInvoiceDto> RecentInvoices { get; set; } = new();
    public List<(string Label, float Value, Color Color)> DonutSegments { get; set; } = new();
}

public class RecentInvoiceDto
{
    public string Code { get; set; } = "";
    public DateTime Date { get; set; }
    public string DateStr => Date.ToString("dd/MM/yyyy HH:mm");
    public string CustomerName { get; set; } = "";
    public decimal Total { get; set; }
    public Invoices.InvoiceStatus Status { get; set; }
    public string TypeText { get; set; } = "";
    public bool IsXuat { get; set; }
}
