using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Posts;

namespace MyCms.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("admin/posts")]
public class PostsController : Controller
{
    private readonly IPostService _posts;
    public PostsController(IPostService posts)
    {
        _posts = posts;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        var res = await _posts.SearchAsync(new PostSearchRequest { Q = q, Page = page, PageSize = 50 });
        ViewBag.q = q;
        return View(res.Items); // یا View(res) اگر صفحه‌بندی می‌خوای
    }

    [HttpGet("create")]
    public IActionResult Create() => View(new PostUpsertDto());

    [HttpPost("create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PostUpsertDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            await _posts.CreateAsync(dto);
            TempData["ok"] = "پست ایجاد شد.";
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
        var p = await _posts.GetByIdAsync(id);
        if (p is null) return NotFound();
        return View(new PostUpsertDto { Title = p.Title, Slug = p.Slug, Type = p.Type, Content = p.Content, Published = p.Published });
    }

    [HttpPost("edit/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PostUpsertDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try
        {
            await _posts.UpdateAsync(id, dto);
            TempData["ok"] = "پست به‌روزرسانی شد.";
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
        var p = await _posts.GetByIdAsync(id);
        return p is null ? NotFound() : View(p);
    }

    [HttpPost("delete/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDelete(Guid id)
    {
        await _posts.DeleteAsync(id);
        TempData["ok"] = "پست حذف شد.";
        return RedirectToAction(nameof(Index));
    }
}
