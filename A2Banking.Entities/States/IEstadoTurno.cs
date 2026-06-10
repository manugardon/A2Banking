using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.Entities.States
{
    public interface IEstadoTurno
    {
        bool PuedeCambiarA(string nuevoEstado);
    }
}
