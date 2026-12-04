using CafeManagement.Business.Interfaces;
using CafeManagement.Business.Services;
using CafeManagement.Core.Interfaces;
using CafeManagement.Data.Context;
using CafeManagement.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CafeManagement.Business;

/// <summary>
/// Đăng ký Dependency Injection cho tầng Dữ liệu (DAL) và Nghiệp vụ (BLL) – dùng chung cho Web và Desktop.
/// Tất cả đều là Scoped: Web tạo 1 scope cho mỗi request, Desktop tạo 1 scope cho mỗi cửa sổ.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCafeManagement(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Chuỗi kết nối CSDL không được để trống.", nameof(connectionString));

        services.AddDbContext<CafeDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ITableService, TableService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
