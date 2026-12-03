using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public HomeController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new MenuViewModel
        {
            Categories = await _categoryService.GetAllAsync(activeOnly: true),
            Products = (await _productService.GetAllAsync(availableOnly: true)).Take(8).ToList()
        };
        return View(vm);
    }

    public IActionResult Error() => View();
}
