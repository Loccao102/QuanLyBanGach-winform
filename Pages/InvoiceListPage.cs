using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

/// <summary>
/// Danh sách hóa đơn (Xuất hàng / Nhập hàng).
/// Layout: TableLayoutPanel 3 rows (tabs + toolbar + grid).
/// </summary>
public class InvoiceListPage : UserControl, IAuthorizable
{
    private readonly DataGridView _grid = new();
    private readonly Button _btnExport;
    private readonly Button _btnNewInvoice;
    private readonly MainForm _mainForm;
    private InvoiceType _currentType = InvoiceType.XuatHang; 
    public InvoiceListPage(MainForm mainForm)
    {
        _mainForm = mainForm;
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(24, 16, 24, 24),
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // type tabs
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // toolbar
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // grid
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Type toggle tabs
        var tabBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        var tabExport = MakeTabBtn("📤  Xuất hàng (Bán ra)", true);
        var tabImport = MakeTabBtn("📥  Nhập hàng (Mua vào)", false);
        tabExport.Click += (s, e) => { _currentType = InvoiceType.XuatHang; SetTabActive(tabExport, tabImport); LoadData(); };
        tabImport.Click += (s, e) => { _currentType = InvoiceType.NhapHang; SetTabActive(tabImport, tabExport); LoadData(); };
        tabBar.Controls.Add(tabExport);
        tabBar.Controls.Add(WithMargin(tabImport, left: 4));

        // Toolbar
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0),
        };
        _btnNewInvoice = MakeBtn("＋ Tạo hóa đơn mới", Theme.Primary, (s, e) => _mainForm.SwitchToSellPage(InvoiceType.XuatHang));
        var btnNewImport = MakeBtn("＋ Nhập hàng mới", Color.FromArgb(52, 120, 180), (s, e) => _mainForm.SwitchToSellPage(InvoiceType.NhapHang));
        _btnExport = MakeBtn("⬇  Xuất Excel", Color.FromArgb(39, 153, 78), BtnExport_Click);

        toolbar.Controls.Add(_btnNewInvoice);
        toolbar.Controls.Add(WithMargin(btnNewImport, left: 8));
        toolbar.Controls.Add(WithMargin(_btnExport, left: 8));

        // Grid
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        GridStyle.Apply(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code",         HeaderText = "Mã hóa đơn", Width = 160 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateStr",       HeaderText = "Ngày tạo",   Width = 160 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName",  HeaderText = "Đối tác",    Width = 240 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Total",         HeaderText = "Tổng tiền",  Width = 150,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        
        var statusCol = new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Trạng thái", Width = 140 };
        _grid.Columns.Add(statusCol);

        _grid.CellPainting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != statusCol.Index) return;
            e.PaintBackground(e.CellBounds, true);
            StatusBadge.Draw(e.Graphics!, e.CellBounds, e.Value?.ToString() ?? "", _grid.DefaultCellStyle.Font!);
            e.Handled = true;
        };

        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 0) };
        card.Controls.Add(_grid);

        root.Controls.Add(tabBar, 0, 0);
        root.Controls.Add(toolbar, 0, 1);
        root.Controls.Add(card, 0, 2);
        Controls.Add(root);
    }

    private static Button MakeTabBtn(string text, bool active)
    {
        var btn = new Button
        {
            Text = text, Height = 36, AutoSize = true, MinimumSize = new Size(150, 36),
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(0),
            Font = Theme.Font(9.5f, FontStyle.Bold),
            BackColor = active ? Theme.Primary : Color.White,
            ForeColor = active ? Color.White : Theme.TextSecondary,
        };
        btn.FlatAppearance.BorderSize = active ? 0 : 1;
        btn.FlatAppearance.BorderColor = Theme.Border;
        return btn;
    }

    private static void SetTabActive(Button active, Button inactive)
    {
        active.BackColor = Theme.Primary; active.ForeColor = Color.White;
        active.FlatAppearance.BorderSize = 0;
        inactive.BackColor = Color.White; inactive.ForeColor = Theme.TextSecondary;
        inactive.FlatAppearance.BorderSize = 1;
    }

    private static Button MakeBtn(string text, Color bg, EventHandler handler)
    {
        var btn = new Button
        {
            Text = text, Height = 36, AutoSize = true, MinimumSize = new Size(120, 36),
            FlatStyle = FlatStyle.Flat, BackColor = bg, ForeColor = Color.White,
            Font = Theme.Font(9.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0),
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += handler;
        return btn;
    }

    private static Control WithMargin(Control c, int left = 0)
    {
        c.Margin = new Padding(left, 0, 0, 0);
        return c;
    }

    public bool IsAuthorized(UserRole role)
    {
        return true; // Admin and Employee
    }
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible) return;
        _btnExport.Visible = Session.CurrentUser?.Role == UserRole.Admin;
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        var invoices = db.Invoices
            .Where(i => i.Type == _currentType)
            .OrderByDescending(i => i.Date)
            .Select(i => new
            {
                i.Code,
                DateStr = i.Date.ToString("dd/MM/yyyy HH:mm"),
                i.CustomerName,
                i.Total,
                i.Status
            })
            .ToList();
        _grid.DataSource = invoices;
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"HoaDon_{_currentType}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(_grid, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
