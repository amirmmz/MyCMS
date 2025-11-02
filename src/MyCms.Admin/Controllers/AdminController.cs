using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyCms.Admin.Controllers;

[Authorize(Policy = "AdminOnly")]
public class AdminController : Controller
{
    [HttpGet("/admin")]
    public IActionResult Index() => View(); // یک ویوی ساده «Hello Admin» کافی است
}
