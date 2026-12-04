using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Common;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Web.Models;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

/// <summary>Đăng nhập, đăng ký (khách hàng), hồ sơ cá nhân và lịch sử đơn hàng.</summary>
public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly IOrderService _orderService;

    public AccountController(IAuthService authService, IOrderService orderService)
    {
        _authService = authService;
        _orderService = orderService;
    }

    // ------------------------------------------------------------------ Đăng nhập / đăng xuất

    [HttpGet]
    public IActionResult Login(string? returnUrl = null, string? reason = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectAfterLogin(returnUrl, User.IsBackOffice());
        if (reason == "cart" || returnUrl?.StartsWith("/Cart", StringComparison.OrdinalIgnoreCase) == true)
            TempData["Warning"] = "Vui lòng đăng nhập hoặc đăng ký tài khoản để thêm món vào giỏ và đặt hàng.";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var user = await _authService.LoginAsync(model.Username, model.Password);
            await SignInAsync(user, model.RememberMe);
            TempData["Success"] = $"Xin chào, {user.FullName}!";
            return RedirectAfterLogin(model.ReturnUrl, RoleNames.IsBackOffice(user.Role?.RoleName));
        }
        catch (CafeAppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Password = string.Empty;
            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "Bạn đã đăng xuất.";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    // ------------------------------------------------------------------ Đăng ký (khách hàng)

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var customer = new User
            {
                Username = model.Username,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email
            };
            await _authService.RegisterCustomerAsync(customer, model.Password);

            // Đăng nhập luôn sau khi đăng ký (nạp lại để có thông tin vai trò).
            var user = await _authService.LoginAsync(model.Username, model.Password);
            await SignInAsync(user, persistent: false);
            TempData["Success"] = "Đăng ký thành công! Chào mừng bạn đến với SGU Coffee House.";
            return RedirectAfterLogin(model.ReturnUrl, backOffice: false);
        }
        catch (CafeAppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // ------------------------------------------------------------------ Hồ sơ cá nhân

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();

        return View(new AccountPageViewModel
        {
            Profile = new ProfileViewModel
            {
                Username = user.Username,
                RoleName = user.Role?.RoleName ?? string.Empty,
                FullName = user.FullName,
                Phone = user.Phone,
                Email = user.Email
            }
        });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Profile([Bind(Prefix = "Profile")] ProfileViewModel model)
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();

        model.Username = user.Username;
        model.RoleName = user.Role?.RoleName ?? string.Empty;
        if (!ModelState.IsValid)
            return View(new AccountPageViewModel { Profile = model });

        try
        {
            await _authService.UpdateProfileAsync(user.UserId, model.FullName, model.Phone, model.Email);
            var updated = await CurrentUserAsync();
            if (updated != null)
                await SignInAsync(updated, persistent: true);
            TempData["Success"] = "Đã cập nhật thông tin cá nhân.";
            return RedirectToAction(nameof(Profile));
        }
        catch (CafeAppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(new AccountPageViewModel { Profile = model });
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordViewModel model)
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();

        if (ModelState.IsValid)
        {
            try
            {
                await _authService.ChangePasswordAsync(user.UserId, model.CurrentPassword, model.NewPassword);
                TempData["Success"] = "Đã đổi mật khẩu thành công.";
                return RedirectToAction(nameof(Profile));
            }
            catch (CafeAppException ex)
            {
                ModelState.AddModelError("Password", ex.Message);
            }
        }

        return View(nameof(Profile), new AccountPageViewModel
        {
            Profile = new ProfileViewModel
            {
                Username = user.Username,
                RoleName = user.Role?.RoleName ?? string.Empty,
                FullName = user.FullName,
                Phone = user.Phone,
                Email = user.Email
            },
            Password = new ChangePasswordViewModel()
        });
    }

    // ------------------------------------------------------------------ Đơn hàng của tôi

    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Orders()
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();
        return View(await _orderService.GetByCustomerPhoneAsync(user.Phone));
    }

    /// <summary>Khách tự hủy đơn của mình khi quán chưa xác nhận (trạng thái "Chờ xác nhận").</summary>
    [Authorize(Roles = RoleNames.Customer)]
    [HttpPost]
    public async Task<IActionResult> CancelOrder(string code, string? returnUrl)
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();

        try
        {
            await _orderService.CancelByCustomerAsync(code, user.Phone);
            TempData["Success"] = $"Đã hủy đơn {code.Trim().ToUpperInvariant()}.";
        }
        catch (CafeAppException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Orders));
    }

    /// <summary>Hóa đơn / phiếu đặt món để in hoặc lưu PDF – chỉ xem được đơn của chính mình.</summary>
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Invoice(string? code)
    {
        var user = await CurrentUserAsync();
        if (user == null)
            return await ForceLogoutAsync();

        var order = await _orderService.GetByCodeAsync(code);
        string? phone = DomainRules.NormalizePhone(user.Phone);
        if (order == null || phone == null || order.CustomerPhone != phone)
            return NotFound();
        return View("Invoice", order);
    }

    // ------------------------------------------------------------------ Hỗ trợ

    private async Task<User?> CurrentUserAsync()
    {
        int? id = User.GetUserId();
        if (id == null)
            return null;
        var user = (await _authService.GetAllUsersAsync(includeCustomers: true)).FirstOrDefault(u => u.UserId == id);
        return user is { IsActive: true } ? user : null;
    }

    /// <summary>Tài khoản đã bị xóa/khóa trong lúc đang đăng nhập: đăng xuất và yêu cầu đăng nhập lại.</summary>
    private async Task<IActionResult> ForceLogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Warning"] = "Phiên đăng nhập không còn hợp lệ. Vui lòng đăng nhập lại.";
        return RedirectToAction(nameof(Login));
    }

    private Task SignInAsync(User user, bool persistent)
        => HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, AuthPolicies.CreatePrincipal(user),
            new AuthenticationProperties { IsPersistent = persistent });

    private IActionResult RedirectAfterLogin(string? returnUrl, bool backOffice)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return backOffice
            ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
            : RedirectToAction("Index", "Home");
    }
}
