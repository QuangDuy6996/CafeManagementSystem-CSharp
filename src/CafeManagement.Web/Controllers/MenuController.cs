using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class MenuController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public MenuController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? keyword)
    {
        var vm = new MenuViewModel
        {
            Categories = await _categoryService.GetAllAsync(activeOnly: true),
            Products = await _productService.GetAllAsync(categoryId, keyword, availableOnly: true),
            SelectedCategoryId = categoryId,
            Keyword = keyword
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }
}
