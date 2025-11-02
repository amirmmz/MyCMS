using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Categories;
using MyCms.Application.Products;

namespace MyCms.Site.Controllers;

[Route("products")]
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    public ProductsController(IProductService products, ICategoryService categoryService)
    {
        _products = products;
        _categories = categoryService;

    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? category, string? q, int page = 1)
    {
        var res = await _products.SearchAsync(new ProductSearchRequest { Q = q, Category = category, Active = true, Page = page, PageSize = 12 });
        ViewBag.category = category; ViewBag.q = q; ViewBag.categories = await _categories.GetAllAsync();
        return View(res); // ← تغییر
    }


    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var p = await _products.GetBySlugAsync(slug, onlyActive: true);
        return p is null ? NotFound() : View(p);
    }
}
