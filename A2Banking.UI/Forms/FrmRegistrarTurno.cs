using A2Banking.BLL.Services;
using A2Banking.Entities.Models;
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
    public partial class FrmRegistrarTurno : Form
    {
        private readonly ClienteService clienteService =
    new ClienteService();

        private readonly SucursalService sucursalService =
            new SucursalService();

        private readonly ServicioService servicioService =
            new ServicioService();

        private readonly TurnoService turnoService =
    new TurnoService();

        public FrmRegistrarTurno()
        {
            InitializeComponent();
            CargarClientes();
            CargarSucursales();
            CargarServicios();
        }
        private void CargarClientes()
        {
            cmbClientes.DataSource =
                clienteService.ObtenerTodos();

            cmbClientes.DisplayMember = "Nombre";

            cmbClientes.ValueMember = "Id";
        }
        private void CargarSucursales()
        {
            cmbSucursales.DataSource =
                sucursalService.ObtenerTodas();

            cmbSucursales.DisplayMember = "Nombre";
            cmbSucursales.ValueMember = "Id";
        }
        private void CargarServicios()
        {
            cmbServicios.DataSource =
                servicioService.ObtenerTodos();

            cmbServicios.DisplayMember = "Nombre";
            cmbServicios.ValueMember = "Id";
        }

        private void FrmRegistrarTurno_Load(object sender, EventArgs e)
        {

        }

        private void bSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Turno turno = new Turno();

            // Armamos el turno pa' guardarlo
            turno.NumeroTurno =
                "T-" + DateTime.Now.Ticks.ToString().Substring(10);

            turno.ClienteId =
                Convert.ToInt32(cmbClientes.SelectedValue);

            turno.SucursalId =
                Convert.ToInt32(cmbSucursales.SelectedValue);

            turno.ServicioId =
                Convert.ToInt32(cmbServicios.SelectedValue);

            turno.EstadoActual = "Registrado";

            turno.FechaRegistro = DateTime.Now;

            bool resultado =
                turnoService.Registrar(turno);

            if (resultado)
            {
                MessageBox.Show(
                    "Turno registrado correctamente."
                );
            }
            else
            {
                MessageBox.Show(
                    "No se pudo registrar el turno."
                );
            }
        }

        private void btnGestionar_Click(object sender, EventArgs e)
        {
            FrmGestionTurnos frmGestionTurnos = new FrmGestionTurnos();
            frmGestionTurnos.ShowDialog();

        }
    }
}
