using BanGachApp.Interfaces;
using BanGachApp.Models.Invoices;
using BanGachApp.Models.Users;
using BanGachApp.Pages;
using BanGachApp.UI;

namespace BanGachApp;

public class MainForm : Form
{
    private readonly Panel _contentHost = new() { Dock = DockStyle.Fill };
    private readonly Label _pageTitle = new();
    private readonly List<SidebarButton> _navButtons = new();
    private readonly Dictionary<string, UserControl> _pages = new();

    public MainForm()
    {
        Text = "Phần mềm quản lý bán gạch xây dựng";
        Size = new Size(1360, 820);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Background;
        Font = Theme.Font(9.5f);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        RegisterPages();
        root.Controls.Add(BuildSidebar(), 0, 0);

        var rightSide = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        rightSide.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        rightSide.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        rightSide.Controls.Add(BuildHeader(), 0, 0);
        rightSide.Controls.Add(_contentHost, 0, 1);
        root.Controls.Add(rightSide, 1, 0);

        ShowPage("dashboard");
    }

    private Control BuildSidebar()
    {
        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Theme.SidebarBackground };

        var logoPanel = new Panel { Dock = DockStyle.Top, Height = 80 };
        logoPanel.Controls.Add(new Label
        {
            Text = "YẾN NHI",
            Font = Theme.Font(15f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(20, 22),
        });
        logoPanel.Controls.Add(new Label
        {
            Text = "BUILDING MATERIALS",
            Font = Theme.Font(7.5f),
            ForeColor = Theme.SidebarText,
            AutoSize = true,
            Location = new Point(21, 50),
        });

        var nav = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Padding = new Padding(0, 8, 0, 0),
        };

        AddNavButton(nav, "dashboard", "Trang chủ");
        AddNavButton(nav, "products",  "Sản phẩm");
        AddNavButton(nav, "categories", "Danh mục");   
        AddNavButton(nav, "customers", "Khách hàng");
        AddNavButton(nav, "users",     "Quản lý tài khoản");
        AddNavButton(nav, "sell",      "Lập hóa đơn");
        AddNavButton(nav, "invoices",  "Danh sách hóa đơn");
        AddNavButton(nav, "receivables", "Quản lý công nợ");

        var spacer = new Panel { Dock = DockStyle.Fill };

        var logoutBtn = new SidebarButton { Text = "Đăng xuất", Width = 240, Dock = DockStyle.Bottom };
        logoutBtn.Click += (s, e) =>
        {
            if (MessageBox.Show(this, "Bạn có chắc muốn đăng xuất?", "Đăng xuất",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.CurrentUser = null;
                Close();
            }
        };

        sidebar.Controls.Add(spacer);
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(logoPanel);
        sidebar.Controls.Add(logoutBtn);
        return sidebar;
    }

    private void AddNavButton(FlowLayoutPanel nav, string key, string text)
    {
        var role = Session.CurrentUser?.Role ?? UserRole.Employee;
        var page = _pages[key];
        if (page is IAuthorizable a && !a.IsAuthorized(role)) return;

        var btn = new SidebarButton { Text = text, Width = 240 };
        btn.Click += (s, e) => ShowPage(key);
        nav.Controls.Add(btn);
        _navButtons.Add(btn);
        btn.Tag = key;
    }

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Theme.CardBackground };
        header.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.Border });

        _pageTitle.Text = "Trang chủ";
        _pageTitle.Font = Theme.Font(13f, FontStyle.Bold);
        _pageTitle.ForeColor = Theme.TextPrimary;
        _pageTitle.AutoSize = true;
        _pageTitle.Location = new Point(24, 18);

        var userInfo = new Label
        {
            Text = $"{Session.CurrentUser?.Username ?? "Guest"}  •  {(Session.CurrentUser?.Role == UserRole.Admin ? "Admin" : "Employee")}",
            Font = Theme.Font(9.5f),
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Anchor = AnchorStyles.Right | AnchorStyles.Top,
        };
        header.Resize += (s, e) => userInfo.Location = new Point(header.Width - userInfo.Width - 24, 22);
        userInfo.Location = new Point(header.Width - 200, 22);

        header.Controls.Add(_pageTitle);
        header.Controls.Add(userInfo);
        return header;
    }

    private readonly Dictionary<string, string> _titles = new()
    {
        ["dashboard"] = "Trang chủ",
        ["products"] = "Quản lý sản phẩm",
        ["categories"] = "Quản lý danh mục",  
        ["customers"] = "Quản lý khách hàng",
        ["users"] = "Quản lý tài khoản",
        ["sell"] = "Lập hóa đơn",
        ["invoices"] = "Danh sách hóa đơn",
        ["receivables"] = "Quản lý công nợ khách hàng",
    };

    private void RegisterPages()
    {
        _pages["dashboard"] = new DashboardPage { Dock = DockStyle.Fill, Visible = false };
        _pages["products"] = new ProductsPage { Dock = DockStyle.Fill, Visible = false };
        _pages["categories"] = new CategoriesPage { Dock = DockStyle.Fill, Visible = false }; 
        _pages["customers"] = new CustomersPage { Dock = DockStyle.Fill, Visible = false };
        _pages["users"] = new UsersPage { Dock = DockStyle.Fill, Visible = false };
        _pages["sell"] = new InvoicePage { Dock = DockStyle.Fill, Visible = false };
        _pages["invoices"] = new InvoiceListPage(this) { Dock = DockStyle.Fill, Visible = false };
        _pages["receivables"] = new ReceivablesPage { Dock = DockStyle.Fill, Visible = false };
        foreach (var page in _pages.Values) _contentHost.Controls.Add(page);
    }

    private void ShowPage(string key)
    {
        foreach (var kv in _pages) kv.Value.Visible = kv.Key == key;
        foreach (var btn in _navButtons)
        {
            btn.Selected = (string)btn.Tag! == key;
            btn.UpdateColors();
        }
        _pageTitle.Text = _titles.GetValueOrDefault(key, "");
    }

    public void SwitchToSellPage(InvoiceType type = InvoiceType.XuatHang)
    {
        if (_pages["sell"] is InvoicePage invoicePage)
            invoicePage.SetInvoiceType(type);
        ShowPage("sell");
        _pageTitle.Text = type == InvoiceType.NhapHang ? "Nhập hàng" : "Lập hóa đơn xuất";
    }
}
