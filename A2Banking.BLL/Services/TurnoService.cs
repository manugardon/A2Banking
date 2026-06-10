using A2Banking.DAL.Repositories;
using A2Banking.Entities.Models;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.BLL.Services
{
    public class TurnoService
    {
        private readonly TurnoRepository repository =
          new TurnoRepository();

        public bool Registrar(Turno turno)
        {
            return repository.Guardar(turno);
        }
        public List<Turno> ObtenerTodos()
        {
            return repository.ObtenerTodos();
        }
        public bool ActualizarEstado(int id, string estado)
        {
            return repository.ActualizarEstado(id, estado);
        }
        public Turno ObtenerPorId(int id)
        {
            return repository.ObtenerPorId(id);
        }
    }
}
