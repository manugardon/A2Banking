using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.Entities.States
{
    public class EnEsperaState : IEstadoTurno
    {
        public bool PuedeCambiarA(string nuevoEstado)
        {
            return nuevoEstado == "Llamado"
                || nuevoEstado == "Cancelado";
        }
    }
}
