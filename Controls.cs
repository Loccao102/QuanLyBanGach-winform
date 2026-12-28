using BanGachApp;
using BanGachApp.Models.Invoices;
using System.Drawing.Drawing2D;

namespace BanGachApp.UI;

/// <summary>A plain panel with rounded corners and an optional thin border.</summary>
public class RoundedPanel : Panel
{
    public int Radius { get; set; } = 14;
    public Color BorderColor { get; set; } = Theme.Border;
    public bool ShowBorder { get; set; } = true;

    public RoundedPanel()
    {
        DoubleBuffered = true;
        BackColor = Theme.CardBackground;
        Padding = new Padding(16);
    }

    private GraphicsPath GetPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = GetPath(rect, Radius);
        using var brush = new SolidBrush(BackColor);
        e.Graphics.FillPath(brush, path);
        if (ShowBorder)
        {
            using var pen = new Pen(BorderColor, 1);
            e.Graphics.DrawPath(pen, path);
        }
        Region = new Region(path);
    }
}

/// <summary>Dashboard stat card: colored icon chip + big number + caption.</summary>
public class StatCard : RoundedPanel
{
    private readonly Label _titleLabel = new();
    private readonly Label _valueLabel = new();
    private readonly Label _subtitleLabel = new();
    private readonly Panel _iconChip = new();
    private Color _accent = Theme.Blue;

    public string Title { get => _titleLabel.Text; set => _titleLabel.Text = value; }
    public string Value { get => _valueLabel.Text; set => _valueLabel.Text = value; }
    public string ValueText { get => _valueLabel.Text; set => _valueLabel.Text = value; }
    public string SubtitleText { get => _subtitleLabel.Text; set => _subtitleLabel.Text = value; }
    public Color Accent
    {
        get => _accent;
        set { _accent = value; _iconChip.Invalidate(); }
    }
    public Color AccentColor
    {
        get => _accent;
        set { _accent = value; _iconChip.Invalidate(); }
    }

    public StatCard()
    {
        Padding = new Padding(18);
        Height = 110;

        _iconChip.Size = new Size(46, 46);
        _iconChip.Location = new Point(18, 18);
        _iconChip.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var b = new SolidBrush(Theme.WithAlpha(_accent, 40));
            e.Graphics.FillEllipse(b, 0, 0, _iconChip.Width - 1, _iconChip.Height - 1);
            using var b2 = new SolidBrush(_accent);
            var inner = new Rectangle(13, 13, 20, 20);
            e.Graphics.FillEllipse(b2, inner);
        };

        _titleLabel.Font = Theme.Font(9f);
        _titleLabel.ForeColor = Theme.TextSecondary;
        _titleLabel.AutoSize = true;
        _titleLabel.Location = new Point(76, 18);

        _valueLabel.Font = Theme.Font(18f, FontStyle.Bold);
        _valueLabel.ForeColor = Theme.TextPrimary;
        _valueLabel.AutoSize = true;
        _valueLabel.Location = new Point(76, 38);

        _subtitleLabel.Font = Theme.Font(8.5f);
        _subtitleLabel.ForeColor = Theme.TextSecondary;
        _subtitleLabel.AutoSize = true;
        _subtitleLabel.Location = new Point(76, 66);

        Controls.Add(_iconChip);
        Controls.Add(_titleLabel);
        Controls.Add(_valueLabel);
        Controls.Add(_subtitleLabel);
    }
}

/// <summary>A hand-drawn line/area chart, no external chart library needed.</summary>
public class MiniLineChart : Control
{
    public List<(string Label, float Value)> Points { get; set; } = new();
    public Color LineColor { get; set; } = Theme.Primary;

    public MiniLineChart() { DoubleBuffered = true; }

    public void SetData(IEnumerable<float> data)
    {
        var list = data.ToList();
        Points.Clear();
        for (int i = 0; i < list.Count; i++)
        {
            string label = i == list.Count - 1 ? "Hôm nay" : $"T-{list.Count - 1 - i}";
            Points.Add((label, list[i]));
        }
        Invalidate();
    }

    public void SetData(List<(string Label, float Value)> points)
    {
        Points = points ?? new();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Points.Count < 2) return;

