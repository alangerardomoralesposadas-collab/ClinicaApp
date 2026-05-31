namespace ClinicaApp
{
    partial class FormPaciente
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCurp = new Label();
            txtCurp = new TextBox();
            lblEdad = new Label();
            txtEdad = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            dgvPacientes = new DataGridView();
            btnVerExpediente = new Button();
            lblAseguranza = new Label();
            rbSi = new RadioButton();
            rbNorbNo = new RadioButton();
            txtAseguranza = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(26, 58, 92);
            lblTitulo.Location = new Point(22, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(228, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Datos del paciente";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 50);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(132, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre completo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 73);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(280, 27);
            txtNombre.TabIndex = 2;
            // 
            // lblCurp
            // 
            lblCurp.AutoSize = true;
            lblCurp.Location = new Point(363, 50);
            lblCurp.Name = "lblCurp";
            lblCurp.Size = new Size(45, 20);
            lblCurp.TabIndex = 3;
            lblCurp.Text = "CURP";
            // 
            // txtCurp
            // 
            txtCurp.Location = new Point(363, 73);
            txtCurp.Name = "txtCurp";
            txtCurp.Size = new Size(280, 27);
            txtCurp.TabIndex = 4;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(22, 121);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(43, 20);
            lblEdad.TabIndex = 5;
            lblEdad.Text = "Edad";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(11, 144);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(120, 27);
            txtEdad.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(26, 58, 92);
            btnGuardar.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(506, 255);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 35);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar paciente";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Brown;
            btnCancelar.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(381, 255);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(119, 35);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dgvPacientes
            // 
            dgvPacientes.BackgroundColor = Color.SteelBlue;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Dock = DockStyle.Bottom;
            dgvPacientes.Location = new Point(0, 303);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersWidth = 51;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.Size = new Size(682, 200);
            dgvPacientes.TabIndex = 11;
            // 
            // btnVerExpediente
            // 
            btnVerExpediente.BackColor = Color.FromArgb(8, 80, 65);
            btnVerExpediente.FlatAppearance.BorderSize = 0;
            btnVerExpediente.FlatStyle = FlatStyle.Flat;
            btnVerExpediente.ForeColor = Color.White;
            btnVerExpediente.Location = new Point(246, 258);
            btnVerExpediente.Name = "btnVerExpediente";
            btnVerExpediente.Size = new Size(119, 29);
            btnVerExpediente.TabIndex = 12;
            btnVerExpediente.Text = "Ver expediente";
            btnVerExpediente.UseVisualStyleBackColor = false;
            btnVerExpediente.Click += btnVerExpediente_Click;
            // 
            // lblAseguranza
            // 
            lblAseguranza.AutoSize = true;
            lblAseguranza.Enabled = false;
            lblAseguranza.Location = new Point(405, 121);
            lblAseguranza.Name = "lblAseguranza";
            lblAseguranza.Size = new Size(146, 20);
            lblAseguranza.TabIndex = 13;
            lblAseguranza.Text = "¿Tiene aseguradora?";
            // 
            // rbSi
            // 
            rbSi.AutoSize = true;
            rbSi.Location = new Point(286, 147);
            rbSi.Name = "rbSi";
            rbSi.Size = new Size(169, 24);
            rbSi.TabIndex = 14;
            rbSi.TabStop = true;
            rbSi.Text = "Sí, tiene aseguradora";
            rbSi.UseVisualStyleBackColor = true;
            rbSi.CheckedChanged += rbSi_CheckedChanged;
            // 
            // rbNorbNo
            // 
            rbNorbNo.AutoSize = true;
            rbNorbNo.Checked = true;
            rbNorbNo.Location = new Point(490, 147);
            rbNorbNo.Name = "rbNorbNo";
            rbNorbNo.Size = new Size(174, 24);
            rbNorbNo.TabIndex = 15;
            rbNorbNo.TabStop = true;
            rbNorbNo.Text = "No tiene aseguradora";
            rbNorbNo.UseVisualStyleBackColor = true;
            rbNorbNo.CheckedChanged += rbNo_CheckedChanged;
            // 
            // txtAseguranza
            // 
            txtAseguranza.Location = new Point(330, 177);
            txtAseguranza.Name = "txtAseguranza";
            txtAseguranza.Size = new Size(280, 27);
            txtAseguranza.TabIndex = 16;
            // 
            // FormPaciente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(682, 503);
            Controls.Add(txtAseguranza);
            Controls.Add(rbNorbNo);
            Controls.Add(rbSi);
            Controls.Add(lblAseguranza);
            Controls.Add(btnVerExpediente);
            Controls.Add(dgvPacientes);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtEdad);
            Controls.Add(lblEdad);
            Controls.Add(txtCurp);
            Controls.Add(lblCurp);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblTitulo);
            Name = "FormPaciente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar Paciente";
            Load += FormPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCurp;
        private TextBox txtCurp;
        private Label lblEdad;
        private TextBox txtEdad;
        private Button btnGuardar;
        private Button btnCancelar;
        private DataGridView dgvPacientes;
        private Button btnVerExpediente;
        private Label lblAseguranza;
        private RadioButton rbSi;
        private RadioButton rbNorbNo;
        private TextBox txtAseguranza;
    }
}