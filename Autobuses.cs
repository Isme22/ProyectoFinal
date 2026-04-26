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
    public partial class Autobuses : Form
    {
        AutobusBLL bll = new AutobusBLL();
        int idSeleccionado = 0;
        string tipoUsuario = "";
        public Autobuses(string t)
        {
            InitializeComponent();
            CargarAutobuses();
            tipoUsuario = t;
        }
        private void CargarAutobuses()
        {
            dgvAutobuses.DataSource = bll.Mostrar();

            dgvAutobuses.Columns["Disponible"].Visible = false;

            if (dgvAutobuses.Columns.Contains("Estado"))
                dgvAutobuses.Columns.Remove("Estado");

            DataGridViewComboBoxColumn estado =
                new DataGridViewComboBoxColumn();

            estado.Name = "Estado";
            estado.HeaderText = "Estado";

            estado.Items.Add("Disponible");
            estado.Items.Add("Ocupado");

            dgvAutobuses.Columns.Add(estado);

            foreach (DataGridViewRow fila in dgvAutobuses.Rows)
            {
                int valor = Convert.ToInt32(fila.Cells["Disponible"].Value);

                fila.Cells["Estado"].Value =
                    valor == 1 ? "Disponible" : "Ocupado";
            }
        }

        private void Limpiar()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtPlaca.Clear();
            txtColor.Clear();
            numAnio.Value = 2024;
            txtMarca.Focus();
            idSeleccionado = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu("");

            menu.Show();

            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Autobus a = new Autobus()
            {
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text,
                Placa = txtPlaca.Text,
                Color = txtColor.Text,
                Anio = numAnio.Text
            };
            bll.Insertar(a);
            MessageBox.Show("Autobús guardado");
            CargarAutobuses();
            Limpiar();
        }

        

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DataTable dt = bll.Buscar(txtMarca.Text);

            dgvAutobuses.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron autobuses");
                CargarAutobuses();
            }
            else
            {
                MessageBox.Show("Autobuses encontrados: " + dt.Rows.Count);
            }
        }

        

        private void dgvAutobuses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAutobuses.CurrentRow != null)
            {
                idSeleccionado = Convert.ToInt32(dgvAutobuses.CurrentRow.Cells[0].Value);

                txtMarca.Text = dgvAutobuses.CurrentRow.Cells[1].Value.ToString();
                txtModelo.Text = dgvAutobuses.CurrentRow.Cells[2].Value.ToString();
                txtPlaca.Text = dgvAutobuses.CurrentRow.Cells[3].Value.ToString();
                txtColor.Text = dgvAutobuses.CurrentRow.Cells[4].Value.ToString();
                numAnio.Text = dgvAutobuses.CurrentRow.Cells[5].Value.ToString();
            }
        }

        private void dgvAutobuses_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAutobuses.Columns[e.ColumnIndex].Name == "Disponible")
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

        private void Autobuses_Load(object sender, EventArgs e)
        {
            dgvAutobuses.AllowUserToAddRows = false;
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

            try
            {
                if (dgvAutobuses.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un autobús.");
                    return;
                }

                int id = Convert.ToInt32(dgvAutobuses.CurrentRow.Cells[0].Value);

                DialogResult r = MessageBox.Show(
                    "¿Seguro que desea eliminar este autobús?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    bll.Eliminar(id);

                    MessageBox.Show("Autobús eliminado correctamente");

                    CargarAutobuses();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se puede eliminar porque está asignado.\n\n" + ex.Message);
            }
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvAutobuses.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una fila.");
                    return;
                }

                if (dgvAutobuses.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Seleccione una fila válida.");
                    return;
                }

                int id = Convert.ToInt32(dgvAutobuses.CurrentRow.Cells[0].Value);

                Autobus a = new Autobus()
                {
                    Id = id,
                    Marca = txtMarca.Text,
                    Modelo = txtModelo.Text,
                    Placa = txtPlaca.Text,
                    Color = txtColor.Text,
                    Anio = numAnio.Text
                };

                bll.Modificar(a);

                MessageBox.Show("Autobús modificado correctamente");

                CargarAutobuses();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
