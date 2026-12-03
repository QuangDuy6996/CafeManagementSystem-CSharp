using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class Order : BaseEntity
{
    public static readonly string[] AllowedTypes = { "Tại quán", "Mang về", "Đặt Web" };
    public static readonly string[] AllowedStatuses = { "Chờ xác nhận", "Đang pha chế", "Đã thanh toán", "Đã hủy" };

    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int? TableId { get; set; }
    public int? UserId { get; set; }
    public string CustomerName { get; set; } = "Khách lẻ";
    public string? CustomerPhone { get; set; }
    public string OrderType { get; set; } = "Tại quán";
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Chờ xác nhận";
    public string? Note { get; set; }

    public CafeTable? Table { get; set; }
    public User? User { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    /// <summary>
    /// Tính tổng tiền đơn hàng từ danh sách chi tiết bằng LINQ.
    /// </summary>
    public decimal RecalculateTotal()
    {
        TotalAmount = OrderDetails.Sum(d => d.Quantity * d.UnitPrice);
        return TotalAmount;
    }

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(OrderCode))
            throw new ValidationException("Mã đơn hàng không được để trống.");
        if (string.IsNullOrWhiteSpace(CustomerName))
            throw new ValidationException("Tên khách hàng không được để trống.");
        if (!AllowedTypes.Contains(OrderType))
            throw new ValidationException("Loại đơn hàng không hợp lệ.");
        if (!AllowedStatuses.Contains(Status))
            throw new ValidationException("Trạng thái đơn hàng không hợp lệ.");
        if (OrderDetails.Count == 0)
            throw new ValidationException("Đơn hàng phải có ít nhất 1 sản phẩm.");
        foreach (var item in OrderDetails)
            item.Validate();
    }
}