        int padLeft = 46, padBottom = 28, padTop = 14, padRight = 14;
        var plot = new Rectangle(padLeft, padTop, Width - padLeft - padRight, Height - padTop - padBottom);

        float max = Points.Max(p => p.Value);
        float min = Math.Min(0, Points.Min(p => p.Value)); // cho phép âm, nhưng vẫn hiển thị mốc 0 nếu toàn số dương
        float range = Math.Max(max - min, 1);

        // gridlines + y labels
        using var gridPen = new Pen(Theme.Border);
        using var gridFont = Theme.Font(7.5f);
        using var gridBrush = new SolidBrush(Theme.TextSecondary);
        for (int i = 0; i <= 4; i++)
        {
            float y = plot.Bottom - (plot.Height * i / 4f);
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            float val = range * i / 4f;
            string label = val >= 1000 ? $"{val / 1000:0}k" : $"{val:0}";
            var size = g.MeasureString(label, gridFont);
            g.DrawString(label, gridFont, gridBrush, plot.Left - size.Width - 6, y - size.Height / 2);
        }

        // points
        var pts = new PointF[Points.Count];
        for (int i = 0; i < Points.Count; i++)
        {
            float x = plot.Left + plot.Width * i / (float)(Points.Count - 1);
            float y = plot.Bottom - plot.Height * ((Points[i].Value - min) / range);
            pts[i] = new PointF(x, y);
        }

        // filled area
        using var path = new GraphicsPath();
        path.AddLine(pts[0].X, plot.Bottom, pts[0].X, pts[0].Y);
        for (int i = 1; i < pts.Length; i++) path.AddLine(pts[i - 1], pts[i]);
        path.AddLine(pts[^1].X, pts[^1].Y, pts[^1].X, plot.Bottom);
        path.CloseFigure();
        using var fillBrush = new LinearGradientBrush(plot, Theme.WithAlpha(LineColor, 70), Theme.WithAlpha(LineColor, 5), LinearGradientMode.Vertical);
        g.FillPath(fillBrush, path);

        using var linePen = new Pen(LineColor, 2.4f) { LineJoin = LineJoin.Round };
        g.DrawLines(linePen, pts);

        using var dotBrush = new SolidBrush(Color.White);
        using var dotPen = new Pen(LineColor, 2f);
        using var labelFont = Theme.Font(7.5f);
        using var labelBrush = new SolidBrush(Theme.TextSecondary);
        for (int i = 0; i < pts.Length; i++)
        {
            g.FillEllipse(dotBrush, pts[i].X - 4, pts[i].Y - 4, 8, 8);
            g.DrawEllipse(dotPen, pts[i].X - 4, pts[i].Y - 4, 8, 8);
            var lbl = Points[i].Label;
            var lsize = g.MeasureString(lbl, labelFont);
            g.DrawString(lbl, labelFont, labelBrush, pts[i].X - lsize.Width / 2, plot.Bottom + 6);
        }
    }
}

/// <summary>A hand-drawn donut chart with a side legend list drawn by the caller.</summary>
public class DonutChart : Control
{
    public List<(string Label, float Value, Color Color)> Segments { get; set; } = new();

    public DonutChart() { DoubleBuffered = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Segments.Count == 0) return;

        int size = Math.Min(Width, Height) - 4;
        var rect = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
        float total = Segments.Sum(s => s.Value);
        float start = -90;

        foreach (var seg in Segments)
        {
            float sweep = total <= 0 ? 0 : seg.Value / total * 360f;
            using var brush = new SolidBrush(seg.Color);
            g.FillPie(brush, rect, start, sweep);
            start += sweep;
        }

        int holeMargin = size / 3;
        var hole = new Rectangle(rect.X + holeMargin, rect.Y + holeMargin, size - holeMargin * 2, size - holeMargin * 2);
        using var holeBrush = new SolidBrush(Theme.CardBackground);
        g.FillEllipse(holeBrush, hole);
    }
}

