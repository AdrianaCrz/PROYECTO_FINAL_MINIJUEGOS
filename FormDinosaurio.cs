using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
   
    public class FormDinosaurio : Form
    {
       
        private const int ANCHO = 700;
        private const int ALTO_CANVAS = 300;
        private const int PANEL_TOP = 80;
        private const int SUELO_Y = 220;   
        private const int DINO_X = 80;    
        private const int DINO_W = 40;
        private const int DINO_H = 50;
        private const int OBSTACULO_W = 25;

      
        private Panel panelInfo;
        private Label lblTitulo, lblNombre, lblPuntaje, lblRecord, lblVelocidad;
        private Timer timerJuego;

      
        private float _dinoY = SUELO_Y - DINO_H;
        private float _velY = 0f;
        private bool _enSuelo = true;

        
        private class Obstaculo
        {
            public float X;
            public int Alto;          
            public int Y => SUELO_Y - Alto;
        }
        private List<Obstaculo> _obstaculos = new List<Obstaculo>();
        private int _framesSiguienteObs = 60;
        private int _frameContador = 0;

       
        private int _puntaje = 0;
        private float _velocidad = 5f;
        private bool _juegoActivo = false;
        private bool _iniciado = false;
        private const string JUEGO_KEY = "Dinosaurio";
        
        private const float GRAVEDAD = 1.1f;
        private const float FUERZA_SALTO = -16f;

        public FormDinosaurio()
        {
            InitializeComponent();
            IniciarJuego();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
        }

        private void InitializeComponent()
        {
            this.Text = " *.*.*Dinosaurio*.*.*";
            this.ClientSize = new Size(ANCHO, ALTO_CANVAS + PANEL_TOP);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.KeyDown += FormDino_KeyDown;
            this.KeyPreview = true;

            
            panelInfo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(ANCHO, PANEL_TOP),
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = " *.*.*Dinosaurio*.*.*",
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
                Location = new Point(300, 8),
                AutoSize = true
            };
            lblRecord = new Label
            {
                Text = "🏆 Récord: --",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(300, 38),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 100, 0)
            };
            lblVelocidad = new Label
            {
                Text = "ESPACIO / o fleca hacia arriba para saltar",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(10, 62),
                AutoSize = true,
                ForeColor = Color.DarkGreen
            };

            panelInfo.Controls.AddRange(new Control[]
            { lblTitulo, lblNombre, lblPuntaje, lblRecord, lblVelocidad });

            
            timerJuego = new Timer { Interval = 16 }; 
            timerJuego.Tick += TimerJuego_Tick;

            this.Controls.Add(panelInfo);
            this.Paint += FormDino_Paint;
        }

        private void IniciarJuego()
        {
            _dinoY = SUELO_Y - DINO_H;
            _velY = 0f;
            _enSuelo = true;
            _obstaculos.Clear();
            _puntaje = 0;
            _velocidad = 5f;
            _framesSiguienteObs = 80;
            _frameContador = 0;
            _juegoActivo = true;
            _iniciado = true;

            lblPuntaje.Text = "Puntaje: 0";
            lblVelocidad.Text = "ESPACIO / ↑ para saltar  |  ESC para salir";

            try
            {
                int rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY);
                lblRecord.Text = $" Récord: {rec} pts";
            }
            catch { lblRecord.Text = " Récord: --"; }

            timerJuego.Start();
        }

    
        private void TimerJuego_Tick(object sender, EventArgs e)
        {
            if (!_juegoActivo) return;

            _frameContador++;

           
            _velY += GRAVEDAD;
            _dinoY += _velY;

            if (_dinoY >= SUELO_Y - DINO_H)
            {
                _dinoY = SUELO_Y - DINO_H;
                _velY = 0f;
                _enSuelo = true;
            }

    
            if (_frameContador >= _framesSiguienteObs)
            {
                _frameContador = 0;
                var rnd = new Random();
                _obstaculos.Add(new Obstaculo
                {
                    X = ANCHO + 10,
                    Alto = rnd.Next(30, 65)
                });
               
                int minInt = Math.Max(40, 80 - (int)(_velocidad * 4));
                _framesSiguienteObs = rnd.Next(minInt, minInt + 50);
            }

           
            for (int i = _obstaculos.Count - 1; i >= 0; i--)
            {
                _obstaculos[i].X -= _velocidad;

               
                if (_obstaculos[i].X + OBSTACULO_W < 0)
                {
                    _obstaculos.RemoveAt(i);
                    _puntaje += 10;
                    lblPuntaje.Text = $"Puntaje: {_puntaje}";
                    continue;
                }

                
                Rectangle rectDino = new Rectangle(
                    DINO_X + 4, (int)_dinoY + 4,
                    DINO_W - 8, DINO_H - 4);

                Rectangle rectObs = new Rectangle(
                    (int)_obstaculos[i].X,
                    _obstaculos[i].Y,
                    OBSTACULO_W, _obstaculos[i].Alto);

                if (rectDino.IntersectsWith(rectObs))
                {
                    TerminarJuego();
                    return;
                }
            }

          
            _velocidad = 5f + (_puntaje / 200f);
            if (_velocidad > 18f) _velocidad = 18f;

            lblVelocidad.Text = $"Velocidad: {_velocidad:0.0}  |  ESPACIO / ↑ para saltar";

            this.Invalidate(new Rectangle(0, PANEL_TOP, ANCHO, ALTO_CANVAS));
        }

     
        private void FormDino_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                && _enSuelo && _juegoActivo)
            {
                _velY = FUERZA_SALTO;
                _enSuelo = false;
            }

            if (e.KeyCode == Keys.Escape)
                TerminarJuego();
        }

        
        private void FormDino_Paint(object sender, PaintEventArgs e)
        {
            if (!_iniciado) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int offY = PANEL_TOP;

           
            g.FillRectangle(new SolidBrush(Color.FromArgb(240, 248, 255)),
                0, offY, ANCHO, ALTO_CANVAS);

           
            using (SolidBrush br = new SolidBrush(Color.FromArgb(210, 230, 250)))
            {
                g.FillEllipse(br, 100, offY + 30, 80, 30);
                g.FillEllipse(br, 350, offY + 20, 100, 35);
                g.FillEllipse(br, 550, offY + 40, 70, 25);
            }

           
            using (SolidBrush br = new SolidBrush(Color.FromArgb(180, 180, 180)))
                g.FillRectangle(br, 0, offY + SUELO_Y, ANCHO, 3);

            
            using (SolidBrush br = new SolidBrush(Color.FromArgb(80, 160, 80)))
            {
               
                g.FillRectangle(br, DINO_X, offY + (int)_dinoY + 10, DINO_W, DINO_H - 10);
              
                g.FillRectangle(br, DINO_X + 10, offY + (int)_dinoY, DINO_W, 22);
               
                g.FillRectangle(br, DINO_X - 12, offY + (int)_dinoY + 20, 14, 10);
            }
         
            using (SolidBrush br = new SolidBrush(Color.White))
                g.FillEllipse(br, DINO_X + 28, offY + (int)_dinoY + 4, 10, 10);
            using (SolidBrush br = new SolidBrush(Color.Black))
                g.FillEllipse(br, DINO_X + 30, offY + (int)_dinoY + 6, 6, 6);

            
            bool pataDer = (_frameContador / 6) % 2 == 0;
            using (SolidBrush br = new SolidBrush(Color.FromArgb(60, 130, 60)))
            {
                if (_enSuelo)
                {
                    g.FillRectangle(br, DINO_X + 5, offY + (int)_dinoY + DINO_H - 10,
                        10, pataDer ? 12 : 8);
                    g.FillRectangle(br, DINO_X + 22, offY + (int)_dinoY + DINO_H - 10,
                        10, pataDer ? 8 : 12);
                }
                else
                {
                   
                    g.FillRectangle(br, DINO_X + 5, offY + (int)_dinoY + DINO_H - 10, 10, 10);
                    g.FillRectangle(br, DINO_X + 22, offY + (int)_dinoY + DINO_H - 10, 10, 10);
                }
            }

            
            foreach (var obs in _obstaculos)
            {
                using (SolidBrush br = new SolidBrush(Color.FromArgb(34, 139, 34)))
                {
                  
                    g.FillRectangle(br,
                        (int)obs.X, offY + obs.Y,
                        OBSTACULO_W, obs.Alto);

                    
                    int armY = offY + obs.Y + obs.Alto / 3;
                    g.FillRectangle(br, (int)obs.X - 10, armY, 10, 8);
                    g.FillRectangle(br, (int)obs.X - 10, armY - 15, 8, 16);
                    g.FillRectangle(br, (int)obs.X + OBSTACULO_W, armY + 5, 10, 8);
                    g.FillRectangle(br, (int)obs.X + OBSTACULO_W + 2, armY - 10, 8, 16);
                }
            }
        }

    
        private void TerminarJuego()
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
                $"¡Juego terminado!\n\n" +
                $"Jugador : {SessionManager.NombreJugador}\n" +
                $"Puntaje : {_puntaje} pts\n" +
                $"🏆 Récord: {rec} pts\n\n" +
                "¿Deseas jugar de nuevo?",
                "Fin del juego", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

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