using A2Banking.DAL.Repositories;
using A2Banking.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.BLL.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository repository =
           new ClienteRepository();

        public List<Cliente> ObtenerTodos()
        {
            return repository.ObtenerTodos();
        }
    }
}
