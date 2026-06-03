using Microsoft.AspNetCore.Mvc;

namespace TechNova.Web.Controllers;

public class RelatoriosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}