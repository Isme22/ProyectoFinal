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
    public partial class Chofer : Form
    {
        ChoferBLL bll = new ChoferBLL();
        string tipoUsuario = "";
        public Chofer(string t)
        {
            InitializeComponent();
            tipoUsuario = t;
            dgvChofer.CellFormatting += dgvChofer_CellFormatting;
            CargarChoferes();
        }


        private void CargarChoferes()
        {
            dgvChofer.DataSource = bll.Mostrar();

            dgvChofer.Columns["Disponible"].Visible = false;

            if (dgvChofer.Columns.Contains("Estado"))
                dgvChofer.Columns.Remove("Estado");

            DataGridViewComboBoxColumn estado =
                new DataGridViewComboBoxColumn();

            estado.Name = "Estado";
            estado.HeaderText = "Estado";

            estado.Items.Add("Disponible");
            estado.Items.Add("Ocupado");

            dgvChofer.Columns.Add(estado);

            foreach (DataGridViewRow fila in dgvChofer.Rows)
            {
                int valor = Convert.ToInt32(fila.Cells["Disponible"].Value);

                fila.Cells["Estado"].Value =
                    valor == 1 ? "Disponible" : "Ocupado";
            }

        }

        private void btnSalirChofer_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu("");

            menu.Show();

            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                // Validación
                if (string.IsNullOrWhiteSpace(txtNombreChofer.Text) ||
                    string.IsNullOrWhiteSpace(txtApellidoChofer.Text) ||
                    string.IsNullOrWhiteSpace(txtCedulaChofer.Text))
                {
                    MessageBox.Show("Complete todos los campos", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Choferes c = new Choferes()
                {
                    Nombre = txtNombreChofer.Text,
                    Apellido = txtApellidoChofer.Text,
                    Cedula = txtCedulaChofer.Text,
                    FechaNacimiento = dtpChofer.Value
                };

                bll.Insertar(c);

                MessageBox.Show("Chofer guardado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarChoferes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        // 🧹 LIMPIAR CAMPOS
        private void Limpiar()
        {
            txtNombreChofer.Clear();
            txtApellidoChofer.Clear();
            txtCedulaChofer.Clear();
            txtNombreChofer.Focus();
        }

        private void dgvChofer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvChofer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChofer.BorderStyle = BorderStyle.None;
            dgvChofer.DefaultCellStyle.BackColor = Color.White;
            dgvChofer.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            if (dgvChofer.CurrentRow != null)
            {
                txtNombreChofer.Text = dgvChofer.CurrentRow.Cells["Nombre"].Value.ToString();
                txtApellidoChofer.Text = dgvChofer.CurrentRow.Cells["Apellido"].Value.ToString();
                txtCedulaChofer.Text = dgvChofer.CurrentRow.Cells["Cedula"].Value.ToString();
                dtpChofer.Value = Convert.ToDateTime(dgvChofer.CurrentRow.Cells["FechaNacimiento"].Value);
            }

        }

        private void btnGuardar_MouseEnter(object sender, EventArgs e)
        {
            btnGuardar.BackColor = Color.PowderBlue;
        }

        private void btnGuardar_MouseLeave(object sender, EventArgs e)
        {
            btnGuardar.BackColor = Color.White;
        }

        private void Chofer_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
            Application.UseWaitCursor = false;
            CargarChoferes();

        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChofer.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un registro", "Aviso");
                    return;
                }

                int id = Convert.ToInt32(dgvChofer.CurrentRow.Cells["Id"].Value);

                DialogResult r = MessageBox.Show("¿Seguro que desea eliminar este chofer?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    bll.Eliminar(id);

                    MessageBox.Show("Chofer eliminado correctamente");

                    Limpiar();
                    CargarChoferes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNombreChofer.Text))
            {
                DataTable dt = bll.Buscar(txtNombreChofer.Text);
                dgvChofer.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Búsqueda realizada correctamente");
                }
                else
                {
                    MessageBox.Show("Sin resultados");
                    CargarChoferes();
                }
            }
            else
            {
                MessageBox.Show("Ingrese un nombre para buscar");
            }
        }

        private void btnModificar_MouseLeave(object sender, EventArgs e)
        {
            btnModificar.BackColor = Color.White;
        }

        private void btnModificar_MouseEnter(object sender, EventArgs e)
        {
            btnModificar.BackColor = Color.PowderBlue;
        }

        private void btnEliminar_MouseLeave(object sender, EventArgs e)
        {
            btnEliminar.BackColor = Color.White;
        }

        private void btnEliminar_MouseEnter(object sender, EventArgs e)
        {
            btnEliminar.BackColor = Color.PowderBlue;
        }

        private void btnBuscar_MouseLeave(object sender, EventArgs e)
        {
            btnBuscar.BackColor = Color.White;
        }

        private void btnBuscar_MouseEnter(object sender, EventArgs e)
        {
            btnBuscar.BackColor = Color.PowderBlue;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvChofer_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvChofer.Columns[e.ColumnIndex].Name == "Disponible")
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

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvChofer.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un chofer.");
                    return;
                }

                int id = Convert.ToInt32(dgvChofer.CurrentRow.Cells["Id"].Value);

                Choferes c = new Choferes()
                {
                    Id = id,
                    Nombre = txtNombreChofer.Text,
                    Apellido = txtApellidoChofer.Text,
                    Cedula = txtCedulaChofer.Text,
                    FechaNacimiento = dtpChofer.Value
                };

                bll.Modificar(c);

                MessageBox.Show("Chofer modificado correctamente");

                CargarChoferes();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
