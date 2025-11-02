using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Products;
using MyCms.Application.Common;

namespace MyCms.Api.Controllers.V1;

[ApiController]
[Route("api/v1/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;
    public ProductsController(IProductService products) => _products = products;

    // GET /api/v1/products?q=&active=&page=&pageSize=
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductListItemDto>), 200)]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] bool? active, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var res = await _products.SearchAsync(new ProductSearchRequest { Q = q, Active = active, Page = page, PageSize = Math.Clamp(pageSize, 1, 100) });
        return Ok(res);
    }

    // GET /api/v1/products/{slug}
    [HttpGet("{slug}")]
    [ProducesResponseType(typeof(ProductDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var p = await _products.GetBySlugAsync(slug, onlyActive: true);
        return p is null ? NotFound(Problem(title: "محصول یافت نشد", statusCode: 404)) : Ok(p);
    }
}
