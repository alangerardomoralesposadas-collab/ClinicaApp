using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ClinicaApp
{
    public partial class FormCalendario : Form
    {
        private DateTime mesActual = DateTime.Now;
        private Panel pnlCalendario;
        private Label lblMesAnio;
        private Button btnAnterior, btnSiguiente, btnAgendar;
        private DateTime? fechaSeleccionada = null;

        public FormCalendario()
        {
            InitializeComponent();
            this.Text = "Calendario de Citas";
            this.Size = new Size(900, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            ConstruirUI();
        }

        private void ConstruirUI()
        {

            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(26, 58, 92)
            };

            lblMesAnio = new Label
            {
                Text = "",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            btnAnterior = new Button
            {
                Text = "◀",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(26, 58, 92),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                Size = new Size(50, 50),
                Dock = DockStyle.Left
            };
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.Click += (s, e) => { mesActual = mesActual.AddMonths(-1); DibujarCalendario(); };

            btnSiguiente = new Button
            {
                Text = "▶",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(26, 58, 92),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                Size = new Size(50, 50),
                Dock = DockStyle.Right
            };
            btnSiguiente.FlatAppearance.BorderSize = 0;
            btnSiguiente.Click += (s, e) => { mesActual = mesActual.AddMonths(1); DibujarCalendario(); };

            pnlTop.Controls.Add(lblMesAnio);
            pnlTop.Controls.Add(btnAnterior);
            pnlTop.Controls.Add(btnSiguiente);

            btnAgendar = new Button
            {
                Text = "+ Agendar cita",
                BackColor = Color.FromArgb(26, 58, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Size = new Size(140, 36),
                Location = new Point(10, 10),
                Visible = false
            };
            btnAgendar.FlatAppearance.BorderSize = 0;
            btnAgendar.Click += btnAgendar_Click;

            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            pnlBottom.Controls.Add(btnAgendar);

            pnlCalendario = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            this.Controls.Add(pnlCalendario);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);

            DibujarCalendario();
        }

        private void DibujarCalendario()
        {
            pnlCalendario.Controls.Clear();
            lblMesAnio.Text = mesActual.ToString("MMMM yyyy").ToUpper();

            string[] diasSemana = { "LUN", "MAR", "MIÉ", "JUE", "VIE", "SÁB", "DOM" };
            int cols = 7;
            int cellW = (pnlCalendario.Width - 20) / cols;
            int cellH = 80;
            int startX = 10;
            int startY = 10;

            for (int i = 0; i < cols; i++)
            {
                Label lbl = new Label
                {
                    Text = diasSemana[i],
                    Size = new Size(cellW, 30),
                    Location = new Point(startX + i * cellW, startY),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 58, 92),
                    BackColor = Color.FromArgb(230, 240, 250)
                };
                pnlCalendario.Controls.Add(lbl);
            }

            DateTime primerDia = new DateTime(mesActual.Year, mesActual.Month, 1);
            int diasMes = DateTime.DaysInMonth(mesActual.Year, mesActual.Month);
            int diaSemana = (int)primerDia.DayOfWeek;
            diaSemana = diaSemana == 0 ? 6 : diaSemana - 1; 

            int col = diaSemana;
            int row = 0;

            for (int dia = 1; dia <= diasMes; dia++)
            {
                DateTime fechaDia = new DateTime(mesActual.Year, mesActual.Month, dia);

                List<Cita> citasDia = FormPrincipal.listaCitas.FindAll(
                    c => c.FechaHora.Date == fechaDia.Date);


                Color colorFondo = Color.White;
                Color colorBorde = Color.FromArgb(220, 220, 220);

                if (fechaDia.Date == DateTime.Today)
                {
                    colorBorde = Color.FromArgb(26, 58, 92);
                }
                if (citasDia.Count > 0)
                {
                    colorFondo = Color.FromArgb(255, 243, 180); 
                    colorBorde = Color.FromArgb(200, 160, 0);
                }

                Panel celdaDia = new Panel
                {
                    Size = new Size(cellW - 4, cellH - 4),
                    Location = new Point(startX + col * cellW + 2,
                                          startY + 34 + row * cellH + 2),
                    BackColor = colorFondo,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = fechaDia,
                    Cursor = Cursors.Hand
                };

                Label lblDia = new Label
                {
                    Text = dia.ToString(),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = fechaDia.Date == DateTime.Today
                                ? Color.FromArgb(26, 58, 92)
                                : Color.FromArgb(60, 60, 60),
                    Location = new Point(4, 2),
                    AutoSize = true
                };
                celdaDia.Controls.Add(lblDia);

                int citaY = 24;
                foreach (Cita c in citasDia)
                {
                    if (citaY > cellH - 20) break;
                    Label lblCita = new Label
                    {
                        Text = $"🕐 {c.FechaHora:HH:mm} {c.Paciente.Nombre}",
                        Font = new Font("Segoe UI", 7),
                        ForeColor = Color.FromArgb(80, 60, 0),
                        Location = new Point(4, citaY),
                        AutoSize = false,
                        Size = new Size(cellW - 12, 16)
                    };
                    celdaDia.Controls.Add(lblCita);
                    citaY += 18;
                }

                DateTime fechaCapturada = fechaDia;
                celdaDia.Click += (s, e) => DiaClick(fechaCapturada, citasDia);
                lblDia.Click += (s, e) => DiaClick(fechaCapturada, citasDia);

                pnlCalendario.Controls.Add(celdaDia);

                col++;
                if (col >= cols) { col = 0; row++; }
            }
        }

        private void DiaClick(DateTime fecha, List<Cita> citasDia)
        {
            fechaSeleccionada = fecha;
            btnAgendar.Visible = true;
            btnAgendar.Text = $"+ Agendar cita ({fecha:dd/MM/yyyy})";

            if (citasDia.Count == 0)
            {
                MessageBox.Show($"📅 {fecha:dddd dd 'de' MMMM}\n\nNo hay citas agendadas.",
                                "Día seleccionado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                string info = $"📅 {fecha:dddd dd 'de' MMMM}\n\nCitas agendadas:\n\n";
                foreach (Cita c in citasDia)
                    info += $"🕐 {c.FechaHora:HH:mm} — {c.Paciente.Nombre} con Dr. {c.Doctor.Nombre}\n" +
                            $"   Motivo: {c.Motivo}\n" +
                            $"   Estado: {c.Estado}\n\n";

                MessageBox.Show(info, "Citas del día",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            if (fechaSeleccionada == null) return;

            if (FormPrincipal.listaPacientes.Count == 0)
            {
                MessageBox.Show("No hay pacientes registrados.\nRegistra un paciente primero.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormCitas formCitas = new FormCitas(fechaSeleccionada.Value);
            formCitas.ShowDialog();
            DibujarCalendario(); 
        }

        private void FormCalendario_Load(object sender, EventArgs e)
        {

        }
    }
}