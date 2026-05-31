using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormExpediente : Form
    {
        private Paciente pacienteActual;

        public FormExpediente(Paciente paciente)
        {
            InitializeComponent();
            pacienteActual = paciente;
        }

        public FormExpediente()
        {
            InitializeComponent();
        }

        private void FormExpediente_Load(object sender, EventArgs e)
        {
            lblNombrePac.Text = "Nombre: " + pacienteActual.Nombre;
            lblCurpPac.Text = "CURP: " + pacienteActual.Curp;
            lblEdadPac.Text = "Edad: " + pacienteActual.Edad + " años";
            lblSeguroPac.Text = "Seguro: " + pacienteActual.Seguro;

            dgvExpedientes.Columns.Add("Fecha", "Fecha");
            dgvExpedientes.Columns.Add("Diagnostico", "Diagnóstico");
            dgvExpedientes.Columns.Add("Tratamiento", "Tratamiento");
            dgvExpedientes.Columns.Add("Temperatura", "Temp. °C");
            dgvExpedientes.Columns.Add("Peso", "Peso kg");
            dgvExpedientes.Columns.Add("Altura", "Altura cm");

            dgvExpedientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpedientes.AllowUserToAddRows = false;
        }

        private void btnAgregarMed_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicamento.Text) ||
                string.IsNullOrWhiteSpace(txtIndicacion.Text))
            {
                MessageBox.Show("Escribe el medicamento y su indicación.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int num = lstTratamiento.Items.Count + 1;
            string item = $"{num}.- {txtMedicamento.Text.Trim()}  |  {txtIndicacion.Text.Trim()}";
            lstTratamiento.Items.Add(item);

            txtMedicamento.Text = "";
            txtIndicacion.Text = "";
            txtMedicamento.Focus();
        }

        private void btnQuitarMed_Click(object sender, EventArgs e)
        {
            if (lstTratamiento.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un medicamento para quitar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstTratamiento.Items.RemoveAt(lstTratamiento.SelectedIndex);

            List<string> items = new List<string>();
            foreach (var item in lstTratamiento.Items)
                items.Add(item.ToString());

            lstTratamiento.Items.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                string sinNum = items[i].Substring(items[i].IndexOf(".-") + 2).Trim();
                lstTratamiento.Items.Add($"{i + 1}.- {sinNum}");
            }
        }

        private void btnAgregarExp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("Por favor llena el diagnóstico.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstTratamiento.Items.Count == 0)
            {
                MessageBox.Show("Agrega al menos un medicamento al tratamiento.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTemperatura.Text) ||
                string.IsNullOrWhiteSpace(txtPeso.Text) ||
                string.IsNullOrWhiteSpace(txtAltura.Text))
            {
                MessageBox.Show("Por favor llena temperatura, peso y altura.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtTemperatura.Text, out double temp) ||
                !double.TryParse(txtPeso.Text, out double peso) ||
                !double.TryParse(txtAltura.Text, out double altura))
            {
                MessageBox.Show("Temperatura, peso y altura deben ser números.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StringBuilder sbTx = new StringBuilder();
            foreach (var item in lstTratamiento.Items)
                sbTx.AppendLine(item.ToString());

            string tratamientoCompleto = sbTx.ToString().Trim();

            Expediente exp = new Expediente(txtDiagnostico.Text, tratamientoCompleto);

            dgvExpedientes.Rows.Add(
                exp.FechaCreacion.ToString("dd/MM/yyyy"),
                exp.Diagnostico,
                tratamientoCompleto,
                temp.ToString("F1") + " °C",
                peso.ToString("F1") + " kg",
                altura.ToString("F0") + " cm");

            pacienteActual.AgregarExpediente(exp);

            txtDiagnostico.Text = "";
            txtMedicamento.Text = "";
            txtIndicacion.Text = "";
            txtTemperatura.Text = "";
            txtPeso.Text = "";
            txtAltura.Text = "";
            lstTratamiento.Items.Clear();

            MessageBox.Show("Expediente agregado correctamente.", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvExpedientes.Rows.Count == 0)
            {
                MessageBox.Show("No hay expedientes para exportar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string ruta = "expedientes";
                string archivo = System.IO.Path.Combine(ruta,
                                 $"Expediente_{pacienteActual.Nombre.Replace(" ", "_")}.txt");

                if (!System.IO.Directory.Exists(ruta))
                    System.IO.Directory.CreateDirectory(ruta);

                var lineas = new List<string>();
                lineas.Add("EXPEDIENTE MÉDICO");
                lineas.Add("=================");
                lineas.Add($"Paciente : {pacienteActual.Nombre}");
                lineas.Add($"CURP     : {pacienteActual.Curp}");
                lineas.Add($"Edad     : {pacienteActual.Edad} años");
                lineas.Add($"Seguro   : {pacienteActual.Seguro}");
                lineas.Add("");
                lineas.Add("HISTORIAL:");
                lineas.Add("----------");

                foreach (DataGridViewRow row in dgvExpedientes.Rows)
                {
                    lineas.Add($"Fecha       : {row.Cells[0].Value}");
                    lineas.Add($"Diagnóstico : {row.Cells[1].Value}");
                    lineas.Add($"Tratamiento : {row.Cells[2].Value}");
                    lineas.Add($"Temperatura : {row.Cells[3].Value}");
                    lineas.Add($"Peso        : {row.Cells[4].Value}");
                    lineas.Add($"Altura      : {row.Cells[5].Value}");
                    lineas.Add("----------");
                }

                System.IO.File.WriteAllLines(archivo, lineas);

                MessageBox.Show($"Expediente exportado.\nArchivo: {archivo}",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimirReceta_Click(object sender, EventArgs e)
        {
            if (dgvExpedientes.Rows.Count == 0)
            {
                MessageBox.Show("No hay expedientes para imprimir.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ultima = dgvExpedientes.Rows.Count - 1;

            string dx = dgvExpedientes.Rows[ultima].Cells[1].Value?.ToString() ?? "";
            string tx = dgvExpedientes.Rows[ultima].Cells[2].Value?.ToString() ?? "";
            string temp = dgvExpedientes.Rows[ultima].Cells[3].Value?.ToString() ?? "";
            string kg = dgvExpedientes.Rows[ultima].Cells[4].Value?.ToString() ?? "";
            string cm = dgvExpedientes.Rows[ultima].Cells[5].Value?.ToString() ?? "";

            Doctor doctor = new Doctor("Roberto Sánchez", "SASR800101XXX",
                                        44, "Medicina General", "CED-12345");

            foreach (Cita c in FormPrincipal.listaCitas)
            {
                if (c.Paciente.Nombre == pacienteActual.Nombre)
                {
                    doctor = c.Doctor;
                    break;
                }
            }

            FormReceta receta = new FormReceta(pacienteActual, doctor, dx, tx, temp, kg, cm);
            receta.ShowDialog();
        }
    }
}