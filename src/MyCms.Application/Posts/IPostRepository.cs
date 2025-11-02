using MyCms.Application.Common;
using MyCms.Domain.Entities;

namespace MyCms.Application.Posts;

public interface IPostRepository
{
    Task<PagedResult<Post>> SearchAsync(PostSearchRequest req, CancellationToken ct = default);
    Task<Post?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<Post?> FindBySlugAsync(string slug, bool onlyPublished, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, Guid? exceptId = null, CancellationToken ct = default);
    Task AddAsync(Post entity, CancellationToken ct = default);
    Task UpdateAsync(Post entity, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
