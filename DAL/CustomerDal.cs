using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Customers;

namespace BanGachApp.DAL;

public class CustomerDal
{
    public List<CustomerDto> GetAll()
    {
        using var db = new AppDbContext();
        return db.Customers
            .AsEnumerable()
            .Select(c => MapToDto(c))
            .ToList();
    }

    public List<CustomerDto> Search(string query)
    {
        var q = query.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Customers.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            list = list.Where(c => c.CompanyName.ToLower().Contains(q)
                                || c.TaxCode.ToLower().Contains(q)
                                || c.Phone.ToLower().Contains(q));
        }
        return list.AsEnumerable().Select(c => MapToDto(c)).ToList();
    }

    public CustomerDto? GetById(int id)
    {
        using var db = new AppDbContext();
        var entity = db.Customers.Find(id);
        return entity == null ? null : MapToDto(entity);
    }

    public CustomerDto SaveOrUpdate(CustomerDto dto)
    {
        using var db = new AppDbContext();
        if (dto.Id > 0)
        {
            var entity = db.Customers.Find(dto.Id);
            if (entity != null)
            {
                entity.CompanyName = dto.CompanyName.Trim();
                entity.TaxCode = dto.TaxCode.Trim();
                entity.Address = dto.Address.Trim();
                entity.ContactPerson = dto.ContactPerson.Trim();
                entity.Phone = dto.Phone.Trim();
                db.SaveChanges();
            }
            return dto;
        }
        else
        {
            var entity = new CustomerEntity
            {
                CompanyName = dto.CompanyName.Trim(),
                TaxCode = dto.TaxCode.Trim(),
                Address = dto.Address.Trim(),
                ContactPerson = dto.ContactPerson.Trim(),
                Phone = dto.Phone.Trim()
            };
            db.Customers.Add(entity);
            db.SaveChanges();
            dto.Id = entity.Id;
            return dto;
        }
    }

    public bool Delete(int id)
    {
        using var db = new AppDbContext();
        var entity = db.Customers.Find(id);
        if (entity == null) return false;
        db.Customers.Remove(entity);
        return db.SaveChanges() > 0;
    }

    private static CustomerDto MapToDto(CustomerEntity entity)
    {
        return new CustomerDto
        {
            Id = entity.Id,
            CompanyName = entity.CompanyName,
            TaxCode = entity.TaxCode,
            Address = entity.Address,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone
        };
    }
}
