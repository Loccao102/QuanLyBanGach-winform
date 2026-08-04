using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Customers;
using BanGachApp.Models.Users;
using BanGachApp.Services;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class CustomersPage : UserControl, IAuthorizable
{
    private int _selectedCustomerId = 0;
    private readonly CustomerDal _customerDal = new();

    public CustomersPage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvCustomers);

        // Wiring
        txtSearch.TextChanged += (s, e) => LoadData();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnExport.Click += BtnExport_Click;

        dgvCustomers.SelectionChanged += DgvCustomers_SelectionChanged;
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
        btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = btnExport.Visible = grpDetail.Visible = isAdmin;
        LoadData();
    }

    private void LoadData()
    {
        var q = txtSearch.Text.Trim();
        dgvCustomers.DataSource = _customerDal.Search(q);
        ClearDetail();
    }

    private void DgvCustomers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerDto c)
        {
            _selectedCustomerId = c.Id;
            txtCompanyName.Text = c.CompanyName;
            txtTaxCode.Text = c.TaxCode;
            txtContactPerson.Text = c.ContactPerson;
            txtPhone.Text = c.Phone;
            txtAddress.Text = c.Address;
        }
    }

    private void ClearDetail()
    {
        _selectedCustomerId = 0;
        txtCompanyName.Text = "";
        txtTaxCode.Text = "";
        txtContactPerson.Text = "";
        txtPhone.Text = "";
        txtAddress.Text = "";
    }

    private void BtnQuickSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
        {
            MessageBox.Show("Tên công ty không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dto = new CustomerDto
        {
            Id = _selectedCustomerId,
            CompanyName = txtCompanyName.Text.Trim(),
            TaxCode = txtTaxCode.Text.Trim(),
            ContactPerson = txtContactPerson.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Address = txtAddress.Text.Trim()
        };

        _customerDal.SaveOrUpdate(dto);
        LoadData();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new CustomerForm();
        if (frm.ShowDialog() != DialogResult.OK) return;
        _customerDal.SaveOrUpdate(frm.CustomerData);
        LoadData();
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto selected) return;
        var customer = _customerDal.GetById(selected.Id);
        if (customer == null) return;
        using var frm = new CustomerForm(customer);
        if (frm.ShowDialog() != DialogResult.OK) return;
        _customerDal.SaveOrUpdate(frm.CustomerData);
        LoadData();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto selected) return;
        if (MessageBox.Show($"Xóa khách hàng \"{selected.CompanyName}\"?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _customerDal.Delete(selected.Id);
        LoadData();
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "KhachHang.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(dgvCustomers, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
