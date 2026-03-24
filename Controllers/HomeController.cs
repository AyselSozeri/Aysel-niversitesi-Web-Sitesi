using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AyselUniversitesi.Models;

namespace AyselUniversitesi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Hakkimizda()
    {
        return View();
    }


    public IActionResult Misyon()
    {
        return View();
    }


    public IActionResult Vizyon()
    {
        return View();
    }

    public IActionResult Rektorluk()
    {
        return View();
    }


    public IActionResult Akademik()
    {
        return View();
    }


    public IActionResult Idari()
    {
        return View();
    }


    public IActionResult Ogrenci()
    {
        return View();
    }

    public IActionResult Iletisim()
    {
        return View();
    }


    public IActionResult SanalTur()
    {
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
