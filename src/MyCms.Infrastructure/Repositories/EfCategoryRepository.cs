using Microsoft.EntityFrameworkCore;
using MyCms.Application.Categories;
using MyCms.Domain.Entities;

namespace MyCms.Infrastructure.Repositories;

public sealed class EfCategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync(CancellationToken ct = default)
        => db.Categories.OrderBy(c => c.Name).ToListAsync(ct);

    public Task<Category?> FindByIdAsync(Guid id, CancellationToken ct = default)
        => db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Category?> FindBySlugAsync(string slug, CancellationToken ct = default)
        => db.Categories.FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public async Task CreateAsync(Category c, CancellationToken ct = default)
    { db.Categories.Add(c); await db.SaveChangesAsync(ct); }

    public async Task UpdateAsync(Category c, CancellationToken ct = default)
    { db.Categories.Update(c); await db.SaveChangesAsync(ct); }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var c = await db.Categories.FindAsync([id], ct);
        if (c is null) return;
        db.Categories.Remove(c);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<Category>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        => db.Categories.Where(c => ids.Contains(c.Id)).ToListAsync(ct);
}
