using System.Globalization;

namespace EJDIC.Models;
public class Usuario
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public DateTime Fecha { get; set; }
    public int Edad { get; set; }
    public string Club { get; set; }
    public string Pais { get; set; }


    public Usuario()
    {

    }

    public Usuario (string nombre, string apellido, DateTime fecha, string club, string pais)
    {
        Nombre = nombre;
        Apellido = apellido;
        Fecha = fecha;
        Club = club;
        Pais = pais;
    }


    public int ObtenerEdad ()
    {
        Edad = DateTime.Now.Year - Fecha.Year;
        if (DateTime.Now.Month < Fecha.Month)
        {
            Edad--;
        }
        else if (DateTime.Now.Month == Fecha.Month && DateTime.Now.Day < Fecha.Day)
        {
            Edad--;
        }
        return Edad;
    }
    public bool Cumplio()
    {
        bool cumplio = true;
        if (DateTime.Now.Month < Fecha.Month)
        {
            cumplio = false;
        }
        else if (DateTime.Now.Month == Fecha.Month && DateTime.Now.Day < Fecha.Day)
        {
            cumplio = false;
        }
        return cumplio;
    }

    public string ObtenerClub()
    {
        return Club;
    }

    public string ObtenerPais()
    {
        return Pais;
    }
}


