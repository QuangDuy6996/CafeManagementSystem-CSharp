using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Web.Areas.Admin.Models;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManagement.Web.Areas.Admin.Controllers;

[Authorize(Policy = AuthPolicies.AdminOnly)]
public class UsersController : AdminControllerBase
{
    private readonly IAuthService _authService;

    public UsersController(IAuthService authService) => _authService = authService;

    public async Task<IActionResult> Index(bool customers = false)
    {
        var users = (await _authService.GetAllUsersAsync(includeCustomers: true))
            .Where(u => (u.Role?.RoleName == RoleNames.Customer) == customers)
            .ToList();
        return View(new UserListViewModel { Users = users, ShowCustomers = customers });
    }

    public async Task<IActionResult> Create() => View("Form", await WithRolesAsync(new UserFormModel()));

    public async Task<IActionResult> Edit(int id)
    {
        var u = (await _authService.GetAllUsersAsync(includeCustomers: true)).FirstOrDefault(x => x.UserId == id);
        if (u == null)
            return NotFound();
        return View("Form", await WithRolesAsync(new UserFormModel
        {
            UserId = u.UserId, Username = u.Username, FullName = u.FullName, Phone = u.Phone, Email = u.Email,
            RoleId = u.RoleId, IsActive = u.IsActive, IsCustomer = u.Role?.RoleName == RoleNames.Customer
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Save(UserFormModel model)
    {
        bool isNew = model.UserId == 0;
        bool isSelf = model.UserId == CurrentUserId;
        if (isNew && string.IsNullOrEmpty(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Vui lòng nhập mật khẩu cho tài khoản mới.");

        if (!isNew)
        {
            // Giữ nguyên các thông tin không được phép đổi trên form (tên đăng nhập, vai trò khách hàng, tự khóa mình).
            var existing = (await _authService.GetAllUsersAsync(includeCustomers: true)).FirstOrDefault(x => x.UserId == model.UserId);
            if (existing == null)
                return NotFound();
            model.Username = existing.Username;
            model.IsCustomer = existing.Role?.RoleName == RoleNames.Customer;
            if (model.IsCustomer || isSelf)
                model.RoleId = existing.RoleId;
            if (isSelf)
                model.IsActive = true;
            ModelState.Remove(nameof(model.Username));
        }

        if (ModelState.IsValid)
        {
            var user = new User
            {
                UserId = model.UserId, Username = model.Username, FullName = model.FullName, Phone = model.Phone,
                Email = model.Email, RoleId = model.RoleId, IsActive = model.IsActive
            };
            bool ok = await TrySaveAsync(async () =>
            {
                if (isNew) await _authService.CreateUserAsync(user, model.Password!);
                else await _authService.UpdateUserAsync(user, string.IsNullOrEmpty(model.Password) ? null : model.Password);
            }, isNew ? $"Đã tạo tài khoản \"{model.Username}\"." : $"Đã lưu tài khoản \"{model.Username}\".");
            if (ok)
                return RedirectToAction(nameof(Index), new { customers = model.IsCustomer });
        }
        return View("Form", await WithRolesAsync(model));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, bool customers = false)
    {
        if (id == CurrentUserId)
            TempData["Error"] = "Bạn không thể tự xóa tài khoản đang đăng nhập.";
        else
            await TryAsync(() => _authService.DeleteUserAsync(id), "Đã xóa tài khoản.");
        return RedirectToAction(nameof(Index), new { customers });
    }

    private async Task<UserFormModel> WithRolesAsync(UserFormModel model)
    {
        var roles = await _authService.GetAllRolesAsync();
        model.RoleOptions = roles
            .Select(r => new SelectListItem(r.RoleName == RoleNames.Admin ? "Quản trị viên (Admin)" : "Nhân viên (Staff)", r.RoleId.ToString()))
            .ToList();
        if (model.RoleId == 0)
            model.RoleId = roles.FirstOrDefault(r => r.RoleName == RoleNames.Staff)?.RoleId ?? 0;
        return model;
    }
}
