using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Users;

namespace BanGachApp.DAL;

public class UserDal
{
    public List<UserDto> GetAll()
    {
        using var db = new AppDbContext();
        return db.Users.AsEnumerable().Select(u => MapToDto(u)).ToList();
    }

    public List<UserDto> Search(string query)
    {
        var q = query.Trim().ToLower();
        using var db = new AppDbContext();
        var list = db.Users.AsQueryable();
        if (!string.IsNullOrEmpty(q))
        {
            list = list.Where(u => u.Username.ToLower().Contains(q));
        }
        return list.AsEnumerable().Select(u => MapToDto(u)).ToList();
    }

    public UserDto? GetById(int id)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(id);
        return user == null ? null : MapToDto(user);
    }

    public UserDto? Authenticate(string username, string passwordHash)
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
        var user = db.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == passwordHash);
        return user == null ? null : MapToDto(user);
    }

    public bool UsernameExists(string username)
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
        return db.Users.Any(u => u.Username == username);
    }

    public UserDto Add(UserDto dto)
    {
        using var db = new AppDbContext();
        var entity = new UserEntity
        {
            Username = dto.Username.Trim(),
            PasswordHash = dto.PasswordHash,
            Role = dto.Role
        };
        db.Users.Add(entity);
        db.SaveChanges();
        dto.Id = entity.Id;
        return dto;
    }

    public bool UpdateRoleAndPassword(int userId, UserRole role, string? newPasswordHash = null)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(userId);
        if (user == null) return false;
        user.Role = role;
        if (!string.IsNullOrEmpty(newPasswordHash))
        {
            user.PasswordHash = newPasswordHash;
        }
        return db.SaveChanges() > 0;
    }

    public bool Delete(int id)
    {
        using var db = new AppDbContext();
        var user = db.Users.Find(id);
        if (user == null) return false;
        db.Users.Remove(user);
        return db.SaveChanges() > 0;
    }

    private static UserDto MapToDto(UserEntity entity)
    {
        return new UserDto
        {
            Id = entity.Id,
            Username = entity.Username,
            PasswordHash = entity.PasswordHash,
            Role = entity.Role
        };
    }
}
