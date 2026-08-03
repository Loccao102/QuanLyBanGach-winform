namespace BanGachApp.Pages;

partial class CustomersPage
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
        pnlHeader = new Panel();
        lblTitle = new Label();
        txtSearch = new TextBox();
        btnExport = new Button();
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        pnlMain = new Panel();
        dgvCustomers = new DataGridView();
        grpDetail = new GroupBox();
        btnCancelDetail = new Button();
        btnQuickSave = new Button();
        txtAddress = new TextBox();
        lblAddress = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtContactPerson = new TextBox();
        lblContactPerson = new Label();
        txtTaxCode = new TextBox();
        lblTaxCode = new Label();
        txtCompanyName = new TextBox();
        lblCompanyName = new Label();
        pnlHeader.SuspendLayout();
        pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        grpDetail.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(txtSearch);
        pnlHeader.Controls.Add(btnExport);
        pnlHeader.Controls.Add(btnDelete);
        pnlHeader.Controls.Add(btnEdit);
        pnlHeader.Controls.Add(btnAdd);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(24, 16);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(12);
        pnlHeader.Size = new Size(1000, 60);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 24, 27);
        lblTitle.Location = new Point(12, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(189, 21);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(220, 16);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Tìm kiếm theo tên công ty, MST, SĐT...";
        txtSearch.Size = new Size(260, 25);
        txtSearch.TabIndex = 1;
        // 
        // btnExport
        // 
        btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExport.BackColor = Color.FromArgb(39, 153, 78);
        btnExport.FlatAppearance.BorderSize = 0;
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExport.ForeColor = Color.White;
        btnExport.Location = new Point(860, 12);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(125, 34);
        btnExport.TabIndex = 5;
        btnExport.Text = "Xuất Excel";
        btnExport.UseVisualStyleBackColor = false;
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(750, 12);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 34);
        btnDelete.TabIndex = 4;
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = false;
        // 
        // btnEdit
        // 
        btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEdit.BackColor = Color.FromArgb(217, 119, 6);
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(640, 12);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(100, 34);
        btnEdit.TabIndex = 3;
        btnEdit.Text = " Sửa";
        btnEdit.UseVisualStyleBackColor = false;
        // 
        // btnAdd
        // 
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(500, 12);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(130, 34);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Thêm khách hàng";
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // pnlMain
        // 
        pnlMain.Controls.Add(dgvCustomers);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(24, 76);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(0, 8, 0, 8);
        pnlMain.Size = new Size(1000, 420);
        pnlMain.TabIndex = 1;
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.BackgroundColor = Color.White;
        dgvCustomers.BorderStyle = BorderStyle.None;
        dgvCustomers.ColumnHeadersHeight = 36;
        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.Location = new Point(0, 8);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.RowTemplate.Height = 32;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(1000, 404);
        dgvCustomers.TabIndex = 0;
        // 
        // grpDetail
        // 
        grpDetail.BackColor = Color.White;
        grpDetail.Controls.Add(btnCancelDetail);
        grpDetail.Controls.Add(btnQuickSave);
        grpDetail.Controls.Add(txtAddress);
        grpDetail.Controls.Add(lblAddress);
        grpDetail.Controls.Add(txtPhone);
        grpDetail.Controls.Add(lblPhone);
        grpDetail.Controls.Add(txtContactPerson);
        grpDetail.Controls.Add(lblContactPerson);
        grpDetail.Controls.Add(txtTaxCode);
        grpDetail.Controls.Add(lblTaxCode);
        grpDetail.Controls.Add(txtCompanyName);
        grpDetail.Controls.Add(lblCompanyName);
        grpDetail.Dock = DockStyle.Bottom;
        grpDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDetail.ForeColor = Color.FromArgb(24, 24, 27);
        grpDetail.Location = new Point(24, 496);
        grpDetail.Name = "grpDetail";
        grpDetail.Size = new Size(1000, 130);
        grpDetail.TabIndex = 2;
        grpDetail.TabStop = false;
        grpDetail.Text = "Chi tiết & Chỉnh sửa nhanh khách hàng";
        // 
        // btnCancelDetail
        // 
        btnCancelDetail.BackColor = Color.FromArgb(228, 228, 231);
        btnCancelDetail.FlatAppearance.BorderSize = 0;
        btnCancelDetail.FlatStyle = FlatStyle.Flat;
        btnCancelDetail.Font = new Font("Segoe UI", 9F);
        btnCancelDetail.ForeColor = Color.FromArgb(39, 39, 42);
        btnCancelDetail.Location = new Point(925, 48);
        btnCancelDetail.Name = "btnCancelDetail";
        btnCancelDetail.Size = new Size(60, 28);
        btnCancelDetail.TabIndex = 11;
        btnCancelDetail.Text = "Hủy";
        btnCancelDetail.UseVisualStyleBackColor = false;
        // 
        // btnQuickSave
        // 
        btnQuickSave.BackColor = Color.FromArgb(37, 99, 235);
        btnQuickSave.FlatAppearance.BorderSize = 0;
        btnQuickSave.FlatStyle = FlatStyle.Flat;
        btnQuickSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnQuickSave.ForeColor = Color.White;
        btnQuickSave.Location = new Point(850, 48);
        btnQuickSave.Name = "btnQuickSave";
        btnQuickSave.Size = new Size(70, 28);
        btnQuickSave.TabIndex = 10;
        btnQuickSave.Text = "Lưu";
        btnQuickSave.UseVisualStyleBackColor = false;
        // 
        // txtAddress
        // 
        txtAddress.Font = new Font("Segoe UI", 9.5F);
        txtAddress.Location = new Point(685, 50);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(150, 24);
        txtAddress.TabIndex = 9;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI", 9F);
        lblAddress.Location = new Point(685, 30);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(46, 15);
        lblAddress.TabIndex = 8;
        lblAddress.Text = "Địa chỉ:";
        // 
        // txtPhone
        // 
        txtPhone.Font = new Font("Segoe UI", 9.5F);
        txtPhone.Location = new Point(540, 50);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(130, 24);
        txtPhone.TabIndex = 7;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("Segoe UI", 9F);
        lblPhone.Location = new Point(540, 30);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(64, 15);
        lblPhone.TabIndex = 6;
        lblPhone.Text = "Điện thoại:";
        // 
        // txtContactPerson
        // 
        txtContactPerson.Font = new Font("Segoe UI", 9.5F);
        txtContactPerson.Location = new Point(375, 50);
        txtContactPerson.Name = "txtContactPerson";
        txtContactPerson.Size = new Size(150, 24);
        txtContactPerson.TabIndex = 5;
        // 
        // lblContactPerson
        // 
        lblContactPerson.AutoSize = true;
        lblContactPerson.Font = new Font("Segoe UI", 9F);
        lblContactPerson.Location = new Point(375, 30);
        lblContactPerson.Name = "lblContactPerson";
        lblContactPerson.Size = new Size(81, 15);
        lblContactPerson.TabIndex = 4;
        lblContactPerson.Text = "Người liên hệ:";
        // 
        // txtTaxCode
        // 
        txtTaxCode.Font = new Font("Segoe UI", 9.5F);
        txtTaxCode.Location = new Point(230, 50);
        txtTaxCode.Name = "txtTaxCode";
        txtTaxCode.Size = new Size(130, 24);
        txtTaxCode.TabIndex = 3;
        // 
        // lblTaxCode
        // 
        lblTaxCode.AutoSize = true;
        lblTaxCode.Font = new Font("Segoe UI", 9F);
        lblTaxCode.Location = new Point(230, 30);
        lblTaxCode.Name = "lblTaxCode";
        lblTaxCode.Size = new Size(69, 15);
        lblTaxCode.TabIndex = 2;
        lblTaxCode.Text = "Mã số thuế:";
        // 
        // txtCompanyName
        // 
        txtCompanyName.Font = new Font("Segoe UI", 9.5F);
        txtCompanyName.Location = new Point(16, 50);
        txtCompanyName.Name = "txtCompanyName";
        txtCompanyName.Size = new Size(200, 24);
        txtCompanyName.TabIndex = 1;
        // 
        // lblCompanyName
        // 
        lblCompanyName.AutoSize = true;
        lblCompanyName.Font = new Font("Segoe UI", 9F);
        lblCompanyName.Location = new Point(16, 30);
        lblCompanyName.Name = "lblCompanyName";
        lblCompanyName.Size = new Size(71, 15);
        lblCompanyName.TabIndex = 0;
        lblCompanyName.Text = "Tên công ty:";
        // 
        // CustomersPage
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 244, 245);
        Controls.Add(pnlMain);
        Controls.Add(grpDetail);
        Controls.Add(pnlHeader);
        Name = "CustomersPage";
        Padding = new Padding(24, 16, 24, 24);
        Size = new Size(1048, 650);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        grpDetail.ResumeLayout(false);
        grpDetail.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.DataGridView dgvCustomers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCompanyName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTaxCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colContactPerson;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
    private System.Windows.Forms.GroupBox grpDetail;
    private System.Windows.Forms.Label lblCompanyName;
    private System.Windows.Forms.TextBox txtCompanyName;
    private System.Windows.Forms.Label lblTaxCode;
    private System.Windows.Forms.TextBox txtTaxCode;
    private System.Windows.Forms.Label lblContactPerson;
    private System.Windows.Forms.TextBox txtContactPerson;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblAddress;
    private System.Windows.Forms.TextBox txtAddress;
    private System.Windows.Forms.Button btnQuickSave;
    private System.Windows.Forms.Button btnCancelDetail;
}
