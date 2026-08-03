namespace BanGachApp.Pages;

partial class ProductsPage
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnExport = new System.Windows.Forms.Button();
        this.pnlMain = new System.Windows.Forms.Panel();
        this.dgvProducts = new System.Windows.Forms.DataGridView();
        this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpDetail = new System.Windows.Forms.GroupBox();
        this.lblDetailCode = new System.Windows.Forms.Label();
        this.txtDetailCode = new System.Windows.Forms.TextBox();
        this.lblDetailName = new System.Windows.Forms.Label();
        this.txtDetailName = new System.Windows.Forms.TextBox();
        this.lblDetailCategory = new System.Windows.Forms.Label();
        this.cmbDetailCategory = new System.Windows.Forms.ComboBox();
        this.lblDetailPrice = new System.Windows.Forms.Label();
        this.numDetailPrice = new System.Windows.Forms.NumericUpDown();
        this.lblDetailStock = new System.Windows.Forms.Label();
        this.numDetailStock = new System.Windows.Forms.NumericUpDown();
        this.btnQuickSave = new System.Windows.Forms.Button();
        this.btnCancelDetail = new System.Windows.Forms.Button();
        this.pnlHeader.SuspendLayout();
        this.pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
        this.grpDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDetailPrice)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDetailStock)).BeginInit();
        this.SuspendLayout();

        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Controls.Add(this.txtSearch);
        this.pnlHeader.Controls.Add(this.btnExport);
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
        this.lblTitle.Size = new System.Drawing.Size(180, 21);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUẢN LÝ SẢN PHẨM";

        // 
        // txtSearch
        // 
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.Location = new System.Drawing.Point(210, 16);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Tìm kiếm sản phẩm theo tên, mã...";
        this.txtSearch.Size = new System.Drawing.Size(260, 25);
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
        this.btnAdd.Location = new System.Drawing.Point(520, 12);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(110, 34);
        this.btnAdd.TabIndex = 2;
        this.btnAdd.Text = "Thêm mới";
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
        this.btnEdit.Location = new System.Drawing.Point(640, 12);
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
        this.btnDelete.Location = new System.Drawing.Point(750, 12);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(100, 34);
        this.btnDelete.TabIndex = 4;
        this.btnDelete.Text = "Xóa";
        this.btnDelete.UseVisualStyleBackColor = false;

        // 
        // btnExport
        // 
        this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(153)))), ((int)(((byte)(78)))));
        this.btnExport.FlatAppearance.BorderSize = 0;
        this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnExport.ForeColor = System.Drawing.Color.White;
        this.btnExport.Location = new System.Drawing.Point(860, 12);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(125, 34);
        this.btnExport.TabIndex = 5;
        this.btnExport.Text = "Xuất Excel";
        this.btnExport.UseVisualStyleBackColor = false;

        // 
        // pnlMain
        // 
        this.pnlMain.Controls.Add(this.dgvProducts);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Location = new System.Drawing.Point(24, 84);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
        this.pnlMain.Size = new System.Drawing.Size(1000, 420);
        this.pnlMain.TabIndex = 1;

        // 
        // dgvProducts
        // 
        this.dgvProducts.AllowUserToAddRows = false;
        this.dgvProducts.AllowUserToDeleteRows = false;
        this.dgvProducts.AutoGenerateColumns = false;
        this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
        this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvProducts.ColumnHeadersHeight = 36;
        this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colCategory,
            this.colPrice,
            this.colStock});
        this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvProducts.Location = new System.Drawing.Point(0, 8);
        this.dgvProducts.MultiSelect = false;
        this.dgvProducts.Name = "dgvProducts";
        this.dgvProducts.ReadOnly = true;
        this.dgvProducts.RowHeadersVisible = false;
        this.dgvProducts.RowTemplate.Height = 32;
        this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvProducts.Size = new System.Drawing.Size(1000, 404);
        this.dgvProducts.TabIndex = 0;

        // 
        // colCode
        // 
        this.colCode.DataPropertyName = "Code";
        this.colCode.HeaderText = "Mã sản phẩm";
        this.colCode.Name = "colCode";
        this.colCode.ReadOnly = true;
        this.colCode.Width = 120;

        // 
        // colName
        // 
        this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colName.DataPropertyName = "Name";
        this.colName.HeaderText = "Tên sản phẩm";
        this.colName.Name = "colName";
        this.colName.ReadOnly = true;

        // 
        // colCategory
        // 
        this.colCategory.DataPropertyName = "Category";
        this.colCategory.HeaderText = "Danh mục";
        this.colCategory.Name = "colCategory";
        this.colCategory.ReadOnly = true;
        this.colCategory.Width = 180;

        // 
        // colPrice
        // 
        this.colPrice.DataPropertyName = "Price";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "N0";
        this.colPrice.DefaultCellStyle = dataGridViewCellStyle1;
        this.colPrice.HeaderText = "Đơn giá (VNĐ)";
        this.colPrice.Name = "colPrice";
        this.colPrice.ReadOnly = true;
        this.colPrice.Width = 150;

        // 
        // colStock
        // 
        this.colStock.DataPropertyName = "Stock";
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colStock.DefaultCellStyle = dataGridViewCellStyle2;
        this.colStock.HeaderText = "Tồn kho";
        this.colStock.Name = "colStock";
        this.colStock.ReadOnly = true;
        this.colStock.Width = 110;

        // 
        // grpDetail
        // 
        this.grpDetail.BackColor = System.Drawing.Color.White;
        this.grpDetail.Controls.Add(this.btnCancelDetail);
        this.grpDetail.Controls.Add(this.btnQuickSave);
        this.grpDetail.Controls.Add(this.numDetailStock);
        this.grpDetail.Controls.Add(this.lblDetailStock);
        this.grpDetail.Controls.Add(this.numDetailPrice);
        this.grpDetail.Controls.Add(this.lblDetailPrice);
        this.grpDetail.Controls.Add(this.cmbDetailCategory);
        this.grpDetail.Controls.Add(this.lblDetailCategory);
        this.grpDetail.Controls.Add(this.txtDetailName);
        this.grpDetail.Controls.Add(this.lblDetailName);
        this.grpDetail.Controls.Add(this.txtDetailCode);
        this.grpDetail.Controls.Add(this.lblDetailCode);
        this.grpDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(27)))));
        this.grpDetail.Location = new System.Drawing.Point(24, 504);
        this.grpDetail.Name = "grpDetail";
        this.grpDetail.Size = new System.Drawing.Size(1000, 130);
        this.grpDetail.TabIndex = 2;
        this.grpDetail.TabStop = false;
        this.grpDetail.Text = "Chi tiết & Chỉnh sửa nhanh";

        // 
        // lblDetailCode
        // 
        this.lblDetailCode.AutoSize = true;
        this.lblDetailCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDetailCode.Location = new System.Drawing.Point(16, 30);
        this.lblDetailCode.Name = "lblDetailCode";
        this.lblDetailCode.Size = new System.Drawing.Size(43, 15);
        this.lblDetailCode.TabIndex = 0;
        this.lblDetailCode.Text = "Mã SP:";

        // 
        // txtDetailCode
        // 
        this.txtDetailCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDetailCode.Location = new System.Drawing.Point(16, 50);
        this.txtDetailCode.Name = "txtDetailCode";
        this.txtDetailCode.Size = new System.Drawing.Size(110, 24);
        this.txtDetailCode.TabIndex = 1;

        // 
        // lblDetailName
        // 
        this.lblDetailName.AutoSize = true;
        this.lblDetailName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDetailName.Location = new System.Drawing.Point(140, 30);
        this.lblDetailName.Name = "lblDetailName";
        this.lblDetailName.Size = new System.Drawing.Size(83, 15);
        this.lblDetailName.TabIndex = 2;
        this.lblDetailName.Text = "Tên sản phẩm:";

        // 
        // txtDetailName
        // 
        this.txtDetailName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDetailName.Location = new System.Drawing.Point(140, 50);
        this.txtDetailName.Name = "txtDetailName";
        this.txtDetailName.Size = new System.Drawing.Size(220, 24);
        this.txtDetailName.TabIndex = 3;

        // 
        // lblDetailCategory
        // 
        this.lblDetailCategory.AutoSize = true;
        this.lblDetailCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDetailCategory.Location = new System.Drawing.Point(375, 30);
        this.lblDetailCategory.Name = "lblDetailCategory";
        this.lblDetailCategory.Size = new System.Drawing.Size(65, 15);
        this.lblDetailCategory.TabIndex = 4;
        this.lblDetailCategory.Text = "Danh mục:";

        // 
        // cmbDetailCategory
        // 
        this.cmbDetailCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDetailCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbDetailCategory.FormattingEnabled = true;
        this.cmbDetailCategory.Location = new System.Drawing.Point(375, 50);
        this.cmbDetailCategory.Name = "cmbDetailCategory";
        this.cmbDetailCategory.Size = new System.Drawing.Size(160, 25);
        this.cmbDetailCategory.TabIndex = 5;

        // 
        // lblDetailPrice
        // 
        this.lblDetailPrice.AutoSize = true;
        this.lblDetailPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDetailPrice.Location = new System.Drawing.Point(550, 30);
        this.lblDetailPrice.Name = "lblDetailPrice";
        this.lblDetailPrice.Size = new System.Drawing.Size(51, 15);
        this.lblDetailPrice.TabIndex = 6;
        this.lblDetailPrice.Text = "Đơn giá:";

        // 
        // numDetailPrice
        // 
        this.numDetailPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numDetailPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        this.numDetailPrice.Location = new System.Drawing.Point(550, 50);
        this.numDetailPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        this.numDetailPrice.Name = "numDetailPrice";
        this.numDetailPrice.Size = new System.Drawing.Size(140, 24);
        this.numDetailPrice.TabIndex = 7;
        this.numDetailPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

        // 
        // lblDetailStock
        // 
        this.lblDetailStock.AutoSize = true;
        this.lblDetailStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDetailStock.Location = new System.Drawing.Point(705, 30);
        this.lblDetailStock.Name = "lblDetailStock";
        this.lblDetailStock.Size = new System.Drawing.Size(54, 15);
        this.lblDetailStock.TabIndex = 8;
        this.lblDetailStock.Text = "Tồn kho:";

        // 
        // numDetailStock
        // 
        this.numDetailStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numDetailStock.Location = new System.Drawing.Point(705, 50);
        this.numDetailStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numDetailStock.Name = "numDetailStock";
        this.numDetailStock.Size = new System.Drawing.Size(90, 24);
        this.numDetailStock.TabIndex = 9;
        this.numDetailStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

        // 
        // btnQuickSave
        // 
        this.btnQuickSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
        this.btnQuickSave.FlatAppearance.BorderSize = 0;
        this.btnQuickSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnQuickSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnQuickSave.ForeColor = System.Drawing.Color.White;
        this.btnQuickSave.Location = new System.Drawing.Point(810, 48);
        this.btnQuickSave.Name = "btnQuickSave";
        this.btnQuickSave.Size = new System.Drawing.Size(85, 28);
        this.btnQuickSave.TabIndex = 10;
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
        this.btnCancelDetail.Location = new System.Drawing.Point(905, 48);
        this.btnCancelDetail.Name = "btnCancelDetail";
        this.btnCancelDetail.Size = new System.Drawing.Size(80, 28);
        this.btnCancelDetail.TabIndex = 11;
        this.btnCancelDetail.Text = "Hủy bỏ";
        this.btnCancelDetail.UseVisualStyleBackColor = false;

        // 
        // ProductsPage
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(245)))));
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.grpDetail);
        this.Controls.Add(this.pnlHeader);
        this.Name = "ProductsPage";
        this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
        this.Size = new System.Drawing.Size(1048, 650);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
        this.grpDetail.ResumeLayout(false);
        this.grpDetail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDetailPrice)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numDetailStock)).EndInit();
        this.ResumeLayout(false);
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
    private System.Windows.Forms.DataGridView dgvProducts;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
    private System.Windows.Forms.GroupBox grpDetail;
    private System.Windows.Forms.Label lblDetailCode;
    private System.Windows.Forms.TextBox txtDetailCode;
    private System.Windows.Forms.Label lblDetailName;
    private System.Windows.Forms.TextBox txtDetailName;
    private System.Windows.Forms.Label lblDetailCategory;
    private System.Windows.Forms.ComboBox cmbDetailCategory;
    private System.Windows.Forms.Label lblDetailPrice;
    private System.Windows.Forms.NumericUpDown numDetailPrice;
    private System.Windows.Forms.Label lblDetailStock;
    private System.Windows.Forms.NumericUpDown numDetailStock;
    private System.Windows.Forms.Button btnQuickSave;
    private System.Windows.Forms.Button btnCancelDetail;
}
