using MyCms.Application.Common;
using MyCms.Domain.Entities;

namespace MyCms.Application.Products;

public interface IProductRepository
{
    Task<PagedResult<Product>> SearchAsync(ProductSearchRequest req, CancellationToken ct = default);
    Task<Product?> FindByIdAsync(Guid id, bool includeCategories = false,CancellationToken ct = default);
    Task<Product?> FindBySlugAsync(string slug, bool onlyActive, CancellationToken ct = default);
    Task<bool> SkuExistsAsync(string sku, Guid? exceptId = null, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default);
    Task AddAsync(Product entity, CancellationToken ct = default);
    Task UpdateAsync(Product entity, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task SetCategoriesAsync(Guid productId, IEnumerable<Guid> categoryIds, CancellationToken ct = default);
    Task<List<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);


}
