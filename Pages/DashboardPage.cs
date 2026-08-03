using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class DashboardPage : UserControl, IAuthorizable
{
    private static readonly Color PositiveColor = Color.FromArgb(37, 99, 235);
    private static readonly Color NegativeColor = Color.FromArgb(220, 38, 38);
    private static readonly Color XuatColor = Color.FromArgb(22, 163, 74);
    private static readonly Color NhapColor = Color.FromArgb(217, 119, 6);

    public DashboardPage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvRecentInvoices);
        dgvRecentInvoices.CellFormatting += DgvRecentInvoices_CellFormatting;
        dgvRecentInvoices.CellPainting += DgvRecentInvoices_CellPainting;
    }

    public bool IsAuthorized(UserRole role) => true;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadDashboardData();
    }

    private void LoadDashboardData()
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

        cardRevenue.ValueText = $"{totalRevenue:#,0} đ";
        cardRevenue.AccentColor = totalRevenue < 0 ? NegativeColor : PositiveColor;

        cardInvoices.ValueText = invoiceCount.ToString("N0");
        cardProducts.ValueText = productCount.ToString("N0");
        cardCustomers.ValueText = customerCount.ToString("N0");

        // ---- Chart 7 ngày gần nhất: doanh thu ròng mỗi ngày (không tính hóa đơn đã hủy) ----
        var now = DateTime.Now.Date;
        var chartPoints = new List<(string Label, float Value)>();

        for (int i = 6; i >= 0; i--)
        {
            var day = now.AddDays(-i);
            var dayXuat = (float)xuatActive.Where(inv => inv.Date.Date == day).Sum(inv => inv.Total);
            var dayNhap = (float)nhapActive.Where(inv => inv.Date.Date == day).Sum(inv => inv.Total);
            chartPoints.Add((day.ToString("dd/MM"), dayXuat - dayNhap));
        }

        miniChart.SetData(chartPoints);

        // ---- Danh sách gần nhất: gộp cả Xuất lẫn Nhập, kèm cả hóa đơn đã hủy để tra cứu ----
        var recent = xuatInvoices.Select(i => new
        {
            i.Code,
            i.Date,
            DateStr = i.Date.ToString("dd/MM/yyyy HH:mm"),
            i.CustomerName,
            i.Total,
            i.Status,
            TypeText = "Xuất",
            IsXuat = true
        })
            .Concat(nhapInvoices.Select(i => new
            {
                i.Code,
                i.Date,
                DateStr = i.Date.ToString("dd/MM/yyyy HH:mm"),
                i.CustomerName,
                i.Total,
                i.Status,
                TypeText = "Nhập",
                IsXuat = false
            }))
            .OrderByDescending(i => i.Date)
            .Take(8)
            .ToList();

        dgvRecentInvoices.DataSource = recent;

        // ---- Donut: tỷ lệ Xuất / Nhập (không tính hóa đơn đã hủy) ----
        donutChart.Segments = new List<(string Label, float Value, Color Color)>
        {
            ("Xuất hàng", (float)totalXuat, XuatColor),
            ("Nhập hàng", (float)totalNhap, NhapColor),
        };
        donutChart.Invalidate();

        BuildDonutLegend(totalXuat, totalNhap);
    }

    private void BuildDonutLegend(decimal totalXuat, decimal totalNhap)
    {
        pnlDonutLegend.Controls.Clear();
        var total = totalXuat + totalNhap;

        void AddItem(string name, decimal value, Color color)
        {
            var pct = total <= 0 ? 0 : value / total * 100m;

            var row = new Panel { Width = 260, Height = 42, Margin = new Padding(0, 4, 0, 4) };
            var dot = new Panel { BackColor = color, Size = new Size(10, 10), Location = new Point(0, 5) };
            var lbl = new Label
            {
                AutoSize = true,
                Location = new Point(18, 0),
                Font = new Font(Theme.Font(9f), FontStyle.Bold),
                Text = $"{name}: {pct:0.#}%"
            };
            var lblValue = new Label
            {
                AutoSize = true,
                Location = new Point(18, 18),
                Font = Theme.Font(8.5f),
                ForeColor = Theme.TextSecondary,
                Text = $"{value:#,0} đ"
            };

            row.Controls.Add(dot);
            row.Controls.Add(lbl);
            row.Controls.Add(lblValue);
            pnlDonutLegend.Controls.Add(row);
        }

        AddItem("Xuất hàng", totalXuat, XuatColor);
        AddItem("Nhập hàng", totalNhap, NhapColor);
    }

    private void DgvRecentInvoices_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colStatus?.Index) return;
        e.PaintBackground(e.CellBounds, true);
        StatusBadge.Draw(e.Graphics!, e.CellBounds, e.Value, dgvRecentInvoices.DefaultCellStyle.Font!);
        e.Handled = true;
    }

    private void DgvRecentInvoices_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvRecentInvoices.Rows[e.RowIndex];
        if (row.DataBoundItem == null) return;

        var isXuatProp = row.DataBoundItem.GetType().GetProperty("IsXuat");
        if (isXuatProp == null) return;
        var isXuat = (bool)(isXuatProp.GetValue(row.DataBoundItem) ?? true);

        var colName = dgvRecentInvoices.Columns[e.ColumnIndex].Name;

        if (colName == "colTotal" && e.Value is decimal total)
        {
            e.CellStyle.ForeColor = isXuat ? XuatColor : NhapColor;
            e.Value = isXuat ? $"+{total:#,0}" : $"-{total:#,0}";
            e.FormattingApplied = true;
        }
        else if (colName == "colType")
        {
            e.CellStyle.ForeColor = isXuat ? XuatColor : NhapColor;
            e.CellStyle.Font = new Font(dgvRecentInvoices.Font, FontStyle.Bold);
        }
    }
}