using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormPrincipal : Form
    {
        // ✅ Estas 4 líneas son las que faltaban
        public static List<Paciente> listaPacientes = new List<Paciente>();
        public static List<Doctor> listaDoctores = new List<Doctor>();
        public static List<Cita> listaCitas = new List<Cita>();
        public static int totalCitas = 0;

        // ✅ Ruta segura en Documentos del usuario
        public static string rutaBase = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "ClinicaSanCarlos");

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            dgvCitas.Columns.Add("Hora", "Hora");
            dgvCitas.Columns.Add("Paciente", "Paciente");
            dgvCitas.Columns.Add("Doctor", "Doctor");
            dgvCitas.Columns.Add("Motivo", "Motivo");
            dgvCitas.Columns.Add("Estado", "Estado");

            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            lblPacientes.Text = "0";
            lblCitasHoy.Text = "0";
            lblDoctores.Text = "2";
            lblPendientes.Text = "0";
        }

        private void btnNavPanel_Click(object sender, EventArgs e)
        {
            lblPacientes.Text = FormPrincipal.listaPacientes.Count.ToString();
            lblDoctores.Text = "2";
            lblCitasHoy.Text = FormPrincipal.totalCitas.ToString();
            lblPendientes.Text = FormPrincipal.listaCitas
                                 .FindAll(c => c.Estado == EstadoCita.Pendiente)
                                 .Count.ToString();

            dgvCitas.Rows.Clear();
            dgvCitas.Columns.Clear();

            dgvCitas.Columns.Add("Hora", "Hora");
            dgvCitas.Columns.Add("Paciente", "Paciente");
            dgvCitas.Columns.Add("Doctor", "Doctor");
            dgvCitas.Columns.Add("Motivo", "Motivo");
            dgvCitas.Columns.Add("Estado", "Estado");

            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (Cita c in FormPrincipal.listaCitas)
            {
                dgvCitas.Rows.Add(
                    c.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    c.Paciente.Nombre,
                    c.Doctor.Nombre,
                    c.Motivo,
                    c.Estado.ToString());
            }
        }

        private void btnNavPacientes_Click(object sender, EventArgs e)
        {
            FormPaciente formPaciente = new FormPaciente();
            formPaciente.Show();
        }

        private void btnNavCitas_Click(object sender, EventArgs e)
        {
            FormCalendario formCal = new FormCalendario();
            formCal.ShowDialog();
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

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                string rutaDatos = Path.Combine(rutaBase, "datos_clinica");
                ArchivoManager archivo = new ArchivoManager(rutaDatos);
                archivo.GuardarPacientes(FormPrincipal.listaPacientes);
                archivo.GuardarLogCitas(GestorCitas.GetInstancia().Citas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar datos: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}