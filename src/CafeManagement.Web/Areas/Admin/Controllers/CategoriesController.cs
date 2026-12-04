using CafeManagement.Business.Interfaces;
using CafeManagement.Core.Entities;
using CafeManagement.Web.Areas.Admin.Models;
using CafeManagement.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Areas.Admin.Controllers;

[Authorize(Policy = AuthPolicies.AdminOnly)]
public class CategoriesController : AdminControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public CategoriesController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var counts = (await _productService.GetAllAsync()).GroupBy(p => p.CategoryId).ToDictionary(g => g.Key, g => g.Count());
        var rows = (await _categoryService.GetAllAsync())
            .Select(c => new CategoryRowViewModel { Category = c, ProductCount = counts.GetValueOrDefault(c.CategoryId) })
            .ToList();
        return View(rows);
    }

    public IActionResult Create() => View("Form", new CategoryFormModel());

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _categoryService.GetByIdAsync(id);
        if (c == null)
            return NotFound();
        return View("Form", new CategoryFormModel
        {
            CategoryId = c.CategoryId, CategoryName = c.CategoryName, Description = c.Description, IsActive = c.IsActive
        });
    }

    [HttpPost]
    public async Task<IActionResult> Save(CategoryFormModel model)
    {
        if (ModelState.IsValid)
        {
            var category = new Category
            {
                CategoryId = model.CategoryId, CategoryName = model.CategoryName,
                Description = model.Description, IsActive = model.IsActive
            };
            bool ok = await TrySaveAsync(async () =>
            {
                if (model.CategoryId == 0) await _categoryService.CreateAsync(category);
                else await _categoryService.UpdateAsync(category);
            }, model.CategoryId == 0 ? $"Đã thêm danh mục \"{model.CategoryName.Trim()}\"." : $"Đã lưu danh mục \"{model.CategoryName.Trim()}\".");
            if (ok)
                return RedirectToAction(nameof(Index));
        }
        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await TryAsync(() => _categoryService.DeleteAsync(id), "Đã xóa danh mục.");
        return RedirectToAction(nameof(Index));
    }
}
