using System.ComponentModel;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;
using CafeManagement.Desktop.UI;

namespace CafeManagement.Desktop.Forms;

[DesignerCategory("Code")]
public partial class OrderManagementForm : BaseForm
{
    private sealed record OrderRow(int OrderId, string OrderCode, string CustomerName, string OrderType, string TableName,
        DateTime OrderDate, decimal TotalAmount, string Status);

    private sealed record DetailRow(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

    private const string AllStatusesText = "Tất cả trạng thái";

    private readonly IOrderService _orderService;
    private List<Order> _orders = new();

    public OrderManagementForm(IOrderService orderService)
    {
        _orderService = orderService;
        InitializeComponent();
        BusyTargets = new Control[] { pnlActions, btnRefresh };

        cboStatus.Items.Add(AllStatusesText);
        cboStatus.Items.AddRange(OrderStatuses.All);
        cboStatus.SelectedIndex = 0;

        // Delegate & Event: lắng nghe sự kiện thay đổi trạng thái do tầng nghiệp vụ phát ra.
        _orderService.OrderStatusChanged += OrderService_OrderStatusChanged;
        FormClosed += (_, _) =>
        {
            _orderService.OrderStatusChanged -= OrderService_OrderStatusChanged;
            autoRefreshTimer.Stop();
        };

        WireEvents();
    }

    /// <summary>Đơn hàng được chọn sẵn khi mở màn hình (VD: nhấp đúp từ màn hình Tổng quan).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? InitialOrderId { get; set; }

    private string? SelectedStatusFilter => cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

    private Order? SelectedOrder => dgvOrders.SelectedItem<OrderRow>() is { } row
        ? _orders.FirstOrDefault(o => o.OrderId == row.OrderId)
        : null;

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            await RunAsync(() => LoadOrdersAsync(InitialOrderId));
            autoRefreshTimer.Enabled = chkAutoRefresh.Checked;
        };

        cboStatus.SelectedIndexChanged += async (_, _) => await RunAsync(() => LoadOrdersAsync());
        searchBox.SearchChanged += async (_, _) => await RunAsync(() => LoadOrdersAsync());
        btnRefresh.Click += async (_, _) => await RunAsync(() => LoadOrdersAsync(), "Đã làm mới danh sách đơn hàng.");
        chkAutoRefresh.CheckedChanged += (_, _) => autoRefreshTimer.Enabled = chkAutoRefresh.Checked;
        autoRefreshTimer.Tick += async (_, _) => await RunSilentlyAsync(() => LoadOrdersAsync());
        dgvOrders.SelectedItemChanged += (_, _) => ShowSelectedOrder();

        btnPrepare.Click += async (_, _) => await ChangeStatusAsync(OrderStatuses.Preparing);
        btnPay.Click += async (_, _) => await ChangeStatusAsync(OrderStatuses.Paid);
        btnCancel.Click += async (_, _) => await ChangeStatusAsync(OrderStatuses.Cancelled);
        btnPrint.Click += (_, _) => PrintSelectedOrder();
    }

    private void PrintSelectedOrder()
    {
        if (SelectedOrder is { } order)
            InvoicePrinter.ShowPreview(this, order);
    }

    protected override bool HandleShortcut(Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5:
                btnRefresh.PerformClick();
                return true;
            case Keys.Control | Keys.F:
                searchBox.FocusInput();
                return true;
            case Keys.Control | Keys.P:
                PrintSelectedOrder();
                return true;
            default:
                return false;
        }
    }

    // ------------------------------------------------------------------ Dữ liệu

    private async Task LoadOrdersAsync(int? selectOrderId = null)
    {
        string? status;
        string keyword;
        // Nếu người dùng đổi bộ lọc trong lúc đang tải thì tải lại theo bộ lọc mới nhất.
        do
        {
            status = SelectedStatusFilter;
            keyword = searchBox.Keyword;
            _orders = await _orderService.GetAllAsync(status, keyword);
        } while (status != SelectedStatusFilter || keyword != searchBox.Keyword);

        var rows = _orders.Select(o => new OrderRow(
            o.OrderId,
            o.OrderCode,
            o.CustomerName,
            o.OrderType,
            o.Table?.TableName ?? "—",
            o.OrderDate,
            o.TotalAmount,
            o.Status)).ToList();
        dgvOrders.Bind(rows, r => r.OrderId, selectOrderId);

        int activeCount = _orders.Count(o => OrderStatuses.IsActive(o.Status));
        listHeader.SubtitleLabel.Text = $"{_orders.Count} đơn hàng  ·  {activeCount} đơn đang chờ xử lý";
    }

    private void ShowSelectedOrder()
    {
        var order = SelectedOrder;
        pnlDetailContent.Visible = order != null;
        lblPlaceholder.Visible = order == null;
        if (order == null)
            return;

        lblOrderCode.Text = order.OrderCode;
        badgeStatus.SetStatus(order.Status, Theme.OrderStatusColor(order.Status));
        lblOrderMeta.Text = $"{order.OrderType}  ·  Đặt lúc {order.OrderDate.ToVnDateTime()}";
        lblCustomer.Text = order.CustomerName;
        lblPhone.Text = order.CustomerPhone ?? "—";
        lblTable.Text = order.Table?.TableName ?? "Không dùng bàn";
        lblStaff.Text = order.User?.FullName ?? "Chưa có";
        lblNote.Text = string.IsNullOrWhiteSpace(order.Note) ? "—" : order.Note;
        lblTotal.Text = order.TotalAmount.ToVnd();

        var details = order.OrderDetails
            .Select(d => new DetailRow(d.ProductId, d.Product?.ProductName ?? $"Sản phẩm #{d.ProductId}",
                d.Quantity, d.UnitPrice, d.Quantity * d.UnitPrice))
            .ToList();
        dgvDetails.Bind(details, d => d.ProductId);

        // Chỉ bật các nút chuyển trạng thái hợp lệ theo quy trình: Chờ xác nhận → Đang pha chế → Đã thanh toán.
        btnPrepare.Enabled = OrderStatuses.CanTransition(order.Status, OrderStatuses.Preparing);
        btnPay.Enabled = OrderStatuses.CanTransition(order.Status, OrderStatuses.Paid);
        btnCancel.Enabled = OrderStatuses.CanTransition(order.Status, OrderStatuses.Cancelled);
    }

    private async Task ChangeStatusAsync(string newStatus)
    {
        var order = SelectedOrder;
        if (order == null)
            return;

        string? question = newStatus switch
        {
            OrderStatuses.Paid => $"Xác nhận khách đã thanh toán {order.TotalAmount.ToVnd()} cho đơn {order.OrderCode}?",
            OrderStatuses.Cancelled => $"Hủy đơn {order.OrderCode} của khách {order.CustomerName}?\nĐơn đã hủy sẽ không thể khôi phục.",
            _ => null
        };
        if (question != null && !Confirm(question))
            return;

        await RunAsync(async () =>
        {
            await _orderService.UpdateStatusAsync(order.OrderId, newStatus, AppSession.CurrentUser?.UserId);
            await LoadOrdersAsync(order.OrderId);
        });
    }

    private void OrderService_OrderStatusChanged(object? sender, OrderChangedEventArgs e)
    {
        if (IsDisposed)
            return;
        if (InvokeRequired)
        {
            BeginInvoke(() => OrderService_OrderStatusChanged(sender, e));
            return;
        }
        ShowSuccess($"Đơn {e.OrderCode} đã chuyển sang \"{e.NewStatus}\" lúc {DateTime.Now:HH:mm:ss}.");
    }
}
