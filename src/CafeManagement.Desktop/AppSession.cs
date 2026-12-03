using CafeManagement.Core.Entities;

namespace CafeManagement.Desktop;

/// <summary>
/// Lưu trữ thông tin phiên đăng nhập hiện tại trên ứng dụng Desktop.
/// </summary>
public static class AppSession
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role?.RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
}
