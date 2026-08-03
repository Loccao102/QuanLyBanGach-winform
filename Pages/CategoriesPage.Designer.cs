namespace BanGachApp.Pages;

partial class CategoriesPage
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
        btnDelete = new Button();
        btnEdit = new Button();
        btnAdd = new Button();
        pnlMain = new Panel();
        dgvCategories = new DataGridView();
        grpDetail = new GroupBox();
        btnCancelDetail = new Button();
        btnQuickSave = new Button();
        txtDetailName = new TextBox();
        lblDetailName = new Label();
        txtDetailId = new TextBox();
        lblDetailId = new Label();
        pnlHeader.SuspendLayout();
        pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        grpDetail.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(txtSearch);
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
        lblTitle.Size = new Size(172, 21);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "QUẢN LÝ DANH MỤC";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(220, 16);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Tìm kiếm danh mục...";
        txtSearch.Size = new Size(260, 25);
        txtSearch.TabIndex = 1;
       
        // 
        // btnDelete
        // 
        btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDelete.BackColor = Color.FromArgb(220, 38, 38);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(870, 12);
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
        btnEdit.Location = new Point(760, 12);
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
        btnAdd.Location = new Point(620, 12);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(130, 34);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Thêm danh mục";
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // pnlMain
        // 
        pnlMain.Controls.Add(dgvCategories);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(24, 76);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(0, 8, 0, 8);
        pnlMain.Size = new Size(1000, 450);
        pnlMain.TabIndex = 1;
        // 
        // dgvCategories
        // 
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.BorderStyle = BorderStyle.None;
        dgvCategories.ColumnHeadersHeight = 36;
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.Location = new Point(0, 8);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.RowTemplate.Height = 32;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(1000, 434);
        dgvCategories.TabIndex = 0;
        // 
        // grpDetail
        // 
        grpDetail.BackColor = Color.White;
        grpDetail.Controls.Add(btnCancelDetail);
        grpDetail.Controls.Add(btnQuickSave);
        grpDetail.Controls.Add(txtDetailName);
        grpDetail.Controls.Add(lblDetailName);
        grpDetail.Controls.Add(txtDetailId);
        grpDetail.Controls.Add(lblDetailId);
        grpDetail.Dock = DockStyle.Bottom;
        grpDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDetail.ForeColor = Color.FromArgb(24, 24, 27);
        grpDetail.Location = new Point(24, 526);
        grpDetail.Name = "grpDetail";
        grpDetail.Size = new Size(1000, 100);
        grpDetail.TabIndex = 2;
        grpDetail.TabStop = false;
        grpDetail.Text = "Chi tiết danh mục";
        // 
        // btnCancelDetail
        // 
        btnCancelDetail.BackColor = Color.FromArgb(228, 228, 231);
        btnCancelDetail.FlatAppearance.BorderSize = 0;
        btnCancelDetail.FlatStyle = FlatStyle.Flat;
        btnCancelDetail.Font = new Font("Segoe UI", 9F);
        btnCancelDetail.ForeColor = Color.FromArgb(39, 39, 42);
        btnCancelDetail.Location = new Point(560, 48);
        btnCancelDetail.Name = "btnCancelDetail";
        btnCancelDetail.Size = new Size(80, 28);
        btnCancelDetail.TabIndex = 5;
        btnCancelDetail.Text = "Hủy bỏ";
        btnCancelDetail.UseVisualStyleBackColor = false;
        // 
        // btnQuickSave
        // 
        btnQuickSave.BackColor = Color.FromArgb(37, 99, 235);
        btnQuickSave.FlatAppearance.BorderSize = 0;
        btnQuickSave.FlatStyle = FlatStyle.Flat;
        btnQuickSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnQuickSave.ForeColor = Color.White;
        btnQuickSave.Location = new Point(460, 48);
        btnQuickSave.Name = "btnQuickSave";
        btnQuickSave.Size = new Size(90, 28);
        btnQuickSave.TabIndex = 4;
        btnQuickSave.Text = "Cập nhật";
        btnQuickSave.UseVisualStyleBackColor = false;
        // 
        // txtDetailName
        // 
        txtDetailName.Font = new Font("Segoe UI", 9.5F);
        txtDetailName.Location = new Point(120, 50);
        txtDetailName.Name = "txtDetailName";
        txtDetailName.Size = new Size(320, 24);
        txtDetailName.TabIndex = 3;
        // 
        // lblDetailName
        // 
        lblDetailName.AutoSize = true;
        lblDetailName.Font = new Font("Segoe UI", 9F);
        lblDetailName.Location = new Point(120, 30);
        lblDetailName.Name = "lblDetailName";
        lblDetailName.Size = new Size(85, 15);
        lblDetailName.TabIndex = 2;
        lblDetailName.Text = "Tên danh mục:";
        // 
        // txtDetailId
        // 
        txtDetailId.Enabled = false;
        txtDetailId.Font = new Font("Segoe UI", 9.5F);
        txtDetailId.Location = new Point(16, 50);
        txtDetailId.Name = "txtDetailId";
        txtDetailId.Size = new Size(80, 24);
        txtDetailId.TabIndex = 1;
        // 
        // lblDetailId
        // 
        lblDetailId.AutoSize = true;
        lblDetailId.Font = new Font("Segoe UI", 9F);
        lblDetailId.Location = new Point(16, 30);
        lblDetailId.Name = "lblDetailId";
        lblDetailId.Size = new Size(21, 15);
        lblDetailId.TabIndex = 0;
        lblDetailId.Text = "ID:";
        // 
        // CategoriesPage
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 244, 245);
        Controls.Add(pnlMain);
        Controls.Add(grpDetail);
        Controls.Add(pnlHeader);
        Name = "CategoriesPage";
        Padding = new Padding(24, 16, 24, 24);
        Size = new Size(1048, 650);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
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
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.DataGridView dgvCategories;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.GroupBox grpDetail;
    private System.Windows.Forms.Label lblDetailId;
    private System.Windows.Forms.TextBox txtDetailId;
    private System.Windows.Forms.Label lblDetailName;
    private System.Windows.Forms.TextBox txtDetailName;
    private System.Windows.Forms.Button btnQuickSave;
    private System.Windows.Forms.Button btnCancelDetail;
}
