using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Categories;

namespace BanGachApp.DAL;

public class CategoryDal
{
    public List<CategoryDto> GetAll()
    {
        using var db = new AppDbContext();
        return db.Categories
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
            .ToList();
    }

    public List<CategoryDto> Search(string query)
    {
        var q = query.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Categories.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            list = list.Where(c => c.Name.ToLower().Contains(q));
        }
        return list.Select(c => new CategoryDto { Id = c.Id, Name = c.Name }).ToList();
    }

    public CategoryDto? GetById(int id)
    {
        using var db = new AppDbContext();
        var entity = db.Categories.Find(id);
        if (entity == null) return null;
        return new CategoryDto { Id = entity.Id, Name = entity.Name };
    }

    public CategoryDto SaveOrUpdate(CategoryDto dto)
    {
        using var db = new AppDbContext();
        if (dto.Id > 0)
        {
            var entity = db.Categories.Find(dto.Id);
            if (entity != null)
            {
                entity.Name = dto.Name.Trim();
                db.SaveChanges();
            }
            return dto;
        }
        else
        {
            var entity = new CategoryEntity { Name = dto.Name.Trim() };
            db.Categories.Add(entity);
            db.SaveChanges();
            dto.Id = entity.Id;
            return dto;
        }
    }

    public bool Delete(int id)
    {
        using var db = new AppDbContext();
        var entity = db.Categories.Find(id);
        if (entity == null) return false;
        db.Categories.Remove(entity);
        return db.SaveChanges() > 0;
    }
}
