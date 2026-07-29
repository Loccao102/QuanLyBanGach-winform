using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BanGachApp.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(50)]
    public string Username { get; set; } = "";
    
    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = "";
    
    public UserRole Role { get; set; } 
}

public class Customer
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(200)]
    public string CompanyName { get; set; } = "";
    
    [MaxLength(50)]
    public string TaxCode { get; set; } = "";
    
    [MaxLength(500)]
    public string Address { get; set; } = "";
    
    [MaxLength(100)]
    public string ContactPerson { get; set; } = "";
    
    [MaxLength(20)]
    public string Phone { get; set; } = "";
}

public class Product
{
    [Key]
    [MaxLength(50)]
    public string Code { get; set; } = "";
    
    [Required, MaxLength(200)]
    public string Name { get; set; } = "";
    
    [MaxLength(100)]
    public string Category { get; set; } = "";
    public int? CategoryId { get; set; }
    [ForeignKey(nameof(CategoryId))]
    public Category? CategoryRef { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
}

public class Invoice
{
    [Key]
    [MaxLength(50)]
    public string Code { get; set; } = "";

    public DateTime Date { get; set; }

    public InvoiceType Type { get; set; } = InvoiceType.XuatHang;   

    public int? CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }

    [MaxLength(200)]
    public string CustomerName { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.DaThanhToan;  

    public List<InvoiceItem> Items { get; set; } = new();
}

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";
}
public class InvoiceItem
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceCode { get; set; } = "";
    [ForeignKey(nameof(InvoiceCode))]
    public Invoice? Invoice { get; set; }

    [MaxLength(50)]
    public string ProductCode { get; set; } = "";
    [ForeignKey(nameof(ProductCode))]
    public Product? Product { get; set; }

    [MaxLength(200)]
    public string ProductName { get; set; } = "";

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int StockBefore { get; set; }
    public int StockAfter { get; set; }

    [NotMapped]
    public decimal Total => Quantity * Price;
}
public enum InvoiceType
{
    XuatHang = 0, // Xuất hàng - bán ra
    NhapHang = 1  // Nhập hàng - mua vào
}

public enum InvoiceStatus
{
    DaThanhToan = 0,
    DangXuLy = 1,
    DaHuy = 2
}
public enum UserRole
{
    Employee = 0,
    Admin = 1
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
        _ => "Đã thanh toán",
    };
}
