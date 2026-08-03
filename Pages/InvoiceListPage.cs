using BanGachApp.Data;
using BanGachApp.Interfaces;
using BanGachApp.Models;
using BanGachApp.Services;
using BanGachApp.UI;
using Microsoft.EntityFrameworkCore;

namespace BanGachApp.Pages;

public partial class InvoiceListPage : UserControl, IAuthorizable
{
    private readonly MainForm _mainForm;
    private InvoiceType _currentType = InvoiceType.XuatHang;

    public InvoiceListPage(MainForm mainForm)
    {
        _mainForm = mainForm;
        InitializeComponent();
        GridStyle.Apply(dgvInvoices);

        // Wiring
        txtSearch.TextChanged += (s, e) => LoadData();

        btnTabExport.Click += (s, e) =>
        {
            _currentType = InvoiceType.XuatHang;
            SetTabStyle(btnTabExport, btnTabImport);
            LoadData();
        };

        btnTabImport.Click += (s, e) =>
        {
            _currentType = InvoiceType.NhapHang;
            SetTabStyle(btnTabImport, btnTabExport);
            LoadData();
        };

        btnNewInvoice.Click += (s, e) => _mainForm.SwitchToSellPage(InvoiceType.XuatHang);
        btnNewImport.Click += (s, e) => _mainForm.SwitchToSellPage(InvoiceType.NhapHang);
        btnExportExcel.Click += BtnExport_Click;

        dgvInvoices.CellPainting += DgvInvoices_CellPainting;
        dgvInvoices.CellFormatting += DgvInvoices_CellFormatting;
        dgvInvoices.CellContentClick += DgvInvoices_CellContentClick;
        dgvInvoices.CellDoubleClick += DgvInvoices_CellDoubleClick;
    }

    private void DgvInvoices_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colStatus?.Index) return;
        e.PaintBackground(e.CellBounds, true);
        StatusBadge.Draw(e.Graphics!, e.CellBounds, e.Value, dgvInvoices.DefaultCellStyle.Font!);
        e.Handled = true;
    }

    private void DgvInvoices_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvInvoices.Rows[e.RowIndex];
        if (row.DataBoundItem == null) return;

        var statusProp = row.DataBoundItem.GetType().GetProperty("Status");
        if (statusProp?.GetValue(row.DataBoundItem) is not InvoiceStatus status) return;

        // Hóa đơn đã hủy: làm mờ cả dòng và đổi text nút Hủy
        if (status == InvoiceStatus.DaHuy)
        {
            var colName = dgvInvoices.Columns[e.ColumnIndex].Name;
            if (colName == "colCancel")
            {
                e.Value = "Đã hủy";
                e.FormattingApplied = true;
            }
            else if (colName != "colStatus" && colName != "colView")
            {
                e.CellStyle.ForeColor = Color.FromArgb(180, 180, 180);
            }
        }
    }

    private void DgvInvoices_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (e.ColumnIndex == colView.Index)
        {
            OpenInvoiceDetail(e.RowIndex);
        }
        else if (e.ColumnIndex == colCancel.Index)
        {
            CancelInvoice(e.RowIndex);
        }
    }

    private void DgvInvoices_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        OpenInvoiceDetail(e.RowIndex);
    }

    private void OpenInvoiceDetail(int rowIndex)
    {
        var code = dgvInvoices.Rows[rowIndex].Cells[colCode.Index].Value?.ToString();
        if (string.IsNullOrEmpty(code)) return;

        using var db = new AppDbContext();
        var invoice = db.Invoices
            .Include(i => i.Items)
            .FirstOrDefault(i => i.Code == code);

        if (invoice == null)
        {
            MessageBox.Show(this, "Không tìm thấy hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var detailForm = new InvoiceDetailForm(invoice);
        detailForm.ShowDialog(this);
    }

    private void CancelInvoice(int rowIndex)
    {
        if (Session.CurrentUser?.Role != UserRole.Admin)
        {
            MessageBox.Show(this, "Chỉ quản trị viên (Admin) mới có quyền hủy hóa đơn.",
                "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var code = dgvInvoices.Rows[rowIndex].Cells[colCode.Index].Value?.ToString();
        if (string.IsNullOrEmpty(code)) return;

        using var db = new AppDbContext();
        var invoice = db.Invoices.Include(i => i.Items).FirstOrDefault(i => i.Code == code);

        if (invoice == null)
        {
            MessageBox.Show(this, "Không tìm thấy hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (invoice.Status == InvoiceStatus.DaHuy)
        {
            MessageBox.Show(this, "Hóa đơn này đã bị hủy trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var typeText = invoice.Type == InvoiceType.XuatHang ? "xuất" : "nhập";
        var confirm = MessageBox.Show(this,
            $"Hủy hóa đơn {invoice.Code} sẽ hoàn lại tồn kho cho các sản phẩm đã {typeText}.\n\nBạn có chắc chắn muốn hủy?",
            "Xác nhận hủy hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        foreach (var item in invoice.Items)
        {
            var product = db.Products.Find(item.ProductCode);
            if (product == null) continue;

            // Hoàn tồn kho ngược lại: hóa đơn Xuất -> trả hàng về kho, hóa đơn Nhập -> trừ ra khỏi kho
            product.Stock += invoice.Type == InvoiceType.XuatHang ? item.Quantity : -item.Quantity;
        }

        invoice.Status = InvoiceStatus.DaHuy;
        db.SaveChanges();

        MessageBox.Show(this, $"Đã hủy hóa đơn {invoice.Code} và hoàn tồn kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadData();
    }

    private static void SetTabStyle(Button active, Button inactive)
    {
        active.BackColor = Theme.Primary;
        active.ForeColor = Color.White;
        active.FlatAppearance.BorderSize = 0;

        inactive.BackColor = Color.White;
        inactive.ForeColor = Theme.TextSecondary;
        inactive.FlatAppearance.BorderSize = 1;
    }

    public bool IsAuthorized(UserRole role)
    {
        return true;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible) return;

        var isAdmin = Session.CurrentUser?.Role == UserRole.Admin;
        btnExportExcel.Visible = isAdmin;
        colCancel.Visible = isAdmin;

        LoadData();
    }

    private void LoadData()
    {
        var q = txtSearch.Text.Trim().ToLower();
        using var db = new AppDbContext();
        var invoices = db.Invoices
            .Where(i => i.Type == _currentType)
            .OrderByDescending(i => i.Date)
            .ToList();

        if (q.Length > 0)
        {
            invoices = invoices.Where(i => i.Code.ToLower().Contains(q) || i.CustomerName.ToLower().Contains(q)).ToList();
        }

        var viewList = invoices.Select(i => new
        {
            i.Code,
            DateStr = i.Date.ToString("dd/MM/yyyy HH:mm"),
            i.CustomerName,
            i.Total,
            i.Status
        }).ToList();

        dgvInvoices.DataSource = viewList;
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = $"HoaDon_{_currentType}.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        ExcelExportService.ExportDataGridView(dgvInvoices, sfd.FileName);
        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}