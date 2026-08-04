using BanGachApp.Models.Categories;

namespace BanGachApp.UI;

public partial class CategoryForm : Form
{
    private TextBox _txtName = new();
    private Button _btnSave = new();

    public CategoryDto CategoryData { get; private set; }

    public CategoryForm(CategoryDto? existing = null)
    {
        Text = existing == null ? "Thêm danh mục" : "Sửa danh mục";
        Size = new Size(360, 180);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = Theme.Font(10f);
        BackColor = Theme.Background;

        CategoryData = existing ?? new CategoryDto();

        var y = 20;
        Controls.Add(new Label { Text = "Tên danh mục (*):", Location = new Point(20, y), AutoSize = true });
        _txtName = new TextBox { Location = new Point(20, y += 25), Width = 300, Text = CategoryData.Name };
        Controls.Add(_txtName);

        _btnSave = new Button { Text = "Lưu", Location = new Point(20, y += 45), Width = 300, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.Click += BtnSave_Click;
        Controls.Add(_btnSave);

        AcceptButton = _btnSave;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text))
        {
            MessageBox.Show("Tên danh mục không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        CategoryData.Name = _txtName.Text.Trim();
        DialogResult = DialogResult.OK;
        Close();
    }
}
