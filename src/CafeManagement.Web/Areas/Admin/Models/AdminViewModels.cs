using System.ComponentModel.DataAnnotations;
using CafeManagement.Core.Common;
using CafeManagement.Core.DTOs;
using CafeManagement.Core.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManagement.Web.Areas.Admin.Models;

public class DashboardViewModel
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public List<Order> ActiveOrders { get; set; } = new();
    public List<BestSellingProductDto> BestSellers { get; set; } = new();
    public List<DailyRevenueDto> Last7Days { get; set; } = new();
}

public class OrderListViewModel
{
    public List<Order> Orders { get; set; } = new();
    public string? Status { get; set; }
    public string? Keyword { get; set; }
}

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? Keyword { get; set; }
}

public class ProductFormModel
{
    public int ProductId { get; set; }

    [Display(Name = "Tên món")]
    [Required(ErrorMessage = "Vui lòng nhập tên món.")]
    [StringLength(150, ErrorMessage = "Tên món tối đa 150 ký tự.")]
    public string ProductName { get; set; } = string.Empty;

    [Display(Name = "Danh mục")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int CategoryId { get; set; }

    [Display(Name = "Giá bán (VNĐ)")]
    [Range(typeof(decimal), "1000", "10000000", ErrorMessage = "Giá bán phải từ 1.000 đ đến 10.000.000 đ.")]
    public decimal Price { get; set; } = 25_000;

    [Display(Name = "Mô tả")]
    [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
    public string? Description { get; set; }

    [Display(Name = "Đường dẫn ảnh")]
    [StringLength(500, ErrorMessage = "Đường dẫn ảnh tối đa 500 ký tự.")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Ảnh món (JPG, PNG, WEBP, GIF – tối đa 2 MB)")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Xóa ảnh hiện tại")]
    public bool RemoveImage { get; set; }

    [Display(Name = "Đang kinh doanh (hiển thị trên Web)")]
    public bool IsAvailable { get; set; } = true;

    public List<SelectListItem> CategoryOptions { get; set; } = new();
}

public class CategoryRowViewModel
{
    public required Category Category { get; init; }
    public int ProductCount { get; init; }
}

public class CategoryFormModel
{
    public int CategoryId { get; set; }

    [Display(Name = "Tên danh mục")]
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
    public string CategoryName { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [StringLength(255, ErrorMessage = "Mô tả tối đa 255 ký tự.")]
    public string? Description { get; set; }

    [Display(Name = "Đang hoạt động (hiển thị trên Web)")]
    public bool IsActive { get; set; } = true;
}

public class TableFormModel
{
    public int TableId { get; set; }

    [Display(Name = "Tên bàn")]
    [Required(ErrorMessage = "Vui lòng nhập tên bàn.")]
    [StringLength(50, ErrorMessage = "Tên bàn tối đa 50 ký tự.")]
    public string TableName { get; set; } = string.Empty;

    [Display(Name = "Khu vực")]
    [Required(ErrorMessage = "Vui lòng nhập khu vực.")]
    [StringLength(50, ErrorMessage = "Khu vực tối đa 50 ký tự.")]
    public string Area { get; set; } = "Tầng 1";

    [Display(Name = "Sức chứa (số chỗ)")]
    [Range(1, CafeTable.MaxCapacity, ErrorMessage = "Sức chứa phải từ 1 đến 20 người.")]
    public int Capacity { get; set; } = 4;

    [Display(Name = "Trạng thái")]
    public string Status { get; set; } = Core.Constants.TableStatuses.Available;

    public List<string> ExistingAreas { get; set; } = new();
}

public class UserListViewModel
{
    public List<User> Users { get; set; } = new();
    public bool ShowCustomers { get; set; }
}

public class UserFormModel
{
    public int UserId { get; set; }
    public bool IsCustomer { get; set; }

    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [RegularExpression(@"^[A-Za-z0-9._]{3,50}$", ErrorMessage = "Tên đăng nhập gồm 3–50 ký tự: chữ không dấu, số, dấu chấm hoặc gạch dưới.")]
    public string Username { get; set; } = string.Empty;

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải có từ 2 đến 100 ký tự.")]
    [RegularExpression(@"^\s*[\p{L}\p{M}][\p{L}\p{M}\s.'\-]*$", ErrorMessage = DomainRules.PersonNameMessage)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [RegularExpression(DomainRules.PhonePattern, ErrorMessage = DomainRules.PhoneMessage)]
    public string? Phone { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Vai trò")]
    public int RoleId { get; set; }

    [Display(Name = "Mật khẩu")]
    [StringLength(100)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Display(Name = "Đang kích hoạt (được phép đăng nhập)")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> RoleOptions { get; set; } = new();
}

public class ReportViewModel
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public List<DailyRevenueDto> Days { get; set; } = new();
    public List<BestSellingProductDto> BestSellers { get; set; } = new();
    public decimal TotalRevenue => Days.Sum(d => d.Revenue);
    public int TotalOrders => Days.Sum(d => d.OrderCount);
    public decimal AverageOrder => TotalOrders == 0 ? 0 : Math.Round(TotalRevenue / TotalOrders);
    public string? Error { get; set; }
}
