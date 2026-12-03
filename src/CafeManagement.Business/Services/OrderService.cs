using CafeManagement.Business.Interfaces;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;

    /// <summary>
    /// Event thông báo khi trạng thái đơn hàng thay đổi (vận dụng Delegate & Event trong C#).
    /// </summary>
    public event EventHandler<OrderChangedEventArgs>? OrderStatusChanged;

    public OrderService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Order>> GetAllAsync(string? status = null, string? keyword = null)
    {
        var q = _uow.Orders.Query()
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả")
            q = q.Where(o => o.Status == status);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string kw = keyword.Trim();
            q = q.Where(o => o.OrderCode.Contains(kw)
                          || o.CustomerName.Contains(kw)
                          || (o.CustomerPhone != null && o.CustomerPhone.Contains(kw)));
        }

        return await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    /// <summary>
    /// Method Overloading 1: Tìm kiếm đơn hàng theo từ khóa.
    /// </summary>
    public Task<List<Order>> SearchOrdersAsync(string keyword)
        => GetAllAsync(status: null, keyword: keyword);

    /// <summary>
    /// Method Overloading 2: Tìm kiếm đơn hàng theo khoảng thời gian và trạng thái.
    /// </summary>
    public async Task<List<Order>> SearchOrdersAsync(DateTime fromDate, DateTime toDate, string? status = null)
    {
        DateTime end = toDate.Date.AddDays(1).AddTicks(-1);
        var q = _uow.Orders.Query()
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .AsNoTracking()
            .Where(o => o.OrderDate >= fromDate.Date && o.OrderDate <= end);

        if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả")
            q = q.Where(o => o.Status == status);

        return await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int orderId)
        => await _uow.Orders.Query()
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task<Order?> GetByCodeAsync(string orderCode)
        => await _uow.Orders.Query()
            .Include(o => o.Table)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderCode == orderCode.Trim());

    public async Task<Order> CreateOrderAsync(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.OrderCode))
            order.OrderCode = $"ORD{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(10, 99)}";

        order.OrderDate = DateTime.Now;
        order.RecalculateTotal();
        order.Validate();

        if (order.TableId.HasValue)
        {
            var table = await _uow.CafeTables.GetByIdAsync(order.TableId.Value);
            if (table != null && order.Status != "Đã thanh toán")
            {
                table.Status = "Đang phục vụ";
                _uow.CafeTables.Update(table);
            }
        }

        await _uow.Orders.AddAsync(order);
        await _uow.SaveChangesAsync();

        OrderStatusChanged?.Invoke(this, new OrderChangedEventArgs(order.OrderId, order.OrderCode, order.Status));
        return order;
    }

    public async Task UpdateStatusAsync(int orderId, string newStatus, int? processedByUserId = null)
    {
        if (!Order.AllowedStatuses.Contains(newStatus))
            throw new ValidationException("Trạng thái đơn hàng mới không hợp lệ.");

        var order = await _uow.Orders.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Đơn hàng", orderId);

        if (order.Status == "Đã hủy")
            throw new BusinessRuleException("Không thể thay đổi trạng thái của đơn hàng đã hủy.");

        order.Status = newStatus;
        if (processedByUserId.HasValue)
            order.UserId = processedByUserId.Value;

        if (order.TableId.HasValue && (newStatus == "Đã thanh toán" || newStatus == "Đã hủy"))
        {
            var table = await _uow.CafeTables.GetByIdAsync(order.TableId.Value);
            if (table != null)
            {
                table.Status = "Trống";
                _uow.CafeTables.Update(table);
            }
        }

        _uow.Orders.Update(order);
        await _uow.SaveChangesAsync();

        OrderStatusChanged?.Invoke(this, new OrderChangedEventArgs(order.OrderId, order.OrderCode, order.Status));
    }
}
