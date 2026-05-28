using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
   
    public class FormSerpiente : Form
    {
       
        private const int CELDA = 20;   
        private const int COLS = 25;   
        private const int FILAS = 22;   
        private const int PANEL_TOP = 80;   

        private Panel panelInfo;
        private Label lblTitulo, lblNombre, lblPuntaje, lblRecord, lblNivel;
        private Timer timerJuego;

        
        private List<Point> _serpiente = new List<Point>();
        private Point _manzana;
        private Point _direccion;
        private Point _proxDireccion;
        private int _puntaje = 0;
        private int _nivel = 1;
        private int _manzanas = 0;
        private bool _juegoActivo = false;
        private bool _iniciado = false;
        private Random _rnd = new Random();
        private const string JUEGO_KEY = "Serpiente";

        
        private int AreaW => COLS * CELDA;
        private int AreaH => FILAS * CELDA;

        public FormSerpiente()
        {
            InitializeComponent();
            IniciarJuego();
        }

        private void InitializeComponent()
        {
            this.Text = "*.*.* Serpiente *.*.*";
            this.ClientSize = new Size(COLS * CELDA, FILAS * CELDA + PANEL_TOP);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(15, 15, 15);
            this.KeyDown += FormSerpiente_KeyDown;
            this.KeyPreview = true;

          
            panelInfo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(COLS * CELDA, PANEL_TOP),
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = "*.*.* SERPIENTE *.*.*",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true
            };
            lblNombre = new Label
            {
                Text = $"Jugador: {SessionManager.NombreJugador}",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(10, 38),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            lblPuntaje = new Label
            {
                Text = "Puntaje: 0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(260, 8),
                AutoSize = true
            };
            lblRecord = new Label
            {
                Text = " Récord: --",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(260, 38),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 100, 0)
            };
            lblNivel = new Label
            {
                Text = "Nivel: 1  |   para moverse",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(10, 60),
                AutoSize = true,
                ForeColor = Color.DarkGreen
            };

            panelInfo.Controls.AddRange(new Control[]
            { lblTitulo, lblNombre, lblPuntaje, lblRecord, lblNivel });

          
            timerJuego = new Timer { Interval = 180 };
            timerJuego.Tick += TimerJuego_Tick;

            this.Controls.Add(panelInfo);
            this.Paint += FormSerpiente_Paint;
        }

     
        private void IniciarJuego()
        {
            _serpiente.Clear();
         
            int cx = COLS / 2;
            int cy = FILAS / 2;
            _serpiente.Add(new Point(cx, cy));
            _serpiente.Add(new Point(cx - 1, cy));
            _serpiente.Add(new Point(cx - 2, cy));

            _direccion = new Point(1, 0); 
            _proxDireccion = new Point(1, 0);
            _puntaje = 0;
            _nivel = 1;
            _manzanas = 0;
            _juegoActivo = true;
            _iniciado = true;

            timerJuego.Interval = 180;

            GenerarManzana();
            ActualizarUI();

            // Récord
            try
            {
                int rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY);
                lblRecord.Text = $"🏆 Récord: {rec} pts";
            }
            catch { lblRecord.Text = "🏆 Récord: --"; }

            timerJuego.Start();
        }

        
        private void GenerarManzana()
        {
            Point p;
            do
            {
                p = new Point(_rnd.Next(0, COLS), _rnd.Next(0, FILAS));
            } while (_serpiente.Contains(p));
            _manzana = p;
        }

        private void TimerJuego_Tick(object sender, EventArgs e)
        {
            if (!_juegoActivo) return;

            _direccion = _proxDireccion;

          
            Point cabeza = _serpiente[0];
            Point nuevaCab = new Point(cabeza.X + _direccion.X,
                                        cabeza.Y + _direccion.Y);

            if (nuevaCab.X < 0 || nuevaCab.X >= COLS ||
                nuevaCab.Y < 0 || nuevaCab.Y >= FILAS)
            {
                TerminarJuego("¡Chocaste con la pared!");
                return;
            }

         
            if (_serpiente.Contains(nuevaCab))
            {
                TerminarJuego("¡La serpiente se mordió!");
                return;
            }

            _serpiente.Insert(0, nuevaCab);

           
            if (nuevaCab == _manzana)
            {
                _manzanas++;
                _puntaje += 10 * _nivel;
                GenerarManzana();

                
                if (_manzanas % 5 == 0)
                {
                    _nivel++;
                    timerJuego.Interval = Math.Max(60, timerJuego.Interval - 20);
                    lblNivel.Text = $"Nivel: {_nivel}  |  ↑↓←→ para moverse";
                }
            }
            else
            {
                _serpiente.RemoveAt(_serpiente.Count - 1);
            }

            ActualizarUI();
            this.Invalidate(new Rectangle(0, PANEL_TOP, AreaW, AreaH));
        }

       
        private void FormSerpiente_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    if (_direccion.Y != 1)  
                        _proxDireccion = new Point(0, -1);
                    break;
                case Keys.Down:
                case Keys.S:
                    if (_direccion.Y != -1)
                        _proxDireccion = new Point(0, 1);
                    break;
                case Keys.Left:
                case Keys.A:
                    if (_direccion.X != 1)
                        _proxDireccion = new Point(-1, 0);
                    break;
                case Keys.Right:
                case Keys.D:
                    if (_direccion.X != -1)
                        _proxDireccion = new Point(1, 0);
                    break;
                case Keys.Escape:
                    TerminarJuego("El jugador decidió salir.");
                    break;
            }
        }

       
        private void FormSerpiente_Paint(object sender, PaintEventArgs e)
        {
            if (!_iniciado) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

           
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 20, 20)),
                0, PANEL_TOP, AreaW, AreaH);

         
            using (Pen grid = new Pen(Color.FromArgb(30, 30, 30), 0.5f))
            {
                for (int x = 0; x <= COLS; x++)
                    g.DrawLine(grid, x * CELDA, PANEL_TOP, x * CELDA, PANEL_TOP + AreaH);
                for (int y = 0; y <= FILAS; y++)
                    g.DrawLine(grid, 0, PANEL_TOP + y * CELDA, AreaW, PANEL_TOP + y * CELDA);
            }

            
            using (SolidBrush br = new SolidBrush(Color.FromArgb(220, 50, 50)))
            {
                g.FillEllipse(br,
                    _manzana.X * CELDA + 2,
                    PANEL_TOP + _manzana.Y * CELDA + 2,
                    CELDA - 4, CELDA - 4);
            }

            for (int i = 0; i < _serpiente.Count; i++)
            {
                Point seg = _serpiente[i];
                Color c = i == 0
                    ? Color.FromArgb(100, 220, 100)   
                    : Color.FromArgb(50, 170, 50);    

                using (SolidBrush br = new SolidBrush(c))
                {
                    g.FillRectangle(br,
                        seg.X * CELDA + 1,
                        PANEL_TOP + seg.Y * CELDA + 1,
                        CELDA - 2, CELDA - 2);
                }
            }
        }

        private void ActualizarUI()
        {
            lblPuntaje.Text = $"Puntaje: {_puntaje}";
        }

       
        private void TerminarJuego(string motivo)
        {
            if (!_juegoActivo) return;
            _juegoActivo = false;
            timerJuego.Stop();

            try { DatabaseManager.GuardarPuntaje(SessionManager.JugadorId, JUEGO_KEY, _puntaje); }
            catch { }
            HistorialManager.RegistrarPartida(SessionManager.NombreJugador, JUEGO_KEY, _puntaje);

            int rec = 0;
            try { rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY); }
            catch { rec = _puntaje; }
            lblRecord.Text = $"🏆 Récord: {rec} pts";

            var res = MessageBox.Show(
                $"{motivo}\n\n" +
                $"Jugador : {SessionManager.NombreJugador}\n" +
                $"Puntaje : {_puntaje} pts\n" +
                $"Nivel alcanzado : {_nivel}\n" +
                $"Manzanas comidas: {_manzanas}\n" +
                $" Récord: {rec} pts\n\n" +
                "¿Deseas jugar de nuevo?",
                "Juego terminado", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
                IniciarJuego();
            else
                this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerJuego.Stop();
            base.OnFormClosing(e);
        }
    }
}