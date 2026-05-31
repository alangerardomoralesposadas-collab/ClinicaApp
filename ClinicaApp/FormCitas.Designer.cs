namespace ClinicaApp
{
    partial class FormCitas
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
            lblTitulo = new Label();
            lblPaciente = new Label();
            cmbPaciente = new ComboBox();
            lblDoctor = new Label();
            cmbDoctor = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            btnAgendar = new Button();
            btnCancelar = new Button();
            dgvCitasForm = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCitasForm).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.DarkBlue;
            lblTitulo.Location = new Point(12, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(119, 24);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Nueva Cita";
            // 
            // lblPaciente
            // 
            lblPaciente.AutoSize = true;
            lblPaciente.Location = new Point(12, 85);
            lblPaciente.Name = "lblPaciente";
            lblPaciente.Size = new Size(64, 20);
            lblPaciente.TabIndex = 1;
            lblPaciente.Text = "Paciente";
            // 
            // cmbPaciente
            // 
            cmbPaciente.BackColor = SystemColors.Control;
            cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaciente.FormattingEnabled = true;
            cmbPaciente.Location = new Point(12, 108);
            cmbPaciente.Name = "cmbPaciente";
            cmbPaciente.Size = new Size(280, 28);
            cmbPaciente.TabIndex = 2;
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Location = new Point(368, 85);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(55, 20);
            lblDoctor.TabIndex = 3;
            lblDoctor.Text = "Doctor";
            // 
            // cmbDoctor
            // 
            cmbDoctor.BackColor = SystemColors.Control;
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(368, 108);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(280, 28);
            cmbDoctor.TabIndex = 4;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 162);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(92, 20);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Fecha y hora";
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarMonthBackground = SystemColors.Control;
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(12, 185);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(230, 27);
            dtpFecha.TabIndex = 6;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(367, 162);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(56, 20);
            lblMotivo.TabIndex = 7;
            lblMotivo.Text = "Motivo";
            // 
            // txtMotivo
            // 
            txtMotivo.BackColor = SystemColors.Control;
            txtMotivo.Location = new Point(299, 187);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(380, 27);
            txtMotivo.TabIndex = 8;
            // 
            // btnAgendar
            // 
            btnAgendar.BackColor = Color.FromArgb(26, 58, 92);
            btnAgendar.ForeColor = Color.White;
            btnAgendar.Location = new Point(542, 230);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(106, 38);
            btnAgendar.TabIndex = 9;
            btnAgendar.Text = "Agendar cita";
            btnAgendar.UseVisualStyleBackColor = false;
            btnAgendar.Click += btnAgendar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Brown;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(418, 230);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(98, 38);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dgvCitasForm
            // 
            dgvCitasForm.BackgroundColor = Color.SteelBlue;
            dgvCitasForm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitasForm.Dock = DockStyle.Bottom;
            dgvCitasForm.Location = new Point(0, 293);
            dgvCitasForm.Name = "dgvCitasForm";
            dgvCitasForm.ReadOnly = true;
            dgvCitasForm.RowHeadersWidth = 51;
            dgvCitasForm.Size = new Size(682, 180);
            dgvCitasForm.TabIndex = 11;
            // 
            // FormCitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(682, 473);
            Controls.Add(dgvCitasForm);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgendar);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbDoctor);
            Controls.Add(lblDoctor);
            Controls.Add(cmbPaciente);
            Controls.Add(lblPaciente);
            Controls.Add(lblTitulo);
            Name = "FormCitas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agendar Cita";
            Load += FormCitas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCitasForm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblPaciente;
        private ComboBox cmbPaciente;
        private Label lblDoctor;
        private ComboBox cmbDoctor;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Button btnAgendar;
        private Button btnCancelar;
        private DataGridView dgvCitasForm;
    }
}