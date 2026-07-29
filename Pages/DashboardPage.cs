using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;
using System.Drawing.Drawing2D;

namespace BanGachApp.Pages;

public class DashboardPage : UserControl, IAuthorizable
{
    private readonly TableLayoutPanel _statsRow = new();
    private readonly TableLayoutPanel _chartsRow = new();
    private readonly TableLayoutPanel _recentInvoicesRow = new();
    private readonly TableLayoutPanel _topProductsRow = new();

    public DashboardPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;
        Padding = new Padding(24);
        AutoScroll = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 960,
            ColumnCount = 1,
            RowCount = 4,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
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

        _topProductsRow.Dock = DockStyle.Fill;
        _topProductsRow.ColumnCount = 1;
        _topProductsRow.RowCount = 1;
        _topProductsRow.Margin = new Padding(0, 16, 0, 0);

        layout.Controls.Add(_statsRow, 0, 0);
        layout.Controls.Add(_chartsRow, 0, 1);
        layout.Controls.Add(_recentInvoicesRow, 0, 2);
        layout.Controls.Add(_topProductsRow, 0, 3);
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

        var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        var monthXuat = db.Invoices
            .Where(i => i.Type == InvoiceType.XuatHang && i.Status != InvoiceStatus.DaHuy && i.Date >= monthStart)
            .Sum(i => (decimal?)i.Total) ?? 0;

        var monthNhap = db.Invoices
            .Where(i => i.Type == InvoiceType.NhapHang && i.Status != InvoiceStatus.DaHuy && i.Date >= monthStart)
            .Sum(i => (decimal?)i.Total) ?? 0;

        var monthRevenue = monthXuat - monthNhap;

        _statsRow.Controls.Clear();
        _statsRow.Controls.Add(MakeCard("TỔNG SẢN PHẨM", productsCount.ToString(), "Mặt hàng", Theme.Blue), 0, 0);
        _statsRow.Controls.Add(MakeCard("TỔNG KHÁCH HÀNG", customersCount.ToString(), "Khách hàng", Theme.Green), 1, 0);
        _statsRow.Controls.Add(MakeCard("TỔNG HÓA ĐƠN", invoicesCount.ToString(), "Hóa đơn", Theme.Orange), 2, 0);
        _statsRow.Controls.Add(MakeCard("DOANH THU", $"{monthRevenue:#,0} đ", "Tháng này", Theme.Purple), 3, 0);

        foreach (Control c in _statsRow.Controls) c.Margin = new Padding(0, 0, 16, 0);
        _statsRow.Controls[_statsRow.Controls.Count - 1].Margin = new Padding(0);

