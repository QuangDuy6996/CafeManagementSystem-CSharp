using CafeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Data.Context;

public class CafeDbContext : DbContext
{
    public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CafeTable> CafeTables => Set<CafeTable>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.RoleId);
            e.Property(x => x.RoleName).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.RoleName).IsUnique();
            e.Property(x => x.Description).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.UserId);
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20);
            e.Property(x => x.Email).HasMaxLength(100);
            e.HasOne(x => x.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(x => x.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("Categories");
            e.HasKey(x => x.CategoryId);
            e.Property(x => x.CategoryName).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.CategoryName).IsUnique();
            e.Property(x => x.Description).HasMaxLength(255);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("Products");
            e.HasKey(x => x.ProductId);
            e.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
            e.Property(x => x.Price).HasColumnType("decimal(18,0)");
            e.Property(x => x.ImageUrl).HasMaxLength(500);
            e.Property(x => x.Description).HasMaxLength(500);
            e.HasOne(x => x.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CafeTable>(e =>
        {
            e.ToTable("CafeTables");
            e.HasKey(x => x.TableId);
            e.Property(x => x.TableName).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.TableName).IsUnique();
            e.Property(x => x.Area).HasMaxLength(50).IsRequired();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("Orders");
            e.HasKey(x => x.OrderId);
            e.Property(x => x.OrderCode).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.OrderCode).IsUnique();
            e.Property(x => x.CustomerName).HasMaxLength(100).IsRequired();
            e.Property(x => x.CustomerPhone).HasMaxLength(20);
            e.Property(x => x.OrderType).HasMaxLength(20).IsRequired();
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,0)");
            e.Property(x => x.Status).HasMaxLength(30).IsRequired();
            e.Property(x => x.Note).HasMaxLength(500);
            e.Ignore(x => x.CreatedAt); // Orders sử dụng OrderDate trong bảng SQL
            e.HasOne(x => x.Table)
             .WithMany(t => t.Orders)
             .HasForeignKey(x => x.TableId)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.User)
             .WithMany(u => u.Orders)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<OrderDetail>(e =>
        {
            e.ToTable("OrderDetails");
            e.HasKey(x => x.OrderDetailId);
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,0)");
            e.Property(x => x.LineTotal)
             .HasColumnType("decimal(18,0)")
             .HasComputedColumnSql("CAST([Quantity] AS DECIMAL(18,0)) * [UnitPrice]", stored: true);
            e.HasOne(x => x.Order)
             .WithMany(o => o.OrderDetails)
             .HasForeignKey(x => x.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product)
             .WithMany(p => p.OrderDetails)
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
