using CafeManagement.Business.Interfaces;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;

    public DashboardService(IUnitOfWork uow) => _uow = uow;

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);

        return new DashboardSummaryDto
        {
            TotalProducts = await _uow.Products.Query().CountAsync(p => p.IsAvailable),
            AvailableTables = await _uow.CafeTables.Query().CountAsync(t => t.Status == "Trống"),
            PendingOrders = await _uow.Orders.Query().CountAsync(o => o.Status == "Chờ xác nhận" || o.Status == "Đang pha chế"),
            TodayRevenue = await _uow.Orders.Query()
                .Where(o => o.Status == "Đã thanh toán" && o.OrderDate >= today && o.OrderDate < tomorrow)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m,
            TotalPaidRevenue = await _uow.Orders.Query()
                .Where(o => o.Status == "Đã thanh toán")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m
        };
    }

    public async Task<List<DailyRevenueDto>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date.AddDays(1).AddTicks(-1);

        var paidOrders = await _uow.Orders.Query()
            .AsNoTracking()
            .Where(o => o.Status == "Đã thanh toán" && o.OrderDate >= start && o.OrderDate <= end)
            .ToListAsync();

        return paidOrders
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new DailyRevenueDto
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToList();
    }

    public async Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int topN = 5)
    {
        var details = await _uow.OrderDetails.Query()
            .Include(d => d.Order)
            .Include(d => d.Product).ThenInclude(p => p!.Category)
            .AsNoTracking()
            .Where(d => d.Order != null && d.Order.Status == "Đã thanh toán")
            .ToListAsync();

        return details
            .GroupBy(d => new
            {
                d.ProductId,
                ProductName = d.Product?.ProductName ?? "N/A",
                CategoryName = d.Product?.Category?.CategoryName ?? "Khác"
            })
            .Select(g => new BestSellingProductDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.ProductName,
                CategoryName = g.Key.CategoryName,
                TotalQuantity = g.Sum(x => x.Quantity),
                TotalSales = g.Sum(x => x.Quantity * x.UnitPrice)
            })
            .OrderByDescending(x => x.TotalQuantity)
            .Take(topN)
            .ToList();
    }
}
