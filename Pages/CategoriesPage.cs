using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public class CategoriesPage : UserControl, IAuthorizable
{
    private readonly DataGridView _grid = new();
    private readonly Button _btnAdd;
    private readonly Button _btnEdit;
    private readonly Button _btnDelete;

    public CategoriesPage()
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

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        _btnAdd = MakeBtn("+ Thêm danh mục", Theme.Primary, BtnAdd_Click);
        _btnEdit = MakeBtn("✎  Sửa", Theme.Orange, BtnEdit_Click);
        _btnDelete = MakeBtn("✕  Xóa", Theme.Danger, BtnDelete_Click);
        toolbar.Controls.Add(_btnAdd);
        toolbar.Controls.Add(Spaced(_btnEdit));
        toolbar.Controls.Add(Spaced(_btnDelete));

        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        GridStyle.Apply(_grid);
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Tên danh mục", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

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
            Text = text,
            Height = 36,
            AutoSize = true,
            MinimumSize = new Size(120, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = Color.White,
            Font = Theme.Font(9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0),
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
        _btnAdd.Visible = _btnEdit.Visible = _btnDelete.Visible = isAdmin;
        LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        _grid.DataSource = db.Categories.ToList();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new CategoryForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        using var db = new AppDbContext();
        db.Categories.Add(frm.CategoryData);
        db.SaveChanges();
        LoadData();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Category selected) return;
        using var db = new AppDbContext();
        var cat = db.Categories.Find(selected.Id);
        if (cat == null) return;
        using var frm = new CategoryForm(cat);
        if (frm.ShowDialog() != DialogResult.OK) return;
        db.SaveChanges();
        LoadData();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not Category selected) return;
        if (MessageBox.Show($"Xóa danh mục \"{selected.Name}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var db = new AppDbContext();
        var c = db.Categories.Find(selected.Id);
        if (c != null) { db.Categories.Remove(c); db.SaveChanges(); }
        LoadData();
    }
}