using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public class DashboardPage : UserControl, IAuthorizable
{
    private readonly TableLayoutPanel _statsRow = new();
    private readonly TableLayoutPanel _chartsRow = new();
    private readonly TableLayoutPanel _recentInvoicesRow = new();

    public DashboardPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(24);
        AutoScroll = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 700,
            ColumnCount = 1,
            RowCount = 3,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270));
        Controls.Add(layout);

        _statsRow.Dock = DockStyle.Fill;
        _statsRow.ColumnCount = 4;
        _statsRow.RowCount = 1;
        for (int i = 0; i < 4; i++) _statsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        _chartsRow.Dock = DockStyle.Fill;
        _chartsRow.ColumnCount = 2;
        _chartsRow.RowCount = 1;
        _chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        _chartsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        _chartsRow.Margin = new Padding(0, 16, 0, 0);
        
        _recentInvoicesRow.Dock = DockStyle.Fill;
        _recentInvoicesRow.ColumnCount = 1;
        _recentInvoicesRow.RowCount = 1;
        _recentInvoicesRow.Margin = new Padding(0, 16, 0, 0);

        layout.Controls.Add(_statsRow, 0, 0);
        layout.Controls.Add(_chartsRow, 0, 1);
        layout.Controls.Add(_recentInvoicesRow, 0, 2);
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        
        var productsCount = db.Products.Count();
        var customersCount = db.Customers.Count();
        var invoicesCount = db.Invoices.Count();
        var monthRevenue = db.Invoices.Where(i => i.Status != InvoiceStatus.DaHuy).Sum(i => (decimal?)i.Total) ?? 0;
        _statsRow.Controls.Clear();
        _statsRow.Controls.Add(MakeCard("TỔNG SẢN PHẨM", productsCount.ToString(), "Mặt hàng", Theme.Blue), 0, 0);
        _statsRow.Controls.Add(MakeCard("TỔNG KHÁCH HÀNG", customersCount.ToString(), "Khách hàng", Theme.Green), 1, 0);
        _statsRow.Controls.Add(MakeCard("TỔNG HÓA ĐƠN", invoicesCount.ToString(), "Hóa đơn", Theme.Orange), 2, 0);
        _statsRow.Controls.Add(MakeCard("DOANH THU", $"{monthRevenue:#,0} đ", "Tháng này", Theme.Purple), 3, 0);

        foreach (Control c in _statsRow.Controls) c.Margin = new Padding(0, 0, 16, 0);
        _statsRow.Controls[_statsRow.Controls.Count - 1].Margin = new Padding(0);

        BuildChartsRow();
        BuildRecentInvoices(db.Invoices.OrderByDescending(i => i.Date).Take(10).ToList());
    }

    private StatCard MakeCard(string title, string value, string subtitle, Color accent)
    {
        var card = new StatCard { Dock = DockStyle.Fill, Accent = accent };
        card.Title = title;
        card.Value = value;
        card.SubtitleText = subtitle;
        return card;
    }

    private void BuildChartsRow()
    {
        _chartsRow.Controls.Clear();
        
        var lineCard = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 0) };
        var lineTitle = new Label { Text = "DOANH THU 7 NGÀY GẦN NHẤT", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };
        var lineChart = new MiniLineChart
        {
            Dock = DockStyle.Fill,
            LineColor = Theme.Primary,
            Points = new List<(string, float)>
            {
                ("T2", 80), ("T3", 120), ("T4", 90), ("T5", 150), ("T6", 110), ("T7", 160), ("CN", 140)
            }
        };
        lineCard.Controls.Add(lineChart);
        lineCard.Controls.Add(lineTitle);

        var donutCard = new RoundedPanel { Dock = DockStyle.Fill };
        var donutTitle = new Label { Text = "TỶ LỆ DOANH THU THEO LOẠI", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };
        var donutBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        donutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        donutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        var segments = new List<(string Label, float Value, Color Color)>
        {
            ("Gạch ốp lát", 45, Theme.Blue),
            ("Thiết bị vệ sinh", 25, Theme.Green),
            ("Ngói lợp", 15, Theme.Orange),
            ("Khác", 15, Theme.Purple),
        };
        var donut = new DonutChart { Dock = DockStyle.Fill, Segments = segments };

        var legend = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        foreach (var seg in segments)
        {
            var item = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
            var dot = new Panel { Size = new Size(10, 10), Margin = new Padding(0, 5, 6, 0) };
            dot.Paint += (s, e) =>
            {
                using var b = new SolidBrush(seg.Color);
                e.Graphics.FillEllipse(b, 0, 0, 9, 9);
            };
            var lbl = new Label { Text = $"{seg.Label}   {seg.Value:0}%", AutoSize = true, Font = Theme.Font(9f), ForeColor = Theme.TextPrimary };
            item.Controls.Add(dot);
            item.Controls.Add(lbl);
            legend.Controls.Add(item);
        }

        donutBody.Controls.Add(donut, 0, 0);
        donutBody.Controls.Add(legend, 1, 0);
        donutCard.Controls.Add(donutBody);
        donutCard.Controls.Add(donutTitle);

        _chartsRow.Controls.Add(lineCard, 0, 0);
        _chartsRow.Controls.Add(donutCard, 1, 0);
    }

    private void BuildRecentInvoices(List<Invoice> recent)
    {
        _recentInvoicesRow.Controls.Clear();
        
        var card = new RoundedPanel { Dock = DockStyle.Fill };
        var title = new Label { Text = "HÓA ĐƠN GẦN ĐÂY", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };

        var grid = new DataGridView { Dock = DockStyle.Fill };
        GridStyle.Apply(grid);
        grid.Columns.Add("Code", "Mã hóa đơn");
        grid.Columns.Add("Date", "Ngày tạo");
        grid.Columns.Add("Customer", "Khách hàng");
        grid.Columns.Add("Total", "Tổng tiền");
        var statusCol = new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Trạng thái" };
        grid.Columns.Add(statusCol);

        foreach (var inv in recent)
            grid.Rows.Add(inv.Code, inv.Date.ToString("dd/MM/yyyy HH:mm"), inv.CustomerName, $"{inv.Total:#,0}", inv.Status);

        grid.CellPainting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != statusCol.Index) return;
            e.PaintBackground(e.CellBounds, true);
            var status = e.Value?.ToString() ?? "";
            StatusBadge.Draw(e.Graphics!, e.CellBounds, status, grid.DefaultCellStyle.Font!);
            e.Handled = true;
        };

        card.Controls.Add(grid);
        card.Controls.Add(title);
        
        _recentInvoicesRow.Controls.Add(card, 0, 0);
    }

    public bool IsAuthorized(UserRole role)
    {
        return true; // Admin and Employee
    }
}
