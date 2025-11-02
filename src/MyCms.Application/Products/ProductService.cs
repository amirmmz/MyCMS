using MyCms.Application.Common;
using MyCms.Domain.Entities;

namespace MyCms.Application.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<PagedResult<ProductListItemDto>> SearchAsync(ProductSearchRequest req, CancellationToken ct = default)
    {
        var res = await _repo.SearchAsync(req, ct);
        return new PagedResult<ProductListItemDto>
        {
            Items = res.Items.Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Slug = p.Slug,
                Price = p.Price,
                Stock = p.Stock,
                Active = p.Active,
                ImageUrl = p.ImageUrl
            }).ToList(),
            Page = res.Page,
            PageSize = res.PageSize,
            TotalItems = res.TotalItems
        };
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {

        var p = await _repo.FindByIdAsync(id,false, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductDto?> GetBySlugAsync(string slug, bool onlyActive = true, CancellationToken ct = default)
    {
        var e = await _repo.FindBySlugAsync(slug, onlyActive, ct);
        if (e is null) return null;

        return new ProductDto
        {
            Id = e.Id,
            Name = e.Name,
            Slug = e.Slug,
            Price = e.Price,
            Stock = e.Stock,
            Active = e.Active,
            ImageUrl = e.ImageUrl,
            ImageAlt = e.ImageAlt,
            // اگر CategoryIds در DTO داری:
            CategoryIds = e.Categories.Select(pc => pc.CategoryId).ToList()
        };
    }

    public async Task<Guid> CreateAsync(ProductUpsertDto dto, string? userId = null, CancellationToken ct = default)
    {
        var sku = (dto.Sku ?? "").Trim();
        var slug = (dto.Slug ?? "").Trim();
        var name = (dto.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(sku)) throw new InvalidOperationException("SKU لازم است.");
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Name لازم است.");
        if (string.IsNullOrWhiteSpace(slug)) throw new InvalidOperationException("Slug لازم است.");
        if (dto.Price < 0 || dto.Stock < 0) throw new InvalidOperationException("Price/Stock نامعتبر است.");
        if (await _repo.SkuExistsAsync(sku, null, ct)) throw new InvalidOperationException("SKU تکراری است.");
        if (await _repo.SlugExistsAsync(slug, null, ct)) throw new InvalidOperationException("Slug تکراری است.");

        var e = new Product
        {
            Id = Guid.NewGuid(),
            Sku = sku,
            Name = name,
            Slug = slug,
            Price = dto.Price,
            Stock = dto.Stock,
            Active = dto.Active,
            ImageUrl = dto.ImageUrl?.Trim(),
            ImageAlt = dto.ImageAlt?.Trim()
        };

        await _repo.AddAsync(e, ct);
        await _repo.SetCategoriesAsync(e.Id, dto.CategoryIds, ct);

        return e.Id;
    }

    public async Task UpdateAsync(Guid id, ProductUpsertDto dto, string? userId = null, CancellationToken ct = default)
    {
        var p = await _repo.FindByIdAsync(id, false,ct) ?? throw new KeyNotFoundException();
        var sku = (dto.Sku ?? "").Trim();
        var slug = (dto.Slug ?? "").Trim();
        var name = (dto.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(slug))
            throw new InvalidOperationException("فیلدهای اجباری خالی است.");
        if (dto.Price < 0 || dto.Stock < 0) throw new InvalidOperationException("Price/Stock نامعتبر است.");
        if (await _repo.SkuExistsAsync(sku, id, ct)) throw new InvalidOperationException("SKU تکراری است.");
        if (await _repo.SlugExistsAsync(slug, id, ct)) throw new InvalidOperationException("Slug تکراری است.");

        p.Sku = sku; p.Name = name; p.Slug = slug;
        p.Price = dto.Price; p.Stock = dto.Stock; p.Active = dto.Active; p.ImageUrl = dto.ImageUrl?.Trim();
        p.ImageAlt = dto.ImageAlt?.Trim();


        await _repo.UpdateAsync(p, ct);
        await _repo.SetCategoriesAsync(id, dto.CategoryIds, ct);


    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => _repo.DeleteAsync(id, ct);

    private static ProductDto ToDto(Product p) => new()
    {
        Id = p.Id,
        Sku = p.Sku,
        Name = p.Name,
        Slug = p.Slug,
        Price = p.Price,
        Stock = p.Stock,
        Active = p.Active,
        ImageUrl = p.ImageUrl,
        ImageAlt = p.ImageAlt
    };
    public Task<List<ProductListItemDto>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    => _repo.GetByIdsAsync(ids, ct)
            .ContinueWith(t => t.Result.Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                Price = p.Price,
                Stock = p.Stock,
                Active = p.Active,
                ImageUrl = p.ImageUrl
            }).ToList(), ct);

}
