namespace BanGachApp.Models.Invoices;

public enum InvoiceType
{
    XuatHang = 0, // Xuất hàng - bán ra
    NhapHang = 1  // Nhập hàng - mua vào
}

public enum InvoiceStatus
{
    DaThanhToan = 0,
    DangXuLy = 1,
    DaHuy = 2,
    DangNo = 3
}

public static class InvoiceEnumExtensions
{
    public static string ToDisplayString(this InvoiceType type) => type switch
    {
        InvoiceType.NhapHang => "Nhập hàng",
        _ => "Xuất hàng",
    };

    public static string ToDisplayString(this InvoiceStatus status) => status switch
    {
        InvoiceStatus.DangXuLy => "Đang xử lý",
        InvoiceStatus.DaHuy => "Đã hủy",
        InvoiceStatus.DangNo => "Còn công nợ",
        _ => "Đã thanh toán",
    };
}
