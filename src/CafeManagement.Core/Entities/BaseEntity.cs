namespace CafeManagement.Core.Entities;

/// <summary>
/// Lớp trừu tượng gốc thể hiện tính Trừu tượng (Abstraction) và Kế thừa (Inheritance).
/// Mọi thực thể nghiệp vụ có thể ghi đè phương thức Validate() để kiểm tra ràng buộc dữ liệu.
/// </summary>
public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Phương thức trừu tượng bắt buộc các lớp con cài đặt quy tắc kiểm tra dữ liệu hợp lệ.
    /// </summary>
    public abstract void Validate();
}
