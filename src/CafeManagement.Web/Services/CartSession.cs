using System.Text.Json;
using CafeManagement.Web.Models;

namespace CafeManagement.Web.Services;

/// <summary>
/// Quản lý giỏ hàng và mã đơn vừa đặt của khách, lưu trong Session phía máy chủ.
/// </summary>
public class CartSession
{
    private const string CartKey = "CAFE_CART";
    private const string LastOrderKey = "CAFE_LAST_ORDER";
    private readonly IHttpContextAccessor _accessor;

    public CartSession(IHttpContextAccessor accessor) => _accessor = accessor;

    private ISession Session => _accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session chưa được cấu hình cho request hiện tại.");

    public List<CartItemViewModel> GetItems()
    {
        string? json = Session.GetString(CartKey);
        if (string.IsNullOrEmpty(json))
            return new List<CartItemViewModel>();

        try
        {
            return JsonSerializer.Deserialize<List<CartItemViewModel>>(json) ?? new List<CartItemViewModel>();
        }
        catch (JsonException)
        {
            return new List<CartItemViewModel>();
        }
    }

    public void Save(List<CartItemViewModel> items)
    {
        if (items.Count == 0)
            Session.Remove(CartKey);
        else
            Session.SetString(CartKey, JsonSerializer.Serialize(items));
    }

    public void Clear() => Session.Remove(CartKey);

    /// <summary>Tổng số phần trong giỏ (hiển thị trên biểu tượng giỏ hàng).</summary>
    public int TotalQuantity => GetItems().Sum(i => i.Quantity);

    /// <summary>Mã đơn vừa đặt trong phiên này – chỉ phiên đặt hàng mới xem được trang xác nhận đầy đủ.</summary>
    public string? LastOrderCode
    {
        get => Session.GetString(LastOrderKey);
        set
        {
            if (value is null) Session.Remove(LastOrderKey);
            else Session.SetString(LastOrderKey, value);
        }
    }
}
