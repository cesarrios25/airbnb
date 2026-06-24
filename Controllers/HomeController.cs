using CesarAirbnbBackend.Models;

using Microsoft.AspNetCore.Mvc;

using System.Diagnostics;

namespace CesarAirbnbBackend.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Propiedades");

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
