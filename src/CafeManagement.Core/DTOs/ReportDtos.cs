namespace CafeManagement.Core.DTOs;

public class DailyRevenueDto
{
    public DateTime Date { get; set; }
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class BestSellingProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public decimal TotalSales { get; set; }
}

public class DashboardSummaryDto
{
    public int TotalProducts { get; set; }
    public int TotalTables { get; set; }
    public int AvailableTables { get; set; }
    public int PendingOrders { get; set; }
    public int TodayPaidOrders { get; set; }
    public decimal TodayRevenue { get; set; }
    public decimal TotalPaidRevenue { get; set; }
}

public class OrderChangedEventArgs : EventArgs
{
    public int OrderId { get; }
    public string OrderCode { get; }
    public string NewStatus { get; }

    public OrderChangedEventArgs(int orderId, string orderCode, string newStatus)
    {
        OrderId = orderId;
        OrderCode = orderCode;
        NewStatus = newStatus;
    }
}
