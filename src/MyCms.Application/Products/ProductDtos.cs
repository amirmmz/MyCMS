using System.ComponentModel.DataAnnotations;

namespace MyCms.Application.Products;

public sealed class ProductDto
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = default!;
    public string Name { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public string? ImageUrl { get; init; }
    public string? ImageAlt { get; init; }

    public bool Active { get; init; }
    public List<Guid> CategoryIds { get; init; } = new();

}

public sealed class ProductListItemDto
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = default!;
    public string Name { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public string? ImageUrl { get; init; }

    public bool Active { get; init; }
}

public sealed class ProductUpsertDto
{
    [Required, MaxLength(64)]
    public string Sku { get; set; } = default!;
    [Required, MaxLength(256)]
    public string Name { get; set; } = default!;
    [Required, MaxLength(128)]
    public string Slug { get; set; } = default!;
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
    [Url(ErrorMessage = "آدرس تصویر معتبر نیست.")]
    public string? ImageUrl { get; set; }
    [MaxLength(256)]
    public string? ImageAlt { get; set; }
    public bool Active { get; set; } = true;
    public List<Guid> CategoryIds { get; set; } = new(); // انتخاب چنددسته

}

public sealed class ProductSearchRequest
{
    public string? Q { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? Active { get; set; }
    public string? Category { get; set; } // slug

}
