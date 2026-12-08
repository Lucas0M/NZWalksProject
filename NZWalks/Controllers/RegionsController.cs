using Microsoft.AspNetCore.Mvc;

namespace NZWalks.Controllers;

public class RegionsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}