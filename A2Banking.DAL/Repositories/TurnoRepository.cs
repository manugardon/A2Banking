using A2Banking.DAL.Database;
using A2Banking.Entities.Models;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.DAL.Repositories
{
    public class TurnoRepository
    {
        private readonly Conexion conexion = new Conexion();

        public bool Guardar(Turno turno)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query = @"INSERT INTO Turnos
                                (
                                    NumeroTurno,
                                    ClienteId,
                                    SucursalId,
                                    ServicioId,
                                    EstadoActual,
                                    FechaRegistro
                                )
                                VALUES
                                (
                                    @NumeroTurno,
                                    @ClienteId,
                                    @SucursalId,
                                    @ServicioId,
                                    @EstadoActual,
                                    @FechaRegistro
                                )";

                SqlCommand cmd = new SqlCommand(query, cn);

                cmd.Parameters.AddWithValue("@NumeroTurno", turno.NumeroTurno);
                cmd.Parameters.AddWithValue("@ClienteId", turno.ClienteId);
                cmd.Parameters.AddWithValue("@SucursalId", turno.SucursalId);
                cmd.Parameters.AddWithValue("@ServicioId", turno.ServicioId);
                cmd.Parameters.AddWithValue("@EstadoActual", turno.EstadoActual);
                cmd.Parameters.AddWithValue("@FechaRegistro", turno.FechaRegistro);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<Turno> ObtenerTodos()
        {
            List<Turno> lista = new List<Turno>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Turnos";

                SqlCommand cmd = new SqlCommand(query, cn);

                cn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Turno
                    {
                        Id = (int)reader["Id"],
                        NumeroTurno = reader["NumeroTurno"].ToString(),
                        ClienteId = (int)reader["ClienteId"],
                        SucursalId = (int)reader["SucursalId"],
                        ServicioId = (int)reader["ServicioId"],
                        EstadoActual = reader["EstadoActual"].ToString(),
                        FechaRegistro = (DateTime)reader["FechaRegistro"]
                    });
                }
            }

            return lista;
        }
        public bool ActualizarEstado(int id, string nuevoEstado)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query =
                    @"UPDATE Turnos
              SET EstadoActual = @Estado
              WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, cn);

                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public Turno ObtenerPorId(int id)
        {
            Turno turno = null;

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query =
                    "SELECT * FROM Turnos WHERE Id=@Id";

                SqlCommand cmd =
                    new SqlCommand(query, cn);

                cmd.Parameters.AddWithValue("@Id", id);

                cn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    turno = new Turno
                    {
                        Id = (int)reader["Id"],
                        NumeroTurno =
                            reader["NumeroTurno"].ToString(),
                        ClienteId =
                            (int)reader["ClienteId"],
                        SucursalId =
                            (int)reader["SucursalId"],
                        ServicioId =
                            (int)reader["ServicioId"],
                        EstadoActual =
                            reader["EstadoActual"].ToString(),
                        FechaRegistro =
                            (DateTime)reader["FechaRegistro"]
                    };
                }
            }

            return turno;
        }
    }


}
