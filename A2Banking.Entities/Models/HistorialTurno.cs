using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.Entities.Models
{
    public class HistorialTurno
    {
        public int Id { get; set; }

        public int TurnoId { get; set; }

        public string EstadoAnterior { get; set; }

        public string EstadoNuevo { get; set; }

        public DateTime FechaCambio { get; set; }

    }
}