        BuildChartsRow(db);
        BuildRecentInvoices(db.Invoices.OrderByDescending(i => i.Date).Take(10).ToList());
        BuildTopProducts(db);
    }

    private StatCard MakeCard(string title, string value, string subtitle, Color accent)
    {
        var card = new StatCard { Dock = DockStyle.Fill, Accent = accent };
        card.Title = title;
        card.Value = value;
        card.SubtitleText = subtitle;
        return card;
    }

    private void BuildChartsRow(AppDbContext db)
    {
        _chartsRow.Controls.Clear();

        // ---------- Doanh thu 7 ngày gần nhất (xuất - nhập, theo ngày) ----------
        var today = DateTime.Today;
        var sevenDaysAgo = today.AddDays(-6);

        var invoicesInRange = db.Invoices
            .Where(i => i.Status != InvoiceStatus.DaHuy
                     && i.Date >= sevenDaysAgo && i.Date < today.AddDays(1))
            .Select(i => new { i.Date, i.Total, i.Type })
            .AsEnumerable()
            .GroupBy(i => i.Date.Date)
            .ToDictionary(
                g => g.Key,
                g => g.Where(x => x.Type == InvoiceType.XuatHang).Sum(x => x.Total)
                    - g.Where(x => x.Type == InvoiceType.NhapHang).Sum(x => x.Total));

        var points = new List<(string, float)>();
        for (int i = 0; i < 7; i++)
        {
            var day = sevenDaysAgo.AddDays(i);
            var label = day.ToString("dd/MM");
            var value = invoicesInRange.TryGetValue(day, out var net) ? (float)net : 0f;
            points.Add((label, value));
        }

        var lineCard = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 0) };
        var lineTitle = new Label { Text = "DOANH THU 7 NGÀY GẦN NHẤT", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };
        var lineChart = new MiniLineChart
        {
            Dock = DockStyle.Fill,
            LineColor = Theme.Primary,
            Points = points
        };
        lineCard.Controls.Add(lineChart);
        lineCard.Controls.Add(lineTitle);

        // ---------- Tỷ lệ Xuất / Nhập ----------
        var xuatTotal = db.Invoices
            .Where(i => i.Type == InvoiceType.XuatHang && i.Status != InvoiceStatus.DaHuy)
            .Sum(i => (decimal?)i.Total) ?? 0;
        var nhapTotal = db.Invoices
            .Where(i => i.Type == InvoiceType.NhapHang && i.Status != InvoiceStatus.DaHuy)
            .Sum(i => (decimal?)i.Total) ?? 0;
        var totalXN = xuatTotal + nhapTotal;

        var segments = new List<(string Label, float Value, Color Color)>();
        if (totalXN > 0)
        {
            segments.Add(("Xuất hàng", (float)(xuatTotal / totalXN * 100), Theme.Blue));
            segments.Add(("Nhập hàng", (float)(nhapTotal / totalXN * 100), Theme.Orange));
        }
        else
        {
            segments.Add(("Chưa có dữ liệu", 100, Theme.TextSecondary));
        }

        var donutCard = new RoundedPanel { Dock = DockStyle.Fill };
        var donutTitle = new Label { Text = "TỶ LỆ XUẤT / NHẬP", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };
        var donutBody = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        donutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        donutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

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
        var typeCol = new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Loại" };
        grid.Columns.Add(typeCol);
        grid.Columns.Add("Customer", "Khách hàng");
        grid.Columns.Add("Total", "Tổng tiền");
        var statusCol = new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Trạng thái" };
        grid.Columns.Add(statusCol);

        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.CardBackground;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextSecondary;
        foreach (var inv in recent)
            grid.Rows.Add(inv.Code, inv.Date.ToString("dd/MM/yyyy HH:mm"), inv.Type, inv.CustomerName, $"{inv.Total:#,0}", inv.Status);

        grid.CellPainting += (s, e) =>
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == statusCol.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                StatusBadge.Draw(e.Graphics!, e.CellBounds, e.Value, grid.DefaultCellStyle.Font!);
                e.Handled = true;
            }
            else if (e.ColumnIndex == typeCol.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                TypeBadge.Draw(e.Graphics!, e.CellBounds, e.Value, grid.DefaultCellStyle.Font!);
                e.Handled = true;
            }
        };

        card.Controls.Add(grid);
        card.Controls.Add(title);

        _recentInvoicesRow.Controls.Add(card, 0, 0);
    }

    private void BuildTopProducts(AppDbContext db)
    {
        _topProductsRow.Controls.Clear();

        var card = new RoundedPanel { Dock = DockStyle.Fill };
        var title = new Label { Text = "TOP 5 SẢN PHẨM BÁN CHẠY", Dock = DockStyle.Top, Height = 26, Font = Theme.Font(9f, FontStyle.Bold), ForeColor = Theme.TextSecondary };

        var topProducts = db.Invoices
            .Where(i => i.Type == InvoiceType.XuatHang && i.Status != InvoiceStatus.DaHuy)
            .SelectMany(i => i.Items)
            .GroupBy(x => x.ProductCode)
            .Select(g => new
            {
                Name = g.Select(x => x.ProductName).FirstOrDefault(n => !string.IsNullOrEmpty(n)) ?? g.Key,
                Revenue = g.Sum(x => x.Quantity * x.Price)
            })
            .OrderByDescending(x => x.Revenue)
            .Take(5)
            .ToList();

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = Math.Max(topProducts.Count, 1) };

        var palette = new[] { Theme.Blue, Theme.Green, Theme.Orange, Theme.Purple, Theme.Danger };

        if (topProducts.Count == 0)
        {
            body.Controls.Add(new Label { Text = "Chưa có dữ liệu", Dock = DockStyle.Fill, ForeColor = Theme.TextSecondary, TextAlign = ContentAlignment.MiddleLeft });
        }
        else
        {
            decimal max = topProducts.Max(x => x.Revenue);
            for (int i = 0; i < topProducts.Count; i++)
            {
                var rank = i + 1;
                var name = topProducts[i].Name;
                var revenue = topProducts[i].Revenue;
                var color = palette[i % palette.Length];
                var ratio = max > 0 ? (float)(revenue / max) : 0f;

                var row = new Panel { Dock = DockStyle.Fill, Height = 38, Margin = new Padding(0, 2, 0, 6) };
                row.Paint += (s, e) =>
                {
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    using var nameFont = Theme.Font(9f, FontStyle.Bold);
                    using var valFont = Theme.Font(8.5f);
                    using var nameBrush = new SolidBrush(Theme.TextPrimary);
                    using var valBrush = new SolidBrush(Theme.TextSecondary);

                    var nameText = $"{rank}. {name}";
                    var valText = $"{revenue:#,0} đ";
                    var valSize = g.MeasureString(valText, valFont);

                    g.DrawString(nameText, nameFont, nameBrush, 0, 0);
                    g.DrawString(valText, valFont, valBrush, row.Width - valSize.Width, 2);

                    int barY = 22, barHeight = 8;
                    var bgRect = new Rectangle(0, barY, row.Width, barHeight);
                    using var bgPath = RoundedRect(bgRect, barHeight);
                    using var bgBrush = new SolidBrush(Theme.WithAlpha(Theme.TextSecondary, 25));
                    g.FillPath(bgBrush, bgPath);

                    int barWidth = Math.Max((int)(row.Width * ratio), ratio > 0 ? barHeight : 0);
                    if (barWidth > 0)
                    {
                        var fgRect = new Rectangle(0, barY, barWidth, barHeight);
                        using var fgPath = RoundedRect(fgRect, barHeight);
                        using var fgBrush = new SolidBrush(color);
                        g.FillPath(fgBrush, fgPath);
                    }
                };
                body.Controls.Add(row);
            }
        }

        card.Controls.Add(body);
        card.Controls.Add(title);

        _topProductsRow.Controls.Add(card, 0, 0);
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int diameter)
    {
        var path = new GraphicsPath();
        var d = Math.Min(diameter, Math.Min(bounds.Width, bounds.Height));
        if (d <= 0) { path.AddRectangle(bounds); return path; }
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public bool IsAuthorized(UserRole role)
    {
        return role == UserRole.Admin;
    }
}