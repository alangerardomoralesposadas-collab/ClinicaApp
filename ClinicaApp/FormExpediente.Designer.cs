namespace ClinicaApp
{
    partial class FormExpediente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlDatosPaciente = new Panel();
            lblSeguroPac = new Label();
            lblEdadPac = new Label();
            lblCurpPac = new Label();
            lblNombrePac = new Label();
            pnlNuevoExp = new Panel();
            btnQuitarMed = new Button();
            lstTratamiento = new ListBox();
            btnAgregarMed = new Button();
            txtIndicacion = new TextBox();
            txtMedicamento = new TextBox();
            lblIndicaciones = new Label();
            btnImprimirReceta = new Button();
            txtAltura = new TextBox();
            lblAltura = new Label();
            txtPeso = new TextBox();
            lblPeso = new Label();
            txtTemperatura = new TextBox();
            lblTemperatura = new Label();
            btnExportar = new Button();
            btnAgregarExp = new Button();
            lblMedicamento = new Label();
            txtDiagnostico = new TextBox();
            lblDiagnostico = new Label();
            pnlHistorial = new Panel();
            dgvExpedientes = new DataGridView();
            pnlDatosPaciente.SuspendLayout();
            pnlNuevoExp.SuspendLayout();
            pnlHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpedientes).BeginInit();
            SuspendLayout();
            // 
            // pnlDatosPaciente
            // 
            pnlDatosPaciente.BackColor = Color.MidnightBlue;
            pnlDatosPaciente.Controls.Add(lblSeguroPac);
            pnlDatosPaciente.Controls.Add(lblEdadPac);
            pnlDatosPaciente.Controls.Add(lblCurpPac);
            pnlDatosPaciente.Controls.Add(lblNombrePac);
            pnlDatosPaciente.Dock = DockStyle.Left;
            pnlDatosPaciente.Location = new Point(0, 0);
            pnlDatosPaciente.Name = "pnlDatosPaciente";
            pnlDatosPaciente.Size = new Size(250, 419);
            pnlDatosPaciente.TabIndex = 0;
            // 
            // lblSeguroPac
            // 
            lblSeguroPac.AutoSize = true;
            lblSeguroPac.BackColor = Color.MidnightBlue;
            lblSeguroPac.Font = new Font("Tahoma", 10.2F);
            lblSeguroPac.ForeColor = Color.White;
            lblSeguroPac.Location = new Point(21, 225);
            lblSeguroPac.Name = "lblSeguroPac";
            lblSeguroPac.Size = new Size(87, 21);
            lblSeguroPac.TabIndex = 3;
            lblSeguroPac.Text = "Seguro: —";
            // 
            // lblEdadPac
            // 
            lblEdadPac.AutoSize = true;
            lblEdadPac.BackColor = Color.MidnightBlue;
            lblEdadPac.Font = new Font("Tahoma", 10.2F);
            lblEdadPac.ForeColor = Color.White;
            lblEdadPac.Location = new Point(21, 175);
            lblEdadPac.Name = "lblEdadPac";
            lblEdadPac.Size = new Size(73, 21);
            lblEdadPac.TabIndex = 2;
            lblEdadPac.Text = "Edad: —";
            // 
            // lblCurpPac
            // 
            lblCurpPac.AutoSize = true;
            lblCurpPac.BackColor = Color.MidnightBlue;
            lblCurpPac.Font = new Font("Tahoma", 10.2F);
            lblCurpPac.ForeColor = Color.White;
            lblCurpPac.Location = new Point(21, 121);
            lblCurpPac.Name = "lblCurpPac";
            lblCurpPac.Size = new Size(77, 21);
            lblCurpPac.TabIndex = 1;
            lblCurpPac.Text = "CURP: —";
            // 
            // lblNombrePac
            // 
            lblNombrePac.AutoSize = true;
            lblNombrePac.BackColor = Color.MidnightBlue;
            lblNombrePac.Font = new Font("Tahoma", 10.2F);
            lblNombrePac.ForeColor = Color.White;
            lblNombrePac.Location = new Point(21, 65);
            lblNombrePac.Name = "lblNombrePac";
            lblNombrePac.Size = new Size(94, 21);
            lblNombrePac.TabIndex = 0;
            lblNombrePac.Text = "Nombre: —";
            // 
            // pnlNuevoExp
            // 
            pnlNuevoExp.BackColor = Color.Ivory;
            pnlNuevoExp.Controls.Add(btnQuitarMed);
            pnlNuevoExp.Controls.Add(lstTratamiento);
            pnlNuevoExp.Controls.Add(btnAgregarMed);
            pnlNuevoExp.Controls.Add(txtIndicacion);
            pnlNuevoExp.Controls.Add(txtMedicamento);
            pnlNuevoExp.Controls.Add(lblIndicaciones);
            pnlNuevoExp.Controls.Add(btnImprimirReceta);
            pnlNuevoExp.Controls.Add(txtAltura);
            pnlNuevoExp.Controls.Add(lblAltura);
            pnlNuevoExp.Controls.Add(txtPeso);
            pnlNuevoExp.Controls.Add(lblPeso);
            pnlNuevoExp.Controls.Add(txtTemperatura);
            pnlNuevoExp.Controls.Add(lblTemperatura);
            pnlNuevoExp.Controls.Add(btnExportar);
            pnlNuevoExp.Controls.Add(btnAgregarExp);
            pnlNuevoExp.Controls.Add(lblMedicamento);
            pnlNuevoExp.Controls.Add(txtDiagnostico);
            pnlNuevoExp.Controls.Add(lblDiagnostico);
            pnlNuevoExp.Dock = DockStyle.Fill;
            pnlNuevoExp.Location = new Point(250, 0);
            pnlNuevoExp.Name = "pnlNuevoExp";
            pnlNuevoExp.Size = new Size(1044, 419);
            pnlNuevoExp.TabIndex = 1;
            // 
            // btnQuitarMed
            // 
            btnQuitarMed.BackColor = Color.FromArgb(192, 57, 43);
            btnQuitarMed.ForeColor = Color.White;
            btnQuitarMed.Location = new Point(922, 135);
            btnQuitarMed.Name = "btnQuitarMed";
            btnQuitarMed.Size = new Size(93, 38);
            btnQuitarMed.TabIndex = 17;
            btnQuitarMed.Text = "✕ Quitar";
            btnQuitarMed.UseVisualStyleBackColor = false;
            btnQuitarMed.Click += btnQuitarMed_Click;
            // 
            // lstTratamiento
            // 
            lstTratamiento.FormattingEnabled = true;
            lstTratamiento.Location = new Point(379, 109);
            lstTratamiento.Name = "lstTratamiento";
            lstTratamiento.Size = new Size(520, 64);
            lstTratamiento.TabIndex = 16;
            // 
            // btnAgregarMed
            // 
            btnAgregarMed.BackColor = Color.FromArgb(8, 80, 65);
            btnAgregarMed.ForeColor = Color.White;
            btnAgregarMed.Location = new Point(922, 53);
            btnAgregarMed.Name = "btnAgregarMed";
            btnAgregarMed.Size = new Size(93, 38);
            btnAgregarMed.TabIndex = 15;
            btnAgregarMed.Text = "+ Agregar";
            btnAgregarMed.UseVisualStyleBackColor = false;
            btnAgregarMed.Click += btnAgregarMed_Click;
            // 
            // txtIndicacion
            // 
            txtIndicacion.Location = new Point(622, 60);
            txtIndicacion.Name = "txtIndicacion";
            txtIndicacion.PlaceholderText = "Ej: 1 cada 8hrs por 5 días";
            txtIndicacion.Size = new Size(280, 27);
            txtIndicacion.TabIndex = 14;
            // 
            // txtMedicamento
            // 
            txtMedicamento.Location = new Point(379, 60);
            txtMedicamento.Name = "txtMedicamento";
            txtMedicamento.PlaceholderText = "Medicamento";
            txtMedicamento.Size = new Size(200, 27);
            txtMedicamento.TabIndex = 13;
            // 
            // lblIndicaciones
            // 
            lblIndicaciones.AutoSize = true;
            lblIndicaciones.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIndicaciones.Location = new Point(622, 36);
            lblIndicaciones.Name = "lblIndicaciones";
            lblIndicaciones.Size = new Size(114, 21);
            lblIndicaciones.TabIndex = 12;
            lblIndicaciones.Text = "Tratamiento";
            // 
            // btnImprimirReceta
            // 
            btnImprimirReceta.BackColor = Color.FromArgb(99, 56, 6);
            btnImprimirReceta.ForeColor = Color.White;
            btnImprimirReceta.Location = new Point(695, 250);
            btnImprimirReceta.Name = "btnImprimirReceta";
            btnImprimirReceta.Size = new Size(147, 38);
            btnImprimirReceta.TabIndex = 11;
            btnImprimirReceta.Text = "🖨️ Imprimir receta";
            btnImprimirReceta.UseVisualStyleBackColor = false;
            btnImprimirReceta.Click += btnImprimirReceta_Click;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(122, 199);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(125, 27);
            txtAltura.TabIndex = 10;
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAltura.Location = new Point(122, 175);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(108, 21);
            lblAltura.TabIndex = 9;
            lblAltura.Text = "Altura (cm)";
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(209, 133);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(125, 27);
            txtPeso.TabIndex = 8;
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeso.Location = new Point(225, 109);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(93, 21);
            lblPeso.TabIndex = 7;
            lblPeso.Text = "Peso (kg)";
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(17, 133);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(125, 27);
            txtTemperatura.TabIndex = 6;
            // 
            // lblTemperatura
            // 
            lblTemperatura.AutoSize = true;
            lblTemperatura.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTemperatura.Location = new Point(6, 109);
            lblTemperatura.Name = "lblTemperatura";
            lblTemperatura.Size = new Size(160, 21);
            lblTemperatura.TabIndex = 5;
            lblTemperatura.Text = "Temperatura (°C)";
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.MidnightBlue;
            btnExportar.ForeColor = Color.White;
            btnExportar.Location = new Point(931, 12);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(101, 29);
            btnExportar.TabIndex = 3;
            btnExportar.Text = "Exportar .txt";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnAgregarExp
            // 
            btnAgregarExp.BackColor = Color.FromArgb(26, 58, 92);
            btnAgregarExp.ForeColor = Color.White;
            btnAgregarExp.Location = new Point(860, 250);
            btnAgregarExp.Name = "btnAgregarExp";
            btnAgregarExp.Size = new Size(172, 38);
            btnAgregarExp.TabIndex = 4;
            btnAgregarExp.Text = "+ Agregar expediente";
            btnAgregarExp.UseVisualStyleBackColor = false;
            btnAgregarExp.Click += btnAgregarExp_Click;
            // 
            // lblMedicamento
            // 
            lblMedicamento.AutoSize = true;
            lblMedicamento.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMedicamento.Location = new Point(379, 36);
            lblMedicamento.Name = "lblMedicamento";
            lblMedicamento.Size = new Size(125, 21);
            lblMedicamento.TabIndex = 2;
            lblMedicamento.Text = "Medicamento";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(3, 59);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(350, 27);
            txtDiagnostico.TabIndex = 1;
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.AutoSize = true;
            lblDiagnostico.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiagnostico.Location = new Point(17, 36);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(112, 21);
            lblDiagnostico.TabIndex = 0;
            lblDiagnostico.Text = "Diagnostico";
            // 
            // pnlHistorial
            // 
            pnlHistorial.Controls.Add(dgvExpedientes);
            pnlHistorial.Dock = DockStyle.Bottom;
            pnlHistorial.Location = new Point(250, 294);
            pnlHistorial.Name = "pnlHistorial";
            pnlHistorial.Size = new Size(1044, 125);
            pnlHistorial.TabIndex = 2;
            // 
            // dgvExpedientes
            // 
            dgvExpedientes.BackgroundColor = Color.SteelBlue;
            dgvExpedientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpedientes.Dock = DockStyle.Fill;
            dgvExpedientes.Location = new Point(0, 0);
            dgvExpedientes.Name = "dgvExpedientes";
            dgvExpedientes.ReadOnly = true;
            dgvExpedientes.RowHeadersWidth = 51;
            dgvExpedientes.Size = new Size(1044, 125);
            dgvExpedientes.TabIndex = 0;
            // 
            // FormExpediente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1294, 419);
            Controls.Add(pnlHistorial);
            Controls.Add(pnlNuevoExp);
            Controls.Add(pnlDatosPaciente);
            Name = "FormExpediente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Expediente Médico";
            Load += FormExpediente_Load;
            pnlDatosPaciente.ResumeLayout(false);
            pnlDatosPaciente.PerformLayout();
            pnlNuevoExp.ResumeLayout(false);
            pnlNuevoExp.PerformLayout();
            pnlHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExpedientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDatosPaciente;
        private Panel pnlNuevoExp;
        private Label lblSeguroPac;
        private Label lblEdadPac;
        private Label lblCurpPac;
        private Label lblNombrePac;
        private Panel pnlHistorial;
        private Button btnAgregarExp;
        private TextBox txtTratamiento;
        private Label lblMedicamento;
        private TextBox txtDiagnostico;
        private Label lblDiagnostico;
        private Button btnExportar;
        private DataGridView dgvExpedientes;
        private TextBox txtTemperatura;
        private Label lblTemperatura;
        private Label lblAltura;
        private TextBox txtPeso;
        private Label lblPeso;
        private TextBox txtAltura;
        private Button btnImprimirReceta;
        private TextBox txtIndicacion;
        private TextBox txtMedicamento;
        private Label lblIndicaciones;
        private ListBox lstTratamiento;
        private Button btnAgregarMed;
        private Button btnQuitarMed;
    }
}