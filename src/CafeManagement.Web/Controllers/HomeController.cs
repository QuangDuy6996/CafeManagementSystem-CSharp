using CafeManagement.Business.Interfaces;
using CafeManagement.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagement.Web.Controllers;

public class HomeController : Controller
{
    private const int FeaturedProductCount = 8;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public HomeController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync(availableOnly: true);

        // Lấy xen kẽ giữa các danh mục (món 1 của mỗi danh mục, rồi món 2...) để trang chủ đa dạng hơn.
        var featured = products
            .GroupBy(p => p.CategoryId)
            .SelectMany(g => g.Select((product, index) => (product, index)))
            .OrderBy(x => x.index)
            .ThenBy(x => x.product.CategoryId)
            .Select(x => x.product)
            .Take(FeaturedProductCount)
            .ToList();

        var vm = new MenuViewModel
        {
            Categories = await _categoryService.GetAllAsync(activeOnly: true),
            Products = featured
        };
        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();

    /// <summary>Trang thông báo thân thiện cho các mã lỗi HTTP (404, 400...).</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code is >= 400 and < 600 ? code : 404;
        return View(new HttpStatusViewModel { StatusCode = Response.StatusCode });
    }
}
