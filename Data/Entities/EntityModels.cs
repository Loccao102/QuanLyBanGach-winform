using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BanGachApp.Models.Invoices;
using BanGachApp.Models.Users;

namespace BanGachApp.Data.Entities;

public class UserEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required, MaxLength(50)]
    public string Username { get; set; } = "";
    
    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = "";
    
    public UserRole Role { get; set; } 
}

public class CustomerEntity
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

public class ProductEntity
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
    public CategoryEntity? CategoryRef { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
}

public class InvoiceEntity
{
    [Key]
    [MaxLength(50)]
    public string Code { get; set; } = "";

    public DateTime Date { get; set; }

    public InvoiceType Type { get; set; } = InvoiceType.XuatHang;   

    public int? CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public CustomerEntity? Customer { get; set; }

    [MaxLength(200)]
    public string CustomerName { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.DaThanhToan;  

    public List<InvoiceItemEntity> Items { get; set; } = new();
    public List<ReceivablePaymentEntity> Payments { get; set; } = new();
}

public class CategoryEntity
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";
}

public class InvoiceItemEntity
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceCode { get; set; } = "";
    [ForeignKey(nameof(InvoiceCode))]
    public InvoiceEntity? Invoice { get; set; }

    [MaxLength(50)]
    public string ProductCode { get; set; } = "";
    [ForeignKey(nameof(ProductCode))]
    public ProductEntity? Product { get; set; }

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
