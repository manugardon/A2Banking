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
    public class ClienteRepository
    {
        private readonly Conexion conexion = new Conexion();

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> clientes = new List<Cliente>();

            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                string query = "SELECT * FROM Clientes";

                SqlCommand cmd = new SqlCommand(query, cn);

                cn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Correo = reader["Correo"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }

            return clientes;
        }
    }
}
