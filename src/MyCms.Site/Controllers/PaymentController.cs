using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCms.Domain.Entities;
using MyCms.Infrastructure;

namespace MyCms.Site.Controllers;

public class PaymentController : Controller
{
    private readonly AppDbContext _db;
    public PaymentController(AppDbContext db) => _db = db;

    [HttpGet("/payment/fake")]
    public async Task<IActionResult> Fake(Guid orderId)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost("/payment/fake/confirm")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(Guid orderId)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null) return NotFound();
        order.Status = OrderStatus.Paid;
        await _db.SaveChangesAsync();
        TempData["ok"] = "پرداخت انجام شد.";
        return RedirectToAction("Index", "Home");
    }
}
