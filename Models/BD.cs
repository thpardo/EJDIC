using Microsoft.Data.SqlClient;
using Dapper;

namespace EJDIC.Models;

public class BD
{
    private string _connectionString = @"Server=localhost\SQLEXPRESS;Database=DIC;
    Integrated Security=True;TrustServerCertificate=True;";
    private SqlConnection ObtenerConexion()
    {
        return new SqlConnection(_connectionString);
    }

    public Usuario? GetUsuario(string nombre, string apellido)
    {
        using (var connection = ObtenerConexion())
        {
            string query = @"SELECT * FROM Usuario
                             WHERE Nombre = @nombre AND Apellido = @apellido";
            return connection.QueryFirstOrDefault<Usuario>(
                query, new { nombre, apellido });
        }
    }
}
