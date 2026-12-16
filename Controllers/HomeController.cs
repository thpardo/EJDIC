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

    public IActionResult Login(string Nombre, string Apellido, string Club, string Pais)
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
        Pais = Usuario.ObtenerPais();
            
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
        ViewBag.Pais = Pais;


        return View("Resultado");
    }

    public IActionResult IrARegistrar()
    {
        return View("Registrar");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(string Nombre, string Apellido, DateTime Fecha, string Club, string Pais)
    {
        if (string.IsNullOrWhiteSpace(Nombre)
            || string.IsNullOrWhiteSpace(Apellido)
            || Fecha == null
            || string.IsNullOrWhiteSpace(Club)
            || string.IsNullOrWhiteSpace(Pais))
        {
        ViewBag.ErrorMessage = "Todos los campos son obligatorios.";
        return View("Registrar");
        }

        Nombre = Nombre.Trim();
        Apellido = Apellido.Trim();
        Club = Club.Trim();
        Pais = Pais.Trim();
        BD bd = new BD();

        Usuario Usuario = new Usuario
        {
            Nombre = Nombre,
            Apellido = Apellido,
            Fecha = Fecha,
            Club = Club,
            Pais = Pais,
        };

        bd.InsertarUsuario(Usuario);
        return View("Index");
    }
}