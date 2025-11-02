using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Posts;
using MyCms.Application.Common;

namespace MyCms.Api.Controllers.V1;

[ApiController]
[Route("api/v1/posts")]
public class PostsController : ControllerBase
{
    private readonly IPostService _posts;
    public PostsController(IPostService posts) => _posts = posts;

    // GET /api/v1/posts?q=&type=&published=&page=&pageSize=
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PostListItemDto>), 200)]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] string? type,
                                            [FromQuery] bool? published, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await _posts.SearchAsync(new PostSearchRequest { Q = q, Type = type, Published = published, Page = page, PageSize = Math.Clamp(pageSize, 1, 100) });
        return Ok(res);
    }

    // GET /api/v1/posts/{slug}
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(PostDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var p = await _posts.GetBySlugAsync(slug, onlyPublished: true);
        return p is null ? NotFound(Problem(title: "پست یافت نشد", statusCode: 404)) : Ok(p);
    }
}
