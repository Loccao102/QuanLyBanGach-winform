using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class UsersPage : UserControl, IAuthorizable
{
    private int _selectedUserId = 0;

    public UsersPage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvUsers);

        cmbRole.DataSource = Enum.GetValues(typeof(UserRole));

        // Wiring
        txtSearch.TextChanged += (s, e) => LoadData();
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;

        dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
        btnQuickSave.Click += BtnQuickSave_Click;
        btnCancelDetail.Click += (s, e) => ClearDetail();
    }

    public bool IsAuthorized(UserRole role) => role == UserRole.Admin;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadData();
    }

    private void LoadData()
    {
        var q = txtSearch.Text.Trim().ToLower();
        using var db = new AppDbContext();
        var users = db.Users.ToList();

        if (q.Length > 0)
        {
            users = users.Where(u => u.Username.ToLower().Contains(q)).ToList();
        }

        dgvUsers.DataSource = users.Select(u => new { u.Id, u.Username, Quyen = u.Role }).ToList();
        ClearDetail();
    }

    private void DgvUsers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem != null)
        {
            var id = (int)dgvUsers.CurrentRow.Cells["colId"].Value;
            using var db = new AppDbContext();
            var user = db.Users.Find(id);
            if (user != null)
            {
                _selectedUserId = user.Id;
                txtUsername.Text = user.Username;
                txtUsername.Enabled = false; // Cannot change username directly
                txtPassword.Text = "";
                cmbRole.SelectedItem = user.Role;
            }
        }
    }

    private void ClearDetail()
    {
        _selectedUserId = 0;
        txtUsername.Text = "";
        txtUsername.Enabled = true;
        txtPassword.Text = "";
        cmbRole.SelectedIndex = 0;
    }

    private void BtnQuickSave_Click(object? sender, EventArgs e)
    {
        if (_selectedUserId == 0 && string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show("Tên đăng nhập không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var db = new AppDbContext();
        if (_selectedUserId > 0)
        {
            var user = db.Users.Find(_selectedUserId);
            if (user != null)
            {
                if (cmbRole.SelectedItem is UserRole role) user.Role = role;
                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    user.PasswordHash = LoginForm.ComputeHash(txtPassword.Text);
                }
                db.SaveChanges();
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống khi tạo tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var username = txtUsername.Text.Trim();
            if (db.Users.Any(u => u.Username == username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new User
            {
                Username = username,
                PasswordHash = LoginForm.ComputeHash(txtPassword.Text),
                Role = cmbRole.SelectedItem is UserRole role ? role : UserRole.Employee
            };
            db.Users.Add(newUser);
            db.SaveChanges();
        }

        LoadData();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new UserForm();
        if (frm.ShowDialog() == DialogResult.OK)
        {
            using var db = new AppDbContext();
            if (db.Users.Any(u => u.Username == frm.UserData.Username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            db.Users.Add(frm.UserData);
            db.SaveChanges();
            LoadData();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem == null) return;
        var id = (int)dgvUsers.CurrentRow.Cells["colId"].Value;

        using var db = new AppDbContext();
        var user = db.Users.Find(id);
        if (user == null) return;

        using var frm = new UserForm(user);
        if (frm.ShowDialog() == DialogResult.OK)
        {
            db.SaveChanges();
            LoadData();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem == null) return;
        var id = (int)dgvUsers.CurrentRow.Cells["colId"].Value;

        if (id == Session.CurrentUser?.Id)
        {
            MessageBox.Show("Bạn không thể xóa chính mình!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            using var db = new AppDbContext();
            var user = db.Users.Find(id);
            if (user != null) { db.Users.Remove(user); db.SaveChanges(); }
            LoadData();
        }
    }
}
