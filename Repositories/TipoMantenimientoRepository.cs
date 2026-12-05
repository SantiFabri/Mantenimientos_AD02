
using Microsoft.Data.SqlClient;
using Mantenimientos_AD02.Data;
using Mantenimientos_AD02.Models;

namespace Mantenimientos_AD02.Repositories
{
    public class TipoMantenimientoRepository
    {
        private readonly Conexion _conexion;

        public TipoMantenimientoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // LISTAR TIPOS DE MANTENIMIENTO
        public List<TipoMantenimiento> Listar()
        {
            List<TipoMantenimiento> lista = new List<TipoMantenimiento>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "SELECT * FROM TipoMantenimiento ORDER BY Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new TipoMantenimiento
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString()!,
                            Descripcion = dr["Descripcion"] == DBNull.Value
                                ? null
                                : dr["Descripcion"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // BUSCAR POR ID
        public TipoMantenimiento? ObtenerPorId(int id)
        {
            TipoMantenimiento? tipo = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "SELECT * FROM TipoMantenimiento WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            tipo = new TipoMantenimiento
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Nombre = dr["Nombre"].ToString()!,
                                Descripcion = dr["Descripcion"] == DBNull.Value
                                    ? null
                                    : dr["Descripcion"].ToString()
                            };
                        }
                    }
                }
            }

            return tipo;
        }

        // CREAR
        public void Crear(TipoMantenimiento tipo)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"INSERT INTO TipoMantenimiento
                    (Nombre, Descripcion)
                    VALUES (@Nombre, @Descripcion)";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", tipo.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion",
                        (object?)tipo.Descripcion ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ACTUALIZAR
        public void Actualizar(TipoMantenimiento tipo)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"UPDATE TipoMantenimiento SET
                    Nombre = @Nombre,
                    Descripcion = @Descripcion
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", tipo.Id);
                    cmd.Parameters.AddWithValue("@Nombre", tipo.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion",
                        (object?)tipo.Descripcion ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "DELETE FROM TipoMantenimiento WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
