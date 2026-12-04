using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

public class DashboardController : AdminControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly IOrderService _orderService;

    public DashboardController(IDashboardService dashboardService, IOrderService orderService)
    {
        _dashboardService = dashboardService;
        _orderService = orderService;
    }

    public async Task<IActionResult> Index()
    {
        DateTime today = DateTime.Today;
        var revenue = await _dashboardService.GetRevenueByDateRangeAsync(today.AddDays(-6), today);
        var vm = new DashboardViewModel
        {
            Summary = await _dashboardService.GetSummaryAsync(),
            ActiveOrders = await _orderService.GetActiveOrdersAsync(),
            BestSellers = await _dashboardService.GetBestSellingProductsAsync(5, today.AddDays(-29), today),
            // Điền đủ 7 ngày (kể cả ngày không có doanh thu) để biểu đồ liền mạch.
            Last7Days = Enumerable.Range(0, 7).Select(i => today.AddDays(i - 6))
                .Select(d => revenue.FirstOrDefault(r => r.Date == d) ?? new Core.DTOs.DailyRevenueDto { Date = d })
                .ToList()
        };
        return View(vm);
    }
}
