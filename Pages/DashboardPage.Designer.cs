namespace BanGachApp.Pages;

partial class DashboardPage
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
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSubTitle = new System.Windows.Forms.Label();
        this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
        this.cardRevenue = new BanGachApp.UI.StatCard();
        this.cardInvoices = new BanGachApp.UI.StatCard();
        this.cardProducts = new BanGachApp.UI.StatCard();
        this.cardCustomers = new BanGachApp.UI.StatCard();
        this.pnlMiddle = new System.Windows.Forms.Panel();
        this.tlpMiddleSplit = new System.Windows.Forms.TableLayoutPanel();
        this.pnlLeft = new System.Windows.Forms.Panel();
        this.grpRecent = new System.Windows.Forms.GroupBox();
        this.dgvRecentInvoices = new System.Windows.Forms.DataGridView();
        this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.miniChart = new BanGachApp.UI.MiniLineChart();
        this.grpDonut = new System.Windows.Forms.GroupBox();
        this.pnlDonutLegend = new System.Windows.Forms.FlowLayoutPanel();
        this.donutChart = new BanGachApp.UI.DonutChart();
        this.pnlHeader.SuspendLayout();
        this.tlpStats.SuspendLayout();
        this.pnlMiddle.SuspendLayout();
        this.tlpMiddleSplit.SuspendLayout();
        this.pnlLeft.SuspendLayout();
        this.grpRecent.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRecentInvoices)).BeginInit();
        this.grpDonut.SuspendLayout();
        this.SuspendLayout();

        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.Controls.Add(this.lblSubTitle);
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(24, 16);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
        this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
        this.pnlHeader.TabIndex = 0;
        // 
        // colStatus
        // 
        this.colStatus.DataPropertyName = "Status";
        this.colStatus.HeaderText = "Trạng thái";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        this.colStatus.Width = 110;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
        this.lblTitle.Location = new System.Drawing.Point(12, 8);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(287, 21);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "TỔNG QUAN KINH DOANH & THỐNG KÊ";

        // 
        // lblSubTitle
        // 
        this.lblSubTitle.AutoSize = true;
        this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
        this.lblSubTitle.Location = new System.Drawing.Point(12, 32);
        this.lblSubTitle.Name = "lblSubTitle";
        this.lblSubTitle.Size = new System.Drawing.Size(352, 15);
        this.lblSubTitle.TabIndex = 1;
        this.lblSubTitle.Text = "Theo dõi doanh thu, số lượng xuất nhập hàng và hóa đơn gần nhất";

        // 
        // tlpStats
        // 
        this.tlpStats.ColumnCount = 4;
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tlpStats.Controls.Add(this.cardRevenue, 0, 0);
        this.tlpStats.Controls.Add(this.cardInvoices, 1, 0);
        this.tlpStats.Controls.Add(this.cardProducts, 2, 0);
        this.tlpStats.Controls.Add(this.cardCustomers, 3, 0);
        this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpStats.Location = new System.Drawing.Point(24, 88);
        this.tlpStats.Name = "tlpStats";
        this.tlpStats.RowCount = 1;
        this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpStats.Size = new System.Drawing.Size(1000, 110);
        this.tlpStats.TabIndex = 1;

        // 
        // cardRevenue
        // 
        this.cardRevenue.AccentColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.cardRevenue.BackColor = System.Drawing.Color.White;
        this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardRevenue.Location = new System.Drawing.Point(0, 0);
        this.cardRevenue.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.cardRevenue.Name = "cardRevenue";
        this.cardRevenue.Size = new System.Drawing.Size(242, 110);
        this.cardRevenue.TabIndex = 0;
        this.cardRevenue.Title = "Doanh thu ròng";
        this.cardRevenue.ValueText = "0 đ";

        // 
        // cardInvoices
        // 
        this.cardInvoices.AccentColor = System.Drawing.Color.FromArgb(22, 163, 74);
        this.cardInvoices.BackColor = System.Drawing.Color.White;
        this.cardInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardInvoices.Location = new System.Drawing.Point(250, 0);
        this.cardInvoices.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
        this.cardInvoices.Name = "cardInvoices";
        this.cardInvoices.Size = new System.Drawing.Size(234, 110);
        this.cardInvoices.TabIndex = 1;
        this.cardInvoices.Title = "Hóa đơn đã xuất";
        this.cardInvoices.ValueText = "0";

        // 
        // cardProducts
        // 
        this.cardProducts.AccentColor = System.Drawing.Color.FromArgb(217, 119, 6);
        this.cardProducts.BackColor = System.Drawing.Color.White;
        this.cardProducts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardProducts.Location = new System.Drawing.Point(500, 0);
        this.cardProducts.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
        this.cardProducts.Name = "cardProducts";
        this.cardProducts.Size = new System.Drawing.Size(234, 110);
        this.cardProducts.TabIndex = 2;
        this.cardProducts.Title = "Mặt hàng tồn kho";
        this.cardProducts.ValueText = "0";

        // 
        // cardCustomers
        // 
        this.cardCustomers.AccentColor = System.Drawing.Color.FromArgb(147, 51, 234);
        this.cardCustomers.BackColor = System.Drawing.Color.White;
        this.cardCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardCustomers.Location = new System.Drawing.Point(750, 0);
        this.cardCustomers.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.cardCustomers.Name = "cardCustomers";
        this.cardCustomers.Size = new System.Drawing.Size(250, 110);
        this.cardCustomers.TabIndex = 3;
        this.cardCustomers.Title = "Tổng đối tác";
        this.cardCustomers.ValueText = "0";

        // 
        // pnlMiddle
        // 
        this.pnlMiddle.Controls.Add(this.tlpMiddleSplit);
        this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMiddle.Location = new System.Drawing.Point(24, 210);
        this.pnlMiddle.Name = "pnlMiddle";
        this.pnlMiddle.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
        this.pnlMiddle.Size = new System.Drawing.Size(1000, 416);
        this.pnlMiddle.TabIndex = 2;

        // 
        // tlpMiddleSplit
        // 
        this.tlpMiddleSplit.ColumnCount = 2;
        this.tlpMiddleSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
        this.tlpMiddleSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
        this.tlpMiddleSplit.Controls.Add(this.pnlLeft, 0, 0);
        this.tlpMiddleSplit.Controls.Add(this.grpDonut, 1, 0);
        this.tlpMiddleSplit.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpMiddleSplit.Location = new System.Drawing.Point(0, 12);
        this.tlpMiddleSplit.Name = "tlpMiddleSplit";
        this.tlpMiddleSplit.RowCount = 1;
        this.tlpMiddleSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMiddleSplit.Size = new System.Drawing.Size(1000, 404);
        this.tlpMiddleSplit.TabIndex = 0;

        // 
        // pnlLeft
        // 
        this.pnlLeft.Controls.Add(this.grpRecent);
        this.pnlLeft.Controls.Add(this.miniChart);
        this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlLeft.Location = new System.Drawing.Point(0, 0);
        this.pnlLeft.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.pnlLeft.Name = "pnlLeft";
        this.pnlLeft.Size = new System.Drawing.Size(670, 404);
        this.pnlLeft.TabIndex = 0;

        // 
        // miniChart
        // 
        this.miniChart.BackColor = System.Drawing.Color.White;
        this.miniChart.Dock = System.Windows.Forms.DockStyle.Top;
        this.miniChart.Location = new System.Drawing.Point(0, 0);
        this.miniChart.Name = "miniChart";
        this.miniChart.Padding = new System.Windows.Forms.Padding(12);
        this.miniChart.Size = new System.Drawing.Size(670, 180);
        this.miniChart.TabIndex = 0;

        // 
        // grpRecent
        // 
        this.grpRecent.BackColor = System.Drawing.Color.White;
        this.grpRecent.Controls.Add(this.dgvRecentInvoices);
        this.grpRecent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpRecent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpRecent.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
        this.grpRecent.Location = new System.Drawing.Point(0, 180);
        this.grpRecent.Name = "grpRecent";
        this.grpRecent.Padding = new System.Windows.Forms.Padding(12);
        this.grpRecent.Size = new System.Drawing.Size(670, 224);
        this.grpRecent.TabIndex = 1;
        this.grpRecent.TabStop = false;
        this.grpRecent.Text = "Hóa đơn gần nhất (Xuất / Nhập)";

        // 
        // dgvRecentInvoices
        // 
        this.dgvRecentInvoices.AllowUserToAddRows = false;
        this.dgvRecentInvoices.AllowUserToDeleteRows = false;
        this.dgvRecentInvoices.AutoGenerateColumns = false;
        this.dgvRecentInvoices.BackgroundColor = System.Drawing.Color.White;
        this.dgvRecentInvoices.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvRecentInvoices.ColumnHeadersHeight = 32;
        this.dgvRecentInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colType,
            this.colDate,
            this.colCustomer,
            this.colTotal,
        this.colStatus});
        this.dgvRecentInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRecentInvoices.Location = new System.Drawing.Point(12, 30);
        this.dgvRecentInvoices.MultiSelect = false;
        this.dgvRecentInvoices.Name = "dgvRecentInvoices";
        this.dgvRecentInvoices.ReadOnly = true;
        this.dgvRecentInvoices.RowHeadersVisible = false;
        this.dgvRecentInvoices.RowTemplate.Height = 28;
        this.dgvRecentInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvRecentInvoices.Size = new System.Drawing.Size(646, 182);
        this.dgvRecentInvoices.TabIndex = 0;

        // 
        // colCode
        // 
        this.colCode.DataPropertyName = "Code";
        this.colCode.HeaderText = "Mã HĐ";
        this.colCode.Name = "colCode";
        this.colCode.ReadOnly = true;
        this.colCode.Width = 110;

        // 
        // colType
        // 
        this.colType.DataPropertyName = "TypeText";
        this.colType.HeaderText = "Loại";
        this.colType.Name = "colType";
        this.colType.ReadOnly = true;
        this.colType.Width = 70;

        // 
        // colDate
        // 
        this.colDate.DataPropertyName = "DateStr";
        this.colDate.HeaderText = "Ngày tạo";
        this.colDate.Name = "colDate";
        this.colDate.ReadOnly = true;
        this.colDate.Width = 140;

        // 
        // colCustomer
        // 
        this.colCustomer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colCustomer.DataPropertyName = "CustomerName";
        this.colCustomer.HeaderText = "Khách hàng / Đối tác";
        this.colCustomer.Name = "colCustomer";
        this.colCustomer.ReadOnly = true;

        // 
        // colTotal
        // 
        this.colTotal.DataPropertyName = "Total";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "N0";
        this.colTotal.DefaultCellStyle = dataGridViewCellStyle1;
        this.colTotal.HeaderText = "Thành tiền (VNĐ)";
        this.colTotal.Name = "colTotal";
        this.colTotal.ReadOnly = true;
        this.colTotal.Width = 140;

        // 
        // grpDonut
        // 
        this.grpDonut.BackColor = System.Drawing.Color.White;
        this.grpDonut.Controls.Add(this.pnlDonutLegend);
        this.grpDonut.Controls.Add(this.donutChart);
        this.grpDonut.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpDonut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpDonut.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
        this.grpDonut.Location = new System.Drawing.Point(686, 0);
        this.grpDonut.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.grpDonut.Name = "grpDonut";
        this.grpDonut.Padding = new System.Windows.Forms.Padding(12);
        this.grpDonut.Size = new System.Drawing.Size(314, 404);
        this.grpDonut.TabIndex = 1;
        this.grpDonut.TabStop = false;
        this.grpDonut.Text = "Tỷ lệ Xuất / Nhập";

        // 
        // donutChart
        // 
        this.donutChart.Dock = System.Windows.Forms.DockStyle.Top;
        this.donutChart.Location = new System.Drawing.Point(12, 30);
        this.donutChart.Name = "donutChart";
        this.donutChart.Size = new System.Drawing.Size(290, 220);
        this.donutChart.TabIndex = 0;

        // 
        // pnlDonutLegend
        // 
        this.pnlDonutLegend.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlDonutLegend.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.pnlDonutLegend.Location = new System.Drawing.Point(12, 250);
        this.pnlDonutLegend.Name = "pnlDonutLegend";
        this.pnlDonutLegend.Padding = new System.Windows.Forms.Padding(4, 12, 4, 4);
        this.pnlDonutLegend.Size = new System.Drawing.Size(290, 142);
        this.pnlDonutLegend.TabIndex = 1;
        this.pnlDonutLegend.WrapContents = false;

        // 
        // DashboardPage
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
        this.Controls.Add(this.pnlMiddle);
        this.Controls.Add(this.tlpStats);
        this.Controls.Add(this.pnlHeader);
        this.Name = "DashboardPage";
        this.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
        this.Size = new System.Drawing.Size(1048, 650);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.tlpStats.ResumeLayout(false);
        this.pnlMiddle.ResumeLayout(false);
        this.tlpMiddleSplit.ResumeLayout(false);
        this.pnlLeft.ResumeLayout(false);
        this.grpRecent.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvRecentInvoices)).EndInit();
        this.grpDonut.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubTitle;
    private System.Windows.Forms.TableLayoutPanel tlpStats;
    private BanGachApp.UI.StatCard cardRevenue;
    private BanGachApp.UI.StatCard cardInvoices;
    private BanGachApp.UI.StatCard cardProducts;
    private BanGachApp.UI.StatCard cardCustomers;
    private System.Windows.Forms.Panel pnlMiddle;
    private System.Windows.Forms.TableLayoutPanel tlpMiddleSplit;
    private System.Windows.Forms.Panel pnlLeft;
    private BanGachApp.UI.MiniLineChart miniChart;
    private System.Windows.Forms.GroupBox grpRecent;
    private System.Windows.Forms.DataGridView dgvRecentInvoices;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.GroupBox grpDonut;
    private BanGachApp.UI.DonutChart donutChart;
    private System.Windows.Forms.FlowLayoutPanel pnlDonutLegend;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
}