using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

/// <summary>
/// Trang quản lý khách hàng doanh nghiệp.
/// Layout: TableLayoutPanel 2 rows (toolbar + grid).
/// </summary>
public class CustomersPage : UserControl, IAuthorizable
{
    private readonly DataGridView _grid = new();
    private readonly Button _btnAdd;
    private readonly Button _btnEdit;
    private readonly Button _btnDelete;
    private readonly Button _btnExport;

    public CustomersPage()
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

        // Toolbar
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };

        _btnAdd    = MakeBtn("+ Thêm khách hàng", Theme.Primary, BtnAdd_Click);
        _btnEdit   = MakeBtn("✎  Sửa", Theme.Orange, BtnEdit_Click);
        _btnDelete = MakeBtn("✕  Xóa", Theme.Danger, BtnDelete_Click);
        _btnExport = MakeBtn("⬇  Xuất Excel", Color.FromArgb(39, 153, 78), BtnExport_Click);

        toolbar.Controls.Add(_btnAdd);
        toolbar.Controls.Add(Spaced(_btnEdit));
        toolbar.Controls.Add(Spaced(_btnDelete));
        toolbar.Controls.Add(Spaced(_btnExport));

        // Grid
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        GridStyle.Apply(_grid);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id",            HeaderText = "ID",            Width = 50 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CompanyName",   HeaderText = "Tên công ty",   Width = 260 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TaxCode",       HeaderText = "Mã số thuế",    Width = 130 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ContactPerson", HeaderText = "Người liên hệ", Width = 160 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Phone",         HeaderText = "Điện thoại",    Width = 130 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Address",       HeaderText = "Địa chỉ",       AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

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
            Text = text, Height = 36, AutoSize = true, MinimumSize = new Size(120, 36),
            FlatStyle = FlatStyle.Flat, BackColor = bg, ForeColor = Color.White,
            Font = Theme.Font(9.5f, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0),
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += handler;
        return btn;
    }

    private static Control Spaced(Control c) { c.Margin = new Padding(8, 0, 0, 0); return c; }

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
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        _grid.DataSource = db.Customers.ToList();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new CustomerForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        using var db = new AppDbContext();
        db.Customers.Add(frm.CustomerData);
        db.SaveChanges();
        LoadData();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Customer selected) return;
        using var db = new AppDbContext();
        var customer = db.Customers.Find(selected.Id);
        if (customer == null) return;
        using var frm = new CustomerForm(customer);
        if (frm.ShowDialog() != DialogResult.OK) return;
        db.SaveChanges();
        LoadData();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Customer selected) return;
        if (MessageBox.Show($"Xóa khách hàng \"{selected.CompanyName}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var db = new AppDbContext();
        var c = db.Customers.Find(selected.Id);
        if (c != null) { db.Customers.Remove(c); db.SaveChanges(); }
        LoadData();
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "KhachHang.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(_grid, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