/// <summary>Flat sidebar navigation button with an active state.</summary>
public class SidebarButton : Button
{
    private bool _selected;
    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    public SidebarButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        FlatAppearance.MouseOverBackColor = Theme.SidebarActiveBg;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(20, 0, 0, 0);
        Height = 42;
        Font = Theme.Font(10f);
        Cursor = Cursors.Hand;
        FlatAppearance.MouseDownBackColor = Theme.SidebarActiveBg;
        UpdateColors();
    }

    public void UpdateColors()
    {
        BackColor = Selected ? Theme.SidebarActiveBg : Theme.SidebarBackground;
        ForeColor = Selected ? Theme.SidebarTextActive : Theme.SidebarText;
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);
        if (Selected)
        {
            using var brush = new SolidBrush(Theme.Primary);
            pevent.Graphics.FillRectangle(brush, 0, 6, 4, Height - 12);
        }
    }
}


public static class StatusBadge
{
    public static Color ColorFor(string status) => status switch
    {
        "Đã thanh toán" => Theme.Green,
        "Đang xử lý" => Theme.Orange,
        "Còn công nợ" => Theme.Danger,
        "Đã hủy" => Theme.Danger,
        _ => Theme.TextSecondary
    };

    /// <summary>Chấp nhận cả InvoiceStatus enum lẫn string, tự quy về text hiển thị tiếng Việt.</summary>
    private static string ToDisplayText(object? rawValue) => rawValue switch
    {
        InvoiceStatus s => s.ToDisplayString(),
        string str => str,
        _ => rawValue?.ToString() ?? ""
    };

    public static void Draw(Graphics g, Rectangle cellBounds, object? rawValue, Font font)
    {
        var status = ToDisplayText(rawValue);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var color = ColorFor(status);
        var size = g.MeasureString(status, font);
        int pillWidth = (int)size.Width + 24;
        int pillHeight = 22;
        var pillRect = new Rectangle(
            cellBounds.X + (cellBounds.Width - pillWidth) / 2,
            cellBounds.Y + (cellBounds.Height - pillHeight) / 2,
            pillWidth, pillHeight);

        using var path = new GraphicsPath();
        int r = pillHeight;
        path.AddArc(pillRect.X, pillRect.Y, r, r, 90, 180);
        path.AddArc(pillRect.Right - r, pillRect.Y, r, r, 270, 180);
        path.CloseFigure();

        using var bg = new SolidBrush(Theme.WithAlpha(color, 35));
        g.FillPath(bg, path);
        using var textBrush = new SolidBrush(color);
        var textRect = new RectangleF(pillRect.X, pillRect.Y, pillRect.Width, pillRect.Height);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(status, font, textBrush, textRect, sf);
    }
}
public static class TypeBadge
{
    public static Color ColorFor(string type) => type switch
    {
        "Nhập hàng" => Theme.Green,
        "Xuất hàng" => Theme.Blue,
        _ => Theme.TextSecondary
    };

    /// <summary>Chấp nhận cả InvoiceType enum lẫn string, tự quy về text hiển thị tiếng Việt.</summary>
    private static string ToDisplayText(object? rawValue) => rawValue switch
    {
        InvoiceType t => t.ToDisplayString(),
        string str => str,
        _ => rawValue?.ToString() ?? ""
    };

    public static void Draw(Graphics g, Rectangle cellBounds, object? rawValue, Font font)
    {
        var type = ToDisplayText(rawValue);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var color = ColorFor(type);
        var size = g.MeasureString(type, font);
        int pillWidth = (int)size.Width + 24;
        int pillHeight = 22;
        var pillRect = new Rectangle(
            cellBounds.X + (cellBounds.Width - pillWidth) / 2,
            cellBounds.Y + (cellBounds.Height - pillHeight) / 2,
            pillWidth, pillHeight);

        using var path = new GraphicsPath();
        int r = pillHeight;
        path.AddArc(pillRect.X, pillRect.Y, r, r, 90, 180);
        path.AddArc(pillRect.Right - r, pillRect.Y, r, r, 270, 180);
        path.CloseFigure();

        using var bg = new SolidBrush(Theme.WithAlpha(color, 35));
        g.FillPath(bg, path);
        using var textBrush = new SolidBrush(color);
        var textRect = new RectangleF(pillRect.X, pillRect.Y, pillRect.Width, pillRect.Height);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(type, font, textBrush, textRect, sf);
    }
}