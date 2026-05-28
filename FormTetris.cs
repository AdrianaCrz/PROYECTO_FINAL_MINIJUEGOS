using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
  
    public class FormTetris : Form
    {
      
        private const int COLS = 10;
        private const int FILAS = 20;
        private const int CELDA = 28;
        private const int PANEL_TOP = 80;
        private const int PANEL_LADO = 160; 

      
        private Panel panelInfo;
        private Label lblTitulo, lblNombre, lblPuntaje, lblRecord,
                       lblLineas, lblNivel, lblSiguiente;
        private Timer timerCaida;

      
        private int[,] _tablero = new int[FILAS, COLS];

       
        private int[,] _piezaActual;
        private int[,] _piezaSiguiente;
        private int _piezaColor;
        private int _siguienteColor;
        private int _piezaX, _piezaY;

       
        private int _puntaje = 0;
        private int _lineas = 0;
        private int _nivel = 1;
        private bool _juegoActivo = false;
        private bool _iniciado = false;
        private const string JUEGO_KEY = "Tetris";
        private Random _rnd = new Random();

        private static readonly int[][,] PIEZAS = new int[][,]
        {
            // I
            new int[,] { {1,1,1,1} },
            // O
            new int[,] { {1,1}, {1,1} },
            // T
            new int[,] { {0,1,0}, {1,1,1} },
            // S
            new int[,] { {0,1,1}, {1,1,0} },
            // Z
            new int[,] { {1,1,0}, {0,1,1} },
            // J
            new int[,] { {1,0,0}, {1,1,1} },
            // L
            new int[,] { {0,0,1}, {1,1,1} }
        };

        private static readonly Color[] COLORES = new Color[]
        {
            Color.Empty,                         
            Color.FromArgb(0,  220, 220),         
            Color.FromArgb(255,220,  0),          
            Color.FromArgb(180,  0, 200),         
            Color.FromArgb(  0, 200,  0),       
            Color.FromArgb(220,  0,  0),          
            Color.FromArgb(  0,  0, 220),         
            Color.FromArgb(255,160,  0)           
        };

        public FormTetris()
        {
            InitializeComponent();
            IniciarJuego();
        }

        private void InitializeComponent()
        {
            this.Text = "*.*.*. Tetris*.*.*.";
            this.ClientSize = new Size(COLS * CELDA + PANEL_LADO, FILAS * CELDA + PANEL_TOP);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(20, 20, 30);
            this.KeyDown += FormTetris_KeyDown;
            this.KeyPreview = true;

            
            panelInfo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(COLS * CELDA + PANEL_LADO, PANEL_TOP),
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = " *.*.*TETRIS*.*.*",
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
                Location = new Point(230, 8),
                AutoSize = true
            };
            lblRecord = new Label
            {
                Text = " Récord: --",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(230, 38),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 100, 0)
            };
            lblLineas = new Label
            {
                Text = "Líneas: 0",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(430, 8),
                AutoSize = true
            };
            lblNivel = new Label
            {
                Text = "Nivel: 1",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(430, 30),
                AutoSize = true
            };
            lblSiguiente = new Label
            {
                Text = "← → mover  ↑ rotar\n↓ bajar  ESC salir",
                Font = new Font("Segoe UI", 8f),
                Location = new Point(10, 62),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            panelInfo.Controls.AddRange(new Control[]
            { lblTitulo, lblNombre, lblPuntaje, lblRecord,
              lblLineas, lblNivel, lblSiguiente });

          
            timerCaida = new Timer { Interval = 600 };
            timerCaida.Tick += TimerCaida_Tick;

            this.Controls.Add(panelInfo);
            this.Paint += FormTetris_Paint;
        }

        
        private void IniciarJuego()
        {
            _tablero = new int[FILAS, COLS];
            _puntaje = 0;
            _lineas = 0;
            _nivel = 1;
            _juegoActivo = true;
            _iniciado = true;
            timerCaida.Interval = 600;

            _piezaSiguiente = NuevaPieza(out _siguienteColor);
            SpawnPieza();

            ActualizarUI();

            try
            {
                int rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY);
                lblRecord.Text = $"🏆 Récord: {rec} pts";
            }
            catch { lblRecord.Text = "🏆 Récord: --"; }

            timerCaida.Start();
        }

        
        private int[,] NuevaPieza(out int color)
        {
            int idx = _rnd.Next(PIEZAS.Length);
            color = idx + 1;
            return (int[,])PIEZAS[idx].Clone();
        }

        
        private void SpawnPieza()
        {
            _piezaActual = _piezaSiguiente;
            _piezaColor = _siguienteColor;
            _piezaSiguiente = NuevaPieza(out _siguienteColor);

            _piezaX = COLS / 2 - _piezaActual.GetLength(1) / 2;
            _piezaY = 0;

            
            if (Colisiona(_piezaActual, _piezaX, _piezaY))
                TerminarJuego();
        }

      
        private void TimerCaida_Tick(object sender, EventArgs e)
        {
            if (!_juegoActivo) return;
            MoverAbajo();
        }

        
        private void MoverAbajo()
        {
            if (!Colisiona(_piezaActual, _piezaX, _piezaY + 1))
            {
                _piezaY++;
            }
            else
            {
                FijarPieza();
                int eliminadas = EliminarLineas();
                ActualizarPuntaje(eliminadas);
                SpawnPieza();
            }
            this.Invalidate();
        }

       
        private void FijarPieza()
        {
            int filasPieza = _piezaActual.GetLength(0);
            int colsPieza = _piezaActual.GetLength(1);

            for (int f = 0; f < filasPieza; f++)
                for (int c = 0; c < colsPieza; c++)
                    if (_piezaActual[f, c] != 0)
                        _tablero[_piezaY + f, _piezaX + c] = _piezaColor;
        }

        
        private int EliminarLineas()
        {
            int count = 0;
            for (int f = FILAS - 1; f >= 0; f--)
            {
                bool completa = true;
                for (int c = 0; c < COLS; c++)
                    if (_tablero[f, c] == 0) { completa = false; break; }

                if (completa)
                {
                    count++;
                    
                    for (int ff = f; ff > 0; ff--)
                        for (int c = 0; c < COLS; c++)
                            _tablero[ff, c] = _tablero[ff - 1, c];
                    for (int c = 0; c < COLS; c++)
                        _tablero[0, c] = 0;
                    f++;
                }
            }
            return count;
        }

       
        private void ActualizarPuntaje(int lineas)
        {
            int[] bonus = { 0, 100, 300, 500, 800 };
            _puntaje += bonus[Math.Min(lineas, 4)] * _nivel;
            _lineas += lineas;
            _nivel = 1 + _lineas / 5;

            timerCaida.Interval = Math.Max(80, 600 - (_nivel - 1) * 50);
            ActualizarUI();
        }

        private void ActualizarUI()
        {
            lblPuntaje.Text = $"Puntaje: {_puntaje}";
            lblLineas.Text = $"Líneas: {_lineas}";
            lblNivel.Text = $"Nivel: {_nivel}";
        }

        
        private bool Colisiona(int[,] pieza, int px, int py)
        {
            int fr = pieza.GetLength(0);
            int fc = pieza.GetLength(1);
            for (int f = 0; f < fr; f++)
                for (int c = 0; c < fc; c++)
                    if (pieza[f, c] != 0)
                    {
                        int ny = py + f;
                        int nx = px + c;
                        if (ny >= FILAS || nx < 0 || nx >= COLS) return true;
                        if (ny >= 0 && _tablero[ny, nx] != 0) return true;
                    }
            return false;
        }

      
        private int[,] Rotar(int[,] pieza)
        {
            int fr = pieza.GetLength(0);
            int fc = pieza.GetLength(1);
            var rot = new int[fc, fr];
            for (int f = 0; f < fr; f++)
                for (int c = 0; c < fc; c++)
                    rot[c, fr - 1 - f] = pieza[f, c];
            return rot;
        }

      
        private void FormTetris_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_juegoActivo) return;

            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.A:
                    if (!Colisiona(_piezaActual, _piezaX - 1, _piezaY))
                    { _piezaX--; this.Invalidate(); }
                    break;

                case Keys.Right:
                case Keys.D:
                    if (!Colisiona(_piezaActual, _piezaX + 1, _piezaY))
                    { _piezaX++; this.Invalidate(); }
                    break;

                case Keys.Down:
                case Keys.S:
                    MoverAbajo();
                    break;

                case Keys.Up:
                case Keys.W:
                    var rot = Rotar(_piezaActual);
                    if (!Colisiona(rot, _piezaX, _piezaY))
                    { _piezaActual = rot; this.Invalidate(); }
                    break;

                case Keys.Space:
                    
                    while (!Colisiona(_piezaActual, _piezaX, _piezaY + 1))
                        _piezaY++;
                    MoverAbajo();
                    break;

                case Keys.Escape:
                    TerminarJuego();
                    break;
            }
        }

       
        private void FormTetris_Paint(object sender, PaintEventArgs e)
        {
            if (!_iniciado) return;

            Graphics g = e.Graphics;
            int offY = PANEL_TOP;
            int boardW = COLS * CELDA;

            
            g.FillRectangle(new SolidBrush(Color.FromArgb(15, 15, 25)),
                0, offY, boardW, FILAS * CELDA);

           
            using (Pen pen = new Pen(Color.FromArgb(35, 35, 50), 0.5f))
            {
                for (int c = 0; c <= COLS; c++)
                    g.DrawLine(pen, c * CELDA, offY, c * CELDA, offY + FILAS * CELDA);
                for (int f = 0; f <= FILAS; f++)
                    g.DrawLine(pen, 0, offY + f * CELDA, boardW, offY + f * CELDA);
            }

           
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLS; c++)
                    if (_tablero[f, c] != 0)
                        DibujarCelda(g, c, f + offY / CELDA, COLORES[_tablero[f, c]], offY - f * 0);

           
            for (int f = 0; f < FILAS; f++)
                for (int c = 0; c < COLS; c++)
                    if (_tablero[f, c] != 0)
                        DibujarCeldaXY(g, c * CELDA, offY + f * CELDA, COLORES[_tablero[f, c]]);

          
            if (_piezaActual != null)
            {
               
                int ghostY = _piezaY;
                while (!Colisiona(_piezaActual, _piezaX, ghostY + 1)) ghostY++;

                int fr = _piezaActual.GetLength(0);
                int fc = _piezaActual.GetLength(1);

                for (int f = 0; f < fr; f++)
                    for (int c = 0; c < fc; c++)
                        if (_piezaActual[f, c] != 0)
                        {
                         
                            Color gc = Color.FromArgb(40, COLORES[_piezaColor]);
                            DibujarCeldaXY(g,
                                (_piezaX + c) * CELDA,
                                offY + (ghostY + f) * CELDA,
                                gc, true);

                       
                            DibujarCeldaXY(g,
                                (_piezaX + c) * CELDA,
                                offY + (_piezaY + f) * CELDA,
                                COLORES[_piezaColor]);
                        }
            }

           
            int lx = boardW + 5;
            g.FillRectangle(new SolidBrush(Color.FromArgb(25, 25, 40)),
                lx, offY, PANEL_LADO - 5, FILAS * CELDA);

            using (SolidBrush br = new SolidBrush(Color.FromArgb(253, 240, 213)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("SIGUIENTE", new Font("Segoe UI", 9f, FontStyle.Bold),
                    br, new RectangleF(lx, offY + 10, PANEL_LADO - 5, 20), sf);
            }

            if (_piezaSiguiente != null)
            {
                int fr = _piezaSiguiente.GetLength(0);
                int fc = _piezaSiguiente.GetLength(1);
                int ox = lx + (PANEL_LADO - 5 - fc * CELDA) / 2;
                int oy = offY + 40;

                for (int f = 0; f < fr; f++)
                    for (int c = 0; c < fc; c++)
                        if (_piezaSiguiente[f, c] != 0)
                            DibujarCeldaXY(g,
                                ox + c * CELDA,
                                oy + f * CELDA,
                                COLORES[_siguienteColor]);
            }
        }

      
        private void DibujarCelda(Graphics g, int col, int fila, Color color, int offY)
        {
            
        }

        private void DibujarCeldaXY(Graphics g, int px, int py, Color color, bool ghost = false)
        {
            if (ghost)
            {
                using (SolidBrush br = new SolidBrush(Color.FromArgb(30, color)))
                    g.FillRectangle(br, px + 1, py + 1, CELDA - 2, CELDA - 2);
                return;
            }

            using (SolidBrush br = new SolidBrush(color))
                g.FillRectangle(br, px + 1, py + 1, CELDA - 2, CELDA - 2);

            
            using (Pen p = new Pen(Illuminate(color, 60), 1.5f))
            {
                g.DrawLine(p, px + 1, py + 1, px + CELDA - 2, py + 1);
                g.DrawLine(p, px + 1, py + 1, px + 1, py + CELDA - 2);
            }
            using (Pen p = new Pen(Darken(color, 60), 1.5f))
            {
                g.DrawLine(p, px + CELDA - 2, py + 1, px + CELDA - 2, py + CELDA - 2);
                g.DrawLine(p, px + 1, py + CELDA - 2, px + CELDA - 2, py + CELDA - 2);
            }
        }

        private Color Illuminate(Color c, int v) =>
            Color.FromArgb(Math.Min(255, c.R + v), Math.Min(255, c.G + v), Math.Min(255, c.B + v));

        private Color Darken(Color c, int v) =>
            Color.FromArgb(Math.Max(0, c.R - v), Math.Max(0, c.G - v), Math.Max(0, c.B - v));

       
        private void TerminarJuego()
        {
            if (!_juegoActivo) return;
            _juegoActivo = false;
            timerCaida.Stop();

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
                $"Líneas  : {_lineas}\n" +
                $"Nivel   : {_nivel}\n" +
                $" Récord: {rec} pts\n\n" +
                "¿Deseas jugar de nuevo?",
                "Fin del juego", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
                IniciarJuego();
            else
                this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerCaida.Stop();
            base.OnFormClosing(e);
        }
    }
}