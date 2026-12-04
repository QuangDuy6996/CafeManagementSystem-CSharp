using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Exceptions;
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

        var paidOrders = _uow.Orders.Query().Where(o => o.Status == OrderStatuses.Paid);
        var paidToday = paidOrders.Where(o => o.OrderDate >= today && o.OrderDate < tomorrow);

        return new DashboardSummaryDto
        {
            TotalProducts = await _uow.Products.Query().CountAsync(p => p.IsAvailable),
            TotalTables = await _uow.CafeTables.Query().CountAsync(),
            AvailableTables = await _uow.CafeTables.Query().CountAsync(t => t.Status == TableStatuses.Available),
            PendingOrders = await _uow.Orders.Query().CountAsync(o => o.Status == OrderStatuses.Pending || o.Status == OrderStatuses.Preparing),
            TodayPaidOrders = await paidToday.CountAsync(),
            TodayRevenue = await paidToday.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m,
            TotalPaidRevenue = await paidOrders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m
        };
    }

    public async Task<List<DailyRevenueDto>> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        var (start, endExclusive) = ToRange(fromDate, toDate);

        // Gom nhóm theo ngày ngay trên SQL Server (GROUP BY CONVERT(date, OrderDate)).
        return await _uow.Orders.Query()
            .AsNoTracking()
            .Where(o => o.Status == OrderStatuses.Paid && o.OrderDate >= start && o.OrderDate < endExclusive)
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new DailyRevenueDto
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(x => x.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();
    }

    public async Task<List<BestSellingProductDto>> GetBestSellingProductsAsync(int topN = 5, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var details = _uow.OrderDetails.Query().AsNoTracking()
            .Where(d => d.Order != null && d.Order.Status == OrderStatuses.Paid);

        if (fromDate.HasValue && toDate.HasValue)
        {
            var (start, endExclusive) = ToRange(fromDate.Value, toDate.Value);
            details = details.Where(d => d.Order!.OrderDate >= start && d.Order.OrderDate < endExclusive);
        }

        return await details
            .GroupBy(d => new
            {
                d.ProductId,
                ProductName = d.Product!.ProductName,
                CategoryName = d.Product.Category!.CategoryName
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
            .ThenByDescending(x => x.TotalSales)
            .Take(Math.Max(1, topN))
            .ToListAsync();
    }

    private static (DateTime Start, DateTime EndExclusive) ToRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate.Date > toDate.Date)
            throw new ValidationException("Ngày bắt đầu không được sau ngày kết thúc.");
        return (fromDate.Date, toDate.Date.AddDays(1));
    }
}
