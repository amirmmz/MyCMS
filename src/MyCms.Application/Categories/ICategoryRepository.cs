using MyCms.Domain.Entities;

namespace MyCms.Application.Categories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(CancellationToken ct = default);
    Task<Category?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<Category?> FindBySlugAsync(string slug, CancellationToken ct = default);
    Task CreateAsync(Category c, CancellationToken ct = default);
    Task UpdateAsync(Category c, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<List<Category>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

}
