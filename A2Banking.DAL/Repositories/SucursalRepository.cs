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
    public class SucursalRepository
    {
        private readonly Conexion conexion = new Conexion();

        public List<Sucursal> ObtenerTodas()
        {
            List<Sucursal> lista = new List<Sucursal>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Sucursales";

                SqlCommand cmd = new SqlCommand(query, cn);

                cn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Sucursal
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Direccion = reader["Direccion"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}
