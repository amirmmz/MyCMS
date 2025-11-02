using Microsoft.EntityFrameworkCore;
using MyCms.Application.Common;
using MyCms.Application.Orders;
using MyCms.Domain.Entities;

namespace MyCms.Infrastructure.Repositories;

public sealed class EfOrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<List<Product>> GetProductsAsync(IEnumerable<Guid> ids, CancellationToken ct = default) =>
       db.Products.Where(p => ids.Contains(p.Id)).ToListAsync(ct);

    public async Task AddOrderAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
    }

    public async Task<Order?> FindAsync(Guid id, bool includeItems = false, CancellationToken ct = default)
    {
        IQueryable<Order> q = db.Orders.AsNoTracking();
        if (includeItems) q = q.Include(o => o.Items).Include(o => o.ShippingAddress);
        return await q.FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public Task<Order?> FindWithItemsAsync(Guid id, CancellationToken ct = default) =>
        db.Orders.AsNoTracking().Include(o => o.Items).Include(o => o.ShippingAddress)
          .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<PagedResult<Order>> SearchAsync(OrderSearchRequest req, CancellationToken ct = default)
    {
        var q = db.Orders.AsNoTracking().Include(o => o.Items).AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.Q))
            q = q.Where(o => o.Number.Contains(req.Q));

        if (!string.IsNullOrWhiteSpace(req.Status)
            && Enum.TryParse<OrderStatus>(req.Status, ignoreCase: true, out var s))
            q = q.Where(o => o.Status == s);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(o => o.CreatedAt)
                           .Skip((req.Page - 1) * req.PageSize)
                           .Take(req.PageSize)
                           .ToListAsync(ct);

        return new PagedResult<Order> { Items = items, Page = req.Page, PageSize = req.PageSize, TotalItems = total };
    }

    public async Task<bool> CancelAsync(Guid id, CancellationToken ct = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);
        if (order is null) return false;

        if (order.Status == OrderStatus.Paid)
        {
            var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(ct);
            foreach (var item in order.Items)
            {
                var p = products.First(x => x.Id == item.ProductId);
                p.Stock += item.Quantity; // برگشت موجودی
            }
        }

        order.Status = OrderStatus.Canceled;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }

    public async Task<bool> MarkPaidAndDecrementStockAsync(Guid orderId, CancellationToken ct = default)
    {
        // یک تراکنش برای اطمینان
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var order = await db.Orders.Include(o => o.Items)
                                   .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order is null || order.Status != OrderStatus.PendingPayment)
            return false;

        // چک موجودی
        var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(ct);

        foreach (var item in order.Items)
        {
            var p = products.First(x => x.Id == item.ProductId);
            if (p.Stock < item.Quantity)
                return false; // کافی نیست
        }

        // کم کردن موجودی
        foreach (var item in order.Items)
        {
            var p = products.First(x => x.Id == item.ProductId);
            p.Stock -= item.Quantity;
        }

        order.Status = OrderStatus.Paid;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }
}
