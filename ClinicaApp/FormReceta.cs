using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.IO;

namespace ClinicaApp
{
    public partial class FormReceta : Form
    {
        private Paciente pacienteActual;
        private Doctor doctorActual;
        private string diagnostico;
        private string tratamiento;
        private string temperatura;
        private string peso;
        private string altura;
        private string numeroExpediente;
        private Image logoClinica;

        public FormReceta(Paciente paciente, Doctor doctor,
                          string dx, string tx,
                          string temp, string kg, string cm)
        {
            InitializeComponent();
            pacienteActual = paciente;
            doctorActual = doctor;
            diagnostico = dx;
            tratamiento = tx;
            temperatura = temp.Replace(" °C", "").Trim();
            peso = kg.Replace(" kg", "").Trim();
            altura = cm.Replace(" cm", "").Trim();
            numeroExpediente = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            string rutaLogo = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png");

            if (!File.Exists(rutaLogo))
                rutaLogo = Path.Combine(FormPrincipal.rutaBase, "Resources", "logo.png");

            if (File.Exists(rutaLogo))
                logoClinica = Image.FromFile(rutaLogo);

            this.Text = "Vista previa — Receta Médica";
            this.Size = new Size(870, 1100);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(200, 200, 200);
            this.WindowState = FormWindowState.Maximized;

            ConstruirUI();
        }

        private void ConstruirUI()
        {
            Panel pnlVista = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(180, 180, 180),
                AutoScroll = true
            };

            Panel pnlBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Button btnImprimir = new Button
            {
                Text = "🖨️  Imprimir receta",
                Size = new Size(160, 36),
                Location = new Point(20, 10),
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnImprimir.FlatAppearance.BorderSize = 0;
            btnImprimir.Click += BtnImprimir_Click;

            Button btnCerrar = new Button
            {
                Text = "Cerrar",
                Size = new Size(100, 36),
                Location = new Point(190, 10),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };
            btnCerrar.Click += (s, e) => this.Close();

            pnlBotones.Controls.Add(btnImprimir);
            pnlBotones.Controls.Add(btnCerrar);

            PictureBox pbVista = new PictureBox
            {
                Size = new Size(816, 1056),
                Location = new Point(30, 20),
                BackColor = Color.White
            };
            pbVista.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                e.Graphics.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                DibujarReceta(e.Graphics, pbVista.Width, pbVista.Height);
            };
            pnlVista.Controls.Add(pbVista);

            this.Controls.Add(pnlVista);
            this.Controls.Add(pnlBotones);
        }

        private void DibujarReceta(Graphics g, int ancho, int alto)
        {
            g.Clear(Color.White);
            int mitad = alto / 2;

            DibujarMediaReceta(g, 0, ancho, mitad - 8);

            using (Pen penCorte = new Pen(Color.Gray, 1))
            {
                penCorte.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawLine(penCorte, 10, mitad, ancho - 10, mitad);
            }
            Font fCorte = new Font("Segoe UI", 7, FontStyle.Italic);
            g.DrawString("✂   Línea de corte", fCorte, Brushes.Gray,
                         ancho / 2 - 45, mitad - 11);

            DibujarMediaReceta(g, mitad + 8, ancho, mitad - 8);
        }

