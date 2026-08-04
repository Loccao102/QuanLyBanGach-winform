using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Users;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class DashboardPage : UserControl, IAuthorizable
{
    private static readonly Color PositiveColor = Color.FromArgb(37, 99, 235);
    private static readonly Color NegativeColor = Color.FromArgb(220, 38, 38);
    private static readonly Color XuatColor = Color.FromArgb(22, 163, 74);
    private static readonly Color NhapColor = Color.FromArgb(217, 119, 6);

    private readonly DashboardDal _dashboardDal = new();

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
        var summary = _dashboardDal.GetDashboardData();

        cardRevenue.ValueText = $"{summary.TotalRevenue:#,0} đ";
        cardRevenue.AccentColor = summary.TotalRevenue < 0 ? NegativeColor : PositiveColor;

        cardInvoices.ValueText = summary.InvoiceCount.ToString("N0");
        cardProducts.ValueText = summary.ProductCount.ToString("N0");
        cardCustomers.ValueText = summary.CustomerCount.ToString("N0");

        miniChart.SetData(summary.ChartPoints);

        var recentView = summary.RecentInvoices.Select(i => new
        {
            i.Code,
            i.Date,
            DateStr = i.Date.ToString("dd/MM/yyyy HH:mm"),
            i.CustomerName,
            i.Total,
            i.Status,
            i.TypeText,
            i.IsXuat
        }).ToList();

        dgvRecentInvoices.DataSource = recentView;

        donutChart.Segments = summary.DonutSegments;
        donutChart.Invalidate();

        BuildDonutLegend(summary.TotalXuat, summary.TotalNhap);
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
