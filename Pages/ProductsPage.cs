using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Categories;
using BanGachApp.Models.Products;
using BanGachApp.Models.Users;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class ProductsPage : UserControl, IAuthorizable
{
    private List<CategoryDto> _categoriesList = new();
    private readonly ProductDal _productDal = new();
    private readonly CategoryDal _categoryDal = new();

    public ProductsPage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvProducts);

        // Event bindings
        txtSearch.TextChanged += (s, e) => Filter();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnExport.Click += BtnExport_Click;

        dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
        btnQuickSave.Click += BtnQuickSave_Click;
        btnCancelDetail.Click += (s, e) => ClearDetailPanel();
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
        btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = btnExport.Visible = grpDetail.Visible = isAdmin;
        LoadCategories();
        Filter();
    }

    private void LoadCategories()
    {
        _categoriesList = _categoryDal.GetAll();
        cmbDetailCategory.DataSource = null;
        cmbDetailCategory.DataSource = _categoriesList;
        cmbDetailCategory.DisplayMember = "Name";
        cmbDetailCategory.ValueMember = "Id";
    }

    private void Filter()
    {
        var q = txtSearch.Text.Trim();
        dgvProducts.DataSource = _productDal.Search(q);
        ClearDetailPanel();
    }

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is ProductDto p)
        {
            txtDetailCode.Text = p.Code;
            txtDetailCode.Enabled = false; // Code is primary key
            txtDetailName.Text = p.Name;
            if (p.CategoryId.HasValue) cmbDetailCategory.SelectedValue = p.CategoryId.Value;
            numDetailPrice.Value = Math.Min(numDetailPrice.Maximum, Math.Max(numDetailPrice.Minimum, p.Price));
            numDetailStock.Value = Math.Min(numDetailStock.Maximum, Math.Max(numDetailStock.Minimum, p.Stock));
        }
    }

    private void ClearDetailPanel()
    {
        txtDetailCode.Text = "";
        txtDetailCode.Enabled = true;
        txtDetailName.Text = "";
        if (cmbDetailCategory.Items.Count > 0) cmbDetailCategory.SelectedIndex = 0;
        numDetailPrice.Value = 0;
        numDetailStock.Value = 0;
    }

    private void BtnQuickSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDetailCode.Text) || string.IsNullOrWhiteSpace(txtDetailName.Text))
        {
            MessageBox.Show("Mã và Tên sản phẩm không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dto = new ProductDto
        {
            Code = txtDetailCode.Text.Trim(),
            Name = txtDetailName.Text.Trim(),
            Price = numDetailPrice.Value,
            Stock = (int)numDetailStock.Value
        };

        if (cmbDetailCategory.SelectedItem is CategoryDto cat)
        {
            dto.CategoryId = cat.Id;
            dto.Category = cat.Name;
        }

        _productDal.SaveOrUpdate(dto);
        MessageBox.Show("Đã cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Filter();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new ProductForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        _productDal.SaveOrUpdate(frm.ProductData);
        Filter();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not ProductDto selected) return;
        var product = _productDal.GetByCode(selected.Code);
        if (product == null) return;
        using var frm = new ProductForm(product);
        if (frm.ShowDialog() != DialogResult.OK) return;
        _productDal.SaveOrUpdate(frm.ProductData);
        Filter();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not ProductDto selected) return;
        if (MessageBox.Show($"Xóa sản phẩm \"{selected.Name}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _productDal.Delete(selected.Code);
        Filter();
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "SanPham.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(dgvProducts, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
