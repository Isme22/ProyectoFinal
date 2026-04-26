using Proyectofinal.BLL;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            UsuarioBLL bll = new UsuarioBLL();

            try
            {
              
                if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                    string.IsNullOrWhiteSpace(txtClave.Text))
                {
                    MessageBox.Show("Debe completar todos los campos", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tipo = bll.Login(txtUsuario.Text, txtClave.Text);

                if (tipo != null)
                {
                    MessageBox.Show("Bienvenido " + tipo, "Acceso correcto",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Menu menu = new Menu(tipo);
                    this.Hide();

                    menu.FormClosed += (s, args) => this.Close();

                    menu.Show();

                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}