using CafeManagement.Core.Entities;
using CafeManagement.Core.Security;
using CafeManagement.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Data.Seed;

/// <summary>
/// Tự động nạp dữ liệu mẫu ban đầu nếu CSDL chưa có dữ liệu (hỗ trợ chạy nhanh trên máy mới).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(CafeDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(
                new Role { RoleName = "Admin", Description = "Quản trị viên toàn quyền hệ thống" },
                new Role { RoleName = "Staff", Description = "Nhân viên thu ngân và phục vụ" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync())
        {
            var adminRole = await context.Roles.FirstAsync(r => r.RoleName == "Admin");
            var staffRole = await context.Roles.FirstAsync(r => r.RoleName == "Staff");

            context.Users.AddRange(
                new User
                {
                    Username = "admin",
                    PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                    FullName = "Nguyễn Minh Quản Trị",
                    Phone = "0901234567",
                    Email = "admin@cafesgu.vn",
                    RoleId = adminRole.RoleId,
                    IsActive = true
                },
                new User
                {
                    Username = "nhanvien01",
                    PasswordHash = PasswordHasher.HashPassword("Staff@123"),
                    FullName = "Trần Thị Thu Ngân",
                    Phone = "0902345678",
                    Email = "thungan01@cafesgu.vn",
                    RoleId = staffRole.RoleId,
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Categories.AnyAsync())
        {
            var c1 = new Category { CategoryName = "Cà phê truyền thống", Description = "Cà phê phin rang xay nguyên chất", IsActive = true };
            var c2 = new Category { CategoryName = "Cà phê máy (Espresso)", Description = "Espresso, Latte, Cappuccino chuẩn Ý", IsActive = true };
            var c3 = new Category { CategoryName = "Trà trái cây", Description = "Trà ủ lạnh kết hợp trái cây tươi", IsActive = true };
            var c4 = new Category { CategoryName = "Bánh ngọt", Description = "Bánh nướng thủ công dùng kèm cà phê", IsActive = true };
            context.Categories.AddRange(c1, c2, c3, c4);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                new Product { ProductName = "Cà phê đen đá", CategoryId = c1.CategoryId, Price = 25000, Description = "Robusta pha phin đậm đà.", IsAvailable = true },
                new Product { ProductName = "Cà phê sữa đá", CategoryId = c1.CategoryId, Price = 29000, Description = "Cà phê phin hòa quyện sữa đặc.", IsAvailable = true },
                new Product { ProductName = "Cà phê muối", CategoryId = c1.CategoryId, Price = 35000, Description = "Lớp kem muối béo mặn hài hòa.", IsAvailable = true },
                new Product { ProductName = "Cappuccino nóng", CategoryId = c2.CategoryId, Price = 45000, Description = "Espresso kết hợp bọt sữa mịn.", IsAvailable = true },
                new Product { ProductName = "Trà đào cam sả", CategoryId = c3.CategoryId, Price = 45000, Description = "Trà đen ủ thơm, đào miếng giòn.", IsAvailable = true },
                new Product { ProductName = "Bánh Tiramisu", CategoryId = c4.CategoryId, Price = 42000, Description = "Phô mai Mascarpone thơm cà phê.", IsAvailable = true }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.CafeTables.AnyAsync())
        {
            context.CafeTables.AddRange(
                new CafeTable { TableName = "Bàn 01", Area = "Tầng 1", Capacity = 2, Status = "Trống" },
                new CafeTable { TableName = "Bàn 02", Area = "Tầng 1", Capacity = 4, Status = "Trống" },
                new CafeTable { TableName = "Bàn 03", Area = "Tầng 2", Capacity = 6, Status = "Trống" },
                new CafeTable { TableName = "Bàn SV01", Area = "Sân vườn", Capacity = 4, Status = "Trống" }
            );
            await context.SaveChangesAsync();
        }
    }
}
