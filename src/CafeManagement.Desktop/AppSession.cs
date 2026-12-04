using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop;

/// <summary>
/// Lưu trữ thông tin phiên đăng nhập hiện tại trên ứng dụng Desktop.
/// Chỉ được thay đổi qua <see cref="SignIn"/> / <see cref="SignOut"/> (đóng gói dữ liệu phiên).
/// </summary>
public static class AppSession
{
    public static User? CurrentUser { get; private set; }

    public static bool IsAuthenticated => CurrentUser != null;

    public static bool IsAdmin =>
        string.Equals(CurrentUser?.Role?.RoleName, RoleNames.Admin, StringComparison.OrdinalIgnoreCase);

    public static string DisplayName => CurrentUser?.FullName ?? string.Empty;

    public static string RoleDisplay => IsAdmin ? "Quản trị viên" : "Nhân viên";

    public static void SignIn(User user) => CurrentUser = user ?? throw new ArgumentNullException(nameof(user));

    public static void SignOut() => CurrentUser = null;
}
