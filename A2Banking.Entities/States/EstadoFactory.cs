using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A2Banking.Entities.States
{
    public static class EstadoFactory
    {
        public static IEstadoTurno Crear(string estado)
        {
            switch (estado)
            {
                case "Registrado":
                    return new RegistradoState();

                case "En Espera":
                    return new EnEsperaState();

                case "Llamado":
                    return new LlamadoState();

                case "Finalizado":
                    return new FinalizadoState();

                case "Cancelado":
                    return new CanceladoState();

                default:
                    return null;
            }
        }
    }
}
