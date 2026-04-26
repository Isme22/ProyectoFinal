using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinal
{
    public partial class Menu : Form
    {
        string tipoUsuario;
        public Menu(string t)
        {
            InitializeComponent();
            tipoUsuario = t;
        }

        private void Menu_Load(object sender, EventArgs e)
        {
         
            if (tipoUsuario != "Admin")
            {
            

                btnChofer.Enabled = false;
                btnAutobus.Enabled = false;
                btnRuta.Enabled = false;

                btnAsignacion.Enabled = true;
            }
        }

        private void btnSalirMenu_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void btnChofer_Click(object sender, EventArgs e)
        {
            Chofer  Chofer = new Chofer("");
            Chofer.ShowDialog();
        }

        private void btnAutobus_Click(object sender, EventArgs e)
        {
            Autobuses Autobus  = new Autobuses("");
            Autobus.ShowDialog();
        }

        private void btnRuta_Click(object sender, EventArgs e)
        {
            Rutas Ruta  = new Rutas();
            Ruta.ShowDialog();
        }

        private void btnAsignacion_Click(object sender, EventArgs e)
        {
            Asignacioness Asignaciones  = new Asignacioness("");
            Asignaciones.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       
    }
}
