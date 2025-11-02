using Microsoft.AspNetCore.Mvc;

public class ErrorController : Controller
{
    [Route("error/404")] public IActionResult E404() => View("NotFound");
    [Route("error/500")] public IActionResult E500() => View("ServerError");
    [Route("error/{code:int}")]
    public IActionResult Code(int code)
        => code == 404 ? E404() : E500();
}
