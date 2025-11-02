namespace MyCms.Application.Categories;

public interface ICategoryService
{
    Task<List<CategoryListItemDto>> GetAllAsync(CancellationToken ct = default);
    Task CreateAsync(CategoryUpsertDto dto, CancellationToken ct = default);
    Task UpdateAsync(Guid id, CategoryUpsertDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
