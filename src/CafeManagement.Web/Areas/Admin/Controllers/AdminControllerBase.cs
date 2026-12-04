using CafeManagement.Core.Exceptions;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

/// <summary>
/// Lớp cơ sở cho mọi trang quản trị: bắt buộc đăng nhập bằng tài khoản nhân viên/quản trị
/// và gom phần xử lý lỗi nghiệp vụ thành thông báo (toast) thân thiện.
/// </summary>
[Area("Admin")]
[Authorize(Policy = AuthPolicies.BackOffice)]
public abstract class AdminControllerBase : Controller
{
    protected int? CurrentUserId => User.GetUserId();

    /// <summary>Chạy một thao tác thay đổi dữ liệu; lỗi nghiệp vụ hiện thành thông báo thay vì trang lỗi.</summary>
    protected async Task<bool> TryAsync(Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            TempData["Success"] = successMessage;
            return true;
        }
        catch (CafeAppException ex)
        {
            TempData["Error"] = ex.Message;
            return false;
        }
    }

    /// <summary>Như <see cref="TryAsync"/> nhưng ghi lỗi vào form (dùng cho trang thêm/sửa).</summary>
    protected async Task<bool> TrySaveAsync(Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            TempData["Success"] = successMessage;
            return true;
        }
        catch (CafeAppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return false;
        }
    }

    protected IActionResult RedirectBack(string? returnUrl, string fallbackAction, object? routeValues = null)
        => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(fallbackAction, routeValues);
}
