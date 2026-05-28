using System;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
   
    public class FormAtraparBoton : Form
    {
       
        private Button btnAtrapar;
        private Label lblPuntaje, lblTiempo, lblRecord, lblTitulo, lblNombre;
        private Timer timerMover, timerContador;
        private Panel panelInfo;

     
        private int _puntaje = 0;
        private int _tiempoRestante = 60;
        private int _intervaloMs = 1200;   
        private int _clics = 0;
        private Random _rnd = new Random();
        private bool _juegoActivo = false;
        private const string JUEGO_KEY = "AtraparBoton";

        public FormAtraparBoton()
        {
            InitializeComponent();
            IniciarJuego();
        }

        private void InitializeComponent()
        {
            this.Text = "*.*.* Atrapar el Botón*.*.*";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

          
            panelInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = "*.*.*. ATRAPA EL BOTÓN *.*.*.",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location = new Point(15, 8),
                AutoSize = true
            };

            lblNombre = new Label
            {
                Text = $"Jugador: {SessionManager.NombreJugador}",
                Font = new Font("Segoe UI", 10f),
                Location = new Point(15, 38),
                AutoSize = true,
                ForeColor = Color.FromArgb(80, 80, 80)
            };

            lblPuntaje = new Label
            {
                Text = "Puntaje: 0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(300, 8),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 30, 30)
            };

            lblRecord = new Label
            {
                Text = " Récord: --",
                Font = new Font("Segoe UI", 10f),
                Location = new Point(300, 38),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 100, 0)
            };

            lblTiempo = new Label
            {
                Text = " Tiempo: 60s",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(510, 22),
                AutoSize = true,
                ForeColor = Color.DarkGreen
            };

            panelInfo.Controls.AddRange(new Control[]
                { lblTitulo, lblNombre, lblPuntaje, lblRecord, lblTiempo });

           
            btnAtrapar = new Button
            {
                Text = "¡ATRÁPAME!",
                Width = 120,
                Height = 55,
                Location = new Point(300, 250),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAtrapar.FlatAppearance.BorderSize = 0;
            btnAtrapar.Click += BtnAtrapar_Click;

           
            timerMover = new Timer { Interval = _intervaloMs };
            timerMover.Tick += TimerMover_Tick;

            timerContador = new Timer { Interval = 1000 };
            timerContador.Tick += TimerContador_Tick;

            this.Controls.Add(panelInfo);
            this.Controls.Add(btnAtrapar);
        }

        private void IniciarJuego()
        {
            _puntaje = 0;
            _tiempoRestante = 60;
            _intervaloMs = 1200;
            _clics = 0;
            _juegoActivo = true;

         
            try
            {
                int rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY);
                lblRecord.Text = $" Récord: {rec} pts";
            }
            catch { lblRecord.Text = " Récord: --"; }

            ActualizarUI();
            MoverBoton();
            timerMover.Start();
            timerContador.Start();
        }

   
        private void MoverBoton()
        {
            int margenX = 20, margenY = 100;
            int maxX = this.ClientSize.Width - btnAtrapar.Width - margenX;
            int maxY = this.ClientSize.Height - btnAtrapar.Height - margenX;

            if (maxX < margenX) maxX = margenX;
            if (maxY < margenY) maxY = margenY;

            btnAtrapar.Location = new Point(
                _rnd.Next(margenX, maxX),
                _rnd.Next(margenY, maxY)
            );

        
            Color[] colores = {
                Color.FromArgb(30,30,30),
                Color.FromArgb(200,60,60),
                Color.FromArgb(40,120,200),
                Color.FromArgb(50,150,50),
                Color.FromArgb(180,100,0)
            };
            btnAtrapar.BackColor = colores[_rnd.Next(colores.Length)];
        }

        private void TimerMover_Tick(object sender, EventArgs e)
        {
            MoverBoton();
        }

        
        private void TimerContador_Tick(object sender, EventArgs e)
        {
            _tiempoRestante--;
            lblTiempo.Text = $" Tiempo: {_tiempoRestante}s";

            if (_tiempoRestante <= 10)
                lblTiempo.ForeColor = Color.Red;

         
            if (_tiempoRestante % 10 == 0 && _tiempoRestante > 0)
            {
                _intervaloMs = Math.Max(200, _intervaloMs - 150);
                timerMover.Interval = _intervaloMs;
            }

            if (_tiempoRestante <= 0)
                TerminarJuego("¡Se acabó el tiempo!");
        }

     
        private void BtnAtrapar_Click(object sender, EventArgs e)
        {
            if (!_juegoActivo) return;

            _clics++;
            
            int pts = 10 + (int)((1200 - _intervaloMs) / 100.0);
            _puntaje += pts;

            lblPuntaje.Text = $"Puntaje: {_puntaje}";
            MoverBoton();
        }

        private void ActualizarUI()
        {
            lblPuntaje.Text = $"Puntaje: {_puntaje}";
            lblTiempo.Text = $"⏱ Tiempo: {_tiempoRestante}s";
        }

        private void TerminarJuego(string motivo)
        {
            if (!_juegoActivo) return;
            _juegoActivo = false;

            timerMover.Stop();
            timerContador.Stop();
            btnAtrapar.Enabled = false;

            try { DatabaseManager.GuardarPuntaje(SessionManager.JugadorId, JUEGO_KEY, _puntaje); }
            catch { }
            HistorialManager.RegistrarPartida(SessionManager.NombreJugador, JUEGO_KEY, _puntaje);

            int record = 0;
            try { record = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY); }
            catch { record = _puntaje; }

            string msg = $"{motivo}\n\n" +
                         $"Jugador : {SessionManager.NombreJugador}\n" +
                         $"Puntaje : {_puntaje} pts\n" +
                         $"Botones atrapados: {_clics}\n" +
                         $"🏆 Tu récord: {record} pts\n\n" +
                         "¿Deseas jugar de nuevo?";

            var res = MessageBox.Show(msg, "Fin del juego",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
                IniciarJuego();
            else
                this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerMover.Stop();
            timerContador.Stop();
            base.OnFormClosing(e);
        }
    }
}