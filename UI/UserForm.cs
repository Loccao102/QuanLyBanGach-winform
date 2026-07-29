using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.UI;

public class UserForm : Form
{
    private TextBox _txtUsername = new();
    private TextBox _txtPassword = new();
    private ComboBox _cboRole = new();
    private Button _btnSave = new();

    public User UserData { get; private set; }
    private bool _isEditMode;

    public UserForm(User? existingUser = null)
    {
        _isEditMode = existingUser != null;
        UserData = existingUser ?? new User();

        Text = _isEditMode ? "Sửa tài khoản" : "Thêm tài khoản";
        Size = new Size(400, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = Theme.Font(10f);
        BackColor = Theme.Background;

        var y = 20;
        Controls.Add(new Label { Text = "Tên đăng nhập (*):", Location = new Point(20, y), AutoSize = true });
        _txtUsername = new TextBox { Location = new Point(20, y += 25), Width = 340, Text = UserData.Username, Enabled = !_isEditMode }; // Không cho đổi username

        Controls.Add(new Label { Text = _isEditMode ? "Mật khẩu (Bỏ trống nếu không đổi):" : "Mật khẩu (*):", Location = new Point(20, y += 40), AutoSize = true });
        _txtPassword = new TextBox { Location = new Point(20, y += 25), Width = 340, UseSystemPasswordChar = true };

        Controls.Add(new Label { Text = "Quyền (Role):", Location = new Point(20, y += 40), AutoSize = true });
        _cboRole = new ComboBox { Location = new Point(20, y += 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboRole.Items.AddRange(new object[] { UserRole.Employee, UserRole.Admin });
        _cboRole.DisplayMember = "Name"; // enum tự hiển thị "Employee"/"Admin" qua ToString()
        _cboRole.SelectedItem = UserData.Role; // enum default đã là Employee nếu user mới

        Controls.Add(_txtUsername);
        Controls.Add(_cboRole);
        Controls.Add(_txtPassword);

        _btnSave = new Button { Text = "Lưu", Location = new Point(20, y += 50), Width = 340, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.Click += BtnSave_Click;
        Controls.Add(_btnSave);

        AcceptButton = _btnSave;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!_isEditMode && string.IsNullOrWhiteSpace(_txtUsername.Text))
        {
            MessageBox.Show("Tên đăng nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!_isEditMode && string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            MessageBox.Show("Mật khẩu không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        UserData.Username = _txtUsername.Text.Trim();
        UserData.Role = _cboRole.SelectedItem is UserRole role ? role : UserRole.Employee;

        if (!string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            UserData.PasswordHash = LoginForm.ComputeHash(_txtPassword.Text);
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}