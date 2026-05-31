namespace ClinicaApp
{
    partial class FormDoctor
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
            pnlTop = new Panel();
            btnCerrarSesion = new Button();
            lblNombreDoc = new Label();
            pnlSidebar = new Panel();
            btnDiagnosticos = new Button();
            btnMisCitas = new Button();
            btnPerfil = new Button();
            pnlContenido = new Panel();
            lblEdaddd = new Label();
            lblCedulaaa = new Label();
            lblEspecialiaddd = new Label();
            lblnombree = new Label();
            dgvMisCitas = new DataGridView();
            lblEdad = new Label();
            lblCedula = new Label();
            lblEspecialidad = new Label();
            lblNombre = new Label();
            lblDatos = new Label();
            pnlTop.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisCitas).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(8, 80, 65);
            pnlTop.Controls.Add(btnCerrarSesion);
            pnlTop.Controls.Add(lblNombreDoc);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(751, 45);
            pnlTop.TabIndex = 0;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.Green;
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(619, 9);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(103, 29);
            btnCerrarSesion.TabIndex = 1;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblNombreDoc
            // 
            lblNombreDoc.AutoSize = true;
            lblNombreDoc.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreDoc.ForeColor = Color.White;
            lblNombreDoc.Location = new Point(21, 9);
            lblNombreDoc.Name = "lblNombreDoc";
            lblNombreDoc.Size = new Size(40, 24);
            lblNombreDoc.TabIndex = 0;
            lblNombreDoc.Text = "Dr.";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(6, 61, 48);
            pnlSidebar.Controls.Add(btnDiagnosticos);
            pnlSidebar.Controls.Add(btnMisCitas);
            pnlSidebar.Controls.Add(btnPerfil);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 45);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(150, 428);
            pnlSidebar.TabIndex = 1;
            // 
            // btnDiagnosticos
            // 
            btnDiagnosticos.BackColor = Color.FromArgb(6, 61, 48);
            btnDiagnosticos.Dock = DockStyle.Top;
            btnDiagnosticos.FlatAppearance.BorderSize = 0;
            btnDiagnosticos.FlatAppearance.MouseOverBackColor = Color.FromArgb(8, 80, 65);
            btnDiagnosticos.FlatStyle = FlatStyle.Flat;
            btnDiagnosticos.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDiagnosticos.ForeColor = Color.White;
            btnDiagnosticos.Location = new Point(0, 90);
            btnDiagnosticos.Name = "btnDiagnosticos";
            btnDiagnosticos.Padding = new Padding(8, 0, 0, 0);
            btnDiagnosticos.Size = new Size(150, 45);
            btnDiagnosticos.TabIndex = 2;
            btnDiagnosticos.Text = "\U0001fa7a Diagnósticos";
            btnDiagnosticos.UseVisualStyleBackColor = false;
            btnDiagnosticos.Click += btnDiagnosticos_Click;
            // 
            // btnMisCitas
            // 
            btnMisCitas.BackColor = Color.FromArgb(6, 61, 48);
            btnMisCitas.Dock = DockStyle.Top;
            btnMisCitas.FlatAppearance.BorderSize = 0;
            btnMisCitas.FlatAppearance.MouseOverBackColor = Color.FromArgb(8, 80, 65);
            btnMisCitas.FlatStyle = FlatStyle.Flat;
            btnMisCitas.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMisCitas.ForeColor = Color.White;
            btnMisCitas.Location = new Point(0, 45);
            btnMisCitas.Name = "btnMisCitas";
            btnMisCitas.Padding = new Padding(8, 0, 0, 0);
            btnMisCitas.Size = new Size(150, 45);
            btnMisCitas.TabIndex = 1;
            btnMisCitas.Text = "📅 Mis citas ";
            btnMisCitas.TextAlign = ContentAlignment.TopCenter;
            btnMisCitas.UseVisualStyleBackColor = false;
            btnMisCitas.Click += btnMisCitas_Click;
            // 
            // btnPerfil
            // 
            btnPerfil.BackColor = Color.FromArgb(6, 61, 48);
            btnPerfil.Dock = DockStyle.Top;
            btnPerfil.FlatAppearance.BorderSize = 0;
            btnPerfil.FlatAppearance.MouseOverBackColor = Color.FromArgb(8, 80, 65);
            btnPerfil.FlatStyle = FlatStyle.Flat;
            btnPerfil.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPerfil.ForeColor = Color.White;
            btnPerfil.Location = new Point(0, 0);
            btnPerfil.Name = "btnPerfil";
            btnPerfil.Padding = new Padding(8, 0, 0, 0);
            btnPerfil.Size = new Size(150, 45);
            btnPerfil.TabIndex = 0;
            btnPerfil.Text = "🏠 Mi perfil";
            btnPerfil.UseVisualStyleBackColor = false;
            btnPerfil.Click += btnPerfil_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.Honeydew;
            pnlContenido.Controls.Add(lblEdaddd);
            pnlContenido.Controls.Add(lblCedulaaa);
            pnlContenido.Controls.Add(lblEspecialiaddd);
            pnlContenido.Controls.Add(lblnombree);
            pnlContenido.Controls.Add(dgvMisCitas);
            pnlContenido.Controls.Add(lblEdad);
            pnlContenido.Controls.Add(lblCedula);
            pnlContenido.Controls.Add(lblEspecialidad);
            pnlContenido.Controls.Add(lblNombre);
            pnlContenido.Controls.Add(lblDatos);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(150, 45);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(601, 428);
            pnlContenido.TabIndex = 2;
            // 
            // lblEdaddd
            // 
            lblEdaddd.AutoSize = true;
            lblEdaddd.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEdaddd.Location = new Point(306, 161);
            lblEdaddd.Name = "lblEdaddd";
            lblEdaddd.Size = new Size(58, 21);
            lblEdaddd.TabIndex = 9;
            lblEdaddd.Text = "Edad:";
            // 
            // lblCedulaaa
            // 
            lblCedulaaa.AutoSize = true;
            lblCedulaaa.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCedulaaa.Location = new Point(21, 161);
            lblCedulaaa.Name = "lblCedulaaa";
            lblCedulaaa.Size = new Size(74, 21);
            lblCedulaaa.TabIndex = 8;
            lblCedulaaa.Text = "Cedula:";
            // 
            // lblEspecialiaddd
            // 
            lblEspecialiaddd.AutoSize = true;
            lblEspecialiaddd.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEspecialiaddd.Location = new Point(306, 50);
            lblEspecialiaddd.Name = "lblEspecialiaddd";
            lblEspecialiaddd.Size = new Size(122, 21);
            lblEspecialiaddd.TabIndex = 7;
            lblEspecialiaddd.Text = "Especialidad:";
            // 
            // lblnombree
            // 
            lblnombree.AutoSize = true;
            lblnombree.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblnombree.Location = new Point(21, 50);
            lblnombree.Name = "lblnombree";
            lblnombree.Size = new Size(84, 21);
            lblnombree.TabIndex = 6;
            lblnombree.Text = "Nombre:";
            // 
            // dgvMisCitas
            // 
            dgvMisCitas.BackgroundColor = Color.SeaGreen;
            dgvMisCitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisCitas.Dock = DockStyle.Bottom;
            dgvMisCitas.Location = new Point(0, 248);
            dgvMisCitas.Name = "dgvMisCitas";
            dgvMisCitas.ReadOnly = true;
            dgvMisCitas.RowHeadersWidth = 51;
            dgvMisCitas.Size = new Size(601, 180);
            dgvMisCitas.TabIndex = 5;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEdad.Location = new Point(306, 191);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(17, 23);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "-";
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCedula.Location = new Point(6, 191);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(17, 23);
            lblCedula.TabIndex = 3;
            lblCedula.Text = "-";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEspecialidad.Location = new Point(306, 79);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(17, 23);
            lblEspecialidad.TabIndex = 2;
            lblEspecialidad.Text = "-";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(6, 79);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(17, 23);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "-";
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatos.Location = new Point(6, 3);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(99, 22);
            lblDatos.TabIndex = 0;
            lblDatos.Text = "Mis datos ";
            // 
            // FormDoctor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 473);
            Controls.Add(pnlContenido);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTop);
            Name = "FormDoctor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar Doctor";
            Load += FormDoctor_Load;
            Click += FormDoctor_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMisCitas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblNombreDoc;
        private Button btnCerrarSesion;
        private Panel pnlSidebar;
        private Button btnPerfil;
        private Button btnDiagnosticos;
        private Button btnMisCitas;
        private Panel pnlContenido;
        private Label lblDatos;
        private DataGridView dgvMisCitas;
        private Label lblEdad;
        private Label lblCedula;
        private Label lblEspecialidad;
        private Label lblNombre;
        private Label lblEspecialiaddd;
        private Label lblnombree;
        private Label lblEdaddd;
        private Label lblCedulaaa;
    }
}