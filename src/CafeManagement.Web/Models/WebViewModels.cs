using CafeManagement.Core.Common;
using System.ComponentModel.DataAnnotations;
using CafeManagement.Core.Entities;

namespace CafeManagement.Web.Models;

public class MenuViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public int? SelectedCategoryId { get; set; }
    public string? SelectedCategoryName { get; set; }
    public string? Keyword { get; set; }
}

public class ProductDetailsViewModel
{
    public required Product Product { get; init; }
    public List<Product> Related { get; init; } = new();
}

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CheckoutViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải có từ 2 đến 100 ký tự.")]
    [RegularExpression(@"^\s*[\p{L}\p{M}][\p{L}\p{M}\s.'\-]*$", ErrorMessage = DomainRules.PersonNameMessage)]
    public string CustomerName { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại để quán liên hệ khi đơn sẵn sàng.")]
    [RegularExpression(DomainRules.PhonePattern, ErrorMessage = DomainRules.PhoneMessage)]
    public string? CustomerPhone { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    public string? Note { get; set; }

    public decimal TotalAmount => Items.Sum(x => x.LineTotal);
    public int TotalQuantity => Items.Sum(x => x.Quantity);
}

public class TrackOrderViewModel
{
    public string? Code { get; set; }
    public bool Searched { get; set; }
    public Order? Order { get; set; }
}

public class HttpStatusViewModel
{
    public int StatusCode { get; set; }
    public string Title => StatusCode == 404 ? "Không tìm thấy trang" : "Đã có lỗi xảy ra";
    public string Message => StatusCode == 404
        ? "Món hoặc trang bạn tìm có thể đã ngừng bán, đổi địa chỉ hoặc không tồn tại."
        : "Yêu cầu của bạn chưa thể xử lý. Vui lòng thử lại sau ít phút.";
}
