using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public class CategoryOption
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
public partial class InvoicePage : UserControl, IAuthorizable
{
    private readonly List<InvoiceItem> _items = new();
    private List<Customer> _customers = new();
    private List<Category> _categories = new();
    private List<Product> _allProducts = new();
    private InvoiceType _invoiceType = InvoiceType.XuatHang;

    private const int AllCategoriesId = -1;

    public InvoicePage()
    {
        InitializeComponent();
        GridStyle.Apply(dgvItems);

        // Wiring
        cmbCategory.SelectedIndexChanged += (s, e) => FilterProductsByCategory();
        btnAddItem.Click += (s, e) => AddItem();
        btnClear.Click += (s, e) => { _items.Clear(); RefreshGrid(); };
        btnSave.Click += (s, e) => SaveInvoice();
    }

    public void SetInvoiceType(InvoiceType type)
    {
        _invoiceType = type;
        lblTypeTitle.Text = type == InvoiceType.NhapHang
            ? "NHẬP HÀNG (Mua vào)"
            : "XUẤT HÀNG (Bán ra)";
        lblTypeTitle.ForeColor = type == InvoiceType.NhapHang ? Color.FromArgb(52, 120, 180) : Theme.Primary;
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
        _categories = db.Categories.ToList();
        _allProducts = _invoiceType == InvoiceType.XuatHang
            ? db.Products.Where(p => p.Stock > 0).ToList()
            : db.Products.ToList();

        cmbCustomer.DataSource = null;
        cmbCustomer.DataSource = _customers;
        cmbCustomer.DisplayMember = "CompanyName";
        cmbCustomer.ValueMember = "Id";

        // Danh mục: thêm mục "Tất cả" lên đầu
        var categoryOptions = new List<CategoryOption> { new() { Id = AllCategoriesId, Name = "-- Tất cả danh mục --" } };
        categoryOptions.AddRange(_categories.Select(c => new CategoryOption { Id = c.Id, Name = c.Name }));

        cmbCategory.DataSource = null;
        cmbCategory.DataSource = categoryOptions;
        cmbCategory.DisplayMember = "Name";
        cmbCategory.ValueMember = "Id";
        cmbCategory.SelectedIndex = 0; // mặc định "Tất cả" -> tự trigger FilterProductsByCategory
    }

    private void FilterProductsByCategory()
    {
        if (cmbCategory.SelectedValue is not int selectedCategoryId) return;

        var filtered = selectedCategoryId == AllCategoriesId
            ? _allProducts
            : _allProducts.Where(p => p.CategoryId == selectedCategoryId).ToList();

        cmbProduct.DataSource = null;
        cmbProduct.DataSource = filtered;
        cmbProduct.DisplayMember = "Name";
        cmbProduct.ValueMember = "Code";
    }

    private void AddItem()
    {
        if (cmbProduct.SelectedItem is not Product product) return;
        var qty = (int)numQty.Value;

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
        dgvItems.Rows.Clear();
        foreach (var i in _items)
            dgvItems.Rows.Add(i.ProductName, i.Quantity, $"{i.Price:#,0}", $"{i.Total:#,0}");
        lblTotal.Text = $"Tổng tiền: {_items.Sum(i => i.Total):#,0} VNĐ";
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

        var customer = cmbCustomer.SelectedItem as Customer;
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
        return true;
    }
}