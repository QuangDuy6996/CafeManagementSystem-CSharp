using System.Globalization;

namespace CafeManagement.Core.Common;

/// <summary>
/// Định dạng hiển thị thống nhất cho cả Web và Desktop (tiền VNĐ, ngày giờ kiểu Việt Nam).
/// </summary>
public static class Formatting
{
    public static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    /// <summary>Ví dụ: 103000 → "103.000 đ".</summary>
    public static string ToVnd(this decimal amount) => amount.ToString("#,##0", Vietnamese) + " đ";

    /// <summary>Ví dụ: "04/12/2026 14:30".</summary>
    public static string ToVnDateTime(this DateTime value) => value.ToString("dd/MM/yyyy HH:mm", Vietnamese);
}
