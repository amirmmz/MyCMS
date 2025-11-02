using MyCms.Application.Common;

namespace MyCms.Application.Products;

public interface IProductService
{
    Task<PagedResult<ProductListItemDto>> SearchAsync(ProductSearchRequest req, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductDto?> GetBySlugAsync(string slug, bool onlyActive = true, CancellationToken ct = default);
    Task<Guid> CreateAsync(ProductUpsertDto dto, string? userId = null, CancellationToken ct = default);
    Task UpdateAsync(Guid id, ProductUpsertDto dto, string? userId = null, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<List<ProductListItemDto>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

}
