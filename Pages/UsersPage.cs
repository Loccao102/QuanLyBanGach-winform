using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Users;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public partial class UsersPage : UserControl, IAuthorizable
{
    private int _selectedUserId = 0;
    private readonly UserDal _userDal = new();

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
        var q = txtSearch.Text.Trim();
        var users = _userDal.Search(q);

        dgvUsers.DataSource = users.Select(u => new { u.Id, u.Username, Quyen = u.Role }).ToList();
        ClearDetail();
    }

    private void DgvUsers_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem != null)
        {
            var id = (int)dgvUsers.CurrentRow.Cells["colId"].Value;
            var user = _userDal.GetById(id);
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

        if (_selectedUserId > 0)
        {
            var userRole = cmbRole.SelectedItem is UserRole role ? role : UserRole.Employee;
            var newPassHash = !string.IsNullOrWhiteSpace(txtPassword.Text)
                ? LoginForm.ComputeHash(txtPassword.Text)
                : null;
            _userDal.UpdateRoleAndPassword(_selectedUserId, userRole, newPassHash);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống khi tạo tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var username = txtUsername.Text.Trim();
            if (_userDal.UsernameExists(username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new UserDto
            {
                Username = username,
                PasswordHash = LoginForm.ComputeHash(txtPassword.Text),
                Role = cmbRole.SelectedItem is UserRole role ? role : UserRole.Employee
            };
            _userDal.Add(newUser);
        }

        LoadData();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var frm = new UserForm();
        if (frm.ShowDialog() == DialogResult.OK)
        {
            if (_userDal.UsernameExists(frm.UserData.Username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _userDal.Add(frm.UserData);
            LoadData();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem == null) return;
        var id = (int)dgvUsers.CurrentRow.Cells["colId"].Value;

        var user = _userDal.GetById(id);
        if (user == null) return;

        using var frm = new UserForm(user);
        if (frm.ShowDialog() == DialogResult.OK)
        {
            var newHash = !string.IsNullOrWhiteSpace(frm.UserData.PasswordHash)
                ? frm.UserData.PasswordHash
                : null;
            _userDal.UpdateRoleAndPassword(user.Id, frm.UserData.Role, newHash);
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
            _userDal.Delete(id);
            LoadData();
        }
    }
}
