using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EJDIC.Models;

namespace EJDIC.Controllers;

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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Login(string Nombre, string Apellido, DateTime Fecha)
    {
        if (string.IsNullOrWhiteSpace(Nombre) ||
            string.IsNullOrWhiteSpace(Apellido) ||
            Fecha == null)
        {
            ViewBag.ErrorMessage = "Todos los campos son obligatorios.";
            return View("Index");
        }
        Usuario Thiago = new Usuario(Nombre, Apellido, Fecha);
        int Edad = Thiago.ObtenerEdad();


        if (Thiago.Cumplio())
        {
            ViewBag.Mensaje = "cumpliste";
        }
        else
        {
            ViewBag.Mensaje = "todavia no cumpliste. Tenes";
        }


        ViewBag.Nombre = Nombre;
        ViewBag.Apellido = Apellido;
        ViewBag.Edad = Edad;


        return View("Resultado");
    }
}