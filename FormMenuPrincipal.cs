using System;
using System.Drawing;
using System.Windows.Forms;
using MiniJuegos.Database;
using MiniJuegos.Utils;

namespace MiniJuegos.Forms
{
 
    public class FormMenuPrincipal : Form
    {
        
        private Label lblTitulo, lblNombre, lblSeleccionar, lblRecord;
        private TextBox txtNombre;
        private ComboBox cmbJuegos;
        private Button btnIniciar, btnHistorial;
        private Panel panelTop;
     

      
        private readonly string[] JuegoNombres =
        {
            "AtraparBoton",
            "Sudoku",
            "Serpiente",
            "Dinosaurio",
            "Tetris"
        };

     
        private readonly string[] JuegoDisplay =
        {
            "*  Atrapar el Botón",
            "*  Sudoku",
            "*  Serpiente",
            "*  Dinosaurio",
            "*  Tetris"
        };

        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

       
        private void InitializeComponent()
        {
            this.Text = "*>**>* MiniJuegos - Menú Principal*>*>*";
            this.Size = new Size(520, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);

           
            panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.FromArgb(253, 240, 213)
            };

            lblTitulo = new Label
            {
                Text = "*.*.* MINI JUEGOS*.*.*",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            panelTop.Controls.Add(lblTitulo);

            
            lblNombre = new Label
            {
                Text = "Ingresa tu nombre:",
                Location = new Point(60, 130),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            txtNombre = new TextBox
            {
                Location = new Point(60, 158),
                Width = 390,
                Height = 30,
                Font = new Font("Segoe UI", 11f),
                MaxLength = 50
            };
            txtNombre.TextChanged += TxtNombre_TextChanged;

           
            lblSeleccionar = new Label
            {
                Text = "Selecciona un minijuego:",
                Location = new Point(60, 210),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            cmbJuegos = new ComboBox
            {
                Location = new Point(60, 238),
                Width = 390,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11f)
            };
            cmbJuegos.Items.AddRange(JuegoDisplay);
            cmbJuegos.SelectedIndex = 0;
            cmbJuegos.SelectedIndexChanged += CmbJuegos_SelectedIndexChanged;

            
            lblRecord = new Label
            {
                Text = " Tu récord: ---",
                Location = new Point(60, 285),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(150, 100, 0)
            };

          
            btnIniciar = new Button
            {
                Text = "--> INICIAR JUEGO",
                Location = new Point(60, 340),
                Width = 390,
                Height = 50,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.Click += BtnIniciar_Click;

            btnHistorial = new Button
            {
                Text = "  Ver Historial",
                Location = new Point(60, 405),
                Width = 390,
                Height = 40,
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.FromArgb(253, 240, 213),
                ForeColor = Color.FromArgb(30, 30, 30),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnHistorial.FlatAppearance.BorderColor = Color.FromArgb(200, 180, 140);
            btnHistorial.Click += BtnHistorial_Click;

          
            var lblCreditos = new Label
            {
                Text = "Krystel · Kristel · Fatima · Rocio · Adriana",
                Location = new Point(60, 460),
                AutoSize = true,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray
            };

            
            this.Controls.Add(panelTop);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblSeleccionar);
            this.Controls.Add(cmbJuegos);
            this.Controls.Add(lblRecord);
            this.Controls.Add(btnIniciar);
            this.Controls.Add(btnHistorial);
            this.Controls.Add(lblCreditos);
        }

    

        private void TxtNombre_TextChanged(object sender, EventArgs e)
        {
            ActualizarRecord();
        }

        private void CmbJuegos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarRecord();
        }

        private void ActualizarRecord()
        {
            string nombre = txtNombre.Text.Trim();
            if (nombre.Length < 2) { lblRecord.Text = " Tu récord: ---"; return; }

            try
            {
                int jid = DatabaseManager.ObtenerOCrearJugador(nombre);
                string key = JuegoNombres[cmbJuegos.SelectedIndex];
                int rec = DatabaseManager.ObtenerRecord(jid, key);
                int glob = DatabaseManager.ObtenerRecordGlobal(key);
                lblRecord.Text = $" Tu récord: {rec} pts    |     Récord global: {glob} pts";
            }
            catch
            {
                lblRecord.Text = " Récord: (sin conexión a MySQL)";
            }
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (nombre.Length < 2)
            {
                MessageBox.Show("Por favor ingresa tu nombre (mínimo 2 caracteres).",
                    "Nombre requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }


            try
            {
                SessionManager.JugadorId = DatabaseManager.ObtenerOCrearJugador(nombre);
            }
            catch
            {
                SessionManager.JugadorId = 0;
            }


            SessionManager.NombreJugador = nombre;
            SessionManager.ReiniciarPuntaje();

            int idx = cmbJuegos.SelectedIndex;
            Form juego = null;

            switch (idx)
            {
                case 0: juego = new MiniJuegos.Forms.FormAtraparBoton(); break;
                case 1: juego = new MiniJuegos.Forms.FormSudoku(); break;
                case 2: juego = new MiniJuegos.Forms.FormSerpiente(); break;
                case 3: juego = new MiniJuegos.Forms.FormDinosaurio(); break;
                case 4: juego = new MiniJuegos.Forms.FormTetris(); break;
            }

            // LÍNEA DE PRUEBA
            MessageBox.Show("idx = " + idx + " | juego = " + (juego == null ? "NULL" : "OK"));

            if (juego != null)
            {
                juego.FormClosed += (s, args) => ActualizarRecord();
                juego.Show();
            }
        }

        private void BtnHistorial_Click(object sender, EventArgs e)
        {
            string historial = HistorialManager.LeerHistorial();
            var fh = new Form
            {
                Text = "📋 Historial de Partidas",
                Size = new Size(700, 450),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White
            };
            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9f),
                Text = historial,
                BackColor = Color.FromArgb(250, 250, 250)
            };
            fh.Controls.Add(txt);
            fh.ShowDialog(this);
        }
    }
}
