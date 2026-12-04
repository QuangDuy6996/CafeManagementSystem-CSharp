using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class CafeTable
{
    public const int MaxCapacity = 20;
    public static readonly string[] AllowedStatuses = TableStatuses.All;

    public int TableId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string Area { get; set; } = "Tầng 1";
    public int Capacity { get; set; } = 2;
    public string Status { get; set; } = TableStatuses.Available;

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public void Validate()
    {
        DomainRules.Required(TableName, "Tên bàn");
        DomainRules.MaxLength(TableName, 50, "Tên bàn");
        DomainRules.Required(Area, "Khu vực");
        DomainRules.MaxLength(Area, 50, "Khu vực");
        if (Capacity <= 0 || Capacity > MaxCapacity)
            throw new ValidationException($"Sức chứa bàn phải từ 1 đến {MaxCapacity} người.");
        if (!AllowedStatuses.Contains(Status))
            throw new ValidationException($"Trạng thái bàn không hợp lệ. Chỉ chấp nhận: {string.Join(", ", AllowedStatuses)}.");
    }
}
