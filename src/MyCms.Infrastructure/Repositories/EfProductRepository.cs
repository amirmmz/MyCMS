using Microsoft.EntityFrameworkCore;
using MyCms.Application.Common;
using MyCms.Application.Products;
using MyCms.Domain.Entities;

namespace MyCms.Infrastructure.Repositories;

public sealed class EfProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public EfProductRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<Product>> SearchAsync(ProductSearchRequest req, CancellationToken ct = default)
    {
        var q = _db.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.Q))
            q = q.Where(p => p.Name.Contains(req.Q) || p.Sku.Contains(req.Q) || p.Slug.Contains(req.Q));
        if (req.Active.HasValue)
            q = q.Where(p => p.Active == req.Active.Value);
        // فیلتر دسته بر اساس slug
        if (!string.IsNullOrWhiteSpace(req.Category))
        {
            var slug = req.Category;
            q = q.Where(p => p.Categories.Any(pc => pc.Category.Slug == slug));
        }

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(p => p.Id)
                           .Skip((req.Page - 1) * req.PageSize)
                           .Take(req.PageSize)
                           .ToListAsync(ct);

        return new PagedResult<Product> { Items = items, Page = req.Page, PageSize = req.PageSize, TotalItems = total };
    }

    public Task<Product?> FindByIdAsync(Guid id, CancellationToken ct = default) =>
    _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> FindByIdAsync(Guid id, bool includeCategories = false,CancellationToken ct = default)
    {
        IQueryable<Product> q = _db.Products;
        if (includeCategories)
            q = q.Include(p => p.Categories).ThenInclude(pc => pc.Category);
        return q.FirstOrDefaultAsync(p => p.Id == id);
    }


    public Task<bool> SkuExistsAsync(string sku, Guid? exceptId = null, CancellationToken ct = default) =>
        _db.Products.AnyAsync(p => p.Sku == sku && (exceptId == null || p.Id != exceptId), ct);

    public Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default) =>
        _db.Products.AnyAsync(p => p.Slug == slug && (exceptId == null || p.Id != exceptId), ct);

    public async Task AddAsync(Product entity, CancellationToken ct = default)
    {
        _db.Products.Add(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Product entity, CancellationToken ct = default)
    {
        _db.Products.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var e = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (e is null) return;
        _db.Products.Remove(e);
        await _db.SaveChangesAsync(ct);
    }

    public async Task SetCategoriesAsync(Guid productId, IEnumerable<Guid> categoryIds, CancellationToken ct = default)
    {
        var ids = categoryIds?.Distinct().ToList() ?? new();
        // موجودها
        var existing = await _db.ProductCategories
            .Where(pc => pc.ProductId == productId)
            .Select(pc => pc.CategoryId)
            .ToListAsync(ct);

        var toAdd = ids.Except(existing).ToList();
        var toRemove = existing.Except(ids).ToList();

        if (toAdd.Count > 0)
            await _db.ProductCategories.AddRangeAsync(toAdd.Select(cId => new ProductCategory { ProductId = productId, CategoryId = cId }), ct);

        if (toRemove.Count > 0)
            await _db.ProductCategories.Where(pc => pc.ProductId == productId && toRemove.Contains(pc.CategoryId)).ExecuteDeleteAsync(ct);

        if (toAdd.Count > 0 || toRemove.Count > 0)
            await _db.SaveChangesAsync(ct);
    }

    public Task<Product?> FindBySlugAsync(string slug, bool onlyActive, CancellationToken ct = default)
    {
        IQueryable<Product> q = _db.Products
            .AsNoTracking()
            .Include(p => p.Categories).ThenInclude(pc => pc.Category);

        q = q.Where(p => p.Slug == slug);
        if (onlyActive) q = q.Where(p => p.Active);

        return q.FirstOrDefaultAsync(ct);
    }
    public Task<List<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    => _db.Products.Where(p => ids.Contains(p.Id)).ToListAsync(ct);

}
