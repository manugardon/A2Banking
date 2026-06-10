using A2Banking.BLL.Services;
using A2Banking.Entities.Models;
using A2Banking.Entities.States;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A2Banking.UI.Forms
{
    public partial class FrmGestionTurnos : Form
    {
        private readonly TurnoService turnoService =
        new TurnoService();
        public FrmGestionTurnos()
        {
            InitializeComponent();
            CargarTurnos();
        }
        private void CargarTurnos()
        {
            dgvTurnos.DataSource =
                turnoService.ObtenerTodos();
        }

        private void FrmGestionTurnos_Load(object sender, EventArgs e)
        {

        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno.");
                return;
            }

            int id =
                Convert.ToInt32(
                    dgvTurnos.CurrentRow.Cells["Id"].Value
                );

            string nuevoEstado =
                cmbEstado.Text;

            // Buscamos el turno actual
            Turno turnoActual =
                turnoService.ObtenerPorId(id);

            // Creamos el State correspondiente
            var estado =
                EstadoFactory.Crear(
                    turnoActual.EstadoActual
                );

            // Validamos si el cambio está permitido
            if (!estado.PuedeCambiarA(nuevoEstado))
            {
                MessageBox.Show(
                    "Transición de estado no permitida."
                );

                return;
            }

            // Si llega aquí, el cambio es válido
            bool resultado =
                turnoService.ActualizarEstado(
                    id,
                    nuevoEstado
                );

            if (resultado)
            {
                MessageBox.Show(
                    "Estado actualizado."
                );

                CargarTurnos();
            }
        }
    }
}
