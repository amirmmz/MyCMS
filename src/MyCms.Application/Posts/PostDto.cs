using System.ComponentModel.DataAnnotations;

namespace MyCms.Application.Posts;

public sealed class PostDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = "post";
    public string Title { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public string Content { get; init; } = "";
    public bool Published { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
}

public sealed class PostListItemDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public string Type { get; init; } = "post";
    public bool Published { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
}

public sealed class PostUpsertDto
{
    [Required, MaxLength(256)]
    public string Title { get; set; } = default!;
    [Required, MaxLength(128)]
    public string Slug { get; set; } = default!;
    [Required]
    [RegularExpression("^(post|page)$", ErrorMessage = "Type باید post یا page باشد.")]
    public string Type { get; set; } = "post";
    public string Content { get; set; } = "";
    public bool Published { get; set; }
}

public sealed class PostSearchRequest
{
    public string? Q { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Type { get; set; } // post | page | null
    public bool? Published { get; set; }
}
