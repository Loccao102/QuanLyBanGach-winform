namespace BanGachApp.Pages;

partial class UsersPage
{
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.pnlMain = new System.Windows.Forms.Panel();
        this.dgvUsers = new System.Windows.Forms.DataGridView();
        this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpDetail = new System.Windows.Forms.GroupBox();
        this.lblUsername = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.lblRole = new System.Windows.Forms.Label();
        this.cmbRole = new System.Windows.Forms.ComboBox();
        this.btnQuickSave = new System.Windows.Forms.Button();
        this.btnCancelDetail = new System.Windows.Forms.Button();
        this.pnlHeader.SuspendLayout();
        this.pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
        this.grpDetail.SuspendLayout();
        this.SuspendLayout();

        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Controls.Add(this.txtSearch);
        this.pnlHeader.Controls.Add(this.btnDelete);
        this.pnlHeader.Controls.Add(this.btnEdit);
        this.pnlHeader.Controls.Add(this.btnAdd);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(24, 16);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(12);
        this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
        this.pnlHeader.TabIndex = 0;

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(27)))));
        this.lblTitle.Location = new System.Drawing.Point(12, 18);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(175, 21);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUẢN LÝ TÀI KHOẢN";

        // 
        // txtSearch
        // 
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.Location = new System.Drawing.Point(210, 16);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Tìm theo tên đăng nhập...";
        this.txtSearch.Size = new System.Drawing.Size(240, 25);
        this.txtSearch.TabIndex = 1;

        // 
        // btnAdd
        // 
        this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.Location = new System.Drawing.Point(620, 12);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(130, 34);
        this.btnAdd.TabIndex = 2;
        this.btnAdd.Text = "Thêm tài khoản";
        this.btnAdd.UseVisualStyleBackColor = false;

        // 
        // btnEdit
        // 
        this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
        this.btnEdit.FlatAppearance.BorderSize = 0;
        this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnEdit.ForeColor = System.Drawing.Color.White;
        this.btnEdit.Location = new System.Drawing.Point(760, 12);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(100, 34);
        this.btnEdit.TabIndex = 3;
        this.btnEdit.Text = " Sửa";
        this.btnEdit.UseVisualStyleBackColor = false;

        // 
        // btnDelete
        // 
        this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.Location = new System.Drawing.Point(870, 12);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(100, 34);
        this.btnDelete.TabIndex = 4;
        this.btnDelete.Text = "Xóa";
        this.btnDelete.UseVisualStyleBackColor = false;

        // 
        // pnlMain
        // 
        this.pnlMain.Controls.Add(this.dgvUsers);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Location = new System.Drawing.Point(24, 84);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.pnlMain.Size = new System.Drawing.Size(1000, 440);
        this.pnlMain.TabIndex = 1;

        // 
        // dgvUsers
        // 
        this.dgvUsers.AllowUserToAddRows = false;
        this.dgvUsers.AllowUserToDeleteRows = false;
        this.dgvUsers.AutoGenerateColumns = false;
        this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
        this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvUsers.ColumnHeadersHeight = 36;
        this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colUsername,
            this.colRole});
        this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvUsers.Location = new System.Drawing.Point(0, 8);
        this.dgvUsers.MultiSelect = false;
        this.dgvUsers.Name = "dgvUsers";
        this.dgvUsers.ReadOnly = true;
        this.dgvUsers.RowHeadersVisible = false;
        this.dgvUsers.RowTemplate.Height = 32;
        this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvUsers.Size = new System.Drawing.Size(1000, 424);
        this.dgvUsers.TabIndex = 0;

        // 
        // colId
        // 
        this.colId.DataPropertyName = "Id";
        this.colId.HeaderText = "ID";
        this.colId.Name = "colId";
        this.colId.ReadOnly = true;
        this.colId.Width = 80;

        // 
        // colUsername
        // 
        this.colUsername.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colUsername.DataPropertyName = "Username";
        this.colUsername.HeaderText = "Tên đăng nhập";
        this.colUsername.Name = "colUsername";
        this.colUsername.ReadOnly = true;

        // 
        // colRole
        // 
        this.colRole.DataPropertyName = "Quyen";
        this.colRole.HeaderText = "Quyền hệ thống";
        this.colRole.Name = "colRole";
        this.colRole.ReadOnly = true;
        this.colRole.Width = 200;

        // 
        // grpDetail
        // 
        this.grpDetail.BackColor = System.Drawing.Color.White;
        this.grpDetail.Controls.Add(this.btnCancelDetail);
        this.grpDetail.Controls.Add(this.btnQuickSave);
        this.grpDetail.Controls.Add(this.cmbRole);
        this.grpDetail.Controls.Add(this.lblRole);
        this.grpDetail.Controls.Add(this.txtPassword);
        this.grpDetail.Controls.Add(this.lblPassword);
        this.grpDetail.Controls.Add(this.txtUsername);
        this.grpDetail.Controls.Add(this.lblUsername);
        this.grpDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(27)))));
        this.grpDetail.Location = new System.Drawing.Point(24, 530);
        this.grpDetail.Name = "grpDetail";
        this.grpDetail.Size = new System.Drawing.Size(1000, 100);
        this.grpDetail.TabIndex = 2;
        this.grpDetail.TabStop = false;
        this.grpDetail.Text = "Chi tiết & Đổi quyền / Mật khẩu";

        // 
        // lblUsername
        // 
        this.lblUsername.AutoSize = true;
        this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblUsername.Location = new System.Drawing.Point(16, 30);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(88, 15);
        this.lblUsername.TabIndex = 0;
        this.lblUsername.Text = "Tên đăng nhập:";

        // 
        // txtUsername
        // 
        this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtUsername.Location = new System.Drawing.Point(16, 50);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(180, 24);
        this.txtUsername.TabIndex = 1;

        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPassword.Location = new System.Drawing.Point(215, 30);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(82, 15);
        this.lblPassword.TabIndex = 2;
        this.lblPassword.Text = "Mật khẩu mới:";

        // 
        // txtPassword
        // 
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPassword.Location = new System.Drawing.Point(215, 50);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.Size = new System.Drawing.Size(180, 24);
        this.txtPassword.TabIndex = 3;

        // 
        // lblRole
        // 
        this.lblRole.AutoSize = true;
        this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblRole.Location = new System.Drawing.Point(415, 30);
        this.lblRole.Name = "lblRole";
        this.lblRole.Size = new System.Drawing.Size(95, 15);
        this.lblRole.TabIndex = 4;
        this.lblRole.Text = "Quyền tài khoản:";

        // 
        // cmbRole
        // 
        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbRole.FormattingEnabled = true;
        this.cmbRole.Location = new System.Drawing.Point(415, 50);
        this.cmbRole.Name = "cmbRole";
        this.cmbRole.Size = new System.Drawing.Size(150, 25);
        this.cmbRole.TabIndex = 5;

        // 
        // btnQuickSave
        // 
        this.btnQuickSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
        this.btnQuickSave.FlatAppearance.BorderSize = 0;
        this.btnQuickSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnQuickSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnQuickSave.ForeColor = System.Drawing.Color.White;
        this.btnQuickSave.Location = new System.Drawing.Point(585, 48);
        this.btnQuickSave.Name = "btnQuickSave";
        this.btnQuickSave.Size = new System.Drawing.Size(90, 28);
        this.btnQuickSave.TabIndex = 6;
        this.btnQuickSave.Text = "Cập nhật";
        this.btnQuickSave.UseVisualStyleBackColor = false;

        // 
        // btnCancelDetail
        // 
        this.btnCancelDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(228)))), ((int)(((byte)(231)))));
        this.btnCancelDetail.FlatAppearance.BorderSize = 0;
        this.btnCancelDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancelDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnCancelDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
        this.btnCancelDetail.Location = new System.Drawing.Point(685, 48);
        this.btnCancelDetail.Name = "btnCancelDetail";
        this.btnCancelDetail.Size = new System.Drawing.Size(80, 28);
        this.btnCancelDetail.TabIndex = 7;
        this.btnCancelDetail.Text = "Hủy bỏ";
        this.btnCancelDetail.UseVisualStyleBackColor = false;

        // 
        // UsersPage
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(245)))));
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.grpDetail);
        this.Controls.Add(this.pnlHeader);
        this.Name = "UsersPage";
        this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
        this.Size = new System.Drawing.Size(1048, 650);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
        this.grpDetail.ResumeLayout(false);
        this.grpDetail.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.DataGridView dgvUsers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
    private System.Windows.Forms.GroupBox grpDetail;
    private System.Windows.Forms.Label lblUsername;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.Button btnQuickSave;
    private System.Windows.Forms.Button btnCancelDetail;
}
