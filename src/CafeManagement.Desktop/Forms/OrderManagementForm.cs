using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Desktop.Forms;

public partial class OrderManagementForm : Form
{
    private readonly IOrderService _orderService;
    private List<Order> _orders = new();
    private int _selectedOrderId;

    public OrderManagementForm(IOrderService orderService)
    {
        _orderService = orderService;
        _orderService.OrderStatusChanged += (_, args) =>
        {
            lblEventLog.Text = $"Cập nhật gần nhất: Đơn {args.OrderCode} -> {args.NewStatus} ({DateTime.Now:HH:mm:ss})";
        };
        InitializeComponent();
        Load += async (_, _) => await LoadOrdersAsync();
    }

    private async Task LoadOrdersAsync()
    {
        _orders = await _orderService.GetAllAsync(cboFilterStatus.Text, txtSearch.Text);
        dgvOrders.DataSource = _orders.Select(o => new
        {
            o.OrderId,
            o.OrderCode,
            o.CustomerName,
            o.OrderType,
            Table = o.Table?.TableName ?? "Web / Mang về",
            o.OrderDate,
            o.TotalAmount,
            o.Status
        }).ToList();
    }

    private void DgvOrders_SelectionChanged(object? s, EventArgs e)
    {
        if (dgvOrders.CurrentRow == null) return;
        _selectedOrderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
        var order = _orders.FirstOrDefault(o => o.OrderId == _selectedOrderId);
        if (order == null) return;

        cboNewStatus.SelectedItem = order.Status;
        dgvDetails.DataSource = order.OrderDetails.Select(d => new
        {
            Product = d.Product?.ProductName ?? $"SP #{d.ProductId}",
            d.Quantity,
            d.UnitPrice,
            LineTotal = d.Quantity * d.UnitPrice
        }).ToList();
    }

    private async void BtnUpdateStatus_Click(object? s, EventArgs e)
    {
        if (_selectedOrderId <= 0) return;
        try
        {
            await _orderService.UpdateStatusAsync(_selectedOrderId, cboNewStatus.Text, AppSession.CurrentUser?.UserId);
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadOrdersAsync();
        }
        catch (CafeAppException ex) { MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async void BtnSearch_Click(object? s, EventArgs e) => await LoadOrdersAsync();
}
