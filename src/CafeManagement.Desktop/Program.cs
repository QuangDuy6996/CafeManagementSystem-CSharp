using System.Globalization;
using CafeManagement.Business;
using CafeManagement.Core.Common;
using CafeManagement.Data.Context;
using CafeManagement.Data.Seed;
using CafeManagement.Desktop.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CafeManagement.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Bắt mọi lỗi chưa được xử lý để hiện thông báo thay vì tắt ứng dụng đột ngột.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowUnexpectedError(ex);
        };

        // Hiển thị tiền tệ, ngày giờ theo chuẩn Việt Nam (45.000 đ, 04/12/2026).
        CultureInfo.DefaultThreadCurrentCulture = Formatting.Vietnamese;
        CultureInfo.DefaultThreadCurrentUICulture = Formatting.Vietnamese;
        CultureInfo.CurrentCulture = Formatting.Vietnamese;
        CultureInfo.CurrentUICulture = Formatting.Vietnamese;

        string connectionString;
        try
        {
            // Có thể ghi đè chuỗi kết nối bằng biến môi trường ConnectionStrings__DefaultConnection.
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection trong appsettings.json.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không đọc được cấu hình ứng dụng:\n{ex.Message}", "Lỗi khởi động",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var services = ConfigureServices(connectionString);

        using (var splash = new SplashForm(() => InitializeDatabaseAsync(services)))
        {
            if (splash.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show(
                    "Không thể kết nối tới SQL Server.\n\n" +
                    $"Chi tiết: {splash.Error?.GetBaseException().Message}\n\n" +
                    "Hãy kiểm tra SQL Server/LocalDB đã được cài đặt và chuỗi kết nối trong appsettings.json.",
                    "Lỗi kết nối cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        RunSessions(services);
    }

    /// <summary>
    /// Vòng đời phiên làm việc: Đăng nhập → Màn hình chính → (Đăng xuất thì quay lại đăng nhập).
    /// Mỗi phiên dùng một DI scope riêng nên dữ liệu không bị lẫn giữa các lần đăng nhập.
    /// </summary>
    private static void RunSessions(ServiceProvider services)
    {
        while (true)
        {
            using (var loginScope = services.CreateScope())
            {
                using var login = loginScope.ServiceProvider.GetRequiredService<LoginForm>();
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            bool logoutRequested;
            using (var mainScope = services.CreateScope())
            {
                using var main = mainScope.ServiceProvider.GetRequiredService<MainForm>();
                main.ShowDialog();
                logoutRequested = main.LogoutRequested;
            }

            AppSession.SignOut();
            if (!logoutRequested)
                return;
        }
    }

    /// <summary>Đăng ký Dependency Injection cho DAL, BLL và các màn hình.</summary>
    public static ServiceProvider ConfigureServices(string connectionString)
    {
        var services = new ServiceCollection();
        services.AddCafeManagement(connectionString);

        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<OrderManagementForm>();
        services.AddTransient<ProductManagementForm>();
        services.AddTransient<CategoryManagementForm>();
        services.AddTransient<TableManagementForm>();
        services.AddTransient<EmployeeManagementForm>();
        services.AddTransient<RevenueReportForm>();

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    private static async Task InitializeDatabaseAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
        await DbSeeder.SeedAsync(db);
    }

    private static void ShowUnexpectedError(Exception ex)
    {
        MessageBox.Show(
            "Đã xảy ra lỗi ngoài dự kiến. Ứng dụng vẫn tiếp tục chạy, bạn có thể thử lại thao tác.\n\n" +
            $"Chi tiết: {ex.GetBaseException().Message}",
            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
