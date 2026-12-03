using CafeManagement.Business.Interfaces;
using CafeManagement.Business.Services;
using CafeManagement.Core.Interfaces;
using CafeManagement.Data.Context;
using CafeManagement.Data.Repositories;
using CafeManagement.Data.Seed;
using CafeManagement.Desktop.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CafeManagement.Desktop;

internal static class Program
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string connStr = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection trong appsettings.json.");

        var services = new ServiceCollection();
        services.AddDbContext<CafeDbContext>(opt => opt.UseSqlServer(connStr), ServiceLifetime.Transient);
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<ICategoryService, CategoryService>();
        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<ITableService, TableService>();
        services.AddTransient<IOrderService, OrderService>();
        services.AddTransient<IDashboardService, DashboardService>();

        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<ProductManagementForm>();
        services.AddTransient<CategoryManagementForm>();
        services.AddTransient<TableManagementForm>();
        services.AddTransient<OrderManagementForm>();
        services.AddTransient<EmployeeManagementForm>();
        services.AddTransient<RevenueReportForm>();

        ServiceProvider = services.BuildServiceProvider();

        try
        {
            using var scope = ServiceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
            DbSeeder.SeedAsync(db).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi kết nối SQL Server:\n{ex.Message}\n\nHãy kiểm tra chuỗi kết nối trong appsettings.json.",
                "Lỗi Khởi Động", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var loginForm = ServiceProvider.GetRequiredService<LoginForm>();
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            Application.Run(ServiceProvider.GetRequiredService<MainForm>());
        }
    }
}
