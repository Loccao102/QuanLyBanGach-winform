using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Categories;
using BanGachApp.Models.Users;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class CategoriesPage : UserControl, IAuthorizable
{
    private readonly CategoryDal _categoryDal = new();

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
        var q = txtSearch.Text.Trim();
        dgvCategories.DataSource = _categoryDal.Search(q);
        ClearDetail();
    }

    private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is CategoryDto cat)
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

        int id = int.TryParse(txtDetailId.Text, out var parsedId) ? parsedId : 0;
        _categoryDal.SaveOrUpdate(new CategoryDto { Id = id, Name = txtDetailName.Text.Trim() });

        LoadData();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new CategoryForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        _categoryDal.SaveOrUpdate(frm.CategoryData);
        LoadData();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is not CategoryDto selected) return;
        var cat = _categoryDal.GetById(selected.Id);
        if (cat == null) return;
        using var frm = new CategoryForm(cat);
        if (frm.ShowDialog() != DialogResult.OK) return;
        _categoryDal.SaveOrUpdate(frm.CategoryData);
        LoadData();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow?.DataBoundItem is not CategoryDto selected) return;
        if (MessageBox.Show($"Xóa danh mục \"{selected.Name}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _categoryDal.Delete(selected.Id);
        LoadData();
    }
}
