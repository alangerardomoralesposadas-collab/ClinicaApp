using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormPaciente : Form
    {
        public FormPaciente()
        {
            InitializeComponent();
        }

        private void FormPaciente_Load(object sender, EventArgs e)
        {
            dgvPacientes.Columns.Add("ID", "ID");
            dgvPacientes.Columns.Add("Nombre", "Nombre");
            dgvPacientes.Columns.Add("CURP", "CURP");
            dgvPacientes.Columns.Add("Edad", "Edad");
            dgvPacientes.Columns.Add("Seguro", "Aseguradora");

            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            foreach (Paciente p in FormPrincipal.listaPacientes)
                dgvPacientes.Rows.Add(p.IdPaciente, p.Nombre, p.Curp, p.Edad, p.Seguro);

            txtAseguranza.Enabled = false;
            rbNorbNo.Checked = true;
        }

        private void rbSi_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSi.Checked)
            {
                txtAseguranza.Enabled = true;
                txtAseguranza.BackColor = Color.White;
                txtAseguranza.Focus();
            }
        }

        private void rbNo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNorbNo.Checked)
            {
                txtAseguranza.Enabled = false;
                txtAseguranza.Text = "";
                txtAseguranza.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCurp.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                MessageBox.Show("Por favor llena todos los campos.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbSi.Checked && string.IsNullOrWhiteSpace(txtAseguranza.Text))
            {
                MessageBox.Show("Por favor escribe el nombre de la aseguradora.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                string seguro = rbSi.Checked
                                ? txtAseguranza.Text
                                : "No tiene aseguradora";

                Paciente nuevoPaciente = new Paciente(
                    txtNombre.Text,
                    txtCurp.Text,
                    int.Parse(txtEdad.Text),
                    seguro);

                dgvPacientes.Rows.Add(
                    nuevoPaciente.IdPaciente,
                    nuevoPaciente.Nombre,
                    nuevoPaciente.Curp,
                    nuevoPaciente.Edad,
                    nuevoPaciente.Seguro);

                FormPrincipal.listaPacientes.Add(nuevoPaciente);

                txtNombre.Text = "";
                txtCurp.Text = "";
                txtEdad.Text = "";
                txtAseguranza.Text = "";
                rbNorbNo.Checked = true;

                MessageBox.Show($"Paciente {nuevoPaciente.Nombre} registrado con éxito.\nID: {nuevoPaciente.IdPaciente}",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("La edad debe ser un número.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerExpediente_Click(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un paciente de la tabla primero.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = dgvPacientes.SelectedRows[0].Cells["Nombre"].Value.ToString();
            string curp = dgvPacientes.SelectedRows[0].Cells["CURP"].Value.ToString();
            int edad = int.Parse(dgvPacientes.SelectedRows[0].Cells["Edad"].Value.ToString());
            string seguro = dgvPacientes.SelectedRows[0].Cells["Seguro"].Value.ToString();

            Paciente p = new Paciente(nombre, curp, edad, seguro);
            FormExpediente formExp = new FormExpediente(p);
            formExp.Show();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}