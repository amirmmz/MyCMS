using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Categories;
using MyCms.Application.Common;
using MyCms.Application.Posts;
using MyCms.Application.Products;
using MyCms.Domain.Entities;

namespace MyCms.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("admin/products")]
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly IFileStorage _files;
    private readonly ICategoryService _cats;
    private readonly IPostService _post;
    public ProductsController(IProductService products, IFileStorage files,ICategoryService category,IPostService post)
    {
        _products = products;
        _files = files;
        _cats = category;
        _post = post;
    }

    
    [HttpGet("")]
    public async Task<IActionResult> Index(string? category, string? q, int page = 1)
    {
        var res = await _products.SearchAsync(new ProductSearchRequest { Q = q, Category = category, Active = true, Page = page, PageSize = 12 });
        ViewBag.category = category;
        ViewBag.categories = await _cats.GetAllAsync(); // ← ctor: ICategoryService _cats
        return View(res.Items);
    }


    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _cats.GetAllAsync();
        return View(new ProductUpsertDto());
    }

    [HttpPost("create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductUpsertDto dto, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            if (imageFile is { Length: > 0 })
            {
                using var s = imageFile.OpenReadStream();
                var saved = await _files.SaveAsync(s, imageFile.FileName, imageFile.ContentType ?? "", "products");
                dto.ImageUrl = saved.Url;  // URL نسبی مثل /media/products/...
            }

            await _products.CreateAsync(dto);
            TempData["ok"] = "محصول ایجاد شد.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var p = await _products.GetByIdAsync(id);   // ← قبلاً اشتباهی _posts بود
        if (p is null) return NotFound();

        ViewBag.Categories = await _cats.GetAllAsync();

        return View(new ProductUpsertDto
        {
            Name = p.Name,
            Slug = p.Slug,
            Price = p.Price,
            Stock = p.Stock,
            Active = p.Active,
            ImageUrl = p.ImageUrl,
            ImageAlt = p.ImageAlt,
            // نگاه نکته 2 ↓
            CategoryIds = p.CategoryIds
        });
    }


    [HttpPost("edit/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, ProductUpsertDto dto, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            if (imageFile is { Length: > 0 })
            {
                using var s = imageFile.OpenReadStream();
                var saved = await _files.SaveAsync(s, imageFile.FileName, imageFile.ContentType ?? "", "products");
                dto.ImageUrl = saved.Url; // اگر فایل جدید آپلود شد، آدرس قبلی را جایگزین کن
            }

            await _products.UpdateAsync(id, dto);
            TempData["ok"] = "محصول به‌روزرسانی شد.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }


    [HttpGet("delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var p = await _products.GetByIdAsync(id);
        return p is null ? NotFound() : View(p);
    }

    [HttpPost("delete/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        await _products.DeleteAsync(id);
        TempData["ok"] = "محصول حذف شد.";
        return RedirectToAction(nameof(Index));
    }
}
