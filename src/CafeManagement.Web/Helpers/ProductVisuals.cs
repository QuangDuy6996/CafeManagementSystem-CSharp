using CafeManagement.Core.Constants;

namespace CafeManagement.Web.Helpers;

/// <summary>
/// Các tiện ích hiển thị cho giao diện Web: biểu tượng theo danh mục, màu nền ảnh món, nhãn trạng thái.
/// </summary>
public static class ProductVisuals
{
    public static string Emoji(string? categoryName)
    {
        string name = (categoryName ?? string.Empty).ToLowerInvariant();
        if (name.Contains("bánh")) return "🍰";
        if (name.Contains("matcha") || name.Contains("đá xay")) return "🥤";
        if (name.Contains("trà")) return "🍹";
        if (name.Contains("sinh tố") || name.Contains("nước ép")) return "🍓";
        return "☕";
    }

    public static string ThemeClass(int categoryId) => $"thumb-theme-{(Math.Abs(categoryId) % 5) + 1}";

    /// <summary>Chỉ hiển thị ảnh khi file thực sự tồn tại trong wwwroot (hoặc là URL tuyệt đối) để tránh ảnh vỡ.</summary>
    public static bool HasImage(IWebHostEnvironment env, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return false;
        if (imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            return true;
        return imageUrl.StartsWith('/') && env.WebRootFileProvider.GetFileInfo(imageUrl).Exists;
    }

    public static string StatusClass(string status) => status switch
    {
        OrderStatuses.Pending => "status-pending",
        OrderStatuses.Preparing => "status-preparing",
        OrderStatuses.Paid => "status-paid",
        OrderStatuses.Cancelled => "status-cancelled",
        _ => "status-pending"
    };

    /// <summary>Ẩn bớt họ tên khách trên trang tra cứu công khai. VD: "Hoàng Mỹ Linh" → "H. M. Linh".</summary>
    public static string MaskName(string? fullName)
    {
        var parts = (fullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length <= 1)
            return parts.FirstOrDefault() ?? "Khách hàng";
        return string.Join(' ', parts[..^1].Select(p => $"{char.ToUpper(p[0])}.")) + " " + parts[^1];
    }
}
