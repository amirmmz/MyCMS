using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Posts;

namespace MyCms.Site.Controllers;

[Route("posts")]
public class PostsController : Controller
{
    private readonly IPostService _posts;
    public PostsController(IPostService posts) => _posts = posts;

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var res = await _posts.SearchAsync(new PostSearchRequest { Page = page, PageSize = 10, Published = true });
        return View(res.Items);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var p = await _posts.GetBySlugAsync(slug, onlyPublished: true);
        return p is null ? NotFound() : View(p);
    }
}
