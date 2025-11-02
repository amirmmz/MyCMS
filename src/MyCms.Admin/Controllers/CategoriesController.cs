using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Categories;

namespace MyCms.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("admin/categories")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _cats;
    public CategoriesController(ICategoryService cats) => _cats = cats;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _cats.GetAllAsync());

    [HttpGet("create")]
    public IActionResult Create() => View(new CategoryUpsertDto());

    [HttpPost("create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryUpsertDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try { await _cats.CreateAsync(dto); TempData["ok"] = "دسته ایجاد شد."; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpGet("edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var list = await _cats.GetAllAsync();
        var c = list.FirstOrDefault(x => x.Id == id);
        if (c is null) return NotFound();
        return View(new CategoryUpsertDto { Name = c.Name, Slug = c.Slug });
    }

    [HttpPost("edit/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, CategoryUpsertDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try { await _cats.UpdateAsync(id, dto); TempData["ok"] = "ذخیره شد."; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpGet("delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var c = (await _cats.GetAllAsync()).FirstOrDefault(x => x.Id == id);
        return c is null ? NotFound() : View(c);
    }

    [HttpPost("delete/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDelete(Guid id)
    { await _cats.DeleteAsync(id); TempData["ok"] = "حذف شد."; return RedirectToAction(nameof(Index)); }
}
