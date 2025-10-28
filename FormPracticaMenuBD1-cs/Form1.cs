using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FormPracticaMenuBD1_cs
{
    public partial class Form1 : Form
    {
        string ConexionSQL = "Server=localhost;Port=3306;Database=practicarecetario1;Uid=root;Pwd=;";

        int nRecetas = 0;

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCLBUTTONDOWN && (int)m.WParam == HTCAPTION)
            {
                return; // No procesa el mensaje de arrastre de la barra de título
            }
            base.WndProc(ref m);
        }

        public Form1()
        {
            InitializeComponent();
            ObtenerRegistro();
        }

        private void ObtenerRegistro()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(ConexionSQL))
                {
                    conexion.Open();
                    string query = "SELECT id, nombre, tiempo, imagen FROM tablapracticarecetario2 ORDER BY Id DESC;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.HasRows)
                        {
                            MessageBox.Show("No se encontraron registros.");
                            return;
                        }

                        while (dr.Read())
                        {
                            string id = dr["id"].ToString();
                            string nombre = dr["nombre"].ToString();
                            string tiempo = dr["tiempo"].ToString();
                            string imagen = dr["imagen"].ToString();

                            Panel panel = CrearPanelVistaReceta(id, nombre, tiempo, imagen);
                            // Añadir al contenedor que tengas en el diseñador (pnlMenuReceta)
                            pnlMenuReceta.Controls.Add(panel);
                            nRecetas++;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de MySQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error general: " + ex.Message);
            }
        }

        private Panel CrearPanelVistaReceta(string id, string nombre, string tiempo, string imagen)
        {
            // Panel principal (local, no campo de clase)
            Panel panel = new Panel();
            panel.Name = "panel_" + id;
            panel.Tag = id; // almacena id real
            panel.Dock = DockStyle.Top;
            panel.BackColor = Color.Orange;
            panel.Width = 400;
            panel.Height = 210;
            panel.BorderStyle = BorderStyle.Fixed3D;
            panel.Padding = new Padding(6);

            // PictureBox
            PictureBox pb = new PictureBox();
            pb.Name = "pbReceta_" + id;
            pb.Dock = DockStyle.Left;
            pb.ImageLocation = imagen;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Width = 145;
            pb.Height = 165;
            pb.Cursor = Cursors.Hand;
            panel.Controls.Add(pb);

            // Contenedor para labels y botón (para ordenar mejor)
            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Right;
            rightPanel.Width = 300;
            rightPanel.Padding = new Padding(8);
            rightPanel.BackColor = Color.Transparent;
            panel.Controls.Add(rightPanel);

            // Label Tiempo (debajo del titulo)
            Label lbTiempo = new Label();
            lbTiempo.Name = "lbTiempo_" + id;
            lbTiempo.Text = $"Tiempo: {tiempo}.";
            lbTiempo.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Regular);
            lbTiempo.AutoSize = false;
            //-----------------------
            lbTiempo.Size = new Size(200, 24);
            lbTiempo.MaximumSize = new Size(200, 24);
            //-----------------------
            lbTiempo.Dock = DockStyle.Top;
            lbTiempo.TextAlign = ContentAlignment.MiddleLeft;
            lbTiempo.Cursor = Cursors.Hand;
            rightPanel.Controls.Add(lbTiempo);

            // Label Titulo (arriba)
            Label lbTitulo = new Label();
            lbTitulo.Name = "lbTituloReceta_" + id;
            lbTitulo.Text = nombre;
            lbTitulo.Font = new Font("Microsoft Sans Serif", 14, FontStyle.Bold);
            lbTitulo.AutoSize = false;
            //-----------------------
            lbTitulo.Size = new Size(250, 80);
            lbTitulo.MaximumSize = new Size(250, 80);
            //-----------------------
            lbTitulo.Dock = DockStyle.Top;
            lbTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lbTitulo.Cursor = Cursors.Hand;
            rightPanel.Controls.Add(lbTitulo);

            // Spacer (opcional)
            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Top;
            spacer.Height = 10;
            rightPanel.Controls.Add(spacer);

            // Botón Ver receta
            Button btnVer = new Button();
            btnVer.Name = "btnVerReceta_" + id;
            btnVer.Text = "Ver receta.";
            btnVer.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            btnVer.Size = new Size(140, 40);
            btnVer.BackColor = Color.Coral;
            btnVer.ForeColor = Color.DarkRed;
            btnVer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVer.Location = new Point(Math.Max(0, rightPanel.Width - btnVer.Width - 10), rightPanel.Height - btnVer.Height - 10);
            btnVer.Click += btnVerReceta_Click;
            // Añadimos el botón al final para que quede visible. Usar Dock puede reordenar.
            rightPanel.Controls.Add(btnVer);

            // Ajuste para que el botón quede en esquina inferior derecha cuando cambie tamaño
            rightPanel.Resize += (s, e) =>
            {
                btnVer.Location = new Point(Math.Max(0, rightPanel.Width - btnVer.Width - 6), Math.Max(0, rightPanel.Height - btnVer.Height - 6));
            };

            return panel;
        }

        private void btnVerReceta_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                // Obtener id desde Name o la Tag del panel padre
                string idFromName = btn.Name.Replace("btnVerReceta_", "");
                // Buscar panel padre
                Control parent = btn.Parent;
                while (parent != null && !(parent is Panel))
                {
                    parent = parent.Parent;
                }

                string idFromTag = parent?.Tag?.ToString() ?? "sin tag";
                //MessageBox.Show($"Botón pulsado: {btn.Name}\nID desde Name: {idFromName}\nID desde Tag del panel: {idFromTag}");
                MessageBox.Show("Cargando receta", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dato.valor = idFromName;
                Form2 formulario = new Form2();
                formulario.Show();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlVistaReceta_Click(object sender, EventArgs e)
        {
            /*
            try
            {
                Control ctrl = sender as Control;
                if (ctrl == null) return;

                // Si el sender es un control hijo (Label, PictureBox, Button) queremos el panel contenedor
                Panel panelSeleccionado = null;

                if (ctrl is Panel)
                {
                    panelSeleccionado = (Panel)ctrl;
                }
                else
                {
                    Control parent = ctrl.Parent;
                    while (parent != null && !(parent is Panel))
                    {
                        parent = parent.Parent;
                    }
                    panelSeleccionado = parent as Panel;
                }

                if (panelSeleccionado != null)
                {
                    string nombrePanel = panelSeleccionado.Name.ToString();
                    string id = panelSeleccionado.Tag?.ToString() ?? "sin tag";
                    MessageBox.Show($"Panel seleccionado: {nombrePanel}\nID: {id}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
        }
        // Si el diseñador usa Form1_Load, se deja vacío o con lógica adicional
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnCrearReceta_Click(object sender, EventArgs e)
        {
            dato.valor = 0.ToString();
            Form2 formulario = new Form2();
            formulario.Show();
            
        }

        private void btnRefrescarMenu_Click(object sender, EventArgs e)
        {
            try
            {
                pnlMenuReceta.SuspendLayout();

                foreach (Control control in pnlMenuReceta.Controls.OfType<Panel>().ToList())
                {
                    if (control is Panel panel)
                    {
                        LimpiarPanelReceta(panel);
                    }
                }

                pnlMenuReceta.Controls.Clear();
                nRecetas = 0;

                GC.Collect();
                GC.WaitForPendingFinalizers();

                pnlMenuReceta.ResumeLayout();
                ObtenerRegistro();

                MessageBox.Show("Menú de recetas actualizado con eficiencia zen.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al refrescar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarPanelReceta(Panel panel)
        {
            foreach (Control child in panel.Controls)
            {
                // Liberar imagen si es PictureBox
                if (child is PictureBox pb)
                {
                    pb.Image = null;
                    pb.ImageLocation = null;
                    pb.Dispose();
                }
                else if (child is Label lb)
                {
                    lb.Dispose();
                }
                else if (child is Button btn)
                {
                    btn.Click -= btnVerReceta_Click;
                    btn.Dispose();
                }
                else if (child is Panel subPanel)
                {
                    LimpiarPanelReceta(subPanel); // Recursivo para paneles anidados
                    subPanel.Dispose();
                }
                else
                {
                    child.Dispose();
                }
            }
            panel.Dispose();
        }
    }
}