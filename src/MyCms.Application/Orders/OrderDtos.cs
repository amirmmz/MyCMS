namespace MyCms.Application.Orders;

public sealed class CartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public sealed class CheckoutDto
{
    public string FullName { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string? Email { get; set; }
    public string City { get; set; } = default!;
    public string Line1 { get; set; } = default!;
    public string? PostalCode { get; set; }

    public List<CartItemDto> Items { get; set; } = new();
}

public sealed class OrderSummaryDto
{
    public Guid Id { get; init; }
    public decimal Total { get; init; }
    public string Status { get; init; } = default!;
}

public sealed class OrderListItemDto
{
    public Guid Id { get; init; }
    public string Number { get; init; } = default!;
    public DateTimeOffset CreatedAt { get; init; }
    public string Status { get; init; } = default!;
    public decimal Total { get; init; }
    public int ItemsCount { get; init; }
}

public sealed class OrderItemDto
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
}

public sealed class OrderDetailDto
{
    public Guid Id { get; init; }
    public string Number { get; init; } = default!;
    public DateTimeOffset CreatedAt { get; init; }
    public string Status { get; init; } = default!;
    public decimal Total { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();

    // Address
    public string FullName { get; init; } = default!;
    public string Phone { get; init; } = default!;
    public string? Email { get; init; }
    public string City { get; init; } = default!;
    public string Line1 { get; init; } = default!;
    public string? PostalCode { get; init; }
}

public sealed class OrderSearchRequest
{
    public string? Q { get; set; }          // Number
    public string? Status { get; set; }     // "Paid" | "PendingPayment" | "Canceled" | ...
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}