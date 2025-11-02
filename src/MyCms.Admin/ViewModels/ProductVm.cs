using System.ComponentModel.DataAnnotations;

namespace MyCms.Admin.ViewModels;

public class ProductVm
{
    public Guid? Id { get; set; }

    [Required, MaxLength(64)]
    public string Sku { get; set; } = default!;

    [Required, MaxLength(256)]
    public string Name { get; set; } = default!;

    [Required, MaxLength(128)]
    public string Slug { get; set; } = default!;

    [Range(0, 1_000_000_000)]
    public decimal Price { get; set; }

    [Range(0, 1_000_000)]
    public int Stock { get; set; }

    public bool Active { get; set; } = true;
}
