using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

/// <summary>
/// Trang quản lý sản phẩm.
/// Layout: TableLayoutPanel 2 rows (toolbar + grid).
/// </summary>
public class ProductsPage : UserControl, IAuthorizable
{
    private readonly DataGridView _grid = new();
    private readonly TextBox _search = new();
    private readonly Button _btnAdd;
    private readonly Button _btnEdit;
    private readonly Button _btnDelete;
    private readonly Button _btnExport;

    public ProductsPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(24, 16, 24, 24),
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Toolbar: [search (fill)] [edit] [delete] [export] [add]
        var toolbar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
        };
        toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // search fills
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); // edit
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); // delete
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130)); // export
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160)); // add

        _search.PlaceholderText = "Tìm kiếm sản phẩm...";
        _search.Dock = DockStyle.Fill;
        _search.Font = Theme.Font(10f);
        _search.TextChanged += (s, e) => Filter();

        _btnEdit   = MakeBtn("✎  Sửa",         Theme.Orange,                  BtnEdit_Click);
        _btnDelete = MakeBtn("✕  Xóa",          Theme.Danger,                  BtnDelete_Click);
        _btnExport = MakeBtn("⬇  Xuất Excel",   Color.FromArgb(39, 153, 78),   BtnExport_Click);
        _btnAdd    = MakeBtn("＋ Thêm sản phẩm", Theme.Primary,                 BtnAdd_Click);

        foreach (var b in new[] { _btnEdit, _btnDelete, _btnExport, _btnAdd })
        {
            b.Dock = DockStyle.Fill;
            b.Margin = new Padding(6, 0, 0, 0);
        }
        _search.Margin = new Padding(0);

        toolbar.Controls.Add(_search, 0, 0);
        toolbar.Controls.Add(_btnEdit, 1, 0);
        toolbar.Controls.Add(_btnDelete, 2, 0);
        toolbar.Controls.Add(_btnExport, 3, 0);
        toolbar.Controls.Add(_btnAdd, 4, 0);

        // Grid
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        GridStyle.Apply(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code",     HeaderText = "Mã SP",        Width = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name",     HeaderText = "Tên sản phẩm", Width = 260 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Danh mục",     Width = 170 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price",    HeaderText = "Đơn giá",      Width = 140,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock",    HeaderText = "Tồn kho",      Width = 100,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });

        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        card.Controls.Add(_grid);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(card, 0, 1);
        Controls.Add(root);
    }

    private static Button MakeBtn(string text, Color bg, EventHandler handler)
    {
        var btn = new Button
        {
            Text = text, FlatStyle = FlatStyle.Flat, BackColor = bg,
            ForeColor = Color.White, Font = Theme.Font(9.5f, FontStyle.Bold), Cursor = Cursors.Hand,
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += handler;
        return btn;
    }

    public bool IsAuthorized(UserRole role)
    {
        return true; // Admin and Employee
    }
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible) return;
        var isAdmin = Session.CurrentUser?.Role == UserRole.Admin;
        _btnAdd.Visible = _btnEdit.Visible = _btnDelete.Visible = _btnExport.Visible = isAdmin;
        Filter();
    }

    private void Filter()
    {
        var q = _search.Text.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Products.ToList();
        _grid.DataSource = q.Length > 0
            ? list.Where(p => p.Name.ToLower().Contains(q) || p.Code.ToLower().Contains(q)).ToList()
            : list;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new ProductForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        using var db = new AppDbContext();
        db.Products.Add(frm.ProductData);
        db.SaveChanges();
        Filter();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Product selected) return;
        using var db = new AppDbContext();
        var product = db.Products.Find(selected.Code);
        if (product == null) return;
        using var frm = new ProductForm(product);
        if (frm.ShowDialog() != DialogResult.OK) return;
        db.SaveChanges();
        Filter();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Product selected) return;
        if (MessageBox.Show($"Xóa sản phẩm \"{selected.Name}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var db = new AppDbContext();
        var p = db.Products.Find(selected.Code);
        if (p != null) { db.Products.Remove(p); db.SaveChanges(); }
        Filter();
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "SanPham.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(_grid, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
