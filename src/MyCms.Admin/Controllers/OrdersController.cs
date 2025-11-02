using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyCms.Application.Orders;
using MyCms.Application.Common;

namespace MyCms.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("admin/orders")]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? status, int page = 1)
    {
        var res = await _orders.SearchAsync(new OrderSearchRequest { Q = q, Status = status, Page = page, PageSize = 50 });
        ViewBag.q = q; ViewBag.status = status;
        return View(res.Items); // ساده‌اش می‌کنیم؛ بعداً اگر خواستی Pager می‌ذاریم
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var o = await _orders.GetDetailAsync(id);
        return o is null ? NotFound() : View(o);
    }

    [HttpPost("pay/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(Guid id)
    {
        var ok = await _orders.ConfirmPaymentAsync(id);
        TempData[ok ? "ok" : "err"] = ok ? "پرداخت تایید شد و موجودی کم شد." : "عدم امکان تایید پرداخت.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("cancel/{id:guid}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var ok = await _orders.CancelAsync(id);
        TempData[ok ? "ok" : "err"] = ok ? "سفارش کنسل شد." : "عدم امکان کنسل‌کردن.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
