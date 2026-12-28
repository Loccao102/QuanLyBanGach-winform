using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Invoices;
using Microsoft.EntityFrameworkCore;

namespace BanGachApp.DAL;

public class InvoiceDal
{
    public List<InvoiceDto> GetByType(InvoiceType type, string search = "")
    {
        var q = search.Trim().ToLower();
        using var db = new AppDbContext();
        var invoices = db.Invoices
            .Include(i => i.Items)
            .Where(i => i.Type == type)
            .OrderByDescending(i => i.Date)
            .AsQueryable();

        if (!string.IsNullOrEmpty(q))
        {
            invoices = invoices.Where(i => i.Code.ToLower().Contains(q) || i.CustomerName.ToLower().Contains(q));
        }

        return invoices.AsEnumerable().Select(i => MapToDto(i)).ToList();
    }

    public List<InvoiceDto> Search(InvoiceType type, string search = "") => GetByType(type, search);

    public InvoiceDto? GetByCode(string code)
    {
        using var db = new AppDbContext();
        var invoice = db.Invoices
            .Include(i => i.Items)
            .FirstOrDefault(i => i.Code == code);

        return invoice == null ? null : MapToDto(invoice);
    }

    public (bool Success, string Message, InvoiceDto? Invoice) CreateInvoice(InvoiceDto dto)
    {
        return CreateInvoice(dto.Type, dto.CustomerId, dto.CustomerName, dto.Items, dto.Status);
    }

    public (bool Success, string Message, InvoiceDto? Invoice) CreateInvoice(InvoiceType type, int? customerId, string customerName, List<InvoiceItemDto> items, InvoiceStatus status = InvoiceStatus.DaThanhToan)
    {
        if (items == null || items.Count == 0)
        {
            return (false, "Vui lòng thêm ít nhất một sản phẩm.", null);
        }

        using var db = new AppDbContext();

        if (type == InvoiceType.XuatHang)
        {
            foreach (var item in items)
            {
                var product = db.Products.Find(item.ProductCode);
                var currentStock = product?.Stock ?? 0;
                if (item.Quantity > currentStock)
                {
                    return (false, $"Không đủ tồn kho. Sản phẩm \"{item.ProductName}\" chỉ còn {currentStock} nhưng đơn yêu cầu {item.Quantity}.", null);
                }
            }
        }

        var prefix = type == InvoiceType.NhapHang ? "NH" : "HD";
        var invoiceEntity = new InvoiceEntity
        {
            Code = $"{prefix}{DateTime.Now:yyMMddHHmmss}",
            Date = DateTime.Now,
            Type = type,
            CustomerId = customerId,
            CustomerName = string.IsNullOrWhiteSpace(customerName) ? "Khách lẻ" : customerName,
            Total = items.Sum(i => i.Total),
            Status = type == InvoiceType.XuatHang ? status : InvoiceStatus.DaThanhToan,
            Items = items.Select(i => new InvoiceItemEntity
            {
                ProductCode = i.ProductCode,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };

        foreach (var item in invoiceEntity.Items)
        {
            var product = db.Products.Find(item.ProductCode);
            if (product != null)
            {
                item.StockBefore = product.Stock;
                product.Stock = type == InvoiceType.NhapHang
                    ? product.Stock + item.Quantity
                    : product.Stock - item.Quantity;
                item.StockAfter = product.Stock;
            }
        }

        db.Invoices.Add(invoiceEntity);
        db.SaveChanges();

        return (true, $"Đã lưu hóa đơn {invoiceEntity.Code}.", MapToDto(invoiceEntity));
    }

    public (bool Success, string Message) CancelInvoice(string code)
    {
        using var db = new AppDbContext();
        var invoice = db.Invoices.Include(i => i.Items).FirstOrDefault(i => i.Code == code);

        if (invoice == null)
        {
            return (false, "Không tìm thấy hóa đơn.");
        }

        if (invoice.Status == InvoiceStatus.DaHuy)
        {
            return (false, "Hóa đơn này đã bị hủy trước đó.");
        }

        foreach (var item in invoice.Items)
        {
            var product = db.Products.Find(item.ProductCode);
            if (product == null) continue;

            // Hoàn tồn kho
            product.Stock += invoice.Type == InvoiceType.XuatHang ? item.Quantity : -item.Quantity;
        }

        invoice.Status = InvoiceStatus.DaHuy;
        db.SaveChanges();

        return (true, $"Đã hủy hóa đơn {invoice.Code} và hoàn tồn kho.");
    }

    private static InvoiceDto MapToDto(InvoiceEntity entity)
    {
        return new InvoiceDto
        {
            Code = entity.Code,
            Date = entity.Date,
            Type = entity.Type,
            CustomerId = entity.CustomerId,
            CustomerName = entity.CustomerName,
            Total = entity.Total,
            Status = entity.Status,
            Items = entity.Items.Select(i => new InvoiceItemDto
            {
                Id = i.Id,
                InvoiceCode = i.InvoiceCode,
                ProductCode = i.ProductCode,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                Price = i.Price,
                StockBefore = i.StockBefore,
                StockAfter = i.StockAfter
            }).ToList()
        };
    }
}
