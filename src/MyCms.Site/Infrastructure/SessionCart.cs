using System.Text.Json;
using MyCms.Application.Orders;

namespace MyCms.Site.Infrastructure;
public static class SessionCart
{
    private const string Key = "CART";

    public static List<CartItemDto> Get(HttpContext ctx)
        => ctx.Session.TryGetValue(Key, out var _)
           ? JsonSerializer.Deserialize<List<CartItemDto>>(ctx.Session.GetString(Key)!) ?? new()
           : new();

    public static void Set(HttpContext ctx, List<CartItemDto> items)
        => ctx.Session.SetString(Key, JsonSerializer.Serialize(items));

    public static void Clear(HttpContext ctx) => ctx.Session.Remove(Key);
}
