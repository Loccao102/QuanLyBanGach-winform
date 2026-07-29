using BanGachApp.Data;
using BanGachApp.Models;

namespace BanGachApp.UI;

public class RegisterForm : Form
{
    private TextBox _txtUsername = new();
    private TextBox _txtPassword = new();
    private Button _btnRegister = new();

    public RegisterForm()
    {
        Text = "Đăng ký";
        Size = new Size(450, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Theme.Background;
        Font = Theme.Font(10f);

        var lblTitle = new Label { Text = "ĐĂNG KÝ TÀI KHOẢN", Font = Theme.Font(14f, FontStyle.Bold), AutoSize = true, Location = new Point(100, 30), ForeColor = Theme.Primary };
        var lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(60, 90), AutoSize = true };
        _txtUsername = new TextBox { Location = new Point(60, 115), Width = 310 };

        var lblPass = new Label { Text = "Mật khẩu:", Location = new Point(60, 150), AutoSize = true };
        _txtPassword = new TextBox { Location = new Point(60, 175), Width = 310, UseSystemPasswordChar = true };

        _btnRegister = new Button { Text = "Đăng ký", Location = new Point(60, 230), Width = 310, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnRegister.FlatAppearance.BorderSize = 0;
        _btnRegister.Click += BtnRegister_Click;

        Controls.AddRange(new Control[] { lblTitle, lblUser, _txtUsername, lblPass, _txtPassword, _btnRegister });
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;
        var role = UserRole.Employee;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (db.Users.Any(u => u.Username == username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hash = LoginForm.ComputeHash(password);
            db.Users.Add(new User { Username = username, PasswordHash = hash, Role = role });
            db.SaveChanges();

            MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
