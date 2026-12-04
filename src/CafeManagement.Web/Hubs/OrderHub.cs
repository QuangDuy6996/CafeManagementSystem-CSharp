using System.Text.RegularExpressions;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.DTOs;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.SignalR;

namespace CafeManagement.Web.Hubs;

/// <summary>
/// Kênh SignalR đẩy thông báo đơn hàng theo thời gian thực:
/// nhân viên/admin nhận mọi thay đổi (nhóm back-office), khách chỉ nhận thay đổi của các đơn mình đang xem.
/// </summary>
public class OrderHub : Hub
{
    public const string Path = "/hubs/orders";
    public const string BackOfficeGroup = "backoffice";
    private const int MaxWatchedOrders = 50;
    private static readonly Regex OrderCodePattern = new("^[A-Z0-9]{6,30}$", RegexOptions.Compiled);

    public static string OrderGroup(string orderCode) => "order:" + orderCode.Trim().ToUpperInvariant();

    public override async Task OnConnectedAsync()
    {
        if (Context.User?.IsBackOffice() == true)
            await Groups.AddToGroupAsync(Context.ConnectionId, BackOfficeGroup);
        await base.OnConnectedAsync();
    }

    /// <summary>Trình duyệt của khách đăng ký theo dõi các mã đơn đang hiển thị trên trang.</summary>
    public async Task WatchOrders(string[]? orderCodes)
    {
        foreach (string code in (orderCodes ?? Array.Empty<string>()).Take(MaxWatchedOrders))
        {
            string normalized = code?.Trim().ToUpperInvariant() ?? string.Empty;
            if (OrderCodePattern.IsMatch(normalized))
                await Groups.AddToGroupAsync(Context.ConnectionId, OrderGroup(normalized));
        }
    }
}

/// <summary>
/// Cầu nối giữa sự kiện <see cref="IOrderService.OrderStatusChanged"/> (Delegate &amp; Event của tầng nghiệp vụ)
/// và SignalR: mỗi lần đơn được tạo/đổi trạng thái thì đẩy thông báo tới các trình duyệt liên quan.
/// </summary>
public sealed class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hub;
    private readonly ILogger<OrderNotifier> _logger;

    public OrderNotifier(IHubContext<OrderHub> hub, ILogger<OrderNotifier> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public void Attach(IOrderService orderService) => orderService.OrderStatusChanged += OnOrderStatusChanged;

    private void OnOrderStatusChanged(object? sender, OrderChangedEventArgs e) => _ = BroadcastAsync(e);

    private async Task BroadcastAsync(OrderChangedEventArgs e)
    {
        try
        {
            var payload = new { orderId = e.OrderId, orderCode = e.OrderCode, status = e.NewStatus };
            await _hub.Clients.Groups(OrderHub.BackOfficeGroup, OrderHub.OrderGroup(e.OrderCode))
                .SendAsync("orderChanged", payload);
        }
        catch (Exception ex)
        {
            // Thông báo thời gian thực chỉ là tiện ích: lỗi gửi không được làm hỏng thao tác đặt/xử lý đơn.
            _logger.LogWarning(ex, "Không gửi được thông báo SignalR cho đơn {OrderCode}.", e.OrderCode);
        }
    }
}
