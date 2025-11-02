using MyCms.Application.Common;
using MyCms.Domain.Entities;

namespace MyCms.Application.Orders;

public sealed class OrderService(IOrderRepository repo) : IOrderService
{
    public async Task<Guid> CreateOrderAsync(CheckoutDto dto, CancellationToken ct = default)
    {
        if (dto.Items.Count == 0) throw new InvalidOperationException("سبد خرید خالی است.");
        if (string.IsNullOrWhiteSpace(dto.FullName) || string.IsNullOrWhiteSpace(dto.Phone) ||
            string.IsNullOrWhiteSpace(dto.City) || string.IsNullOrWhiteSpace(dto.Line1))
            throw new InvalidOperationException("اطلاعات آدرس ناقص است.");

        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await repo.GetProductsAsync(productIds, ct);
        if (products.Count != productIds.Count) throw new InvalidOperationException("محصولی یافت نشد.");
        var now = DateTimeOffset.UtcNow;
        var number = $"{now:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
        // ساخت سفارش + آیتم‌ها با قیمت فعلی
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Number= number, 
            Status = OrderStatus.PendingPayment,
            Items = dto.Items.Select(ci =>
            {
                var p = products.First(x => x.Id == ci.ProductId);
                if (ci.Quantity <= 0) throw new InvalidOperationException("تعداد نامعتبر است.");
                return new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = p.Id,
                    ProductName = p.Name,
                    UnitPrice = p.Price,
                    Quantity = ci.Quantity
                };
            }).ToList(),
            ShippingAddress = new OrderAddress
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName.Trim(),
                Phone = dto.Phone.Trim(),
                Email = dto.Email?.Trim(),
                City = dto.City.Trim(),
                Line1 = dto.Line1.Trim(),
                PostalCode = dto.PostalCode?.Trim()
            }
        };
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        await repo.AddOrderAsync(order, ct);
        return order.Id;
    }

    public Task<bool> ConfirmPaymentAsync(Guid orderId, CancellationToken ct = default)
        => repo.CancelAsync(orderId, ct);

    public async Task<OrderSummaryDto?> GetAsync(Guid id, CancellationToken ct = default)
    {
        var o = await repo.FindAsync(id, includeItems: false, ct);
        return o is null ? null : new OrderSummaryDto
        {
            Id = o.Id,
            Total = o.Total,
            Status = o.Status.ToString()
        };
    }
    public async Task<PagedResult<OrderListItemDto>> SearchAsync(OrderSearchRequest req, CancellationToken ct = default)
    {
        var res = await repo.SearchAsync(req, ct);
        return new PagedResult<OrderListItemDto>
        {
            Page = res.Page,
            PageSize = res.PageSize,
            TotalItems = res.TotalItems,
            Items = res.Items.Select(o => new OrderListItemDto
            {
                Id = o.Id,
                Number = o.Number,
                CreatedAt = o.CreatedAt,
                Status = o.Status.ToString(),
                Total = o.Total,
                ItemsCount = o.Items.Count
            }).ToList()
        };
    }

    public async Task<OrderDetailDto?> GetDetailAsync(Guid id, CancellationToken ct = default)
    {
        var o = await repo.FindWithItemsAsync(id, ct);
        if (o is null) return null;
        return new OrderDetailDto
        {
            Id = o.Id,
            Number = o.Number,
            CreatedAt = o.CreatedAt,
            Status = o.Status.ToString(),
            Total = o.Total,
            Items = o.Items.Select(i => new OrderItemDto { ProductId = i.ProductId, ProductName = i.ProductName, UnitPrice = i.UnitPrice, Quantity = i.Quantity }).ToList(),
            FullName = o.ShippingAddress?.FullName ?? "",
            Phone = o.ShippingAddress?.Phone ?? "",
            Email = o.ShippingAddress?.Email,
            City = o.ShippingAddress?.City ?? "",
            Line1 = o.ShippingAddress?.Line1 ?? "",
            PostalCode = o.ShippingAddress?.PostalCode
        };
    }
    public Task<bool> CancelAsync(Guid id, CancellationToken ct = default) => repo.CancelAsync(id, ct);

}
