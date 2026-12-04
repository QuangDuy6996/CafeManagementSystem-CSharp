using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Web.Areas.Admin.Models;
using CafeManagement.Web.Security;
using CafeManagement.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManagement.Web.Areas.Admin.Controllers;

public class ProductsController : AdminControllerBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ProductImageStorage _imageStorage;

    public ProductsController(IProductService productService, ICategoryService categoryService, ProductImageStorage imageStorage)
    {
        _productService = productService;
        _categoryService = categoryService;
        _imageStorage = imageStorage;
    }

    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        keyword = keyword?.Trim();
        return View(new ProductListViewModel
        {
            Products = await _productService.GetAllAsync(categoryId, keyword),
            Categories = await _categoryService.GetAllAsync(),
            CategoryId = categoryId,
            Keyword = keyword
        });
    }

    /// <summary>Nhân viên được bật/tắt "đang bán" khi món tạm hết.</summary>
    [HttpPost]
    public async Task<IActionResult> ToggleAvailability(int id, string? returnUrl)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
            return NotFound();
        product.IsAvailable = !product.IsAvailable;
        await TryAsync(() => _productService.UpdateAsync(product),
            product.IsAvailable ? $"\"{product.ProductName}\" đã mở bán trở lại." : $"Đã tạm ngừng bán \"{product.ProductName}\".");
        return RedirectBack(returnUrl, nameof(Index));
    }

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Create() => View("Form", await WithOptionsAsync(new ProductFormModel()));

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _productService.GetByIdAsync(id);
        if (p == null)
            return NotFound();
        return View("Form", await WithOptionsAsync(new ProductFormModel
        {
            ProductId = p.ProductId, ProductName = p.ProductName, CategoryId = p.CategoryId, Price = p.Price,
            Description = p.Description, ImageUrl = p.ImageUrl, IsAvailable = p.IsAvailable
        }));
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [RequestSizeLimit(ProductImageStorage.MaxBytes + 512 * 1024)]
    public async Task<IActionResult> Save(ProductFormModel model)
    {
        if (ModelState.IsValid)
        {
            // Ảnh cũ lấy từ CSDL (không tin giá trị ẩn trong form).
            string? oldImage = model.ProductId == 0 ? null : (await _productService.GetByIdAsync(model.ProductId))?.ImageUrl;
            string? newImage = model.RemoveImage ? null : oldImage;
            string? uploaded = null;

            bool ok = await TrySaveAsync(async () =>
            {
                if (model.ImageFile is { Length: > 0 })
                    newImage = uploaded = await _imageStorage.SaveAsync(model.ImageFile);

                var product = new Product
                {
                    ProductId = model.ProductId, ProductName = model.ProductName, CategoryId = model.CategoryId,
                    Price = model.Price, Description = model.Description, ImageUrl = newImage, IsAvailable = model.IsAvailable
                };
                if (model.ProductId == 0) await _productService.CreateAsync(product);
                else await _productService.UpdateAsync(product);
            }, model.ProductId == 0 ? $"Đã thêm món \"{model.ProductName.Trim()}\"." : $"Đã lưu món \"{model.ProductName.Trim()}\".");

            if (ok)
            {
                if (oldImage != newImage)
                    _imageStorage.TryDelete(oldImage);
                return RedirectToAction(nameof(Index));
            }
            _imageStorage.TryDelete(uploaded); // Lưu món thất bại → không để lại ảnh rác.
            model.ImageUrl = oldImage;
        }
        return View("Form", await WithOptionsAsync(model));
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        string? image = (await _productService.GetByIdAsync(id))?.ImageUrl;
        if (await TryAsync(() => _productService.DeleteAsync(id), "Đã xóa món khỏi thực đơn."))
            _imageStorage.TryDelete(image);
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProductFormModel> WithOptionsAsync(ProductFormModel model)
    {
        model.CategoryOptions = (await _categoryService.GetAllAsync())
            .Select(c => new SelectListItem(c.IsActive ? c.CategoryName : $"{c.CategoryName} (đang ẩn)", c.CategoryId.ToString()))
            .ToList();
        return model;
    }
}
