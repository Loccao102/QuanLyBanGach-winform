using BanGachApp.Data;
using BanGachApp.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Color = System.Drawing.Color;

namespace BanGachApp.UI;

public class ProductForm : Form
{
    private TextBox _txtCode = new();
    private TextBox _txtName = new();
    private TextBox _txtCategory = new();
    private NumericUpDown _numPrice = new();
    private NumericUpDown _numStock = new();
    private Button _btnSave = new();
    private ComboBox _cmbCategory = new();
    private List<Category> _categories = new();
    public Product ProductData { get; private set; }

    public ProductForm(Product? existingProduct = null)
    {
        Text = existingProduct == null ? "Thêm sản phẩm" : "Sửa sản phẩm";
        Size = new Size(400, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = Theme.Font(10f);
        BackColor = Theme.Background;

        ProductData = existingProduct ?? new Product();

        var y = 20;
        Controls.Add(new Label { Text = "Mã sản phẩm (*):", Location = new Point(20, y), AutoSize = true });
        _txtCode = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = ProductData.Code };
        Controls.Add(_txtCode);

        using var db = new AppDbContext();
        _categories = db.Categories.ToList();

        Controls.Add(new Label { Text = "Danh mục:", Location = new Point(20, y += 40), AutoSize = true });
        _cmbCategory = new ComboBox { Location = new Point(20, y += 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbCategory.DataSource = _categories;
        _cmbCategory.DisplayMember = "Name";
        _cmbCategory.ValueMember = "Id";
        if (ProductData.CategoryId.HasValue) _cmbCategory.SelectedValue = ProductData.CategoryId.Value;
        Controls.Add(_cmbCategory);

        Controls.Add(new Label { Text = "Danh mục:", Location = new Point(20, y += 40), AutoSize = true });
        _txtCategory = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = ProductData.Category };
        Controls.Add(_txtCategory);

        Controls.Add(new Label { Text = "Giá bán (*):", Location = new Point(20, y += 40), AutoSize = true });
        _numPrice = new NumericUpDown { Location = new Point(20, y += 25), Width = 340, Maximum = 1000000000, Minimum = 0, Increment = 1000, Value = ProductData.Price };
        Controls.Add(_numPrice);

        Controls.Add(new Label { Text = "Số lượng tồn kho:", Location = new Point(20, y += 40), AutoSize = true });
        _numStock = new NumericUpDown { Location = new Point(20, y += 25), Width = 340, Maximum = 1000000, Minimum = 0, Value = ProductData.Stock };
        Controls.Add(_numStock);

        _btnSave = new Button { Text = "Lưu", Location = new Point(20, y += 50), Width = 340, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.Click += BtnSave_Click;
        Controls.Add(_btnSave);

        AcceptButton = _btnSave;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtCode.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Mã và Tên sản phẩm không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ProductData.Code = _txtCode.Text.Trim();
        ProductData.Name = _txtName.Text.Trim();
        if (_cmbCategory.SelectedItem is Category selectedCat)
        {
            ProductData.CategoryId = selectedCat.Id;
            ProductData.Category = selectedCat.Name;
        }
        ProductData.Price = _numPrice.Value;
        ProductData.Stock = (int)_numStock.Value;

        DialogResult = DialogResult.OK;
        Close();
    }
}
