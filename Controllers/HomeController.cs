using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CheckpointVII_Boletim_de_Notas.Models;

namespace CheckpointVII_Boletim_de_Notas.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Boletim()
    {
        ViewBag.Disciplinas = new List<string>
        {
            "Matemática",
            "Português",
            "História",
            "Ciências",
            "Inglês"
        };

        ViewBag.Notas = new List<decimal>
        {
            9.5m,
            7.0m,
            8.2m,
            5.4m,
            4.8m
        };

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
