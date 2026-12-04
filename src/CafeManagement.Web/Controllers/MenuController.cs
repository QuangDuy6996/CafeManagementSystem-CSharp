using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class MenuController : Controller
{
    private const int MaxKeywordLength = 100;
    private const int RelatedProductCount = 4;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public MenuController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        keyword = keyword?.Trim();
        if (keyword?.Length > MaxKeywordLength)
            keyword = keyword[..MaxKeywordLength];

        var categories = await _categoryService.GetAllAsync(activeOnly: true);
        var vm = new MenuViewModel
        {
            Categories = categories,
            Products = await _productService.GetAllAsync(categoryId, keyword, availableOnly: true),
            SelectedCategoryId = categoryId,
            SelectedCategoryName = categories.FirstOrDefault(c => c.CategoryId == categoryId)?.CategoryName,
            Keyword = keyword
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null || !product.IsAvailable || product.Category is { IsActive: false })
            return NotFound();

        var related = (await _productService.GetAllAsync(product.CategoryId, availableOnly: true))
            .Where(p => p.ProductId != id)
            .Take(RelatedProductCount)
            .ToList();

        return View(new ProductDetailsViewModel { Product = product, Related = related });
    }
}
