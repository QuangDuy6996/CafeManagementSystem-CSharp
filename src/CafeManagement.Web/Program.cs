using System.Text.Encodings.Web;
using System.Text.Unicode;
using CafeManagement.Business;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using Microsoft.AspNetCore.Authentication.Cookies;
using CafeManagement.Data.Context;
using CafeManagement.Data.Seed;
using CafeManagement.Web.Security;
using CafeManagement.Web.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Tự động kiểm tra Anti-forgery token cho mọi request POST (chống tấn công CSRF).
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Xuất tiếng Việt có dấu trực tiếp trong HTML thay vì mã hóa thành "&#x1EC5;" (HTML gọn và dễ đọc hơn).
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".SGUCoffee.Session";
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
builder.Services.AddHttpContextAccessor();

// Đăng nhập bằng cookie: khách hàng (Customer) và nhân sự (Admin/Staff) dùng chung trang đăng nhập.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".SGUCoffee.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthPolicies.BackOffice, p => p.RequireRole(RoleNames.Admin, RoleNames.Staff));
    options.AddPolicy(AuthPolicies.AdminOnly, p => p.RequireRole(RoleNames.Admin));
});
builder.Services.AddScoped<CartSession>();

string connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection trong appsettings.json.");

// Đăng ký Dependency Injection cho DAL & BLL (dùng chung với ứng dụng Desktop)
builder.Services.AddCafeManagement(connStr);

var app = builder.Build();

// Tự động kiểm tra và nạp dữ liệu mẫu nếu CSDL chưa khởi tạo
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
        await DbSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Không thể khởi tạo/nạp dữ liệu mẫu SQL Server. Hãy kiểm tra chuỗi kết nối.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Hiển thị tiền tệ, ngày giờ theo chuẩn Việt Nam (VD: 45.000 đ, 04/12/2026).
var vietnamese = new List<System.Globalization.CultureInfo> { Formatting.Vietnamese };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(Formatting.Vietnamese),
    SupportedCultures = vietnamese,
    SupportedUICultures = vietnamese
});

app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
