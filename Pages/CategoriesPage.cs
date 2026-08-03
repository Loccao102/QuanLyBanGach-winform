using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class CategoriesPage : UserControl, IAuthorizable
{
    public CategoriesPage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvCategories);

        // Wiring
        txtSearch.TextChanged += (s, e) => LoadData();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;

        dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
        btnQuickSave.Click += BtnQuickSave_Click;
        btnCancelDetail.Click += (s, e) => ClearDetail();
    }

    public bool IsAuthorized(UserRole role)
    {
        return true;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible) return;
        var isAdmin = Session.CurrentUser?.Role == UserRole.Admin;
        btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = grpDetail.Visible = isAdmin;
        LoadData();
    }

    private void LoadData()
    {
        var q = txtSearch.Text.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Categories.ToList();
        dgvCategories.DataSource = q.Length > 0
            ? list.Where(c => c.Name.ToLower().Contains(q)).ToList()
            : list;
        ClearDetail();
    }

    private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is Category cat)
        {
            txtDetailId.Text = cat.Id.ToString();
            txtDetailName.Text = cat.Name;
        }
    }

    private void ClearDetail()
    {
        txtDetailId.Text = "";
        txtDetailName.Text = "";
    }

    private void BtnQuickSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDetailName.Text))
        {
            MessageBox.Show("Tên danh mục không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var db = new AppDbContext();
        if (int.TryParse(txtDetailId.Text, out int id) && id > 0)
        {
            var existing = db.Categories.Find(id);
            if (existing != null)
            {
                existing.Name = txtDetailName.Text.Trim();
                db.SaveChanges();
            }
        }
        else
        {
            db.Categories.Add(new Category { Name = txtDetailName.Text.Trim() });
            db.SaveChanges();
        }

        LoadData();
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
        if (dgvCategories.CurrentRow?.DataBoundItem is not Category selected) return;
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
        if (dgvCategories.CurrentRow?.DataBoundItem is not Category selected) return;
        if (MessageBox.Show($"Xóa danh mục \"{selected.Name}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        using var db = new AppDbContext();
        var c = db.Categories.Find(selected.Id);
        if (c != null) { db.Categories.Remove(c); db.SaveChanges(); }
        LoadData();
    }

    
}
