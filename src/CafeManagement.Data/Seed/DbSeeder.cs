using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Security;
using CafeManagement.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Data.Seed;

/// <summary>
/// Tự động tạo CSDL và nạp dữ liệu mẫu (giống script SQL) nếu CSDL chưa có dữ liệu,
/// giúp chạy nhanh trên máy mới mà không cần mở SSMS.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(CafeDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(
                new Role { RoleName = RoleNames.Admin, Description = "Quản trị viên toàn quyền hệ thống" },
                new Role { RoleName = RoleNames.Staff, Description = "Nhân viên thu ngân và phục vụ" });
            await context.SaveChangesAsync();
        }

        // Vai trò Khách hàng (thêm cả vào CSDL cũ đã tạo từ trước khi có chức năng đăng ký trên Web).
        if (!await context.Roles.AnyAsync(r => r.RoleName == RoleNames.Customer))
        {
            context.Roles.Add(new Role { RoleName = RoleNames.Customer, Description = "Khách hàng đăng ký tài khoản trên Website" });
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync())
        {
            var adminRole = await context.Roles.FirstAsync(r => r.RoleName == RoleNames.Admin);
            var staffRole = await context.Roles.FirstAsync(r => r.RoleName == RoleNames.Staff);

            context.Users.AddRange(
                NewUser("admin", "Admin@123", "Nguyễn Minh Quản Trị", "0901234567", "admin@cafesgu.vn", adminRole.RoleId),
                NewUser("nhanvien01", "Staff@123", "Trần Thị Thu Ngân", "0902345678", "thungan01@cafesgu.vn", staffRole.RoleId),
                NewUser("nhanvien02", "Staff@123", "Lê Hoàng Pha Chế", "0903456789", "phache02@cafesgu.vn", staffRole.RoleId));
            await context.SaveChangesAsync();
        }

        // Tài khoản khách hàng mẫu (trùng SĐT với đơn mẫu của "Hoàng Mỹ Linh" để thấy ngay lịch sử đơn).
        if (!await context.Users.AnyAsync(u => u.Role != null && u.Role.RoleName == RoleNames.Customer)
            && !await context.Users.AnyAsync(u => u.Username == "khachhang01"))
        {
            var customerRole = await context.Roles.FirstAsync(r => r.RoleName == RoleNames.Customer);
            context.Users.Add(NewUser("khachhang01", "Khach@123", "Hoàng Mỹ Linh", "0912345005", "mylinh@gmail.com", customerRole.RoleId));
            await context.SaveChangesAsync();
        }

        if (!await context.Categories.AnyAsync())
        {
            var traditional = new Category { CategoryName = "Cà phê truyền thống", Description = "Cà phê phin rang xay nguyên chất hương vị Việt Nam" };
            var espresso = new Category { CategoryName = "Cà phê máy (Espresso)", Description = "Các dòng cà phê pha máy chuẩn Ý: Espresso, Latte, Cappuccino" };
            var fruitTea = new Category { CategoryName = "Trà trái cây", Description = "Trà ủ lạnh kết hợp trái cây tươi thanh mát" };
            var blended = new Category { CategoryName = "Đá xay & Matcha", Description = "Thức uống đá xay mịn và bột trà xanh Nhật Bản" };
            var bakery = new Category { CategoryName = "Bánh ngọt", Description = "Bánh nướng thủ công dùng kèm cà phê và trà" };
            context.Categories.AddRange(traditional, espresso, fruitTea, blended, bakery);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                NewProduct("Cà phê đen đá", traditional, 25000, "Cà phê Robusta pha phin đậm đà, hậu vị ngọt."),
                NewProduct("Cà phê sữa đá", traditional, 29000, "Cà phê phin hòa quyện sữa đặc béo ngậy."),
                NewProduct("Bạc xỉu đá", traditional, 32000, "Sữa tươi và sữa đặc kết hợp chút cà phê thơm nhẹ."),
                NewProduct("Cà phê muối", traditional, 35000, "Lớp kem muối béo mặn hài hòa cùng cà phê phin."),
                NewProduct("Espresso nóng", espresso, 35000, "Chiết xuất 100% Arabica Cầu Đất nguyên bản."),
                NewProduct("Americano đá", espresso, 38000, "Espresso pha loãng với nước tinh khiết và đá viên."),
                NewProduct("Cappuccino nóng", espresso, 45000, "Espresso kết hợp sữa nóng và lớp bọt sữa mịn."),
                NewProduct("Latte nghệ thuật", espresso, 48000, "Vị cà phê êm dịu cùng sữa tươi đánh nóng tạo hình."),
                NewProduct("Trà đào cam sả", fruitTea, 45000, "Trà đen ủ thơm, đào miếng giòn và hương sả tươi."),
                NewProduct("Trà vải hoa hồng", fruitTea, 45000, "Trà ô long thanh nhẹ cùng vải thiều và hương hoa hồng."),
                NewProduct("Trà dâu tằm mật ong", fruitTea, 42000, "Mứt dâu tằm nhà làm chua ngọt tự nhiên."),
                NewProduct("Matcha Latte đá", blended, 49000, "Bột Matcha Uji Nhật Bản kết hợp sữa tươi thanh béo."),
                NewProduct("Chocolate đá xay", blended, 52000, "Sô-cô-la nguyên chất xay mịn phủ kem tươi."),
                NewProduct("Bánh Tiramisu", bakery, 42000, "Bánh kem phô mai Mascarpone thấm hương cà phê."),
                NewProduct("Bánh Croissant bơ tỏi", bakery, 35000, "Bánh sừng bò vỏ giòn thơm lừng bơ Pháp."));
            await context.SaveChangesAsync();
        }

        if (!await context.CafeTables.AnyAsync())
        {
            context.CafeTables.AddRange(
                NewTable("Bàn 01", "Tầng 1", 2), NewTable("Bàn 02", "Tầng 1", 2, TableStatuses.Occupied),
                NewTable("Bàn 03", "Tầng 1", 4), NewTable("Bàn 04", "Tầng 1", 4),
                NewTable("Bàn 05", "Tầng 2", 4), NewTable("Bàn 06", "Tầng 2", 6),
                NewTable("Bàn 07", "Tầng 2", 6, TableStatuses.Reserved), NewTable("Bàn 08", "Tầng 2", 8),
                NewTable("Bàn SV01", "Sân vườn", 2), NewTable("Bàn SV02", "Sân vườn", 4));
            await context.SaveChangesAsync();
        }

        if (!await context.Orders.AnyAsync())
            await SeedSampleOrdersAsync(context);
    }

    private static async Task SeedSampleOrdersAsync(CafeDbContext context)
    {
        var products = await context.Products.ToDictionaryAsync(p => p.ProductName, p => p.ProductId);
        var tables = await context.CafeTables.ToDictionaryAsync(t => t.TableName, t => t.TableId);
        int? cashierId = (await context.Users.FirstOrDefaultAsync(u => u.Username == "nhanvien01"))?.UserId;
        DateTime now = DateTime.Now;

        OrderDetail Line(string productName, int quantity, decimal unitPrice)
            => new() { ProductId = products[productName], Quantity = quantity, UnitPrice = unitPrice };

        var orders = new List<Order>
        {
            new()
            {
                OrderCode = $"ORD{now.AddDays(-4):yyMMdd}00001", TableId = tables["Bàn 01"], UserId = cashierId,
                CustomerName = "Nguyễn Văn An", CustomerPhone = "0912345001", OrderType = OrderTypes.DineIn,
                OrderDate = now.AddDays(-4), Status = OrderStatuses.Paid, Note = "Ít đường",
                OrderDetails = { Line("Cà phê sữa đá", 2, 29000), Line("Trà đào cam sả", 1, 45000) }
            },
            new()
            {
                OrderCode = $"ORD{now.AddDays(-3):yyMMdd}00002", TableId = tables["Bàn 03"], UserId = cashierId,
                CustomerName = "Lê Thị Bích", CustomerPhone = "0912345002", OrderType = OrderTypes.DineIn,
                OrderDate = now.AddDays(-3), Status = OrderStatuses.Paid,
                OrderDetails = { Line("Cappuccino nóng", 2, 45000), Line("Trà đào cam sả", 1, 45000) }
            },
            new()
            {
                OrderCode = $"ORD{now.AddDays(-2):yyMMdd}00003", UserId = cashierId,
                CustomerName = "Phạm Quốc Cường", CustomerPhone = "0912345003", OrderType = OrderTypes.Online,
                OrderDate = now.AddDays(-2), Status = OrderStatuses.Paid, Note = "Giao lúc 9h sáng",
                OrderDetails = { Line("Matcha Latte đá", 2, 49000), Line("Bánh Tiramisu", 1, 44000) }
            },
            new()
            {
                OrderCode = $"ORD{now.AddDays(-1):yyMMdd}00004", TableId = tables["Bàn 02"], UserId = cashierId,
                CustomerName = "Trần Minh Đức", CustomerPhone = "0912345004", OrderType = OrderTypes.DineIn,
                OrderDate = now.AddDays(-1), Status = OrderStatuses.Preparing, Note = "Không đá",
                OrderDetails = { Line("Latte nghệ thuật", 1, 48000), Line("Trà vải hoa hồng", 1, 45000) }
            },
            new()
            {
                OrderCode = $"ORD{now:yyMMdd}00005",
                CustomerName = "Hoàng Mỹ Linh", CustomerPhone = "0912345005", OrderType = OrderTypes.Online,
                OrderDate = now, Status = OrderStatuses.Pending, Note = "Đặt qua trang Web khách hàng",
                OrderDetails = { Line("Cà phê muối", 2, 35000), Line("Bánh Croissant bơ tỏi", 1, 35000), Line("Cà phê đen đá", 1, 21000) }
            }
        };

        foreach (var order in orders)
            order.RecalculateTotal();

        context.Orders.AddRange(orders);
        await context.SaveChangesAsync();
    }

    private static User NewUser(string username, string password, string fullName, string phone, string email, int roleId) => new()
    {
        Username = username,
        PasswordHash = PasswordHasher.HashPassword(password),
        FullName = fullName,
        Phone = phone,
        Email = email,
        RoleId = roleId,
        IsActive = true
    };

    private static Product NewProduct(string name, Category category, decimal price, string description) => new()
    {
        ProductName = name,
        CategoryId = category.CategoryId,
        Price = price,
        Description = description,
        IsAvailable = true
    };

    private static CafeTable NewTable(string name, string area, int capacity, string status = TableStatuses.Available)
        => new() { TableName = name, Area = area, Capacity = capacity, Status = status };
}
