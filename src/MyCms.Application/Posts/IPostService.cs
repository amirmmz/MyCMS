using MyCms.Application.Common;

namespace MyCms.Application.Posts;

public interface IPostService
{
    Task<PagedResult<PostListItemDto>> SearchAsync(PostSearchRequest req, CancellationToken ct = default);
    Task<PostDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PostDto?> GetBySlugAsync(string slug, bool onlyPublished = true, CancellationToken ct = default);
    Task<Guid> CreateAsync(PostUpsertDto dto, string? userId = null, CancellationToken ct = default);
    Task UpdateAsync(Guid id, PostUpsertDto dto, string? userId = null, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
