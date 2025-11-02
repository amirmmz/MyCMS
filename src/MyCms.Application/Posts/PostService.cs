using MyCms.Application.Common;
using MyCms.Domain.Entities;

namespace MyCms.Application.Posts;

public sealed class PostService : IPostService
{
    private readonly IPostRepository _repo;
    public PostService(IPostRepository repo) => _repo = repo;

    public async Task<PagedResult<PostListItemDto>> SearchAsync(PostSearchRequest req, CancellationToken ct = default)
    {
        var res = await _repo.SearchAsync(req, ct);
        return new PagedResult<PostListItemDto>
        {
            Items = res.Items.Select(p => new PostListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Type = p.Type,
                Published = p.Published,
                PublishedAt = p.PublishedAt
            }).ToList(),
            Page = res.Page,
            PageSize = res.PageSize,
            TotalItems = res.TotalItems
        };
    }

    public async Task<PostDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var p = await _repo.FindByIdAsync(id, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<PostDto?> GetBySlugAsync(string slug, bool onlyPublished = true, CancellationToken ct = default)
    {
        var p = await _repo.FindBySlugAsync(slug, onlyPublished, ct);
        return p is null ? null : ToDto(p);
    }

    public async Task<Guid> CreateAsync(PostUpsertDto dto, string? userId = null, CancellationToken ct = default)
    {
        var title = (dto.Title ?? "").Trim();
        var slug = (dto.Slug ?? "").Trim();
        var type = (dto.Type ?? "post").Trim();

        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("Title لازم است.");
        if (string.IsNullOrWhiteSpace(slug)) throw new InvalidOperationException("Slug لازم است.");
        if (type is not ("post" or "page")) throw new InvalidOperationException("Type نامعتبر است.");
        if (await _repo.SlugExistsAsync(slug, null, ct)) throw new InvalidOperationException("Slug تکراری است.");

        var e = new Post
        {
            Id = Guid.NewGuid(),
            Title = title,
            Slug = slug,
            Type = type,
            Content = dto.Content ?? "",
            Published = dto.Published,
            PublishedAt = dto.Published ? DateTimeOffset.UtcNow : null
        };
        await _repo.AddAsync(e, ct);
        return e.Id;
    }

    public async Task UpdateAsync(Guid id, PostUpsertDto dto, string? userId = null, CancellationToken ct = default)
    {
        var p = await _repo.FindByIdAsync(id, ct) ?? throw new KeyNotFoundException();
        var title = (dto.Title ?? "").Trim();
        var slug = (dto.Slug ?? "").Trim();
        var type = (dto.Type ?? "post").Trim();

        if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("Title لازم است.");
        if (string.IsNullOrWhiteSpace(slug)) throw new InvalidOperationException("Slug لازم است.");
        if (type is not ("post" or "page")) throw new InvalidOperationException("Type نامعتبر است.");
        if (await _repo.SlugExistsAsync(slug, id, ct)) throw new InvalidOperationException("Slug تکراری است.");

        p.Title = title; p.Slug = slug; p.Type = type;
        p.Content = dto.Content ?? "";
        if (!p.Published && dto.Published) p.PublishedAt = DateTimeOffset.UtcNow;
        if (p.Published && !dto.Published) p.PublishedAt = null;
        p.Published = dto.Published;

        await _repo.UpdateAsync(p, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => _repo.DeleteAsync(id, ct);

    private static PostDto ToDto(Post p) => new()
    {
        Id = p.Id,
        Type = p.Type,
        Title = p.Title,
        Slug = p.Slug,
        Content = p.Content,
        Published = p.Published,
        PublishedAt = p.PublishedAt
    };
}
