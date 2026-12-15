using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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

    public IActionResult Login(string Nombre, string Apellido, string Club)
    {
        int Edad = 0;
        if (string.IsNullOrWhiteSpace(Nombre) ||
            string.IsNullOrWhiteSpace(Apellido))
        {
            ViewBag.ErrorMessage = "Todos los campos son obligatorios.";
            return View("Index");
        }
        BD bd = new BD();
        Usuario Usuario = bd.GetUsuario(Nombre, Apellido);
        Edad = Usuario.ObtenerEdad();
        Club = Usuario.ObtenerClub();
            
        if (Usuario.Cumplio())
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
        ViewBag.Club = Club;


        return View("Resultado");
    }
}