using System.Text.Json;
using MyCms.Site.ViewModels;

namespace MyCms.Site.Services;

public class SessionCartService : ICartService
{
    private readonly IHttpContextAccessor _ctx;
    private const string Key = "cart";
    public SessionCartService(IHttpContextAccessor ctx) => _ctx = ctx;

    public Task AddAsync(Guid productId, int qty = 1)
    {
        var cart = Get();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item is null) cart.Add(new CartItemVm { ProductId = productId, Qty = qty });
        else item.Qty += qty;
        Save(cart);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid productId)
    {
        var cart = Get();
        cart.RemoveAll(x => x.ProductId == productId);
        Save(cart);
        return Task.CompletedTask;
    }

    public Task<CartVm> GetAsync() => Task.FromResult(new CartVm { Items = Get() });

    public Task ClearAsync() { Save(new List<CartItemVm>()); return Task.CompletedTask; }

    private List<CartItemVm> Get()
    {
        var s = _ctx.HttpContext!.Session.GetString(Key);
        return string.IsNullOrWhiteSpace(s) ? new() : (JsonSerializer.Deserialize<List<CartItemVm>>(s) ?? new());
    }
    private void Save(List<CartItemVm> items) =>
        _ctx.HttpContext!.Session.SetString(Key, JsonSerializer.Serialize(items));
}
