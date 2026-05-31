namespace ClinicaApp
{
    partial class FormLogin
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
            pnlFondo = new Panel();
            btnEntrar = new Button();
            txtContraseña = new TextBox();
            lblContraseña = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblSub = new Label();
            lblTitulo = new Label();
            pnlFondo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFondo
            // 
            pnlFondo.Controls.Add(btnEntrar);
            pnlFondo.Controls.Add(txtContraseña);
            pnlFondo.Controls.Add(lblContraseña);
            pnlFondo.Controls.Add(txtUsuario);
            pnlFondo.Controls.Add(lblUsuario);
            pnlFondo.Controls.Add(lblSub);
            pnlFondo.Controls.Add(lblTitulo);
            pnlFondo.Location = new Point(25, -35);
            pnlFondo.Name = "pnlFondo";
            pnlFondo.Size = new Size(307, 391);
            pnlFondo.TabIndex = 0;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.RoyalBlue;
            btnEntrar.Location = new Point(78, 311);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(145, 50);
            btnEntrar.TabIndex = 6;
            btnEntrar.Text = "Iniciar Sesion";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtContraseña
            // 
            txtContraseña.BackColor = Color.White;
            txtContraseña.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContraseña.ForeColor = Color.Black;
            txtContraseña.Location = new Point(41, 254);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '*';
            txtContraseña.Size = new Size(239, 28);
            txtContraseña.TabIndex = 5;
            txtContraseña.TextChanged += txtContraseña_TextChanged;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(41, 220);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(107, 21);
            lblContraseña.TabIndex = 4;
            lblContraseña.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.White;
            txtUsuario.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.Black;
            txtUsuario.Location = new Point(41, 174);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(239, 28);
            txtUsuario.TabIndex = 3;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(41, 138);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(76, 21);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSub.Location = new Point(48, 99);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(262, 21);
            lblSub.TabIndex = 1;
            lblSub.Text = "Sistema de Gestion de Clinica";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(109, 79);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(110, 22);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Bienvenido";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(382, 333);
            Controls.Add(pnlFondo);
            ForeColor = SystemColors.ControlText;
            Name = "FormLogin";
            Text = "Clinica--Iniciar Sesion";
            Load += FormLogin_Load;
            pnlFondo.ResumeLayout(false);
            pnlFondo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFondo;
        private Label lblSub;
        private Label lblTitulo;
        private Label lblContraseña;
        private TextBox txtUsuario;
        private Label lblUsuario;
        private Button btnEntrar;
        private TextBox txtContraseña;
    }
}