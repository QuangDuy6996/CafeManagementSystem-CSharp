using CafeManagement.Core.Common;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Entities;

public class User : BaseEntity
{
    public const int MinPasswordLength = 6;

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
        DomainRules.Username(Username);
        DomainRules.PersonName(FullName, "Họ tên nhân viên");
        DomainRules.MaxLength(FullName, 100, "Họ tên nhân viên");
        DomainRules.Phone(Phone);
        DomainRules.Email(Email);
        if (string.IsNullOrWhiteSpace(PasswordHash))
            throw new ValidationException("Mật khẩu băm không được để trống.");
        if (RoleId <= 0)
            throw new ValidationException("Vai trò người dùng không hợp lệ.");
    }

    /// <summary>Kiểm tra độ mạnh tối thiểu của mật khẩu (trước khi băm).</summary>
    public static void ValidatePlainPassword(string? plainPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < MinPasswordLength)
            throw new ValidationException($"Mật khẩu phải có ít nhất {MinPasswordLength} ký tự.");
        if (plainPassword.Length > 100)
            throw new ValidationException("Mật khẩu không được vượt quá 100 ký tự.");
        if (plainPassword.Any(char.IsWhiteSpace))
            throw new ValidationException("Mật khẩu không được chứa khoảng trắng.");
        if (!plainPassword.Any(char.IsLetter) || !plainPassword.Any(char.IsDigit))
            throw new ValidationException("Mật khẩu phải có cả chữ cái và chữ số (VD: Cafe2026).");
    }
}
