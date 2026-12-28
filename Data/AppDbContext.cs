using BanGachApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BanGachApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<CustomerEntity> Customers { get; set; } = null!;
    public DbSet<ProductEntity> Products { get; set; } = null!;
    public DbSet<InvoiceEntity> Invoices { get; set; } = null!;
    public DbSet<InvoiceItemEntity> InvoiceItems { get; set; } = null!;
    public DbSet<CategoryEntity> Categories { get; set; } = null!;
    public DbSet<ReceivablePaymentEntity> ReceivablePayments { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=BanGachAppDb;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<UserEntity>().ToTable("Users");
        modelBuilder.Entity<CustomerEntity>().ToTable("Customers");
        modelBuilder.Entity<ProductEntity>().ToTable("Products");
        modelBuilder.Entity<InvoiceEntity>().ToTable("Invoices");
        modelBuilder.Entity<InvoiceItemEntity>().ToTable("InvoiceItems");
        modelBuilder.Entity<CategoryEntity>().ToTable("Categories");
        modelBuilder.Entity<ReceivablePaymentEntity>().ToTable("ReceivablePayments");
    }
}
