using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyectofinal.BLL;

namespace ProyectoFinal
{
    public partial class Asignacioness : Form
    {
        AsignacionBLL bll = new AsignacionBLL();
        int idSeleccionado = 0;
        string tipoUsuario = "";
        public Asignacioness(string t)
        {
            InitializeComponent();
            tipoUsuario = t;
            CargarTodo();
            Limpiar();
        }

        //METODOS

        private void CargarTodo()
        {

            cboChofer.DataSource = bll.Choferes();
            cboChofer.DisplayMember = "Nombre";
            cboChofer.ValueMember = "Id";

            cboAutobus.DataSource = bll.Autobuses();
            cboAutobus.DisplayMember = "Marca";
            cboAutobus.ValueMember = "Id";

            cboRuta.DataSource = bll.Rutas();
            cboRuta.DisplayMember = "Nombre";
            cboRuta.ValueMember = "Id";

            dgvAsignaciones.DataSource = bll.Mostrar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;

            if (cboChofer.Items.Count > 0)
                cboChofer.SelectedIndex = 0;

            if (cboAutobus.Items.Count > 0)
                cboAutobus.SelectedIndex = 0;

            if (cboRuta.Items.Count > 0)
                cboRuta.SelectedIndex = 0;

            dgvAsignaciones.ClearSelection();
        }


        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (cboChofer.SelectedIndex == -1 ||
                 cboAutobus.SelectedIndex == -1 ||
                 cboRuta.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione chofer, autobús y ruta");
                return;
            }

            bll.Asignar(
                Convert.ToInt32(cboChofer.SelectedValue),
                Convert.ToInt32(cboAutobus.SelectedValue),
                Convert.ToInt32(cboRuta.SelectedValue)
            );

            MessageBox.Show("Asignación realizada");

            CargarTodo();
            Limpiar();
        }

        private void btnLiberar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una asignación");
                return;
            }

            bll.Liberar(idSeleccionado);

            MessageBox.Show("Asignación liberada");

            CargarTodo();
            Limpiar();
        }


        private void btnSalir_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu("");

            menu.Show();

            this.Close();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            cboChofer.SelectedValue.ToString() + " - " +
            cboAutobus.SelectedValue.ToString() + " - " +
            cboRuta.SelectedValue.ToString()
            );


        }

        private void dgvAsignaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvAsignaciones.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells[0].Value);

                cboChofer.SelectedValue = fila.Cells[1].Value;
                cboAutobus.SelectedValue = fila.Cells[3].Value;
                cboRuta.SelectedValue = fila.Cells[5].Value;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Asignacioness_Load(object sender, EventArgs e)
        {
            if (tipoUsuario == "Usuario")
            {
                btnAsignar.Enabled = false;
                btnLiberar.Enabled = false;
                btnLimpiar.Enabled = false;
                btnModificar.Enabled = false;

            }
        }
    }
    
}