        private void DibujarMediaReceta(Graphics g, int y, int ancho, int alto)
        {
            Font fClinica = new Font("Arial", 13, FontStyle.Bold);
            Font fSlogan = new Font("Arial", 7, FontStyle.Italic);
            Font fSubtitulo = new Font("Arial", 8, FontStyle.Bold);
            Font fNormal = new Font("Arial", 8);
            Font fPeq = new Font("Arial", 7);
            Font fDr = new Font("Arial", 9, FontStyle.Bold);

            Brush bNegro = Brushes.Black;
            Brush bAzul = new SolidBrush(Color.FromArgb(26, 58, 92));
            Brush bVerde = new SolidBrush(Color.FromArgb(30, 130, 100));
            Brush bGris = Brushes.Gray;
            Brush bBlanco = Brushes.White;

            int mx = 20;

            g.DrawRectangle(new Pen(Color.FromArgb(200, 220, 240), 1.5f),
                            mx, y + 2, ancho - mx * 2, alto - 6);

            int hHeader = 80;

            g.FillRectangle(new SolidBrush(Color.FromArgb(26, 58, 92)),
                            mx, y + 2, 6, hHeader);

            if (logoClinica != null)
                g.DrawImage(logoClinica, mx + 10, y + 6, 66, 66);
            else
            {
                g.FillEllipse(new SolidBrush(Color.FromArgb(26, 58, 92)),
                              mx + 10, y + 10, 60, 60);
                g.DrawString("+", new Font("Arial", 26, FontStyle.Bold),
                             Brushes.White, mx + 22, y + 20);
            }

            g.DrawString("CLÍNICA SAN CARLOS", fClinica, bAzul, mx + 86, y + 12);
            g.DrawString("Salud  ·  Bienestar  ·  Confianza",
                         fSlogan, bVerde, mx + 88, y + 34);

            g.DrawLine(new Pen(Color.FromArgb(26, 58, 92), 1f),
                       mx + 86, y + 48, ancho - mx - 10, y + 48);

            g.DrawString($"Dr(a). {doctorActual.Nombre.ToUpper()}",
                         fDr, bAzul, mx + 88, y + 54);
            g.DrawString(
                $"Especialidad: {doctorActual.Especialidad}   Cédula: {doctorActual.CedulaProfesional}",
                fPeq, bGris, mx + 88, y + 68);

            g.DrawString("Receta No.", fPeq, bGris, ancho - 130, y + 10);
            g.DrawString(numeroExpediente,
                         new Font("Arial", 8, FontStyle.Bold), bAzul,
                         ancho - 130, y + 22);
            g.DrawString(DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                         fPeq, bGris, ancho - 130, y + 34);

            int yBanda = y + hHeader + 6;
            g.FillRectangle(new SolidBrush(Color.FromArgb(26, 58, 92)),
                            mx, yBanda, ancho - mx * 2, 22);

            g.DrawString("PACIENTE:", fPeq, bBlanco, mx + 8, yBanda + 5);
            g.DrawString(pacienteActual.Nombre.ToUpper(),
                         new Font("Arial", 8, FontStyle.Bold), bBlanco,
                         mx + 70, yBanda + 5);
            g.DrawString("EDAD:", fPeq, bBlanco, mx + 300, yBanda + 5);
            g.DrawString($"{pacienteActual.Edad} años",
                         fPeq, bBlanco, mx + 332, yBanda + 5);
            g.DrawString("ASEGURADORA:", fPeq, bBlanco, mx + 410, yBanda + 5);
            g.DrawString(pacienteActual.Seguro,
                         fPeq, bBlanco, mx + 488, yBanda + 5);

            int ySv = yBanda + 26;
            g.FillRectangle(new SolidBrush(Color.FromArgb(235, 245, 255)),
                            mx, ySv, ancho - mx * 2, 34);
            g.DrawRectangle(new Pen(Color.FromArgb(200, 220, 240), 0.5f),
                            mx, ySv, ancho - mx * 2, 34);

            g.DrawString("SIGNOS VITALES", fSubtitulo, bAzul, mx + 8, ySv + 6);
            g.DrawString("Temperatura:", fPeq, bGris, mx + 120, ySv + 6);
            g.DrawString(temperatura + " °C", fNormal, bNegro, mx + 196, ySv + 6);
            g.DrawString("Peso:", fPeq, bGris, mx + 300, ySv + 6);
            g.DrawString(peso + " kg", fNormal, bNegro, mx + 330, ySv + 6);
            g.DrawString("Talla:", fPeq, bGris, mx + 420, ySv + 6);
            g.DrawString(altura + " cm", fNormal, bNegro, mx + 452, ySv + 6);
            g.DrawString("F.C.:", fPeq, bGris, mx + 120, ySv + 20);
            g.DrawString("___ x/min", fPeq, bGris, mx + 148, ySv + 20);
            g.DrawString("F.R.:", fPeq, bGris, mx + 240, ySv + 20);
            g.DrawString("___ x/min", fPeq, bGris, mx + 268, ySv + 20);
            g.DrawString("T.A.:", fPeq, bGris, mx + 360, ySv + 20);
            g.DrawString("___ mmHg", fPeq, bGris, mx + 388, ySv + 20);
            g.DrawString("SpO2:", fPeq, bGris, mx + 460, ySv + 20);
            g.DrawString("___ %", fPeq, bGris, mx + 490, ySv + 20);

            int yDx = ySv + 40;
            g.FillRectangle(new SolidBrush(Color.FromArgb(26, 58, 92)),
                            mx, yDx, ancho - mx * 2, 18);
            g.DrawString("DIAGNÓSTICO", fSubtitulo, bBlanco, mx + 8, yDx + 3);

            yDx += 22;
            g.DrawString(
                string.IsNullOrEmpty(diagnostico) ? "Sin diagnóstico" : diagnostico,
                fNormal, bNegro, mx + 8, yDx);

            yDx += 22;
            g.FillRectangle(new SolidBrush(Color.FromArgb(26, 58, 92)),
                            mx, yDx, ancho - mx * 2, 18);
            g.DrawString("TRATAMIENTO", fSubtitulo, bBlanco, mx + 8, yDx + 3);

            yDx += 22;
            string txLimpio = string.IsNullOrEmpty(tratamiento)
                              ? "Sin tratamiento" : tratamiento;
            string[] lineas = txLimpio.Split(
                new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string linea in lineas)
            {
                g.DrawString("• " + linea.Trim(), fNormal, bNegro, mx + 8, yDx);
                yDx += 16;
            }

            int yPie = y + alto - 48;
            g.DrawLine(new Pen(Color.FromArgb(200, 220, 240), 0.5f),
                       mx, yPie, ancho - mx, yPie);
            yPie += 4;

            g.DrawString("Favor de tomar el tratamiento completo.",
                         fPeq, bGris, mx + 8, yPie);
            g.DrawString("Presentar esta receta en su próxima cita.",
                         fPeq, bGris, mx + 8, yPie + 14);

            g.DrawLine(Pens.Black,
                       ancho - 200, yPie + 28, ancho - mx - 10, yPie + 28);
            g.DrawString("Firma del médico", fPeq, bGris,
                         ancho - 190, yPie + 30);
            g.DrawString("ORIGINAL — PACIENTE", fPeq, bGris, mx + 8, yPie + 30);

            g.FillRectangle(new SolidBrush(Color.FromArgb(26, 58, 92)),
                            mx, y + alto - 6, ancho - mx * 2, 5);
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.PaperSize =
                new PaperSize("Letter", 850, 1100);
            pd.DefaultPageSettings.Margins =
                new System.Drawing.Printing.Margins(40, 40, 40, 40);
            pd.DefaultPageSettings.Landscape = false;

            pd.PrintPage += (s, ev) =>
            {
                ev.Graphics.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                ev.Graphics.TextRenderingHint =
                    System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                DibujarReceta(ev.Graphics,
                              ev.MarginBounds.Width,
                              ev.MarginBounds.Height);
            };

            PrintPreviewDialog ppd = new PrintPreviewDialog
            {
                Document = pd,
                Width = 900,
                Height = 1100,
                WindowState = FormWindowState.Maximized
            };
            ppd.ShowDialog();
        }

        private void FormReceta_Load(object sender, EventArgs e) { }
    }
}