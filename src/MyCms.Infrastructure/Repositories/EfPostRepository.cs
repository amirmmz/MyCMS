using Microsoft.EntityFrameworkCore;
using MyCms.Application.Common;
using MyCms.Application.Posts;
using MyCms.Domain.Entities;

namespace MyCms.Infrastructure.Repositories;

public sealed class EfPostRepository : IPostRepository
{
    private readonly AppDbContext _db;
    public EfPostRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<Post>> SearchAsync(PostSearchRequest req, CancellationToken ct = default)
    {
        var q = _db.Posts.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.Q))
            q = q.Where(p => p.Title.Contains(req.Q) || p.Slug.Contains(req.Q));
        if (!string.IsNullOrWhiteSpace(req.Type))
            q = q.Where(p => p.Type == req.Type);
        if (req.Published.HasValue)
            q = q.Where(p => p.Published == req.Published.Value);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(p => p.PublishedAt ?? DateTimeOffset.MinValue)
                           .ThenByDescending(p => p.Id)
                           .Skip((req.Page - 1) * req.PageSize)
                           .Take(req.PageSize)
                           .ToListAsync(ct);

        return new PagedResult<Post> { Items = items, Page = req.Page, PageSize = req.PageSize, TotalItems = total };
    }

    public Task<Post?> FindByIdAsync(Guid id, CancellationToken ct = default) =>
     _db.Posts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Post?> FindBySlugAsync(string slug, bool onlyPublished, CancellationToken ct = default)
    {
        var q = _db.Posts.AsNoTracking().Where(p => p.Slug == slug);
        if (onlyPublished) q = q.Where(p => p.Published);
        return await q.FirstOrDefaultAsync(ct);
    }

    public Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default) =>
        _db.Posts.AnyAsync(p => p.Slug == slug && (exceptId == null || p.Id != exceptId), ct);

    public async Task AddAsync(Post entity, CancellationToken ct = default)
    {
        _db.Posts.Add(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Post entity, CancellationToken ct = default)
    {
        _db.Posts.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var e = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (e is null) return;
        _db.Posts.Remove(e);
        await _db.SaveChangesAsync(ct);
    }
}
