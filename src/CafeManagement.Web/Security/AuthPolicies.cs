using System.Security.Claims;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;

namespace CafeManagement.Web.Security;

/// <summary>Tên các chính sách phân quyền dùng với [Authorize(Policy = ...)].</summary>
public static class AuthPolicies
{
    /// <summary>Nhân viên hoặc quản trị viên (khu vực /Admin).</summary>
    public const string BackOffice = "BackOffice";

    /// <summary>Chỉ quản trị viên (nhân viên, danh mục, báo cáo...).</summary>
    public const string AdminOnly = "AdminOnly";

    public const string UserIdClaim = "uid";
    public const string PhoneClaim = ClaimTypes.MobilePhone;

    public static ClaimsPrincipal CreatePrincipal(User user)
    {
        var claims = new List<Claim>
        {
            new(UserIdClaim, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.GivenName, user.FullName),
            new(ClaimTypes.Role, user.Role?.RoleName ?? RoleNames.Customer)
        };
        if (!string.IsNullOrEmpty(user.Phone))
            claims.Add(new Claim(PhoneClaim, user.Phone));
        if (!string.IsNullOrEmpty(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Cookies"));
    }

    public static int? GetUserId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirstValue(UserIdClaim), out int id) ? id : null;

    public static string DisplayName(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.GivenName) ?? user.Identity?.Name ?? string.Empty;

    public static bool IsBackOffice(this ClaimsPrincipal user)
        => user.IsInRole(RoleNames.Admin) || user.IsInRole(RoleNames.Staff);
}
