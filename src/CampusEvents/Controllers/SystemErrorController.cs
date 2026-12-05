using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;
namespace CampusEvents.Controllers;
[AllowAnonymous]
public class SystemErrorController : Controller
{
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index()
    {
        Response.StatusCode = 500;
        return View("~/Views/Shared/SystemError.cshtml", Activity.Current?.Id ?? HttpContext.TraceIdentifier);
    }
}
