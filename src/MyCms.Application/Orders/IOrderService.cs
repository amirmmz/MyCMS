using MyCms.Application.Common;

namespace MyCms.Application.Orders;

public interface IOrderService
{
    Task<Guid> CreateOrderAsync(CheckoutDto dto, CancellationToken ct = default);
    Task<bool> ConfirmPaymentAsync(Guid orderId, CancellationToken ct = default);
    Task<OrderSummaryDto?> GetAsync(Guid id, CancellationToken ct = default);

    // Admin
    Task<PagedResult<OrderListItemDto>> SearchAsync(OrderSearchRequest req, CancellationToken ct = default);
    Task<OrderDetailDto?> GetDetailAsync(Guid id, CancellationToken ct = default);
    Task<bool> CancelAsync(Guid id, CancellationToken ct = default);
}
