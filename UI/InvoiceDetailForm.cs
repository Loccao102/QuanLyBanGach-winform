using BanGachApp.Models.Invoices;

namespace BanGachApp.UI;

public partial class InvoiceDetailForm : Form
{
    public InvoiceDetailForm(InvoiceDto invoice)
    {
        Text = $"Chi tiết hóa đơn {invoice.Code}";
        Size = new Size(720, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = Theme.Font(10f);
        BackColor = Theme.Background;

        var pnlInfo = new Panel { Dock = DockStyle.Top, Height = 150, BackColor = Color.White, Padding = new Padding(20) };

        var isXuat = invoice.Type == InvoiceType.XuatHang;
        var typeColor = isXuat ? Theme.Primary : Color.FromArgb(52, 120, 180);

        var lblCode = new Label
        {
            Text = invoice.Code,
            Font = new Font(Theme.Font(16f), FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 24, 27),
            AutoSize = true,
            Location = new Point(20, 16)
        };

        var lblType = new Label
        {
            Text = invoice.Type.ToDisplayString(),
            Font = new Font(Theme.Font(9f), FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = typeColor,
            AutoSize = true,
            Padding = new Padding(10, 4, 10, 4),
            Location = new Point(20, 48)
        };

        var lblStatus = new Label
        {
            Text = invoice.Status.ToDisplayString(),
            Font = Theme.Font(9f),
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Location = new Point(150, 52)
        };

        var lblDate = new Label
        {
            Text = $"Ngày lập: {invoice.Date:dd/MM/yyyy HH:mm}",
            Font = Theme.Font(9.5f),
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Location = new Point(20, 82)
        };

        var lblCustomer = new Label
        {
            Text = $"Khách hàng / Đối tác: {invoice.CustomerName}",
            Font = Theme.Font(9.5f),
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Location = new Point(20, 104)
        };

        pnlInfo.Controls.Add(lblCode);
        pnlInfo.Controls.Add(lblType);
        pnlInfo.Controls.Add(lblStatus);
        pnlInfo.Controls.Add(lblDate);
        pnlInfo.Controls.Add(lblCustomer);

        var dgvItems = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeight = 34,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        GridStyle.Apply(dgvItems);

        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Sản phẩm",
            DataPropertyName = "ProductName",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Số lượng",
            DataPropertyName = "Quantity",
            Width = 90,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Đơn giá",
            DataPropertyName = "Price",
            Width = 120,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Thành tiền",
            DataPropertyName = "Total",
            Width = 130,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Tồn kho (trước → sau)",
            DataPropertyName = "StockChangeText",
            Width = 150,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        var itemsView = invoice.Items.Select(i => new
        {
            i.ProductName,
            i.Quantity,
            i.Price,
            i.Total,
            StockChangeText = $"{i.StockBefore} → {i.StockAfter}"
        }).ToList();

        dgvItems.DataSource = itemsView;

        var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(20, 12, 20, 12) };
        var lblTotal = new Label
        {
            Text = $"Tổng cộng: {invoice.Total:#,0} đ",
            Font = new Font(Theme.Font(12f), FontStyle.Bold),
            ForeColor = typeColor,
            AutoSize = true,
            Location = new Point(20, 16)
        };
        var btnClose = new Button
        {
            Text = "Đóng",
            Width = 100,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.Primary,
            ForeColor = Color.White,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(pnlBottom.Width - 120, 12)
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => Close();

        pnlBottom.Controls.Add(lblTotal);
        pnlBottom.Controls.Add(btnClose);

        Controls.Add(dgvItems);
        Controls.Add(pnlBottom);
        Controls.Add(pnlInfo);

        AcceptButton = btnClose;
        CancelButton = btnClose;
    }
}
