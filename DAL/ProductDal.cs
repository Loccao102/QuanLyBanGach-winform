using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Products;

namespace BanGachApp.DAL;

public class ProductDal
{
    public List<ProductDto> GetAll()
    {
        using var db = new AppDbContext();
        return db.Products
            .AsEnumerable()
            .Select(p => MapToDto(p))
            .ToList();
    }

    public List<ProductDto> GetInStock()
    {
        using var db = new AppDbContext();
        return db.Products
            .Where(p => p.Stock > 0)
            .AsEnumerable()
            .Select(p => MapToDto(p))
            .ToList();
    }

    public List<ProductDto> GetAllInStock() => GetInStock();

    public List<ProductDto> Search(string query)
    {
        var q = query.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Products.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            list = list.Where(p => p.Name.ToLower().Contains(q) || p.Code.ToLower().Contains(q));
        }
        return list.AsEnumerable().Select(p => MapToDto(p)).ToList();
    }

    public ProductDto? GetByCode(string code)
    {
        using var db = new AppDbContext();
        var entity = db.Products.Find(code);
        return entity == null ? null : MapToDto(entity);
    }

    public ProductDto SaveOrUpdate(ProductDto dto)
    {
        using var db = new AppDbContext();
        var code = dto.Code.Trim();
        var existing = db.Products.Find(code);

        if (existing == null)
        {
            var entity = new ProductEntity
            {
                Code = code,
                Name = dto.Name.Trim(),
                Category = dto.Category,
                CategoryId = dto.CategoryId,
                Price = dto.Price,
                Stock = dto.Stock
            };
            db.Products.Add(entity);
            db.SaveChanges();
        }
        else
        {
            existing.Name = dto.Name.Trim();
            existing.Category = dto.Category;
            existing.CategoryId = dto.CategoryId;
            existing.Price = dto.Price;
            existing.Stock = dto.Stock;
            db.SaveChanges();
        }

        return dto;
    }

    public bool Delete(string code)
    {
        using var db = new AppDbContext();
        var entity = db.Products.Find(code);
        if (entity == null) return false;
        db.Products.Remove(entity);
        return db.SaveChanges() > 0;
    }

    private static ProductDto MapToDto(ProductEntity entity)
    {
        return new ProductDto
        {
            Code = entity.Code,
            Name = entity.Name,
            Category = entity.Category,
            CategoryId = entity.CategoryId,
            Price = entity.Price,
            Stock = entity.Stock
        };
    }
}
