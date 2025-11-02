using Microsoft.AspNetCore.Mvc;
using MyCms.Site.Infrastructure;
using MyCms.Application.Orders;
using MyCms.Application.Products;
using MyCms.Site.Models;


[Route("cart")]
public class CartController : Controller
{
    private readonly IProductService _products;
    public CartController(IProductService products) => _products = products;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var raw = SessionCart.Get(HttpContext);
        if (raw.Count == 0) return View(new CartViewModel(new(), 0));

        var ids = raw.Select(x => x.ProductId).Distinct().ToList();
        var prods = await _products.GetByIdsAsync(ids);
        var items = (from c in raw
                     join p in prods on c.ProductId equals p.Id
                     select new CartViewItem(p.Id, p.Name,p.Slug, p.Price, c.Quantity, p.ImageUrl)).ToList();
        var total = items.Sum(i => i.UnitPrice * i.Quantity);
        return View(new CartViewModel(items, total));
    }

    [HttpPost("add"), ValidateAntiForgeryToken]
    public IActionResult Add(Guid productId, int qty = 1)
    {
        var cart = SessionCart.Get(HttpContext);
        var it = cart.FirstOrDefault(x => x.ProductId == productId);
        if (it is null) cart.Add(new CartItemDto { ProductId = productId, Quantity = Math.Max(1, qty) });
        else it.Quantity += Math.Max(1, qty);
        SessionCart.Set(HttpContext, cart);
        TempData["ok"] = "به سبد اضافه شد.";
        return Redirect(Request.Headers["Referer"].ToString() ?? "/products");
    }

    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(Guid productId)
    {
        var cart = SessionCart.Get(HttpContext);
        cart.RemoveAll(x => x.ProductId == productId);
        SessionCart.Set(HttpContext, cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("clear")]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        SessionCart.Clear(HttpContext);
        return RedirectToAction(nameof(Index));
    }
}
