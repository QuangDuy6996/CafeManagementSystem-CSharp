using System.Text.Json;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "CAFE_CART";
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;

    public CartController(IProductService productService, IOrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    private List<CartItemViewModel> GetCart()
    {
        string? json = HttpContext.Session.GetString(CartSessionKey);
        return string.IsNullOrEmpty(json)
            ? new List<CartItemViewModel>()
            : JsonSerializer.Deserialize<List<CartItemViewModel>>(json) ?? new List<CartItemViewModel>();
    }

    private void SaveCart(List<CartItemViewModel> cart)
        => HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));

    public IActionResult Index()
    {
        var vm = new CheckoutViewModel { Items = GetCart() };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _productService.GetByIdAsync(productId);
        if (product == null || !product.IsAvailable)
        {
            TempData["Error"] = "Sản phẩm không tồn tại hoặc đã ngừng bán.";
            return RedirectToAction("Index", "Menu");
        }

        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item == null)
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                UnitPrice = product.Price,
                Quantity = Math.Max(1, quantity)
            });
        }
        else
        {
            item.Quantity += Math.Max(1, quantity);
        }

        SaveCart(cart);
        TempData["Success"] = $"Đã thêm '{product.ProductName}' vào giỏ hàng.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = GetCart();
        if (cart.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng đang trống. Vui lòng chọn món trước khi đặt hàng.";
            return RedirectToAction("Index");
        }

        try
        {
            var order = new Order
            {
                CustomerName = model.CustomerName?.Trim() ?? "",
                CustomerPhone = model.CustomerPhone?.Trim(),
                OrderType = "Đặt Web",
                Status = "Chờ xác nhận",
                Note = model.Note?.Trim(),
                OrderDetails = cart.Select(c => new OrderDetail
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            var created = await _orderService.CreateOrderAsync(order);
            SaveCart(new List<CartItemViewModel>());
            return RedirectToAction("Confirmation", new { code = created.OrderCode });
        }
        catch (CafeAppException ex)
        {
            TempData["Error"] = ex.Message;
            model.Items = cart;
            return View("Index", model);
        }
    }

    public async Task<IActionResult> Confirmation(string code)
    {
        var order = await _orderService.GetByCodeAsync(code);
        if (order == null) return NotFound();
        return View(order);
    }
}
