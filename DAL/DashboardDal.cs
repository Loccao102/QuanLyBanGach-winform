using System.Drawing;
using BanGachApp.Data;
using BanGachApp.Models.Dashboard;
using BanGachApp.Models.Invoices;

namespace BanGachApp.DAL;

public class DashboardDal
{
    private static readonly Color XuatColor = Color.FromArgb(22, 163, 74);
    private static readonly Color NhapColor = Color.FromArgb(217, 119, 6);

    public DashboardSummaryDto GetDashboardData()
    {
        using var db = new AppDbContext();

        var xuatInvoices = db.Invoices.Where(i => i.Type == InvoiceType.XuatHang).ToList();
        var nhapInvoices = db.Invoices.Where(i => i.Type == InvoiceType.NhapHang).ToList();

        // Hóa đơn đã hủy KHÔNG tính vào doanh thu / thống kê
        var xuatActive = xuatInvoices.Where(i => i.Status != InvoiceStatus.DaHuy).ToList();
        var nhapActive = nhapInvoices.Where(i => i.Status != InvoiceStatus.DaHuy).ToList();

        var totalXuat = xuatActive.Sum(i => i.Total);
        var totalNhap = nhapActive.Sum(i => i.Total);
        var totalRevenue = totalXuat - totalNhap;

        var invoiceCount = xuatActive.Count;
        var productCount = db.Products.Count();
        var customerCount = db.Customers.Count();

        // ---- Chart 7 ngày gần nhất ----
        var now = DateTime.Now.Date;
        var chartPoints = new List<(string Label, float Value)>();

        for (int i = 6; i >= 0; i--)
        {
            var day = now.AddDays(-i);
            var dayXuat = (float)xuatActive.Where(inv => inv.Date.Date == day).Sum(inv => inv.Total);
            var dayNhap = (float)nhapActive.Where(inv => inv.Date.Date == day).Sum(inv => inv.Total);
            chartPoints.Add((day.ToString("dd/MM"), dayXuat - dayNhap));
        }

        // ---- Recent Invoices ----
        var recent = xuatInvoices.Select(i => new RecentInvoiceDto
        {
            Code = i.Code,
            Date = i.Date,
            CustomerName = i.CustomerName,
            Total = i.Total,
            Status = i.Status,
            TypeText = "Xuất",
            IsXuat = true
        })
        .Concat(nhapInvoices.Select(i => new RecentInvoiceDto
        {
            Code = i.Code,
            Date = i.Date,
            CustomerName = i.CustomerName,
            Total = i.Total,
            Status = i.Status,
            TypeText = "Nhập",
            IsXuat = false
        }))
        .OrderByDescending(i => i.Date)
        .Take(8)
        .ToList();

        var donutSegments = new List<(string Label, float Value, Color Color)>
        {
            ("Xuất hàng", (float)totalXuat, XuatColor),
            ("Nhập hàng", (float)totalNhap, NhapColor),
        };

        return new DashboardSummaryDto
        {
            TotalRevenue = totalRevenue,
            TotalXuat = totalXuat,
            TotalNhap = totalNhap,
            InvoiceCount = invoiceCount,
            ProductCount = productCount,
            CustomerCount = customerCount,
            ChartPoints = chartPoints,
            RecentInvoices = recent,
            DonutSegments = donutSegments
        };
    }
}
