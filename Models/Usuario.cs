namespace EJDIC.Models;
public class Usuario
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public DateTime Fecha { get; set; }
    public int Edad { get; set; }


    public Usuario (string nombre, string apellido, DateTime fecha)
    {
        Nombre = nombre;
        Apellido = apellido;
        Fecha = fecha;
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


}


