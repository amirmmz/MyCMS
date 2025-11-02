using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Orders;
using MyCms.Site.Infrastructure;

[Route("checkout")]
public class CheckoutController : Controller
{
    private readonly IOrderService _orders;
    public CheckoutController(IOrderService orders) => _orders = orders;

    [HttpGet("")]
    public IActionResult Index() => View(new CheckoutDto());

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutDto dto)
    {
        var cart = SessionCart.Get(HttpContext);
        if (cart.Count == 0)
        {
            TempData["err"] = "سبد خالی است.";
            return RedirectToAction("Index", "Cart");
        }

        dto.Items = cart;
        try
        {
            var id = await _orders.CreateOrderAsync(dto);
            SessionCart.Clear(HttpContext);
            return RedirectToAction(nameof(Summary), new { id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(dto);
        }
    }

    [HttpGet("summary/{id:guid}")]
    public async Task<IActionResult> Summary(Guid id)
    {
        var o = await _orders.GetAsync(id);
        return o is null ? NotFound() : View(o);
    }

    // شبیه‌سازی پرداخت
    [HttpPost("pay/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        var ok = await _orders.ConfirmPaymentAsync(id);
        TempData[ok ? "ok" : "err"] = ok ? "پرداخت تایید شد." : "موجودی کافی نیست یا سفارش نامعتبر است.";
        return RedirectToAction(nameof(Summary), new { id });
    }
}
