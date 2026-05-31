using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormCitas : Form
    {
        private DateTime fechaInicial;
        public FormCitas(DateTime fecha)
        {
            InitializeComponent();
            fechaInicial = fecha;
        }
        public FormCitas()
        {
            InitializeComponent();
            fechaInicial = DateTime.Now.AddDays(1);
        }

        private void FormCitas_Load(object sender, EventArgs e)
        {
            dgvCitasForm.Columns.Add("Fecha", "Fecha y hora");
            dgvCitasForm.Columns.Add("Paciente", "Paciente");
            dgvCitasForm.Columns.Add("Doctor", "Doctor");
            dgvCitasForm.Columns.Add("Motivo", "Motivo");
            dgvCitasForm.Columns.Add("Estado", "Estado");

            dgvCitasForm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCitasForm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (FormPrincipal.listaPacientes.Count == 0)
            {
                MessageBox.Show("No hay pacientes registrados.\nRegistra un paciente primero.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            cmbPaciente.Items.Clear();
            foreach (Paciente p in FormPrincipal.listaPacientes)
                cmbPaciente.Items.Add(p.Nombre);
            cmbPaciente.SelectedIndex = 0;

            cmbDoctor.Items.Clear();
            cmbDoctor.Items.Add("Dr. Roberto Sánchez — Medicina General");
            cmbDoctor.Items.Add("Dra. Ana Torres — Pediatría");
            cmbDoctor.SelectedIndex = 0;

            dtpFecha.MinDate = DateTime.Now;
            dtpFecha.Value = fechaInicial < DateTime.Now
                               ? DateTime.Now.AddDays(1)
                               : fechaInicial;
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Por favor escribe el motivo de la cita.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Paciente paciente = FormPrincipal.listaPacientes[cmbPaciente.SelectedIndex];

                Doctor doctor;
                if (cmbDoctor.SelectedIndex == 0)
                    doctor = new Doctor("Roberto Sánchez", "SASR800101XXX",
                                        44, "Medicina General", "CED-12345");
                else
                    doctor = new Doctor("Ana Torres", "TOAA850202YYY",
                                        38, "Pediatría", "CED-67890");

                Cita nuevaCita = new Cita(
                    dtpFecha.Value,
                    txtMotivo.Text,
                    paciente,
                    doctor);

                GestorCitas.GetInstancia().AgendarCita(nuevaCita);

                dgvCitasForm.Rows.Add(
                    nuevaCita.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    paciente.Nombre,
                    doctor.Nombre,
                    nuevaCita.Motivo,
                    nuevaCita.Estado.ToString());

                FormPrincipal.totalCitas++;
                FormPrincipal.listaCitas.Add(nuevaCita);

                txtMotivo.Text = "";

                MessageBox.Show($"Cita agendada correctamente.\nPaciente: {paciente.Nombre}\nDoctor: {doctor.Nombre}\nID: {nuevaCita.IdCita}",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (CitaDuplicadaException ex)
            {
                MessageBox.Show(ex.Message, "Cita duplicada",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}