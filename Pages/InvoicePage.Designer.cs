namespace BanGachApp.Pages;

partial class InvoicePage
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        this.grpInvoiceConfig = new System.Windows.Forms.GroupBox();
        this.lblTypeTitle = new System.Windows.Forms.Label();
        this.lblCustomer = new System.Windows.Forms.Label();
        this.cmbCustomer = new System.Windows.Forms.ComboBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblProduct = new System.Windows.Forms.Label();
        this.cmbProduct = new System.Windows.Forms.ComboBox();
        this.lblQty = new System.Windows.Forms.Label();
        this.numQty = new System.Windows.Forms.NumericUpDown();
        this.btnAddItem = new System.Windows.Forms.Button();
        this.pnlMain = new System.Windows.Forms.Panel();
        this.dgvItems = new System.Windows.Forms.DataGridView();
        this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlFooter = new System.Windows.Forms.Panel();
        this.lblTotal = new System.Windows.Forms.Label();
        this.btnClear = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.grpInvoiceConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
        this.pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
        this.pnlFooter.SuspendLayout();
        this.SuspendLayout();

        // 
        // grpInvoiceConfig
        // 
        this.grpInvoiceConfig.BackColor = System.Drawing.Color.White;
        this.grpInvoiceConfig.Controls.Add(this.btnAddItem);
        this.grpInvoiceConfig.Controls.Add(this.numQty);
        this.grpInvoiceConfig.Controls.Add(this.lblQty);
        this.grpInvoiceConfig.Controls.Add(this.cmbProduct);
        this.grpInvoiceConfig.Controls.Add(this.lblProduct);
        this.grpInvoiceConfig.Controls.Add(this.cmbCategory);
        this.grpInvoiceConfig.Controls.Add(this.lblCategory);
        this.grpInvoiceConfig.Controls.Add(this.cmbCustomer);
        this.grpInvoiceConfig.Controls.Add(this.lblCustomer);
        this.grpInvoiceConfig.Controls.Add(this.lblTypeTitle);
        this.grpInvoiceConfig.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpInvoiceConfig.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpInvoiceConfig.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
        this.grpInvoiceConfig.Location = new System.Drawing.Point(24, 16);
        this.grpInvoiceConfig.Name = "grpInvoiceConfig";
        this.grpInvoiceConfig.Size = new System.Drawing.Size(1000, 160);
        this.grpInvoiceConfig.TabIndex = 0;
        this.grpInvoiceConfig.TabStop = false;

        // 
        // lblTypeTitle
        // 
        this.lblTypeTitle.AutoSize = true;
        this.lblTypeTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTypeTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.lblTypeTitle.Location = new System.Drawing.Point(16, 20);
        this.lblTypeTitle.Name = "lblTypeTitle";
        this.lblTypeTitle.Size = new System.Drawing.Size(158, 20);
        this.lblTypeTitle.TabIndex = 0;
        this.lblTypeTitle.Text = "XUẤT HÀNG (Bán ra)";

        // 
        // lblCustomer
        // 
        this.lblCustomer.AutoSize = true;
        this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCustomer.Location = new System.Drawing.Point(16, 50);
        this.lblCustomer.Name = "lblCustomer";
        this.lblCustomer.Size = new System.Drawing.Size(47, 15);
        this.lblCustomer.TabIndex = 1;
        this.lblCustomer.Text = "Đối tác:";

        // 
        // cmbCustomer
        // 
        this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbCustomer.FormattingEnabled = true;
        this.cmbCustomer.Location = new System.Drawing.Point(16, 70);
        this.cmbCustomer.Name = "cmbCustomer";
        this.cmbCustomer.Size = new System.Drawing.Size(240, 25);
        this.cmbCustomer.TabIndex = 2;

        // 
        // lblCategory
        // 
        this.lblCategory.AutoSize = true;
        this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblCategory.Location = new System.Drawing.Point(270, 50);
        this.lblCategory.Name = "lblCategory";
        this.lblCategory.Size = new System.Drawing.Size(63, 15);
        this.lblCategory.TabIndex = 3;
        this.lblCategory.Text = "Danh mục:";

        // 
        // cmbCategory
        // 
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbCategory.FormattingEnabled = true;
        this.cmbCategory.Location = new System.Drawing.Point(270, 70);
        this.cmbCategory.Name = "cmbCategory";
        this.cmbCategory.Size = new System.Drawing.Size(240, 25);
        this.cmbCategory.TabIndex = 4;

        // 
        // lblProduct
        // 
        this.lblProduct.AutoSize = true;
        this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblProduct.Location = new System.Drawing.Point(16, 100);
        this.lblProduct.Name = "lblProduct";
        this.lblProduct.Size = new System.Drawing.Size(63, 15);
        this.lblProduct.TabIndex = 5;
        this.lblProduct.Text = "Sản phẩm:";

        // 
        // cmbProduct
        // 
        this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbProduct.FormattingEnabled = true;
        this.cmbProduct.Location = new System.Drawing.Point(16, 120);
        this.cmbProduct.Name = "cmbProduct";
        this.cmbProduct.Size = new System.Drawing.Size(494, 25);
        this.cmbProduct.TabIndex = 6;

        // 
        // lblQty
        // 
        this.lblQty.AutoSize = true;
        this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblQty.Location = new System.Drawing.Point(530, 100);
        this.lblQty.Name = "lblQty";
        this.lblQty.Size = new System.Drawing.Size(57, 15);
        this.lblQty.TabIndex = 7;
        this.lblQty.Text = "Số lượng:";

        // 
        // numQty
        // 
        this.numQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.numQty.Location = new System.Drawing.Point(530, 120);
        this.numQty.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
        this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numQty.Name = "numQty";
        this.numQty.Size = new System.Drawing.Size(100, 24);
        this.numQty.TabIndex = 8;
        this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

        // 
        // btnAddItem
        // 
        this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnAddItem.FlatAppearance.BorderSize = 0;
        this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAddItem.ForeColor = System.Drawing.Color.White;
        this.btnAddItem.Location = new System.Drawing.Point(650, 116);
        this.btnAddItem.Name = "btnAddItem";
        this.btnAddItem.Size = new System.Drawing.Size(150, 32);
        this.btnAddItem.TabIndex = 9;
        this.btnAddItem.Text = "Thêm vào đơn";
        this.btnAddItem.UseVisualStyleBackColor = false;

        // 
        // pnlMain
        // 
        this.pnlMain.Controls.Add(this.dgvItems);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Location = new System.Drawing.Point(24, 176);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
        this.pnlMain.Size = new System.Drawing.Size(1000, 390);
        this.pnlMain.TabIndex = 1;

        // 
        // dgvItems
        // 
        this.dgvItems.AllowUserToAddRows = false;
        this.dgvItems.AllowUserToDeleteRows = false;
        this.dgvItems.BackgroundColor = System.Drawing.Color.White;
        this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvItems.ColumnHeadersHeight = 36;
        this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductName,
            this.colQuantity,
            this.colPrice,
            this.colTotal});
        this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvItems.Location = new System.Drawing.Point(0, 12);
        this.dgvItems.MultiSelect = false;
        this.dgvItems.Name = "dgvItems";
        this.dgvItems.ReadOnly = true;
        this.dgvItems.RowHeadersVisible = false;
        this.dgvItems.RowTemplate.Height = 32;
        this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvItems.Size = new System.Drawing.Size(1000, 366);
        this.dgvItems.TabIndex = 0;

        // 
        // colProductName
        // 
        this.colProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colProductName.HeaderText = "Sản phẩm";
        this.colProductName.Name = "colProductName";
        this.colProductName.ReadOnly = true;

        // 
        // colQuantity
        // 
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colQuantity.DefaultCellStyle = dataGridViewCellStyle1;
        this.colQuantity.HeaderText = "Số lượng";
        this.colQuantity.Name = "colQuantity";
        this.colQuantity.ReadOnly = true;
        this.colQuantity.Width = 120;

        // 
        // colPrice
        // 
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colPrice.DefaultCellStyle = dataGridViewCellStyle2;
        this.colPrice.HeaderText = "Đơn giá (VNĐ)";
        this.colPrice.Name = "colPrice";
        this.colPrice.ReadOnly = true;
        this.colPrice.Width = 160;

        // 
        // colTotal
        // 
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colTotal.DefaultCellStyle = dataGridViewCellStyle3;
        this.colTotal.HeaderText = "Thành tiền (VNĐ)";
        this.colTotal.Name = "colTotal";
        this.colTotal.ReadOnly = true;
        this.colTotal.Width = 180;

        // 
        // pnlFooter
        // 
        this.pnlFooter.BackColor = System.Drawing.Color.White;
        this.pnlFooter.Controls.Add(this.lblTotal);
        this.pnlFooter.Controls.Add(this.btnClear);
        this.pnlFooter.Controls.Add(this.btnSave);
        this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlFooter.Location = new System.Drawing.Point(24, 566);
        this.pnlFooter.Name = "pnlFooter";
        this.pnlFooter.Padding = new System.Windows.Forms.Padding(12);
        this.pnlFooter.Size = new System.Drawing.Size(1000, 60);
        this.pnlFooter.TabIndex = 2;

        // 
        // lblTotal
        // 
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
        this.lblTotal.Location = new System.Drawing.Point(16, 18);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(130, 21);
        this.lblTotal.TabIndex = 0;
        this.lblTotal.Text = "Tổng tiền: 0 VNĐ";

        // 
        // btnClear
        // 
        this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Location = new System.Drawing.Point(710, 12);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(120, 36);
        this.btnClear.TabIndex = 1;
        this.btnClear.Text = "Làm mới";
        this.btnClear.UseVisualStyleBackColor = false;

        // 
        // btnSave
        // 
        this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(845, 12);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(140, 36);
        this.btnSave.TabIndex = 2;
        this.btnSave.Text = "💾 Lưu hóa đơn";
        this.btnSave.UseVisualStyleBackColor = false;

        // 
        // InvoicePage
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.pnlFooter);
        this.Controls.Add(this.grpInvoiceConfig);
        this.Name = "InvoicePage";
        this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
        this.Size = new System.Drawing.Size(1048, 650);
        this.grpInvoiceConfig.ResumeLayout(false);
        this.grpInvoiceConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
        this.pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
        this.pnlFooter.ResumeLayout(false);
        this.pnlFooter.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpInvoiceConfig;
    private System.Windows.Forms.Label lblTypeTitle;
    private System.Windows.Forms.Label lblCustomer;
    private System.Windows.Forms.ComboBox cmbCustomer;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblProduct;
    private System.Windows.Forms.ComboBox cmbProduct;
    private System.Windows.Forms.Label lblQty;
    private System.Windows.Forms.NumericUpDown numQty;
    private System.Windows.Forms.Button btnAddItem;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.DataGridView dgvItems;
    private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.Button btnSave;
}