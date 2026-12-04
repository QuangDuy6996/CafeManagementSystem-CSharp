using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeManagement.Business.Services;

public class OrderService : IOrderService
{
    private const string AllStatusesFilter = "Tất cả";
    private readonly IUnitOfWork _uow;

    /// <summary>
    /// Event thông báo khi trạng thái đơn hàng thay đổi (vận dụng Delegate & Event trong C#).
    /// </summary>
    public event EventHandler<OrderChangedEventArgs>? OrderStatusChanged;

    public OrderService(IUnitOfWork uow) => _uow = uow;

    private IQueryable<Order> QueryWithDetails() => _uow.Orders.Query()
        .Include(o => o.Table)
        .Include(o => o.User)
        .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
        .AsNoTracking();

    public async Task<List<Order>> GetAllAsync(string? status = null, string? keyword = null)
    {
        var q = QueryWithDetails();

        if (!string.IsNullOrWhiteSpace(status) && status != AllStatusesFilter)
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

    /// <summary>Các đơn đang chờ xác nhận hoặc đang pha chế (cũ nhất lên đầu để xử lý trước).</summary>
    public async Task<List<Order>> GetActiveOrdersAsync()
        => await QueryWithDetails()
            .Where(o => o.Status == OrderStatuses.Pending || o.Status == OrderStatuses.Preparing)
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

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
        DateTime start = fromDate.Date;
        DateTime endExclusive = toDate.Date.AddDays(1);
        var q = QueryWithDetails().Where(o => o.OrderDate >= start && o.OrderDate < endExclusive);

        if (!string.IsNullOrWhiteSpace(status) && status != AllStatusesFilter)
            q = q.Where(o => o.Status == status);

        return await q.OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int orderId)
        => await QueryWithDetails().FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task<Order?> GetByCodeAsync(string? orderCode)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
            return null;

