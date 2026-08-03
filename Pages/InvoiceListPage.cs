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

        dgvInvoices.CellPainting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colStatus?.Index) return;
            e.PaintBackground(e.CellBounds, true);
            StatusBadge.Draw(e.Graphics!, e.CellBounds, e.Value, dgvInvoices.DefaultCellStyle.Font!);
            e.Handled = true;
        };

        dgvInvoices.CellContentClick += DgvInvoices_CellContentClick;
        dgvInvoices.CellDoubleClick += DgvInvoices_CellDoubleClick;
    }

    private void DgvInvoices_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colView.Index) return;
        OpenInvoiceDetail(e.RowIndex);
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
        btnExportExcel.Visible = Session.CurrentUser?.Role == UserRole.Admin;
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