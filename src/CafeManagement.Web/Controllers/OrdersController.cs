using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class OrdersController : Controller
{
    private const int MaxCodeLength = 30;
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    public async Task<IActionResult> Track(string? code)
    {
        var vm = new TrackOrderViewModel { Code = code?.Trim() };
        if (!string.IsNullOrEmpty(vm.Code))
        {
            vm.Searched = true;
            if (vm.Code.Length <= MaxCodeLength)
                vm.Order = await _orderService.GetByCodeAsync(vm.Code);
        }
        return View(vm);
    }
}
