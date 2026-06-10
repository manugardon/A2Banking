using A2Banking.DAL.Database;
using A2Banking.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.DAL.Repositories
{
    public class ServicioRepository
    {
        private readonly Conexion conexion = new Conexion();

        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> lista = new List<Servicio>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Servicios";

                SqlCommand cmd = new SqlCommand(query, cn);

                cn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Servicio
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}
