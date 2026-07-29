using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

/// <summary>
/// Trang quản lý tài khoản người dùng - chỉ Admin.
/// Layout: TableLayoutPanel 2 rows (toolbar top, grid fill).
/// </summary>
public class UsersPage : UserControl, IAuthorizable
{
    private readonly DataGridView _grid = new();
    private readonly Button _btnAdd;
    private readonly Button _btnEdit;
    private readonly Button _btnDelete;

    public UsersPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        // Root layout: toolbar (fixed height) + grid (fill)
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

        _btnAdd = MakeBtn("+ Thêm tài khoản", Theme.Primary, BtnAdd_Click);
        _btnEdit = MakeBtn("✎  Sửa", Theme.Orange, BtnEdit_Click);
        _btnDelete = MakeBtn("✕  Xóa", Theme.Danger, BtnDelete_Click);

        toolbar.Controls.Add(_btnAdd);
        toolbar.Controls.Add(WithMargin(_btnEdit, left: 8));
        toolbar.Controls.Add(WithMargin(_btnDelete, left: 8));

        // Grid
        GridStyle.Apply(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        card.Controls.Add(_grid);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(card, 0, 1);
        Controls.Add(root);

        LoadData();
    }

    private static Button MakeBtn(string text, Color bg, EventHandler handler)
    {
        var btn = new Button
        {
            Text = text, Height = 36, AutoSize = true, MinimumSize = new Size(120, 36),
            FlatStyle = FlatStyle.Flat, BackColor = bg, ForeColor = Color.White,
            Font = Theme.Font(9.5f, FontStyle.Bold), Cursor = Cursors.Hand,
            Margin = new Padding(0),
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += handler;
        return btn;
    }

    private static Control WithMargin(Control c, int left = 0, int top = 0, int right = 0, int bottom = 0)
    {
        c.Margin = new Padding(left, top, right, bottom);
        return c;
    }

    public bool IsAuthorized(UserRole role) => role == UserRole.Admin;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        _grid.DataSource = db.Users
            .Select(u => new { u.Id, u.Username, Quyen = u.Role })
            .ToList();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new UserForm();
        if (frm.ShowDialog() == DialogResult.OK)
        {
            using var db = new AppDbContext();
            if (db.Users.Any(u => u.Username == frm.UserData.Username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            db.Users.Add(frm.UserData);
            db.SaveChanges();
            LoadData();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem == null) return;
        var id = (int)_grid.CurrentRow.Cells["Id"].Value;

        using var db = new AppDbContext();
        var user = db.Users.Find(id);
        if (user == null) return;

        using var frm = new UserForm(user);
        if (frm.ShowDialog() == DialogResult.OK)
        {
            db.SaveChanges();
            LoadData();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem == null) return;
        var id = (int)_grid.CurrentRow.Cells["Id"].Value;

        if (id == Session.CurrentUser?.Id)
        {
            MessageBox.Show("Bạn không thể xóa chính mình!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            using var db = new AppDbContext();
            var user = db.Users.Find(id);
            if (user != null) { db.Users.Remove(user); db.SaveChanges(); }
            LoadData();
        }
    }
}
