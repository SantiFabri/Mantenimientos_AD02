
using Microsoft.Data.SqlClient;
using Mantenimientos_AD02.Data;
using Mantenimientos_AD02.Models;

namespace Mantenimientos_AD02.Repositories
{
    public class VehiculoRepository
    {
        private readonly Conexion _conexion;

        public VehiculoRepository(Conexion conexion)
        {
            _conexion = conexion;
        }

        // LISTAR VEHICULOS
        public List<Vehiculo> Listar()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "SELECT * FROM Vehiculos ORDER BY Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Vehiculo
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Placa = dr["Placa"].ToString()!,
                            Marca = dr["Marca"].ToString()!,
                            Modelo = dr["Modelo"].ToString()!,
                            Anio = Convert.ToInt16(dr["Anio"]),
                            Kilometraje = Convert.ToInt32(dr["Kilometraje"])
                        });
                    }
                }
            }

            return lista;
        }

        // BUSCAR VEHICULO POR ID
        public Vehiculo? ObtenerPorId(int id)
        {
            Vehiculo? vehiculo = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "SELECT * FROM Vehiculos WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            vehiculo = new Vehiculo
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Placa = dr["Placa"].ToString()!,
                                Marca = dr["Marca"].ToString()!,
                                Modelo = dr["Modelo"].ToString()!,
                                Anio = Convert.ToInt16(dr["Anio"]),
                                Kilometraje = Convert.ToInt32(dr["Kilometraje"])
                            };
                        }
                    }
                }
            }

            return vehiculo;
        }

        // INSERTAR VEHICULO
        public void Crear(Vehiculo vehiculo)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"INSERT INTO Vehiculos
                    (Placa, Marca, Modelo, Anio, Kilometraje)
                    VALUES
                    (@Placa, @Marca, @Modelo, @Anio, @Kilometraje)";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                    cmd.Parameters.AddWithValue("@Kilometraje", vehiculo.Kilometraje);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ACTUALIZAR VEHICULO
        public void Actualizar(Vehiculo vehiculo)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = @"UPDATE Vehiculos SET
                    Placa = @Placa,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    Anio = @Anio,
                    Kilometraje = @Kilometraje
                    WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", vehiculo.Id);
                    cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                    cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                    cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                    cmd.Parameters.AddWithValue("@Kilometraje", vehiculo.Kilometraje);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR VEHICULO
        public void Eliminar(int id)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                string sql = "DELETE FROM Vehiculos WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
