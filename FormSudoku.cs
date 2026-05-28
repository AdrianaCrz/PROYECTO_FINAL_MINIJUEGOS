using System;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
   
    public class FormSudoku : Form
    {
        
        private TextBox[,] _celdas = new TextBox[9, 9];
        private Label lblTitulo, lblPuntaje, lblRecord, lblNombre, lblInstrucciones;
        private Button btnVerificar, btnNuevo, btnSalir;
        private Panel panelInfo, panelTablero;

      
        private int[,] _solucion = new int[9, 9];
        private int[,] _tablero = new int[9, 9];  
        private int _puntaje = 0;
        private bool _juegoActivo = true;
        private const string JUEGO_KEY = "Sudoku";
        private Random _rnd = new Random();

       
        private static readonly int[][,] PuzzlesBases = new int[][,]
        {
            new int[9,9] {
                {5,3,0, 0,7,0, 0,0,0},
                {6,0,0, 1,9,5, 0,0,0},
                {0,9,8, 0,0,0, 0,6,0},
                {8,0,0, 0,6,0, 0,0,3},
                {4,0,0, 8,0,3, 0,0,1},
                {7,0,0, 0,2,0, 0,0,6},
                {0,6,0, 0,0,0, 2,8,0},
                {0,0,0, 4,1,9, 0,0,5},
                {0,0,0, 0,8,0, 0,7,9}
            },
            new int[9,9] {
                {0,0,0, 2,6,0, 7,0,1},
                {6,8,0, 0,7,0, 0,9,0},
                {1,9,0, 0,0,4, 5,0,0},
                {8,2,0, 1,0,0, 0,4,0},
                {0,0,4, 6,0,2, 9,0,0},
                {0,5,0, 0,0,3, 0,2,8},
                {0,0,9, 3,0,0, 0,7,4},
                {0,4,0, 0,5,0, 0,3,6},
                {7,0,3, 0,1,8, 0,0,0}
            },
            new int[9,9] {
                {0,0,0, 0,0,0, 0,0,0},
                {0,0,0, 0,0,3, 0,8,5},
                {0,0,1, 0,2,0, 0,0,0},
                {0,0,0, 5,0,7, 0,0,0},
                {0,0,4, 0,0,0, 1,0,0},
                {0,9,0, 0,0,0, 0,0,0},
                {5,0,0, 0,0,0, 0,7,3},
                {0,0,2, 0,1,0, 0,0,0},
                {0,0,0, 0,4,0, 0,0,9}
            }
        };

        private static readonly int[][,] SolucionesBases = new int[][,]
        {
            new int[9,9] {
                {5,3,4, 6,7,8, 9,1,2},
                {6,7,2, 1,9,5, 3,4,8},
                {1,9,8, 3,4,2, 5,6,7},
                {8,5,9, 7,6,1, 4,2,3},
                {4,2,6, 8,5,3, 7,9,1},
                {7,1,3, 9,2,4, 8,5,6},
                {9,6,1, 5,3,7, 2,8,4},
                {2,8,7, 4,1,9, 6,3,5},
                {3,4,5, 2,8,6, 1,7,9}
            },
            new int[9,9] {
                {4,3,5, 2,6,9, 7,8,1},
                {6,8,2, 5,7,1, 4,9,3},
                {1,9,7, 8,3,4, 5,6,2},
                {8,2,6, 1,9,5, 3,4,7},
                {3,7,4, 6,8,2, 9,1,5},
                {9,5,1, 7,4,3, 6,2,8},
                {5,1,9, 3,2,6, 8,7,4},
                {2,4,8, 9,5,7, 1,3,6},
                {7,6,3, 4,1,8, 2,5,9}
            },
            new int[9,9] {
                {9,8,7, 6,5,4, 3,2,1},
                {2,4,6, 1,7,3, 9,8,5},
                {3,5,1, 9,2,8, 7,4,6},
                {1,2,8, 5,3,7, 6,9,4},
                {6,3,4, 8,9,9, 1,5,2},  
                {7,9,5, 2,6,1, 8,3,0},  
                {5,1,9, 3,8,2, 4,7,3},
                {4,7,2, 6,1,5, 0,0,8},
                {8,6,3, 7,4,0, 5,1,9}
            }
        };

        public FormSudoku()
        {
            InitializeComponent();
            GenerarNuevoPuzzle();
        }

        private void InitializeComponent()
        {
            this.Text = "*.*.* Sudoku*.*.*";
            this.Size = new Size(620, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            panelInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = "*.*.* SUDOKU *.*.*",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location = new Point(15, 8),
                AutoSize = true
            };
            lblNombre = new Label
            {
                Text = $"Jugador: {SessionManager.NombreJugador}",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(15, 38),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            lblPuntaje = new Label
            {
                Text = "Puntaje: 0",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location = new Point(320, 10),
                AutoSize = true
            };
            lblRecord = new Label
            {
                Text = " Récord: --",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(320, 40),
                AutoSize = true,
                ForeColor = Color.FromArgb(150, 100, 0)
            };
            lblInstrucciones = new Label
            {
                Text = "Completa el tablero y presiona VERIFICAR",
                Font = new Font("Segoe UI", 9f),
                Location = new Point(15, 65),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            panelInfo.Controls.AddRange(new Control[]
            { lblTitulo, lblNombre, lblPuntaje, lblRecord, lblInstrucciones });

            
            panelTablero = new Panel
            {
                Location = new Point(30, 110),
                Size = new Size(549, 459),
                BackColor = Color.FromArgb(30, 30, 30)
            };

            CrearCeldas();

           
            btnVerificar = new Button
            {
                Text = " VERIFICAR",
                Location = new Point(30, 585),
                Width = 170,
                Height = 40,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnVerificar.FlatAppearance.BorderSize = 0;
            btnVerificar.Click += BtnVerificar_Click;

            btnNuevo = new Button
            {
                Text = " NUEVO JUEGO",
                Location = new Point(215, 585),
                Width = 170,
                Height = 40,
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.FromArgb(253, 240, 213),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(200, 180, 140);
            btnNuevo.Click += (s, e) => GenerarNuevoPuzzle();

            btnSalir = new Button
            {
                Text = " SALIR",
                Location = new Point(400, 585),
                Width = 170,
                Height = 40,
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.FromArgb(240, 240, 240),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSalir.Click += (s, e) => this.Close();

            this.Controls.Add(panelInfo);
            this.Controls.Add(panelTablero);
            this.Controls.Add(btnVerificar);
            this.Controls.Add(btnNuevo);
            this.Controls.Add(btnSalir);
        }

       
        private void CrearCeldas()
        {
            int tamCelda = 59;
            int borde = 1;

            for (int f = 0; f < 9; f++)
            {
                for (int c = 0; c < 9; c++)
                {
                   
                    int extraX = (c / 3) * 2;
                    int extraY = (f / 3) * 2;

                    var tb = new TextBox
                    {
                        Width = tamCelda,
                        Height = tamCelda,
                        Location = new Point(borde + c * tamCelda + extraX,
                                              borde + f * tamCelda + extraY),
                        TextAlign = HorizontalAlignment.Center,
                        Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                        MaxLength = 1,
                        BackColor = Color.White,
                        ForeColor = Color.Black,
                        BorderStyle = BorderStyle.FixedSingle,
                        Multiline = false
                    };

                    int fila = f, col = c;
                    tb.KeyPress += (s, e) =>
                    {
                 
                        if (!char.IsDigit(e.KeyChar) || e.KeyChar == '0')
                            e.Handled = true;
                    };

                    _celdas[f, c] = tb;
                    panelTablero.Controls.Add(tb);
                }
            }
        }

        
        private void GenerarNuevoPuzzle()
        {
            _puntaje = 0;
            _juegoActivo = true;
            lblPuntaje.Text = "Puntaje: 0";

            int idx = _rnd.Next(0, 2); 
            _tablero = (int[,])PuzzlesBases[idx].Clone();
            _solucion = (int[,])SolucionesBases[idx].Clone();

            
            try
            {
                int rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY);
                lblRecord.Text = $" Récord: {rec} pts";
            }
            catch { lblRecord.Text = " Récord: --"; }

            for (int f = 0; f < 9; f++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var tb = _celdas[f, c];
                    if (_tablero[f, c] != 0)
                    {
                        tb.Text = _tablero[f, c].ToString();
                        tb.ReadOnly = true;
                        tb.BackColor = Color.FromArgb(245, 235, 200);
                        tb.ForeColor = Color.FromArgb(30, 30, 30);
                    }
                    else
                    {
                        tb.Text = "";
                        tb.ReadOnly = false;
                        tb.BackColor = Color.White;
                        tb.ForeColor = Color.FromArgb(40, 100, 200);
                    }
                }
            }
        }

     
        private void BtnVerificar_Click(object sender, EventArgs e)
        {
            if (!_juegoActivo) return;

            int correctas = 0, incorrectas = 0, vacias = 0;

            for (int f = 0; f < 9; f++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (_celdas[f, c].ReadOnly) continue; 

                    string val = _celdas[f, c].Text.Trim();
                    if (val == "")
                    {
                        vacias++;
                        _celdas[f, c].BackColor = Color.LightYellow;
                    }
                    else if (int.TryParse(val, out int num) && num == _solucion[f, c])
                    {
                        correctas++;
                        _celdas[f, c].BackColor = Color.FromArgb(200, 240, 200); 
                    }
                    else
                    {
                        incorrectas++;
                        _celdas[f, c].BackColor = Color.FromArgb(255, 200, 200); 
                    }
                }
            }

            _puntaje = correctas * 10 - incorrectas * 5;
            if (_puntaje < 0) _puntaje = 0;
            lblPuntaje.Text = $"Puntaje: {_puntaje}";

         
            if (vacias == 0 && incorrectas == 0)
            {
                _juegoActivo = false;
                _puntaje = 500 + correctas * 10; 
                lblPuntaje.Text = $"Puntaje: {_puntaje}";

                try { DatabaseManager.GuardarPuntaje(SessionManager.JugadorId, JUEGO_KEY, _puntaje); }
                catch { }
                HistorialManager.RegistrarPartida(SessionManager.NombreJugador, JUEGO_KEY, _puntaje);

                int rec = 0;
                try { rec = DatabaseManager.ObtenerRecord(SessionManager.JugadorId, JUEGO_KEY); }
                catch { rec = _puntaje; }
                lblRecord.Text = $" Récord: {rec} pts";

                var res = MessageBox.Show(
                    $"¡¡SUDOKU COMPLETADO!!\n\nPuntaje: {_puntaje} pts\n Récord: {rec} pts\n\n¿Jugar de nuevo?",
                    "¡Felicitaciones!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (res == DialogResult.Yes) GenerarNuevoPuzzle();
                else this.Close();
            }
            else
            {
                MessageBox.Show(
                    $"Progreso:\n Correctas: {correctas}\n Incorrectas: {incorrectas}\n Vacías: {vacias}\n\nPuntaje parcial: {_puntaje} pts",
                    "Verificando...", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
