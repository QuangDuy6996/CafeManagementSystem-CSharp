using System.Security.Claims;
using CafeManagement.Web.Security;
using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Constants;
using CafeManagement.Core.Entities;
using CafeManagement.Core.Exceptions;
using CafeManagement.Web.Models;
using CafeManagement.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

/// <summary>Giỏ hàng và đặt hàng: chỉ khách hàng đã đăng nhập mới được sử dụng.</summary>
[Authorize(Roles = RoleNames.Customer)]
public class CartController : Controller
{
    private const int MaxQuantity = OrderDetail.MaxQuantityPerItem;
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;
    private readonly CartSession _cart;

    public CartController(IProductService productService, IOrderService orderService, CartSession cart)
    {
        _productService = productService;
        _orderService = orderService;
        _cart = cart;
    }

    public async Task<IActionResult> Index()
    {
        var model = new CheckoutViewModel { Items = await SyncCartWithMenuAsync() };
        // Khách đã đăng nhập: điền sẵn họ tên và số điện thoại.
        if (User.Identity?.IsAuthenticated == true && !User.IsBackOffice())
        {
            model.CustomerName = User.DisplayName();
            model.CustomerPhone = User.FindFirstValue(AuthPolicies.PhoneClaim);
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        quantity = Math.Clamp(quantity, 1, MaxQuantity);
        var product = await _productService.GetByIdAsync(productId);
        if (product == null || !product.IsAvailable || product.Category is { IsActive: false })
            return Respond(false, "Món này không tồn tại hoặc đã ngừng bán.", returnUrl);

        var cart = _cart.GetItems();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        string message;
        if (item == null)
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName,
                UnitPrice = product.Price,
                Quantity = quantity
            });
            message = $"Đã thêm {quantity} × {product.ProductName} vào giỏ hàng.";
        }
        else
        {
            int newQuantity = Math.Min(item.Quantity + quantity, MaxQuantity);
            message = newQuantity == item.Quantity
                ? $"{product.ProductName} đã đạt tối đa {MaxQuantity} phần trong giỏ."
                : $"Đã thêm {newQuantity - item.Quantity} × {product.ProductName} vào giỏ hàng.";
            item.Quantity = newQuantity;
            item.UnitPrice = product.Price;
        }

        _cart.Save(cart);
        return Respond(true, message, returnUrl);
    }

    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        var cart = _cart.GetItems();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                cart.Remove(item);
                TempData["Success"] = $"Đã xóa {item.ProductName} khỏi giỏ hàng.";
            }
            else
            {
                item.Quantity = Math.Min(quantity, MaxQuantity);
            }
            _cart.Save(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = _cart.GetItems();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            cart.Remove(item);
            _cart.Save(cart);
            TempData["Success"] = $"Đã xóa {item.ProductName} khỏi giỏ hàng.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        model.Items = await SyncCartWithMenuAsync();
        if (model.Items.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng đang trống. Vui lòng chọn món trước khi đặt hàng.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
            return View(nameof(Index), model);

        try
        {
            var order = new Order
            {
                CustomerName = model.CustomerName,
                CustomerPhone = model.CustomerPhone,
                OrderType = OrderTypes.Online,
                Status = OrderStatuses.Pending,
                Note = model.Note,
                OrderDetails = model.Items.Select(c => new OrderDetail
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            var created = await _orderService.CreateOrderAsync(order);
            _cart.Clear();
            _cart.LastOrderCode = created.OrderCode;
            return RedirectToAction(nameof(Confirmation), new { code = created.OrderCode });
        }
        catch (CafeAppException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(nameof(Index), model);
        }
    }

    public async Task<IActionResult> Confirmation(string? code)
    {
        // Trang xác nhận đầy đủ chỉ dành cho phiên vừa đặt đơn; người khác được chuyển sang trang tra cứu.
        if (string.IsNullOrWhiteSpace(code) || !string.Equals(_cart.LastOrderCode, code.Trim(), StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("Track", "Orders", new { code });

        var order = await _orderService.GetByCodeAsync(code);
        return order == null ? NotFound() : View(order);
    }

    /// <summary>
    /// Đồng bộ giỏ hàng với thực đơn hiện tại: cập nhật giá mới, loại bỏ món đã ngừng bán.
    /// Nhờ vậy số tiền khách nhìn thấy luôn khớp với số tiền được ghi nhận khi đặt đơn.
    /// </summary>
    private async Task<List<CartItemViewModel>> SyncCartWithMenuAsync()
    {
        var cart = _cart.GetItems();
        if (cart.Count == 0)
            return cart;

        var products = (await _productService.GetByIdsAsync(cart.Select(c => c.ProductId)))
            .ToDictionary(p => p.ProductId);

        var removed = new List<string>();
        bool priceChanged = false;
        var synced = new List<CartItemViewModel>();
        foreach (var item in cart)
        {
            if (!products.TryGetValue(item.ProductId, out var product) || !product.IsAvailable || product.Category is { IsActive: false })
            {
                removed.Add(item.ProductName);
                continue;
            }

            priceChanged |= item.UnitPrice != product.Price;
            item.ProductName = product.ProductName;
            item.CategoryId = product.CategoryId;
            item.CategoryName = product.Category?.CategoryName;
            item.UnitPrice = product.Price;
            item.Quantity = Math.Clamp(item.Quantity, 1, MaxQuantity);
            synced.Add(item);
        }

        _cart.Save(synced);
        if (removed.Count > 0)
            TempData["Warning"] = $"Đã bỏ khỏi giỏ các món vừa ngừng bán: {string.Join(", ", removed)}.";
        else if (priceChanged)
            TempData["Warning"] = "Giá một số món vừa được cập nhật theo thực đơn mới nhất.";

        return synced;
    }

    private IActionResult Respond(bool success, string message, string? returnUrl)
    {
        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return Json(new { success, message, count = _cart.TotalQuantity });

        TempData[success ? "Success" : "Error"] = message;
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);
        return success ? RedirectToAction(nameof(Index)) : RedirectToAction("Index", "Menu");
    }
}
