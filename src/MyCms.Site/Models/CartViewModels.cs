namespace MyCms.Site.Models;

public record CartViewItem(
    Guid ProductId,
    string Name,
    string Slug,
    decimal UnitPrice,
    int Quantity,
    string? ImageUrl
);

public record CartViewModel(
    List<CartViewItem> Items,
    decimal Total
);
