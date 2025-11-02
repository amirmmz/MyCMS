namespace MyCms.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }    // nvarchar(1024)
    public string? ImageAlt { get; set; }    // nvarchar(256)

    public bool Active { get; set; } = true;

    public ICollection<ProductCategory> Categories { get; set; } = new List<ProductCategory>();

}
