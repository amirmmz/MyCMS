using MyCms.Domain.Entities;
using MyCms.Application.Common;

namespace MyCms.Application.Orders;

public interface IOrderRepository
{
    Task<List<Product>> GetProductsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task AddOrderAsync(Order order, CancellationToken ct = default);
    Task<Order?> FindAsync(Guid id, bool includeItems = false, CancellationToken ct = default);

    // Admin
    Task<PagedResult<Order>> SearchAsync(OrderSearchRequest req, CancellationToken ct = default);
    Task<Order?> FindWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<bool> CancelAsync(Guid id, CancellationToken ct = default);  // اگر Paid بود موجودی را برمی‌گرداند و Canceled می‌کند
}
