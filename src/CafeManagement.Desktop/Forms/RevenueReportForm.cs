using System.Text;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.DTOs;

namespace CafeManagement.Desktop.Forms;

public partial class RevenueReportForm : Form
{
    private readonly IDashboardService _dashboardService;
    private List<DailyRevenueDto> _dailyData = new();

    public RevenueReportForm(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        InitializeComponent();
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today;
        Load += async (_, _) => await LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        _dailyData = await _dashboardService.GetRevenueByDateRangeAsync(dtpFrom.Value, dtpTo.Value);
        dgvRevenue.DataSource = _dailyData;
        dgvBestSellers.DataSource = await _dashboardService.GetBestSellingProductsAsync(5);
        decimal total = _dailyData.Sum(x => x.Revenue);
        lblTotal.Text = $"Tổng doanh thu kỳ lọc: {total:N0} VNĐ ({_dailyData.Sum(x => x.OrderCount)} đơn đã thanh toán)";
    }

    private async void BtnFilter_Click(object? s, EventArgs e) => await LoadReportAsync();

    private void BtnExportCsv_Click(object? s, EventArgs e)
    {
        using var sfd = new SaveFileDialog { Filter = "CSV Files|*.csv", FileName = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd}.csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        var sb = new StringBuilder();
        sb.AppendLine("Ngay,SoDonHang,DoanhThuVND");
        foreach (var row in _dailyData)
            sb.AppendLine($"{row.Date:yyyy-MM-dd},{row.OrderCount},{row.Revenue}");

        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
        MessageBox.Show($"Đã xuất báo cáo thành công tại:\n{sfd.FileName}", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
