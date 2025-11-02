namespace MyCms.Domain.Entities;

public enum OrderStatus { Draft = 0, PendingPayment = 1, Paid = 2, Canceled = 3 }

public class Order
{
    public Guid Id { get; set; }
    public string Number { get; set; } = default!;   // ← اضافه شد
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;
    public decimal Total { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public OrderAddress? ShippingAddress { get; set; }
}


public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public Order Order { get; set; } = default!;
}

public class OrderAddress
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }

    public string FullName { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string? Email { get; set; }

    public string City { get; set; } = default!;
    public string Line1 { get; set; } = default!;
    public string? PostalCode { get; set; }

    public Order Order { get; set; } = default!;
}
