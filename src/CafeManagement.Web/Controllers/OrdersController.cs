using CafeManagement.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    public async Task<IActionResult> Track(string? code)
    {
        ViewBag.SearchCode = code;
        if (string.IsNullOrWhiteSpace(code))
            return View(null);

        var order = await _orderService.GetByCodeAsync(code);
        if (order == null)
            ViewBag.Message = $"Không tìm thấy đơn hàng với mã '{code}'.";

        return View(order);
    }
}
