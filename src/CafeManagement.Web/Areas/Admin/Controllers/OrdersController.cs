using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

public class OrdersController : AdminControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    public async Task<IActionResult> Index(string? status, string? keyword)
    {
        keyword = keyword?.Trim();
        if (keyword?.Length > 100)
            keyword = keyword[..100];
        return View(new OrderListViewModel
        {
            Orders = await _orderService.GetAllAsync(status, keyword),
            Status = status,
            Keyword = keyword
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return order == null ? NotFound() : View(order);
    }

    /// <summary>Hóa đơn khổ giấy in nhiệt (80 mm) – mở trang và bấm In / lưu PDF.</summary>
    public async Task<IActionResult> Invoice(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return order == null ? NotFound() : View("Invoice", order);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status, string? returnUrl)
    {
        await TryAsync(() => _orderService.UpdateStatusAsync(id, status, CurrentUserId),
            $"Đã chuyển đơn sang \"{status}\".");
        return RedirectBack(returnUrl, nameof(Details), new { id });
    }
}
