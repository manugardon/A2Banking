using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.Entities.Models
{
    public class Turno
    {
        public int Id { get; set; }

        public string NumeroTurno { get; set; }

        public int ClienteId { get; set; }

        public int SucursalId { get; set; }

        public int ServicioId { get; set; }

        public string EstadoActual { get; set; }

        public DateTime FechaRegistro { get; set; }

    }
}
