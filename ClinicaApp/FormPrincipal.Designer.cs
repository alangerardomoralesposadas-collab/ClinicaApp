namespace ClinicaApp
{
    partial class FormPrincipal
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            btnCerrarSesion = new Button();
            lblTituloPanel = new Label();
            pnlSidebar = new Panel();
            btnNavCitas = new Button();
            btnNavPacientes = new Button();
            btnNavPanel = new Button();
            pnlContenido = new Panel();
            lblTitPendientes = new Label();
            lblTitDoctores = new Label();
            lblTitCitas = new Label();
            lblTitPacientes = new Label();
            dgvCitas = new DataGridView();
            lblPendientes = new Label();
            lblDoctores = new Label();
            lblCitasHoy = new Label();
            lblPacientes = new Label();
            pnlTop.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(44, 82, 130);
            pnlTop.Controls.Add(btnCerrarSesion);
            pnlTop.Controls.Add(lblTituloPanel);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(882, 45);
            pnlTop.TabIndex = 0;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(192, 57, 43);
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(756, 6);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(114, 36);
            btnCerrarSesion.TabIndex = 1;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblTituloPanel
            // 
            lblTituloPanel.AutoSize = true;
            lblTituloPanel.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPanel.ForeColor = Color.White;
            lblTituloPanel.Location = new Point(20, 9);
            lblTituloPanel.Name = "lblTituloPanel";
            lblTituloPanel.Size = new Size(140, 24);
            lblTituloPanel.TabIndex = 0;
            lblTituloPanel.Text = "Panel principal";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(26, 58, 92);
            pnlSidebar.Controls.Add(btnNavCitas);
            pnlSidebar.Controls.Add(btnNavPacientes);
            pnlSidebar.Controls.Add(btnNavPanel);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 45);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(160, 508);
            pnlSidebar.TabIndex = 1;
            // 
            // btnNavCitas
            // 
            btnNavCitas.Dock = DockStyle.Top;
            btnNavCitas.FlatAppearance.BorderSize = 0;
            btnNavCitas.FlatStyle = FlatStyle.Flat;
            btnNavCitas.ForeColor = Color.White;
            btnNavCitas.Location = new Point(0, 90);
            btnNavCitas.Name = "btnNavCitas";
            btnNavCitas.Size = new Size(160, 45);
            btnNavCitas.TabIndex = 3;
            btnNavCitas.Text = "\t📅 Citas";
            btnNavCitas.UseVisualStyleBackColor = true;
            btnNavCitas.Click += btnNavCitas_Click;
            // 
            // btnNavPacientes
            // 
            btnNavPacientes.Dock = DockStyle.Top;
            btnNavPacientes.FlatAppearance.BorderSize = 0;
            btnNavPacientes.FlatStyle = FlatStyle.Flat;
            btnNavPacientes.ForeColor = Color.White;
            btnNavPacientes.Location = new Point(0, 45);
            btnNavPacientes.Name = "btnNavPacientes";
            btnNavPacientes.Size = new Size(160, 45);
            btnNavPacientes.TabIndex = 1;
            btnNavPacientes.Text = "👤 Pacientes";
            btnNavPacientes.UseVisualStyleBackColor = true;
            btnNavPacientes.Click += btnNavPacientes_Click;
            // 
            // btnNavPanel
            // 
            btnNavPanel.Dock = DockStyle.Top;
            btnNavPanel.FlatAppearance.BorderSize = 0;
            btnNavPanel.FlatStyle = FlatStyle.Flat;
            btnNavPanel.ForeColor = Color.White;
            btnNavPanel.Location = new Point(0, 0);
            btnNavPanel.Name = "btnNavPanel";
            btnNavPanel.Size = new Size(160, 45);
            btnNavPanel.TabIndex = 0;
            btnNavPanel.Text = "\t🏠 Panel";
            btnNavPanel.UseVisualStyleBackColor = true;
            btnNavPanel.Click += btnNavPanel_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.Ivory;
            pnlContenido.Controls.Add(lblTitPendientes);
            pnlContenido.Controls.Add(lblTitDoctores);
            pnlContenido.Controls.Add(lblTitCitas);
            pnlContenido.Controls.Add(lblTitPacientes);
            pnlContenido.Controls.Add(dgvCitas);
            pnlContenido.Controls.Add(lblPendientes);
            pnlContenido.Controls.Add(lblDoctores);
            pnlContenido.Controls.Add(lblCitasHoy);
            pnlContenido.Controls.Add(lblPacientes);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.ForeColor = Color.Black;
            pnlContenido.Location = new Point(160, 45);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(722, 508);
            pnlContenido.TabIndex = 2;
            // 
            // lblTitPendientes
            // 
            lblTitPendientes.AutoSize = true;
            lblTitPendientes.BackColor = Color.Transparent;
            lblTitPendientes.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitPendientes.ForeColor = Color.Black;
            lblTitPendientes.Location = new Point(552, 45);
            lblTitPendientes.Name = "lblTitPendientes";
            lblTitPendientes.Size = new Size(132, 18);
            lblTitPendientes.TabIndex = 8;
            lblTitPendientes.Text = "Citas pendientes";
            // 
            // lblTitDoctores
            // 
            lblTitDoctores.AutoSize = true;
            lblTitDoctores.BackColor = Color.Transparent;
            lblTitDoctores.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitDoctores.ForeColor = Color.Black;
            lblTitDoctores.Location = new Point(377, 45);
            lblTitDoctores.Name = "lblTitDoctores";
            lblTitDoctores.Size = new Size(133, 18);
            lblTitDoctores.TabIndex = 7;
            lblTitDoctores.Text = "Doctores activos";
            // 
            // lblTitCitas
            // 
            lblTitCitas.AutoSize = true;
            lblTitCitas.BackColor = Color.Transparent;
            lblTitCitas.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitCitas.ForeColor = Color.Black;
            lblTitCitas.Location = new Point(211, 45);
            lblTitCitas.Name = "lblTitCitas";
            lblTitCitas.Size = new Size(140, 18);
            lblTitCitas.TabIndex = 6;
            lblTitCitas.Text = "Citas Registradas";
            // 
            // lblTitPacientes
            // 
            lblTitPacientes.AutoSize = true;
            lblTitPacientes.BackColor = Color.Transparent;
            lblTitPacientes.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitPacientes.ForeColor = Color.Black;
            lblTitPacientes.Location = new Point(19, 45);
            lblTitPacientes.Name = "lblTitPacientes";
            lblTitPacientes.Size = new Size(171, 18);
            lblTitPacientes.TabIndex = 5;
            lblTitPacientes.Text = "Pacientes registrados";
            // 
            // dgvCitas
            // 
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.BackgroundColor = Color.SteelBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 58, 92);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCitas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCitas.Dock = DockStyle.Bottom;
            dgvCitas.Location = new Point(0, 320);
            dgvCitas.Name = "dgvCitas";
            dgvCitas.ReadOnly = true;
            dgvCitas.RowHeadersWidth = 51;
            dgvCitas.Size = new Size(722, 188);
            dgvCitas.TabIndex = 4;
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Tahoma", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendientes.ForeColor = Color.FromArgb(26, 58, 92);
            lblPendientes.Location = new Point(596, 85);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(37, 41);
            lblPendientes.TabIndex = 3;
            lblPendientes.Text = "0";
            // 
            // lblDoctores
            // 
            lblDoctores.AutoSize = true;
            lblDoctores.Font = new Font("Tahoma", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDoctores.ForeColor = Color.FromArgb(26, 58, 92);
            lblDoctores.Location = new Point(417, 85);
            lblDoctores.Name = "lblDoctores";
            lblDoctores.Size = new Size(37, 41);
            lblDoctores.TabIndex = 2;
            lblDoctores.Text = "0";
            // 
            // lblCitasHoy
            // 
            lblCitasHoy.AutoSize = true;
            lblCitasHoy.Font = new Font("Tahoma", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCitasHoy.ForeColor = Color.FromArgb(26, 58, 92);
            lblCitasHoy.Location = new Point(249, 85);
            lblCitasHoy.Name = "lblCitasHoy";
            lblCitasHoy.Size = new Size(37, 41);
            lblCitasHoy.TabIndex = 1;
            lblCitasHoy.Text = "0";
            // 
            // lblPacientes
            // 
            lblPacientes.AutoSize = true;
            lblPacientes.Font = new Font("Tahoma", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPacientes.ForeColor = Color.FromArgb(26, 58, 92);
            lblPacientes.Location = new Point(71, 85);
            lblPacientes.Name = "lblPacientes";
            lblPacientes.Size = new Size(37, 41);
            lblPacientes.TabIndex = 0;
            lblPacientes.Text = "0";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 553);
            Controls.Add(pnlContenido);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTop);
            Name = "FormPrincipal";
            Text = "Clínica San Carlos";
            FormClosing += FormPrincipal_FormClosing;
            Load += FormPrincipal_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCitas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Panel pnlSidebar;
        private Panel pnlContenido;
        private Button btnCerrarSesion;
        private Label lblTituloPanel;
        private Button btnNavPacientes;
        private Button btnNavPanel;
        private Button btnNavCitas;
        private Label lblCitasHoy;
        private Label lblPacientes;
        private DataGridView dgvCitas;
        private Label lblPendientes;
        private Label lblDoctores;
        private Label lblTitCitas;
        private Label lblTitPacientes;
        private Label lblTitPendientes;
        private Label lblTitDoctores;
    }
}