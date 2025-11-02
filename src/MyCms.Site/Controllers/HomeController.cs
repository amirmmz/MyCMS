using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCms.Infrastructure;

namespace MyCms.Site.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var latestPosts = await _db.Posts.AsNoTracking()
            .Where(p => p.Published)
            .OrderByDescending(p => p.PublishedAt).Take(5).ToListAsync();

        var latestProducts = await _db.Products.AsNoTracking()
            .Where(p => p.Active)
            .OrderByDescending(p => p.Id).Take(8).ToListAsync();

        ViewBag.LatestPosts = latestPosts;
        ViewBag.LatestProducts = latestProducts;
        return View();
    }
}
