using System.Security.Cryptography;
using System.Text;
using BanGachApp.Data;

namespace BanGachApp.UI;

public class LoginForm : Form
{
    private TextBox _txtUsername = new();
    private TextBox _txtPassword = new();
    private Button _btnLogin = new();
    private LinkLabel _lnkRegister = new();

    public LoginForm()
    {
        Text = "Đăng nhập";
        Size = new Size(450, 350);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Theme.Background;
        Font = Theme.Font(10f);

        var lblTitle = new Label { Text = "ĐĂNG NHẬP HỆ THỐNG", Font = Theme.Font(14f, FontStyle.Bold), AutoSize = true, Location = new Point(100, 30), ForeColor = Theme.Primary };
        var lblUser = new Label { Text = "Tên đăng nhập:", Location = new Point(60, 90), AutoSize = true };
        _txtUsername = new TextBox { Location = new Point(60, 115), Width = 310 };

        var lblPass = new Label { Text = "Mật khẩu:", Location = new Point(60, 150), AutoSize = true };
        _txtPassword = new TextBox { Location = new Point(60, 175), Width = 310, UseSystemPasswordChar = true };

        _btnLogin = new Button { Text = "Đăng nhập", Location = new Point(60, 220), Width = 310, Height = 40, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Click += BtnLogin_Click;

        _lnkRegister = new LinkLabel { Text = "Chưa có tài khoản? Đăng ký ngay", Location = new Point(110, 275), AutoSize = true, LinkColor = Theme.Primary };
        _lnkRegister.Click += (s, e) => {
            var reg = new RegisterForm();
            this.Hide();
            reg.ShowDialog();
            this.Show();
        };

        Controls.AddRange(new Control[] { lblTitle, lblUser, _txtUsername, lblPass, _txtPassword, _btnLogin, _lnkRegister });
        AcceptButton = _btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated(); // Ensure DB is there for testing if migrations not run

            var hash = ComputeHash(password);
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash);

            if (user != null)
            {
                Session.CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static string ComputeHash(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}
