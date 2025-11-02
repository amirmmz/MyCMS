using MyCms.Domain.Entities;

namespace MyCms.Application.Categories;

public sealed class CategoryService(ICategoryRepository repo) : ICategoryService
{
    public async Task<List<CategoryListItemDto>> GetAllAsync(CancellationToken ct = default)
        => (await repo.GetAllAsync(ct)).Select(c => new CategoryListItemDto(c.Id, c.Name, c.Slug)).ToList();

    public async Task CreateAsync(CategoryUpsertDto dto, CancellationToken ct = default)
    {
        var slug = Normalize(dto.Slug);
        if (await repo.FindBySlugAsync(slug, ct) is not null) throw new InvalidOperationException("اسلاگ تکراری است.");
        await repo.CreateAsync(new Category { Id = Guid.NewGuid(), Name = dto.Name.Trim(), Slug = slug }, ct);
    }

    public async Task UpdateAsync(Guid id, CategoryUpsertDto dto, CancellationToken ct = default)
    {
        var c = await repo.FindByIdAsync(id, ct) ?? throw new InvalidOperationException("دسته یافت نشد.");
        var slug = Normalize(dto.Slug);
        if (slug != c.Slug && await repo.FindBySlugAsync(slug, ct) is not null) throw new InvalidOperationException("اسلاگ تکراری است.");
        c.Name = dto.Name.Trim();
        c.Slug = slug;
        await repo.UpdateAsync(c, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => repo.DeleteAsync(id, ct);

    private static string Normalize(string s) => s.Trim().ToLowerInvariant().Replace(' ', '-');
}
