using BanGachApp.Models.Customers;

namespace BanGachApp.UI;

public class CustomerForm : Form
{
    private TextBox _txtCompanyName = new();
    private TextBox _txtTaxCode = new();
    private TextBox _txtAddress = new();
    private TextBox _txtContactPerson = new();
    private TextBox _txtPhone = new();
    private Button _btnSave = new();
    
    public CustomerDto CustomerData { get; private set; }

    public CustomerForm(CustomerDto? existingCustomer = null)
    {
        Text = existingCustomer == null ? "Thêm khách hàng" : "Sửa khách hàng";
        Size = new Size(400, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = Theme.Font(10f);
        BackColor = Theme.Background;

        CustomerData = existingCustomer ?? new CustomerDto();

        var y = 20;
        Controls.Add(new Label { Text = "Tên công ty (*):", Location = new Point(20, y), AutoSize = true });
        _txtCompanyName = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = CustomerData.CompanyName };

        Controls.Add(new Label { Text = "Mã số thuế:", Location = new Point(20, y += 40), AutoSize = true });
        _txtTaxCode = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = CustomerData.TaxCode };

        Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(20, y += 40), AutoSize = true });
        _txtAddress = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = CustomerData.Address };

        Controls.Add(new Label { Text = "Người liên hệ:", Location = new Point(20, y += 40), AutoSize = true });
        _txtContactPerson = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = CustomerData.ContactPerson };

        Controls.Add(new Label { Text = "Điện thoại:", Location = new Point(20, y += 40), AutoSize = true });
        _txtPhone = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = CustomerData.Phone };

        Controls.Add(_txtPhone);
        Controls.Add(_txtAddress);
        Controls.Add(_txtTaxCode);
        Controls.Add(_txtContactPerson);
        Controls.Add(_txtCompanyName);

        _btnSave = new Button { Text = "Lưu", Location = new Point(20, y += 50), Width = 340, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.Click += BtnSave_Click;
        Controls.Add(_btnSave);

        AcceptButton = _btnSave;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtCompanyName.Text))
        {
            MessageBox.Show("Tên công ty không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        CustomerData.CompanyName = _txtCompanyName.Text.Trim();
        CustomerData.TaxCode = _txtTaxCode.Text.Trim();
        CustomerData.Address = _txtAddress.Text.Trim();
        CustomerData.ContactPerson = _txtContactPerson.Text.Trim();
        CustomerData.Phone = _txtPhone.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }
}
