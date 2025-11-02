using MyCms.Site.ViewModels;

namespace MyCms.Site.Services;

public interface ICartService
{
    Task AddAsync(Guid productId, int qty = 1);
    Task RemoveAsync(Guid productId);
    Task<CartVm> GetAsync();
    Task ClearAsync();
}
