using CafeManagement.Business.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CafeManagement.Desktop.Forms;

public partial class MainForm : Form
{
    private readonly IDashboardService _dashboardService;

    public MainForm(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        InitializeComponent();
        ApplyPermissions();
        Load += async (_, _) => await RefreshDashboardAsync();
    }

    private void ApplyPermissions()
    {
        lblWelcome.Text = $"Xin chào: {AppSession.CurrentUser?.FullName} ({AppSession.CurrentUser?.Role?.RoleName})";
        // Nhân viên (Staff) không được truy cập Quản lý Nhân viên và Báo cáo Doanh thu
        btnEmployees.Enabled = AppSession.IsAdmin;
        btnReports.Enabled = AppSession.IsAdmin;
        btnCategories.Enabled = AppSession.IsAdmin;
    }

    private async Task RefreshDashboardAsync()
    {
        try
        {
            var summary = await _dashboardService.GetSummaryAsync();
            lblKpiProducts.Text = $"Sản phẩm đang bán\n{summary.TotalProducts}";
            lblKpiTables.Text = $"Bàn đang trống\n{summary.AvailableTables}";
            lblKpiPending.Text = $"Đơn đang chờ / pha chế\n{summary.PendingOrders}";
            lblKpiRevenue.Text = $"Tổng doanh thu đã thu\n{summary.TotalPaidRevenue:N0} đ";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void OpenChild<TForm>() where TForm : Form
    {
        using var form = Program.ServiceProvider.GetRequiredService<TForm>();
        form.ShowDialog(this);
        await RefreshDashboardAsync();
    }

    private void BtnOrders_Click(object? s, EventArgs e) => OpenChild<OrderManagementForm>();
    private void BtnProducts_Click(object? s, EventArgs e) => OpenChild<ProductManagementForm>();
    private void BtnCategories_Click(object? s, EventArgs e) => OpenChild<CategoryManagementForm>();
    private void BtnTables_Click(object? s, EventArgs e) => OpenChild<TableManagementForm>();
    private void BtnEmployees_Click(object? s, EventArgs e) => OpenChild<EmployeeManagementForm>();
    private void BtnReports_Click(object? s, EventArgs e) => OpenChild<RevenueReportForm>();
    private async void BtnRefresh_Click(object? s, EventArgs e) => await RefreshDashboardAsync();
}
