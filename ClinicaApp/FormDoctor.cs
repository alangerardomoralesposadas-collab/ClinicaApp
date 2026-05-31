using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormDoctor : Form
    {
        private Doctor doctorActual;
        public FormDoctor(Doctor doctor)
        {
            InitializeComponent();
            doctorActual = doctor;
        }
        public FormDoctor()
        {
            InitializeComponent();
        }

        private void FormDoctor_Load(object sender, EventArgs e)
        {

            lblNombreDoc.Text = "Dr. " + doctorActual.Nombre;

            lblNombre.Text = doctorActual.Nombre;
            lblEspecialidad.Text =  doctorActual.Especialidad;
            lblCedula.Text =  doctorActual.CedulaProfesional;
            lblEdad.Text =  doctorActual.Edad + " años";

            dgvMisCitas.Columns.Add("Hora", "Hora");
            dgvMisCitas.Columns.Add("Paciente", "Paciente");
            dgvMisCitas.Columns.Add("Motivo", "Motivo");
            dgvMisCitas.Columns.Add("Estado", "Estado");

            dgvMisCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMisCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            CargarMisCitas();
        }

        private void CargarMisCitas()
        {
            dgvMisCitas.Rows.Clear();
            foreach (Cita c in FormPrincipal.listaCitas)
            {
                if (c.Doctor.Nombre == doctorActual.Nombre)
                {
                    dgvMisCitas.Rows.Add(
                        c.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                        c.Paciente.Nombre,
                        c.Motivo,
                        c.Estado.ToString());
                }
            }
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {

            lblNombre.Text =  doctorActual.Nombre;
            lblEspecialidad.Text = doctorActual.Especialidad;
            lblCedula.Text =  doctorActual.CedulaProfesional;
            lblEdad.Text = doctorActual.Edad + " años";
        }

        private void btnMisCitas_Click(object sender, EventArgs e)
        {

            CargarMisCitas();

            if (dgvMisCitas.Rows.Count == 0)
                MessageBox.Show("No tienes citas asignadas aún.", "Mis citas",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDiagnosticos_Click(object sender, EventArgs e)
        {
            if (FormPrincipal.listaCitas.Count == 0)
            {
                MessageBox.Show("No hay citas registradas aún.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Paciente> misPacientes = new List<Paciente>();
            foreach (Cita c in FormPrincipal.listaCitas)
            {
                if (c.Doctor.Nombre == doctorActual.Nombre)
                    misPacientes.Add(c.Paciente);
            }

            if (misPacientes.Count == 0)
            {
                MessageBox.Show("No tienes pacientes asignados aún.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormExpediente formExp = new FormExpediente(misPacientes[0]);
            formExp.Show();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro que deseas cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
                this.Close();
            }
        }
    }
}