using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class User : BaseEntity
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;

    public Role? Role { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Username) || Username.Trim().Length < 3)
            throw new ValidationException("Tên đăng nhập phải có ít nhất 3 ký tự.");
        if (string.IsNullOrWhiteSpace(FullName))
            throw new ValidationException("Họ tên nhân viên không được để trống.");
        if (string.IsNullOrWhiteSpace(PasswordHash))
            throw new ValidationException("Mật khẩu băm không được để trống.");
        if (RoleId <= 0)
            throw new ValidationException("Vai trò người dùng không hợp lệ.");
    }
}
