using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContraseña.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Por favor ingresa usuario y contraseña.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usuario == "recepcion" && contrasena == "rec123")
            {
                FormPrincipal formPrincipal = new FormPrincipal();
                formPrincipal.Show();
                this.Hide();
                return;
            }

            if (usuario == "doctor1" && contrasena == "doc123")
            {
                Doctor dr1 = new Doctor("Roberto Sánchez", "SASR800101XXX",
                                        44, "Medicina General", "CED-12345");
                FormDoctor formDoctor = new FormDoctor(dr1);
                formDoctor.Show();
                this.Hide();
                return;
            }

            if (usuario == "doctor2" && contrasena == "doc456")
            {
                Doctor dr2 = new Doctor("Ana Torres", "TOAA850202YYY",
                                        38, "Pediatría", "CED-67890");
                FormDoctor formDoctor = new FormDoctor(dr2);
                formDoctor.Show();
                this.Hide();
                return;
            }
            MessageBox.Show("Usuario o contraseña incorrectos.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}