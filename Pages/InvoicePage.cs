using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

/// <summary>
/// Trang lập hóa đơn - hỗ trợ cả Xuất hàng (bán ra) và Nhập hàng (mua vào).
/// Layout: TableLayoutPanel 2 rows (info picker + items grid).
/// </summary>
public class InvoicePage : UserControl, IAuthorizable
{
    private readonly ComboBox _customerBox = new();
    private readonly ComboBox _productBox = new();
    private readonly NumericUpDown _qty = new();
    private readonly DataGridView _itemsGrid = new();
    private readonly Label _totalLabel = new();
    private readonly Label _typeLabel = new();
    private readonly List<InvoiceItem> _items = new();
    private List<Customer> _customers = new();
    private List<Product> _products = new();
    private InvoiceType _invoiceType = InvoiceType.XuatHang; 
    public InvoicePage()
    {
        Dock = DockStyle.Fill;
        BackColor = Theme.Background;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(24, 16, 24, 24),
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildPickerCard(), 0, 0);
        root.Controls.Add(BuildItemsCard(), 0, 1);
        Controls.Add(root);
    }

    /// <summary>MainForm calls this when switching to this page with a type.</summary>
    public void SetInvoiceType(InvoiceType type)
    {
        _invoiceType = type;
        _typeLabel.Text = type == InvoiceType.NhapHang
            ? "NHẬP HÀNG (Mua vào)"
            : "XUẤT HÀNG (Bán ra)";
        _typeLabel.ForeColor = type == InvoiceType.NhapHang ? Color.FromArgb(52, 120, 180) : Theme.Primary;
        _items.Clear();
        RefreshGrid();
        LoadData();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadData();
    }

    private void LoadData()
    {
        using var db = new AppDbContext();
        _customers = db.Customers.ToList();
        _products = _invoiceType == InvoiceType.XuatHang
            ? db.Products.Where(p => p.Stock > 0).ToList()
            : db.Products.ToList(); 

        _customerBox.DataSource = null;
        _customerBox.DataSource = _customers;
        _customerBox.DisplayMember = "CompanyName";
        _customerBox.ValueMember = "Id";

        _productBox.DataSource = null;
        _productBox.DataSource = _products;
        _productBox.DisplayMember = "Name";
        _productBox.ValueMember = "Code";
    }

    private Control BuildPickerCard()
    {
        var card = new RoundedPanel { Dock = DockStyle.Fill };

        _typeLabel.Text = "XUẤT HÀNG (Bán ra)";
        _typeLabel.Font = Theme.Font(11f, FontStyle.Bold);
        _typeLabel.ForeColor = Theme.Primary;
        _typeLabel.AutoSize = true;
        _typeLabel.Dock = DockStyle.Top;
        _typeLabel.Padding = new Padding(12, 8, 0, 4);

        var row = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(8, 0, 8, 0),
        };

        _customerBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _customerBox.Width = 220;
        _customerBox.Font = Theme.Font(10f);

        _productBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _productBox.Width = 280;
        _productBox.Font = Theme.Font(10f);

        _qty.Minimum = 1; _qty.Maximum = 9999; _qty.Value = 1;
        _qty.Width = 80; _qty.Font = Theme.Font(10f);

        var addBtn = MakeBtn("＋ Thêm vào đơn", Theme.Primary, (s, e) => AddItem());
        addBtn.Width = 160; addBtn.Height = 34;

        row.Controls.Add(Labeled("Đối tác", _customerBox));
        row.Controls.Add(Labeled("Sản phẩm", _productBox));
        row.Controls.Add(Labeled("Số lượng", _qty));
        row.Controls.Add(Padded(addBtn, top: 18));

        card.Controls.Add(row);
        card.Controls.Add(_typeLabel);
        return card;
    }

    private static Panel Labeled(string label, Control input)
    {
        var wrap = new Panel { Width = input.Width + 16, Height = 60, Margin = new Padding(0, 0, 12, 0) };
        wrap.Controls.Add(new Label { Text = label, AutoSize = true, Font = Theme.Font(8.5f), ForeColor = Theme.TextSecondary, Location = new Point(0, 0) });
        input.Location = new Point(0, 20);
        wrap.Controls.Add(input);
        return wrap;
    }

    private static Panel Padded(Control c, int top = 0) { var p = new Panel { Width = c.Width + 4, Height = 60 }; c.Location = new Point(0, top); p.Controls.Add(c); return p; }

    private Control BuildItemsCard()
    {
        var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 12, 0, 0) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1, RowCount = 2,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

        GridStyle.Apply(_itemsGrid);
        _itemsGrid.Dock = DockStyle.Fill;
        _itemsGrid.AllowUserToAddRows = false;
        _itemsGrid.ReadOnly = true;

        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sản phẩm",  Name = "Product", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số lượng",  Name = "Qty",     Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá",   Name = "Price",   Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", Name = "Total",  Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(8, 4, 8, 4),
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));

        _totalLabel.Text = "Tổng tiền: 0 đ";
        _totalLabel.Font = Theme.Font(11f, FontStyle.Bold);
        _totalLabel.ForeColor = Theme.TextPrimary;
        _totalLabel.Dock = DockStyle.Fill;
        _totalLabel.TextAlign = ContentAlignment.MiddleRight;
        _totalLabel.Padding = new Padding(0, 0, 16, 0);

        var clearBtn = MakeBtn("Làm mới", Theme.Danger, (s, e) => { _items.Clear(); RefreshGrid(); });
        clearBtn.Dock = DockStyle.Fill;
        clearBtn.Margin = new Padding(0, 0, 8, 0);

        var saveBtn = MakeBtn("Lưu hóa đơn", Theme.Green, (s, e) => SaveInvoice());
        saveBtn.Dock = DockStyle.Fill;

        footer.Controls.Add(_totalLabel, 0, 0);
        footer.Controls.Add(clearBtn, 1, 0);
        footer.Controls.Add(saveBtn, 2, 0);

        layout.Controls.Add(_itemsGrid, 0, 0);
        layout.Controls.Add(footer, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static Button MakeBtn(string text, Color bg, EventHandler handler)
    {
        var btn = new Button
        {
            Text = text, FlatStyle = FlatStyle.Flat, BackColor = bg,
            ForeColor = Color.White, Font = Theme.Font(9.5f, FontStyle.Bold), Cursor = Cursors.Hand,
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += handler;
        return btn;
    }

    private void AddItem()
    {
        if (_productBox.SelectedItem is not Product product) return;
        var qty = (int)_qty.Value;

        var existing = _items.FirstOrDefault(i => i.ProductCode == product.Code);
        var newTotalQty = (existing?.Quantity ?? 0) + qty;

        if (_invoiceType == InvoiceType.XuatHang && newTotalQty > product.Stock)
        {
            MessageBox.Show(this,
                $"Không đủ tồn kho. Sản phẩm \"{product.Name}\" chỉ còn {product.Stock} trong khi đơn đang yêu cầu {newTotalQty}.",
                "Vượt quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (existing != null)
            existing.Quantity = newTotalQty;
        else
            _items.Add(new InvoiceItem { ProductCode = product.Code, ProductName = product.Name, Quantity = qty, Price = product.Price });

        RefreshGrid();
    }
    private void RefreshGrid()
    {
        _itemsGrid.Rows.Clear();
        foreach (var i in _items)
            _itemsGrid.Rows.Add(i.ProductName, i.Quantity, $"{i.Price:#,0}", $"{i.Total:#,0}");
        _totalLabel.Text = $"Tổng tiền: {_items.Sum(i => i.Total):#,0} đ";
    }

    private void SaveInvoice()
    {
        if (_items.Count == 0)
        {
            MessageBox.Show(this, "Vui lòng thêm ít nhất một sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var db = new AppDbContext();

        if (_invoiceType == InvoiceType.XuatHang)
        {
            foreach (var item in _items)
            {
                var product = db.Products.Find(item.ProductCode);
                var currentStock = product?.Stock ?? 0;
                if (item.Quantity > currentStock)
                {
                    MessageBox.Show(this,
                        $"Không đủ tồn kho. Sản phẩm \"{item.ProductName}\" chỉ còn {currentStock} nhưng đơn yêu cầu {item.Quantity}.",
                        "Vượt quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        var customer = _customerBox.SelectedItem as Customer;
        var prefix = _invoiceType == InvoiceType.NhapHang ? "NH" : "HD";

        var invoice = new Invoice
        {
            Code = $"{prefix}{DateTime.Now:yyMMddHHmmss}",
            Date = DateTime.Now,
            Type = _invoiceType,
            CustomerId = customer?.Id,
            CustomerName = customer?.CompanyName ?? "Khách lẻ",
            Total = _items.Sum(i => i.Total),
            Status = InvoiceStatus.DaThanhToan,
            Items = _items.Select(i => new InvoiceItem
            {
                ProductCode = i.ProductCode,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };

        foreach (var item in invoice.Items)
        {
            var product = db.Products.Find(item.ProductCode);
            if (product != null)
            {
                item.StockBefore = product.Stock;
                product.Stock = _invoiceType == InvoiceType.NhapHang
                    ? product.Stock + item.Quantity
                    : product.Stock - item.Quantity;
                item.StockAfter = product.Stock;
            }
        }

        db.Invoices.Add(invoice);
        db.SaveChanges();

        MessageBox.Show(this, $"Đã lưu hóa đơn {invoice.Code}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _items.Clear();
        RefreshGrid();
        LoadData(); 
    }

    public bool IsAuthorized(UserRole role)
    {
        return true; // Admin and Employee
    }
}
