namespace BanGachApp.Pages;

partial class InvoiceListPage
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
        btnTabExport = new Button();
        btnTabImport = new Button();
        btnExportExcel = new Button();
        btnNewImport = new Button();
        btnNewInvoice = new Button();
        pnlMain = new Panel();
        dgvInvoices = new DataGridView();
        colCode = new DataGridViewTextBoxColumn();
        colDateStr = new DataGridViewTextBoxColumn();
        colCustomerName = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colView = new DataGridViewButtonColumn();
        colCancel = new DataGridViewButtonColumn();
        pnlHeader.SuspendLayout();
        pnlMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(txtSearch);
        pnlHeader.Controls.Add(btnTabExport);
        pnlHeader.Controls.Add(btnTabImport);
        pnlHeader.Controls.Add(btnExportExcel);
        pnlHeader.Controls.Add(btnNewImport);
        pnlHeader.Controls.Add(btnNewInvoice);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(24, 16);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(12);
        pnlHeader.Size = new Size(1000, 75);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 24, 27);
        lblTitle.Location = new Point(12, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(184, 21);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "DANH SÁCH HÓA ĐƠN";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(197, 10);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Tìm theo mã HĐ, tên đối tác...";
        txtSearch.Size = new Size(220, 25);
        txtSearch.TabIndex = 1;
        // colView
        // 
        colView.HeaderText = "";
        colView.Name = "colView";
        colView.ReadOnly = true;
        colView.Text = "🔍 Xem";
        colView.UseColumnTextForButtonValue = true;
        colView.FlatStyle = FlatStyle.Flat;
        colView.Width = 90;
        // 
        colCancel.HeaderText = "";
        colCancel.Name = "colCancel";
        colCancel.ReadOnly = true;
        colCancel.Text = "🚫 Hủy";
        colCancel.UseColumnTextForButtonValue = true;
        colCancel.FlatStyle = FlatStyle.Flat;
        colCancel.DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.FromArgb(220, 38, 38) };
        colCancel.Width = 90;
        // 
        // btnTabExport
        // 
        btnTabExport.BackColor = Color.FromArgb(37, 99, 235);
        btnTabExport.FlatAppearance.BorderSize = 0;
        btnTabExport.FlatStyle = FlatStyle.Flat;
        btnTabExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnTabExport.ForeColor = Color.White;
        btnTabExport.Location = new Point(12, 40);
        btnTabExport.Name = "btnTabExport";
        btnTabExport.Size = new Size(140, 28);
        btnTabExport.TabIndex = 2;
        btnTabExport.Text = "Xuất hàng (Bán ra)";
        btnTabExport.UseVisualStyleBackColor = false;
        // 
        // btnTabImport
        // 
        btnTabImport.BackColor = Color.White;
        btnTabImport.FlatAppearance.BorderColor = Color.FromArgb(228, 228, 231);
        btnTabImport.FlatStyle = FlatStyle.Flat;
        btnTabImport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnTabImport.ForeColor = Color.FromArgb(113, 113, 122);
        btnTabImport.Location = new Point(158, 40);
        btnTabImport.Name = "btnTabImport";
        btnTabImport.Size = new Size(140, 28);
        btnTabImport.TabIndex = 3;
        btnTabImport.Text = "Nhập hàng (Mua vào)";
        btnTabImport.UseVisualStyleBackColor = false;
        // 
        // btnExportExcel
        // 
        btnExportExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportExcel.BackColor = Color.FromArgb(39, 153, 78);
        btnExportExcel.FlatAppearance.BorderSize = 0;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExportExcel.ForeColor = Color.White;
        btnExportExcel.Location = new Point(860, 20);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.Size = new Size(125, 34);
        btnExportExcel.TabIndex = 6;
        btnExportExcel.Text = "Xuất Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
        // 
        // btnNewImport
        // 
        btnNewImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNewImport.BackColor = Color.FromArgb(52, 120, 180);
        btnNewImport.FlatAppearance.BorderSize = 0;
        btnNewImport.FlatStyle = FlatStyle.Flat;
        btnNewImport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnNewImport.ForeColor = Color.White;
        btnNewImport.Location = new Point(720, 20);
        btnNewImport.Name = "btnNewImport";
        btnNewImport.Size = new Size(130, 34);
        btnNewImport.TabIndex = 5;
        btnNewImport.Text = "Nhập hàng mới";
        btnNewImport.UseVisualStyleBackColor = false;
        // 
        // btnNewInvoice
        // 
        btnNewInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNewInvoice.BackColor = Color.FromArgb(37, 99, 235);
        btnNewInvoice.FlatAppearance.BorderSize = 0;
        btnNewInvoice.FlatStyle = FlatStyle.Flat;
        btnNewInvoice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnNewInvoice.ForeColor = Color.White;
        btnNewInvoice.Location = new Point(580, 20);
        btnNewInvoice.Name = "btnNewInvoice";
        btnNewInvoice.Size = new Size(130, 34);
        btnNewInvoice.TabIndex = 4;
        btnNewInvoice.Text = "Tạo HĐ bán";
        btnNewInvoice.UseVisualStyleBackColor = false;
        // 
        // pnlMain
        // 
        pnlMain.Controls.Add(dgvInvoices);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(24, 91);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(0, 8, 0, 8);
        pnlMain.Size = new Size(1000, 535);
        pnlMain.TabIndex = 1;
        // 
        // colCode
        // 
        colCode.DataPropertyName = "Code";
        colCode.HeaderText = "Mã hóa đơn";
        colCode.Name = "colCode";
        colCode.ReadOnly = true;
        colCode.Width = 130;
        // 
        // colDateStr
        // 
        colDateStr.DataPropertyName = "DateStr";
        colDateStr.HeaderText = "Ngày lập";
        colDateStr.Name = "colDateStr";
        colDateStr.ReadOnly = true;
        colDateStr.Width = 150;
        // 
        // colCustomerName
        // 
        colCustomerName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCustomerName.DataPropertyName = "CustomerName";
        colCustomerName.HeaderText = "Khách hàng / Đối tác";
        colCustomerName.Name = "colCustomerName";
        colCustomerName.ReadOnly = true;
        // 
        // colTotal
        // 
        colTotal.DataPropertyName = "Total";
        colTotal.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        };
        colTotal.HeaderText = "Tổng tiền";
        colTotal.Name = "colTotal";
        colTotal.ReadOnly = true;
        colTotal.Width = 150;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.HeaderText = "Trạng thái";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Width = 130;
        // 
        // dgvInvoices
        // 
        dgvInvoices.AllowUserToAddRows = false;
        dgvInvoices.AllowUserToDeleteRows = false;
        dgvInvoices.AutoGenerateColumns = false;
        dgvInvoices.BackgroundColor = Color.White;
        dgvInvoices.BorderStyle = BorderStyle.None;
        dgvInvoices.ColumnHeadersHeight = 36;
        dgvInvoices.Columns.AddRange(new DataGridViewColumn[] { colCode, colDateStr, colCustomerName, colTotal, colStatus, colView, colCancel });
        dgvInvoices.Dock = DockStyle.Fill;
        dgvInvoices.Location = new Point(0, 8);
        dgvInvoices.MultiSelect = false;
        dgvInvoices.Name = "dgvInvoices";
        dgvInvoices.ReadOnly = true;
        dgvInvoices.RowHeadersVisible = false;
        dgvInvoices.RowTemplate.Height = 32;
        dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInvoices.Size = new Size(1000, 519);
        dgvInvoices.TabIndex = 0;
        // 
        // InvoiceListPage
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 244, 245);
        Controls.Add(pnlMain);
        Controls.Add(pnlHeader);
        Name = "InvoiceListPage";
        Padding = new Padding(24, 16, 24, 24);
        Size = new Size(1048, 650);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnTabExport;
    private System.Windows.Forms.Button btnTabImport;
    private System.Windows.Forms.Button btnNewInvoice;
    private System.Windows.Forms.Button btnNewImport;
    private System.Windows.Forms.Button btnExportExcel;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.DataGridView dgvInvoices;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDateStr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewButtonColumn colView;
    private System.Windows.Forms.DataGridViewButtonColumn colCancel;
}
