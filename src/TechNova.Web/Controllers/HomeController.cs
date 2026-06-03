
using Microsoft.AspNetCore.Mvc;

namespace TechNova.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
