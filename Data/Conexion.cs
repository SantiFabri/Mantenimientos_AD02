using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Mantenimientos_AD02.Data
{
    public class Conexion
    {
        private readonly IConfiguration _configuration;

        public Conexion(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection ObtenerConexion()
        {
            string cadena = _configuration.GetConnectionString("ConexionSQL");
            return new SqlConnection(cadena);
        }
    }
}