        string code = orderCode.Trim();
        return await QueryWithDetails().FirstOrDefaultAsync(o => o.OrderCode == code);
    }

    public async Task<List<Order>> GetByCustomerPhoneAsync(string? phone)
    {
        string? normalized = DomainRules.NormalizePhone(phone);
        if (normalized == null)
            return new List<Order>();
        return await QueryWithDetails().Where(o => o.CustomerPhone == normalized)
            .OrderByDescending(o => o.OrderDate).ToListAsync();
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        if (order.OrderDetails.Count == 0)
            throw new ValidationException("Đơn hàng phải có ít nhất 1 sản phẩm.");

        // Giá và tình trạng món luôn lấy từ CSDL (không tin dữ liệu giỏ hàng phía client có thể đã cũ).
        order.OrderDetails = await BuildDetailsFromCatalogAsync(order.OrderDetails);
        order.CustomerName = DomainRules.CollapseSpaces(order.CustomerName);
        order.CustomerPhone = DomainRules.NormalizePhone(order.CustomerPhone);
        order.Note = DomainRules.NormalizeOptional(order.Note);
        if (string.IsNullOrWhiteSpace(order.Status))
            order.Status = OrderStatuses.Pending;
        if (string.IsNullOrWhiteSpace(order.OrderCode))
            order.OrderCode = await GenerateOrderCodeAsync();

        order.OrderDate = DateTime.Now;
        order.RecalculateTotal();
        order.Validate();
        DomainRules.PersonName(order.CustomerName, "Họ tên khách hàng");
        if (order.OrderType == OrderTypes.Online && order.CustomerPhone == null)
            throw new ValidationException("Vui lòng nhập số điện thoại để quán liên hệ khi đơn đặt qua Web đã sẵn sàng.");

        if (order.TableId.HasValue)
        {
            var table = await _uow.CafeTables.GetByIdAsync(order.TableId.Value)
                ?? throw new NotFoundException("Bàn", order.TableId.Value);
            if (OrderStatuses.IsActive(order.Status))
                table.Status = TableStatuses.Occupied;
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

        if (order.Status == newStatus)
            throw new BusinessRuleException($"Đơn hàng {order.OrderCode} đang ở trạng thái '{newStatus}'.");
        if (OrderStatuses.IsFinal(order.Status))
            throw new BusinessRuleException($"Đơn hàng {order.OrderCode} đã ở trạng thái '{order.Status}' nên không thể thay đổi nữa.");
        if (!OrderStatuses.CanTransition(order.Status, newStatus))
            throw new BusinessRuleException($"Không thể chuyển đơn hàng từ '{order.Status}' về '{newStatus}'.");

        order.Status = newStatus;
        if (processedByUserId.HasValue)
            order.UserId = processedByUserId.Value;

        // Đơn kết thúc → trả bàn về "Trống" nếu bàn không còn đơn nào khác đang phục vụ.
        if (order.TableId.HasValue && OrderStatuses.IsFinal(newStatus))
        {
            int tableId = order.TableId.Value;
            bool tableStillBusy = await _uow.Orders.Query().AnyAsync(o =>
                o.TableId == tableId && o.OrderId != orderId &&
                (o.Status == OrderStatuses.Pending || o.Status == OrderStatuses.Preparing));

            var table = tableStillBusy ? null : await _uow.CafeTables.GetByIdAsync(tableId);
            if (table != null)
                table.Status = TableStatuses.Available;
        }

        await _uow.SaveChangesAsync();

        OrderStatusChanged?.Invoke(this, new OrderChangedEventArgs(order.OrderId, order.OrderCode, order.Status));
    }

    public async Task CancelByCustomerAsync(string orderCode, string? customerPhone)
    {
        string? phone = DomainRules.NormalizePhone(customerPhone);
        string code = orderCode?.Trim() ?? string.Empty;
        var order = await _uow.Orders.Query().AsNoTracking().FirstOrDefaultAsync(o => o.OrderCode == code);

        // Không tiết lộ đơn của người khác: sai chủ đơn cũng báo "không tìm thấy".
        if (order == null || phone == null || order.CustomerPhone != phone)
            throw new BusinessRuleException($"Không tìm thấy đơn hàng {code} trong tài khoản của bạn.");
        if (order.Status != OrderStatuses.Pending)
            throw new BusinessRuleException(order.Status == OrderStatuses.Cancelled
                ? $"Đơn hàng {order.OrderCode} đã được hủy trước đó."
                : $"Đơn hàng {order.OrderCode} đã được quán xác nhận ({order.Status}) nên không thể tự hủy. Vui lòng liên hệ quầy.");

        await UpdateStatusAsync(order.OrderId, OrderStatuses.Cancelled);
    }

    /// <summary>
    /// Gộp các dòng trùng món, kiểm tra món còn bán và áp giá hiện hành từ CSDL.
    /// </summary>
    private async Task<List<OrderDetail>> BuildDetailsFromCatalogAsync(IEnumerable<OrderDetail> requested)
    {
        var lines = requested
            .GroupBy(d => d.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var ids = lines.Select(l => l.ProductId).ToList();
        var products = await _uow.Products.Query().AsNoTracking()
            .Include(p => p.Category)
            .Where(p => ids.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId);

        var details = new List<OrderDetail>();
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                throw new BusinessRuleException($"Sản phẩm mã {line.ProductId} không còn tồn tại trong thực đơn.");
            if (!product.IsAvailable || product.Category is { IsActive: false })
                throw new BusinessRuleException($"Món '{product.ProductName}' hiện đã ngừng bán. Vui lòng xóa món này khỏi giỏ hàng.");

            details.Add(new OrderDetail { ProductId = product.ProductId, Quantity = line.Quantity, UnitPrice = product.Price });
        }

        return details;
    }

    /// <summary>Sinh mã đơn dạng ORD + yyMMdd + 5 chữ số ngẫu nhiên (VD: ORD26120448213), đảm bảo không trùng.</summary>
    private async Task<string> GenerateOrderCodeAsync()
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            string code = $"ORD{DateTime.Now:yyMMdd}{Random.Shared.Next(10000, 100000)}";
            if (!await _uow.Orders.Query().AnyAsync(o => o.OrderCode == code))
                return code;
        }

        return $"ORD{DateTime.Now:yyMMddHHmmssfff}{Random.Shared.Next(100, 1000)}";
    }
}
