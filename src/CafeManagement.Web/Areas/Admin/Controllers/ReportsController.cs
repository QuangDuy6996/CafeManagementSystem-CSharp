using System.Globalization;
using System.Text;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Exceptions;
using CafeManagement.Web.Areas.Admin.Models;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

[Authorize(Policy = AuthPolicies.AdminOnly)]
public class ReportsController : AdminControllerBase
{
    private const int MaxDailyBars = 62;
    private readonly IDashboardService _dashboardService;

    public ReportsController(IDashboardService dashboardService) => _dashboardService = dashboardService;

    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var vm = new ReportViewModel { To = (to ?? DateTime.Today).Date, From = (from ?? DateTime.Today.AddDays(-6)).Date };
        try
        {
            await LoadAsync(vm);
        }
        catch (ValidationException ex)
        {
            vm.Error = ex.Message;
        }
        return View(vm);
    }

    /// <summary>Xuất báo cáo ra file CSV (mở được bằng Excel, giữ tiếng Việt nhờ UTF-8 BOM).</summary>
    public async Task<IActionResult> Export(DateTime from, DateTime to)
    {
        var vm = new ReportViewModel { From = from.Date, To = to.Date };
        try
        {
            await LoadAsync(vm);
        }
        catch (ValidationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }

        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine($"Báo cáo doanh thu từ {vm.From:dd/MM/yyyy} đến {vm.To:dd/MM/yyyy}");
        sb.AppendLine("Ngày,Số đơn,Doanh thu (VNĐ)");
        foreach (var d in vm.Days.Where(d => d.OrderCount > 0))
            sb.AppendLine($"{d.Date:dd/MM/yyyy},{d.OrderCount},{d.Revenue.ToString("0", inv)}");
        sb.AppendLine($"Tổng cộng,{vm.TotalOrders},{vm.TotalRevenue.ToString("0", inv)}");
        sb.AppendLine();
        sb.AppendLine("Top món bán chạy,Danh mục,Số lượng,Doanh thu (VNĐ)");
        foreach (var b in vm.BestSellers)
            sb.AppendLine($"{Csv(b.ProductName)},{Csv(b.CategoryName)},{b.TotalQuantity},{b.TotalSales.ToString("0", inv)}");

        byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"BaoCaoDoanhThu_{vm.From:yyyyMMdd}_{vm.To:yyyyMMdd}.csv");
    }

    private async Task LoadAsync(ReportViewModel vm)
    {
        var days = await _dashboardService.GetRevenueByDateRangeAsync(vm.From, vm.To);
        int span = (vm.To - vm.From).Days + 1;
        // Khoảng ngắn: điền đủ các ngày không có doanh thu để biểu đồ liền mạch.
        vm.Days = span <= MaxDailyBars
            ? Enumerable.Range(0, span).Select(i => vm.From.AddDays(i))
                .Select(d => days.FirstOrDefault(x => x.Date == d) ?? new DailyRevenueDto { Date = d }).ToList()
            : days;
        vm.BestSellers = await _dashboardService.GetBestSellingProductsAsync(10, vm.From, vm.To);
    }

    private static string Csv(string value)
        => value.IndexOfAny(new[] { ',', '"', '\n' }) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
