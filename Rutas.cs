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
using Proyectofinal.ENTIT;

namespace ProyectoFinal
{
    public partial class Rutas : Form
    {
        RutaBLL bll = new RutaBLL();
        int idSeleccionado = 0;
        public Rutas()
        {
            InitializeComponent();
            dgvRutas.CellFormatting += dgvRutas_CellFormatting;
            CargarRutas();
        }


        private void Limpiar()
        {
            txtNombre.Clear();
            txtNombre.Focus();
            idSeleccionado = 0;
            dgvRutas.ClearSelection();
        }
        private void CargarRutas()
        {
            dgvRutas.DataSource = bll.Disponibles();

            dgvRutas.Columns["Disponible"].Visible = false;

            if (dgvRutas.Columns.Contains("Estado"))
                dgvRutas.Columns.Remove("Estado");

            DataGridViewComboBoxColumn estado =
                new DataGridViewComboBoxColumn();

            estado.Name = "Estado";
            estado.HeaderText = "Estado";

            estado.Items.Add("Disponible");
            estado.Items.Add("Ocupado");

            dgvRutas.Columns.Add(estado);

            foreach (DataGridViewRow fila in dgvRutas.Rows)
            {
                int valor = Convert.ToInt32(fila.Cells["Disponible"].Value);

                fila.Cells["Estado"].Value =
                    valor == 1 ? "Disponible" : "Ocupado";
            }

        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu("");

            menu.Show();

            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Insertar(txtNombre.Text.Trim());

                MessageBox.Show("Ruta guardada correctamente");
                CargarRutas();
                txtNombre.Clear();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvRutas.CurrentRow.Cells["Id"].Value);

            string estado =
            dgvRutas.CurrentRow.Cells["Estado"].Value.ToString();

            int disponible = estado == "Disponible" ? 1 : 0;

            bll.CambiarEstado(id, disponible);

            MessageBox.Show("Estado actualizado");

            CargarRutas();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una ruta");
                return;
            }

            MessageBox.Show("ID a eliminar: " + idSeleccionado);

            bll.Eliminar(idSeleccionado);

            CargarRutas();
            Limpiar();

            MessageBox.Show("Ruta eliminada");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dt = bll.Buscar(txtNombre.Text.Trim());
            dgvRutas.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron rutas");
                CargarRutas();
            }
        }

        private void dgvRutas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvRutas.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            }
        }

        private void Rutas_Load(object sender, EventArgs e)
        {

        }

        private void dgvRutas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRutas.Columns[e.ColumnIndex].Name == "Disponible")
            {
                int estado = Convert.ToInt32(e.Value);

                if (estado == 1)
                {
                    e.Value = "🟢 Disponible";
                    e.CellStyle.ForeColor = Color.Green;
                }
                else
                {
                    e.Value = "🔴 Ocupado";
                    e.CellStyle.ForeColor = Color.Red;
                }

                e.FormattingApplied = true;
            }
        }
    }
}
