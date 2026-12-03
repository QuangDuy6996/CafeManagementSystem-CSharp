using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class CafeTable
{
    public static readonly string[] AllowedStatuses = { "Trống", "Đang phục vụ", "Đã đặt" };

    public int TableId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string Area { get; set; } = "Tầng 1";
    public int Capacity { get; set; } = 2;
    public string Status { get; set; } = "Trống";

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TableName))
            throw new ValidationException("Tên bàn không được để trống.");
        if (Capacity <= 0 || Capacity > 20)
            throw new ValidationException("Sức chứa bàn phải từ 1 đến 20 người.");
        if (!AllowedStatuses.Contains(Status))
            throw new ValidationException($"Trạng thái bàn không hợp lệ. Chỉ chấp nhận: {string.Join(", ", AllowedStatuses)}.");
    }
}
