using BanGachApp.DAL;
using BanGachApp.Interfaces;
using BanGachApp.Models.Invoices;
using BanGachApp.Models.Users;
using BanGachApp.UI;

namespace BanGachApp.Pages;

public class ReceivablesPage : UserControl, IAuthorizable
{
    private readonly ReceivableDal _dal = new();
    private readonly TextBox _search = new() { PlaceholderText = "Tìm mã hóa đơn / khách hàng...", Width = 300 };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
    private readonly Label _summary = new() { AutoSize = true, Font = Theme.Font(11, FontStyle.Bold), ForeColor = Theme.TextPrimary };
    private readonly Button _collect = new() { Text = "Ghi nhận thu tiền", Width = 160, Height = 34, BackColor = Theme.Primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Button _history = new() { Text = "Lịch sử thu", Width = 130, Height = 34 };
    private readonly Button _refresh = new() { Text = "Làm mới", Width = 100, Height = 34 };

    public ReceivablesPage()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24, 16, 24, 24);
        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.White, Padding = new Padding(14) };
        var title = new Label { Text = "QUẢN LÝ CÔNG NỢ KHÁCH HÀNG", AutoSize = true, Font = Theme.Font(12, FontStyle.Bold), ForeColor = Theme.TextPrimary, Location = new Point(14, 12) };
        _search.Location = new Point(14, 52);
        _summary.Location = new Point(330, 56);
        _collect.Location = new Point(650, 48);
        _history.Location = new Point(820, 48);
        _refresh.Location = new Point(960, 48);
        header.Controls.AddRange(new Control[] { title, _search, _summary, _collect, _history, _refresh });

        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceCode", HeaderText = "Mã hóa đơn", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceDateText", HeaderText = "Ngày lập", Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "Khách hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "InvoiceTotal", HeaderText = "Tổng hóa đơn", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaidTotal", HeaderText = "Đã thu", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Outstanding", HeaderText = "Còn nợ", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, ForeColor = Theme.Danger } });
        GridStyle.Apply(_grid);

        var main = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        main.Controls.Add(_grid);
        Controls.Add(main);
        Controls.Add(header);

        _search.TextChanged += (_, _) => LoadData();
        _refresh.Click += (_, _) => LoadData();
        _collect.Click += (_, _) => CollectPayment();
        _history.Click += (_, _) => ShowHistory();
        LoadData();
    }

    public bool IsAuthorized(UserRole role) => true;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) LoadData();
    }

    private ReceivableDto? Selected => _grid.CurrentRow?.DataBoundItem as ReceivableDto;

    private void LoadData()
    {
        var rows = _dal.GetOpenReceivables(_search.Text).Select(r => new
        {
            r.InvoiceCode,
            InvoiceDateText = r.InvoiceDate.ToString("dd/MM/yyyy HH:mm"),
            r.CustomerName,
            r.InvoiceTotal,
            r.PaidTotal,
            r.Outstanding
        }).ToList();
        _grid.DataSource = rows;
        _summary.Text = $"Tổng công nợ: {rows.Sum(r => r.Outstanding):N0} VNĐ";
    }

    private void CollectPayment()
    {
        var selected = Selected;
        if (selected == null) { MessageBox.Show(this, "Chọn hóa đơn cần thu tiền."); return; }
        var code = selected.InvoiceCode;
        var current = _dal.GetPaymentHistory(code).FirstOrDefault();
        if (current == null) return;

        using var dialog = new Form { Text = $"Thu tiền - {code}", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, ClientSize = new Size(420, 250), MaximizeBox = false, MinimizeBox = false };
        var amountLabel = new Label { Text = $"Còn nợ: {current.Outstanding:N0} VNĐ", Location = new Point(18, 18), AutoSize = true, Font = Theme.Font(10, FontStyle.Bold) };
        var amount = new NumericUpDown { Location = new Point(18, 52), Width = 370, Maximum = 1000000000000m, DecimalPlaces = 0, ThousandsSeparator = true, Minimum = 1, Value = current.Outstanding > 0 ? Math.Min(current.Outstanding, 1000000000000m) : 1 };
        var method = new ComboBox { Location = new Point(18, 92), Width = 370, DropDownStyle = ComboBoxStyle.DropDownList };
        method.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Khác" });
        method.SelectedIndex = 0;
        var note = new TextBox { Location = new Point(18, 132), Width = 370, PlaceholderText = "Ghi chú (không bắt buộc)" };
        var save = new Button { Text = "Xác nhận thu", Location = new Point(250, 180), Width = 138, Height = 34, DialogResult = DialogResult.OK };
        dialog.Controls.AddRange(new Control[] { amountLabel, amount, method, note, save });
        dialog.AcceptButton = save;
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var result = _dal.RecordPayment(code, amount.Value, method.Text, note.Text);
        MessageBox.Show(this, result.Message, result.Success ? "Thành công" : "Không thể ghi nhận", MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        LoadData();
    }

    private void ShowHistory()
    {
        var selected = Selected;
        if (selected == null) { MessageBox.Show(this, "Chọn hóa đơn cần xem lịch sử."); return; }
        var history = _dal.GetPaymentHistory(selected.InvoiceCode).FirstOrDefault();
        if (history == null) return;

        var text = history.Payments.Count == 0
            ? "Chưa có khoản thu nào được ghi nhận."
            : string.Join(Environment.NewLine, history.Payments.Select(p => $"{p.PaidAt:dd/MM/yyyy HH:mm} | {p.Amount:N0} VNĐ | {p.PaymentMethod} | {p.Note}"));
        MessageBox.Show(this, text, $"Lịch sử thu tiền: {selected.InvoiceCode}", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}