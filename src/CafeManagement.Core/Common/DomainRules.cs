using System.Text.RegularExpressions;
using CafeManagement.Core.Exceptions;

namespace CafeManagement.Core.Common;

/// <summary>
/// Các quy tắc kiểm tra dữ liệu dùng chung cho mọi thực thể.
/// Giới hạn độ dài khớp với kích thước cột trong CSDL để tránh lỗi "String or binary data would be truncated".
/// </summary>
public static partial class DomainRules
{
    public const string PhonePattern = @"^0\d{9}$";
    public const string PhoneMessage = "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0 (VD: 0912345678).";

    /// <summary>Họ tên: chỉ chữ cái (có dấu tiếng Việt), khoảng trắng và dấu . ' -</summary>
    public const string PersonNamePattern = @"^[\p{L}\p{M}][\p{L}\p{M}\s.'\-]*$";
    public const string PersonNameMessage = "Họ tên chỉ được chứa chữ cái và khoảng trắng (không chứa số hoặc ký tự đặc biệt).";

    /// <summary>Số điện thoại Việt Nam: đúng 10 chữ số, bắt đầu bằng 0.</summary>
    [GeneratedRegex(PhonePattern)]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(PersonNamePattern)]
    private static partial Regex PersonNameRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^[A-Za-z0-9._]+$")]
    private static partial Regex UsernameRegex();

    /// <summary>Cắt khoảng trắng; chuỗi rỗng được chuyển thành null.</summary>
    public static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Bỏ khoảng trắng và các ký tự phân cách thường gặp trong số điện thoại (". - ( )").</summary>
    public static string? NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        var digits = phone.Where(c => !char.IsWhiteSpace(c) && c is not ('.' or '-' or '(' or ')'));
        return new string(digits.ToArray());
    }

    public static void Required(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ValidationException($"{fieldName} không được để trống.");
    }

    public static void MaxLength(string? value, int maxLength, string fieldName)
    {
        if (value is not null && value.Length > maxLength)
            throw new ValidationException($"{fieldName} không được vượt quá {maxLength} ký tự.");
    }

    public static void Phone(string? phone)
    {
        if (!string.IsNullOrEmpty(phone) && !PhoneRegex().IsMatch(phone))
            throw new ValidationException(PhoneMessage);
    }

    /// <summary>Kiểm tra họ tên người (khách hàng, nhân viên): bắt buộc, 2–100 ký tự, chỉ gồm chữ cái.</summary>
    public static void PersonName(string? name, string fieldName)
    {
        Required(name, fieldName);
        string value = name!.Trim();
        if (value.Length < 2)
            throw new ValidationException($"{fieldName} phải có ít nhất 2 ký tự.");
        MaxLength(value, 100, fieldName);
        if (!PersonNameRegex().IsMatch(value))
            throw new ValidationException($"{fieldName}: {PersonNameMessage}");
    }

    /// <summary>Gộp các khoảng trắng liên tiếp thành một ("Nguyễn   Văn  An" → "Nguyễn Văn An").</summary>
    public static string CollapseSpaces(string? value)
        => string.Join(' ', (value ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Email không phân biệt hoa/thường nên lưu dạng chữ thường cho thống nhất.</summary>
    public static string? NormalizeEmail(string? email)
        => NormalizeOptional(email)?.ToLowerInvariant();

    public static void Email(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return;
        MaxLength(email, 100, "Email");
        if (!EmailRegex().IsMatch(email))
            throw new ValidationException("Địa chỉ email không hợp lệ (VD: nhanvien@cafesgu.vn).");
    }

    public static void Username(string? username)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3 || username.Length > 50)
            throw new ValidationException("Tên đăng nhập phải có từ 3 đến 50 ký tự.");
        if (!UsernameRegex().IsMatch(username))
            throw new ValidationException("Tên đăng nhập chỉ gồm chữ không dấu, chữ số, dấu chấm (.) hoặc gạch dưới (_).");
    }
}
