using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.DAL.Database
{
    public class Conexion
    {
        private string cadena =
             "Data Source=Emmanuel;Initial Catalog=A2BankingDB;User ID=sa;Password=123456789;TrustServerCertificate=True";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
