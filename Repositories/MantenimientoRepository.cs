
using Microsoft.Data.SqlClient;
using Mantenimientos_AD02.Data;
using Mantenimientos_AD02.Models;

namespace Mantenimientos_AD02.Repositories
{
    public class MantenimientoRepository
    {
        private readonly Conexion _conexion;

        public MantenimientoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // 1. LISTAR MANTENIMIENTOS
        public List<Mantenimiento> Listar()
        {
            List<Mantenimiento> lista = new List<Mantenimiento>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
                    SELECT M.*, V.Placa, T.Nombre
                    FROM Mantenimientos M
                    INNER JOIN Vehiculos V ON M.IdVehiculo = V.Id
                    INNER JOIN TipoMantenimiento T
                        ON M.IdTipoMantenimiento = T.Id
                    ORDER BY M.Id DESC";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Mantenimiento
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            IdVehiculo = Convert.ToInt32(dr["IdVehiculo"]),
                            IdTipoMantenimiento = Convert.ToInt32(dr["IdTipoMantenimiento"]),
                            Fecha = Convert.ToDateTime(dr["Fecha"]),
                            Hora = (TimeSpan)dr["Hora"],
                            Kilometraje = Convert.ToInt32(dr["Kilometraje"]),
                            Estado = dr["Estado"].ToString()!,
                            Observaciones = dr["Observaciones"] == DBNull.Value
                                ? null
                                : dr["Observaciones"].ToString(),

                            Vehiculo = new Vehiculo
                            {
                                Placa = dr["Placa"].ToString()!
                            },

                            TipoMantenimiento = new TipoMantenimiento
                            {
                                Nombre = dr["Nombre"].ToString()!
                            }
                        });
                    }
                }
            }

            return lista;
        }

        // 2. BUSCAR POR ID
        public Mantenimiento? ObtenerPorId(int id)
        {
            Mantenimiento? mantenimiento = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
                    SELECT *
                    FROM Mantenimientos
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            mantenimiento = new Mantenimiento
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                IdVehiculo = Convert.ToInt32(dr["IdVehiculo"]),
                                IdTipoMantenimiento = Convert.ToInt32(dr["IdTipoMantenimiento"]),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                Hora = (TimeSpan)dr["Hora"],
                                Kilometraje = Convert.ToInt32(dr["Kilometraje"]),
                                Estado = dr["Estado"].ToString()!,
                                Observaciones = dr["Observaciones"] == DBNull.Value
                                    ? null
                                    : dr["Observaciones"].ToString()
                            };
                        }
                    }
                }
            }

            return mantenimiento;
        }

        // 3. CREAR MANTENIMIENTO
        public void Crear(Mantenimiento mantenimiento)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
                    INSERT INTO Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha,
                     Hora, Kilometraje, Estado, Observaciones)
                    VALUES
                    (@IdVehiculo, @IdTipoMantenimiento, @Fecha,
                     @Hora, @Kilometraje, @Estado, @Observaciones)";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    AgregarParametros(cmd, mantenimiento);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 4. ACTUALIZAR MANTENIMIENTO
        public void Actualizar(Mantenimiento mantenimiento)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
                    UPDATE Mantenimientos SET
                        IdVehiculo = @IdVehiculo,
                        IdTipoMantenimiento = @IdTipoMantenimiento,
                        Fecha = @Fecha,
                        Hora = @Hora,
                        Kilometraje = @Kilometraje,
                        Estado = @Estado,
                        Observaciones = @Observaciones
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    AgregarParametros(cmd, mantenimiento);

                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int)
                        .Value = mantenimiento.Id;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 5. CAMBIAR ESTADO
        public void CambiarEstado(int id, string estado)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"
                    UPDATE Mantenimientos
                    SET Estado = @Estado
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Estado", System.Data.SqlDbType.NVarChar, 30).Value = estado;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 6. ELIMINAR MANTENIMIENTO
        public void Eliminar(int id)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "DELETE FROM Mantenimientos WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // PARAMETROS COMPARTIDOS
        private void AgregarParametros(
            SqlCommand cmd, Mantenimiento mantenimiento)
        {
            cmd.Parameters.Add("@IdVehiculo", System.Data.SqlDbType.Int)
                .Value = mantenimiento.IdVehiculo;

            cmd.Parameters.Add("@IdTipoMantenimiento", System.Data.SqlDbType.Int)
                .Value = mantenimiento.IdTipoMantenimiento;

            cmd.Parameters.Add("@Fecha", System.Data.SqlDbType.Date)
                .Value = mantenimiento.Fecha.Date;

            cmd.Parameters.Add("@Hora", System.Data.SqlDbType.Time)
                .Value = mantenimiento.Hora;

            cmd.Parameters.Add("@Kilometraje", System.Data.SqlDbType.Int)
                .Value = mantenimiento.Kilometraje;

            cmd.Parameters.Add("@Estado", System.Data.SqlDbType.NVarChar, 30)
                .Value = mantenimiento.Estado;

            cmd.Parameters.Add("@Observaciones", System.Data.SqlDbType.NVarChar, 500)
                .Value = (object?)mantenimiento.Observaciones ?? DBNull.Value;
        }
    }
}
