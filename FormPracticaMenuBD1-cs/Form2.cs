using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FormPracticaMenuBD1_cs
{
    public partial class Form2 : Form
    {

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

        string accion = "";

        string ConexionSQL = "Server=localhost;Port=3306;Database=practicarecetario1;Uid=root;Pwd=;";
        public Form2()
        {
            string filtro = dato.valor;
            InitializeComponent();

            if(dato.valor != "0")
            {
                accion = "EditarReceta";
                if (!string.IsNullOrEmpty(filtro))
                {
                    ObtenerRegistro();
                }
                else
                {
                    MessageBox.Show("No se pudo conectar con la base de datos");
                }
            }
            else if(dato.valor == "0")
            {
                accion = "IngresarReceta";
                IngresarReceta();
            }
            else
            {
                accion = "";
                MessageBox.Show("Error al conectar iniciar con el form.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void ObtenerRegistro()
        {
            try
            {
                using (MySqlConnection conexion = new MySqlConnection(ConexionSQL))
                {
                    conexion.Open();
                    string query = "SELECT id, nombre, tiempo, imagen, ingredientes, receta FROM tablapracticarecetario2 WHERE id LIKE @filtro;"; //@"SELECT Id, Nombre, Apellidos, Edad, Estatura, Telefono, Genero From registros WHERE Nombre LIKE @filtro OR Apellidos LIKE @filtro OR Telefono LIKE @filtro ORDER BY Id DESC;";
                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        if (!string.IsNullOrEmpty(dato.valor))
                        {
                            cmd.Parameters.AddWithValue("@filtro", "%" + dato.valor + "%");
                        }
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
                                string ingredientes = dr["ingredientes"].ToString();
                                string receta = dr["receta"].ToString();
                           
                                CargarReceta(nombre, tiempo, imagen, ingredientes, receta);
                            }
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

        private void InsertarRegistro(string nombre, string tiempo, string imagen, string ingredientes, string receta)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConexionSQL))
                {
                    connection.Open();
                    string insertQuery = "INSERT INTO tablapracticarecetario2(nombre, tiempo, imagen, ingredientes, receta) " +
                        "VALUES(@nombre, @tiempo, @imagen, @ingredientes, @receta);";
                    using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                    {
                        //--------------------------agregar valores reales dentro de la cadena de instruccion sql-------------
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@tiempo", tiempo);
                        command.Parameters.AddWithValue("@imagen", imagen);
                        command.Parameters.AddWithValue("@ingredientes", ingredientes);
                        command.Parameters.AddWithValue("@receta", receta);
                        //--------------------------ejecutamos la instruccion mysql con los datos agregados-------------------
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                MessageBox.Show("Nombre del platillo:"+nombre + "\n"+"Tiempo: "+tiempo+"\n"+"Ruta de la imagen: "+imagen+"\n"+"Ingredientes: "+ingredientes+"\n"+"Receta: "+receta, "Se ha guardado el platillo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(MySqlException ex)
            {
                MessageBox.Show($"Ha ocurrido un error al conectar con MySQL: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditarRegistro(string nombre, string tiempo, string imagen, string ingredientes, string receta)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConexionSQL))
                {
                    connection.Open();
                    string insertQuery = "UPDATE tablapracticarecetario2 SET nombre = @nombre, tiempo = @tiempo, imagen = @imagen, ingredientes = @ingredientes, receta = @receta WHERE id LIKE @filtro;";
                    using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                    {
                        if (!string.IsNullOrEmpty(dato.valor))
                        {
                            command.Parameters.AddWithValue("@filtro", "%" + dato.valor + "%");
                        }
                        //--------------------------agregar valores reales dentro de la cadena de instruccion sql-------------
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@tiempo", tiempo);
                        command.Parameters.AddWithValue("@imagen", imagen);
                        command.Parameters.AddWithValue("@ingredientes", ingredientes);
                        command.Parameters.AddWithValue("@receta", receta);
                        //--------------------------ejecutamos la instruccion mysql con los datos agregados-------------------
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                MessageBox.Show("Nombre del platillo:" + nombre + "\n" + "Tiempo: " + tiempo + "\n" + "Ruta de la imagen: " + imagen + "\n" + "Ingredientes: " + ingredientes + "\n" + "Receta: " + receta, "Se ha guardado el platillo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ha ocurrido un error al conectar con MySQL: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarRegistro()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConexionSQL))
                {
                    connection.Open();
                    string insertQuery = "DELETE FROM tablapracticarecetario2 WHERE id LIKE @filtro;";
                    using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                    {
                        if (!string.IsNullOrEmpty(dato.valor))
                        {
                            command.Parameters.AddWithValue("@filtro", "%" + dato.valor + "%");
                        }
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                MessageBox.Show("Se ha eliminado el platillo del recetario.\nPor favor reinicie el programa.", "informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ha ocurrido un error al conectar con MySQL: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarReceta(string nombre, string tiempo, string foto, string ingredientes, string receta)
        {
            btnCancelar.Visible = false;
            btnGuardarReceta.Visible = false;
            btnTutorial.Visible = false;
            btnCapturarImagen.Visible = false;
            tbRutaImagen.Visible = false;
            tbTituloReceta.Text = nombre;
            tbTituloReceta.ReadOnly = true;
            tbReceta.Text = receta;
            tbReceta.ReadOnly = true;
            tbTiempo.Text = tiempo;
            tbTiempo.ReadOnly = true;
            tbIngredientes.Text = ingredientes;
            tbIngredientes.ReadOnly = true;
            pbImagenReceta.Visible = true;
            pbImagenReceta.ImageLocation = foto;
            btnBorrarPlatillo.Visible = true;
            btnEditarPlatillo.Visible = true;
        }

        private void IngresarReceta()
        {
            tbTituloReceta.Text = "Nombre de la receta.";
            tbTituloReceta.MaxLength = 50;
            tbIngredientes.Text = "Ingredientes de la receta.";
            tbIngredientes.MaxLength = 1000;
            tbReceta.Text = "Receta.";
            tbReceta.MaxLength = 1000;
            tbTiempo.Text = "Tiempo de la receta en formato 'HH:MM:SS'.";
            pbImagenReceta.Visible = false;
            tbRutaImagen.Text = "Ruta de la imagen.";
            tbRutaImagen.MaxLength = 1000;
            btnBorrarPlatillo.Visible = false;
            btnEditarPlatillo.Visible = false;
        }

        private bool ValidarReceta()
        {
            string receta = tbReceta.Text;
            string nombre = tbTituloReceta.Text;
            string tiempo = tbTiempo.Text;
            string imagen = tbRutaImagen.Text;
            string ingredientes = tbIngredientes.Text;
            if(receta != "Receta." && nombre != "Nombre de la receta." && tiempo != "Tiempo de la receta en formato 'HH:MM:SS'." && imagen != "Ruta de la imagen." && ingredientes != "Ingredientes de la receta." && receta != "" && nombre != "" && tiempo != "" && imagen != "" && ingredientes != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (accion == "IngresarReceta")
            {
                IngresarReceta();
            }
            else if (accion == "EditarReceta")
            {
                ObtenerRegistro();
            }
            else
            {
                MessageBox.Show("Error al intentar realizar la accion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTutorial_Click(object sender, EventArgs e)
        {
            string tutorial = "Paso 1: Ingresa en el apartado que dice 'Nombre de la receta.' el nombre de su platillo.\n" +
                "Paso 2: Ingrese en el apartado que dice 'Tiempo de la receta' el tiempo de preparacion de su platillo.\n" +
                "Paso 3: Ingrese en el apartado que dice 'Ingredientes de la receta' Los ingredientes necesarios para su platillo.\n" +
                "Paso 4: Ingrese en el apartado que dice 'Receta' la receta completa de su platillo.\n" +
                "Paso 5: seleccione el boton 'Capturar foto del platillo' para poder ir al apartado de capturas y poder tomarle una foto a su platillo\n" +
                "Paso 6: Una vez capturada la foto de su platillo, subala a cualquier red social con el hashtag '#MyResetario' y obtenga la url de dicha imagen.\n" +
                "Paso 7: Ingrese en el apartado que dice 'Ruta de la imagen' la ruta de internet o alguna red social de la foto de su platillo.\n" +
                "(Asegurece de que la foto sea de tipo jpg o que la url sea de imagenes de google de preferencia)\n" +
                "Paso 8: Asegurece de que todos los datos sean correctos y todos los apartados esten llenos.\n" +
                "Paso 9: Seleccione el boton 'Guardar platillo' y listo, su platillo habra sido enviada y guardada en nuestro recetario.";
            MessageBox.Show(tutorial, "Turoria para subir receta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGuardarReceta_Click(object sender, EventArgs e)
        {
            try
            {
                if (accion == "IngresarReceta")
                {
                    if (ValidarReceta())
                    {
                        string receta = tbReceta.Text;
                        string nombre = tbTituloReceta.Text;
                        string tiempo = tbTiempo.Text;
                        string imagen = tbRutaImagen.Text;
                        string ingredientes = tbIngredientes.Text;
                        InsertarRegistro(nombre, tiempo, imagen, ingredientes, receta);
                        MessageBox.Show("Nombre del platillo:" + nombre + "\n" + "Tiempo: " + tiempo + "\n" + "Ruta de la imagen: " + imagen + "\n" + "Ingredientes: " + ingredientes + "\n" + "Receta: " + receta, "Se ha guardado el platillo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Por favor ingrese valores correctos en los apartados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if(accion == "EditarReceta")
                {
                    if (ValidarReceta())
                    {
                        string receta = tbReceta.Text;
                        string nombre = tbTituloReceta.Text;
                        string tiempo = tbTiempo.Text;
                        string imagen = tbRutaImagen.Text;
                        string ingredientes = tbIngredientes.Text;
                        EditarRegistro(nombre, tiempo, imagen, ingredientes, receta);
                        MessageBox.Show("Nombre del platillo:" + nombre + "\n" + "Tiempo: " + tiempo + "\n" + "Ruta de la imagen: " + imagen + "\n" + "Ingredientes: " + ingredientes + "\n" + "Receta: " + receta, "Se ha guardado el platillo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Por favor ingrese valores correctos en los apartados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Error al intentar realizar la accion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un erro al conectar con MySQL: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapturarImagen_Click(object sender, EventArgs e)
        {
            Form3 formulario = new Form3();
            formulario.Show();
        }

        private void btnEditarPlatillo_Click(object sender, EventArgs e)
        {
            EditarPlatillo();
        }

        private void EditarPlatillo()
        {
            string rutaImagen = pbImagenReceta.ImageLocation;
            btnCancelar.Text = "Salir";
            tbRutaImagen.Text = rutaImagen;
            tbTituloReceta.MaxLength = 50;
            tbIngredientes.MaxLength = 1000;
            tbReceta.MaxLength = 1000;
            pbImagenReceta.Visible = false;
            tbRutaImagen.MaxLength = 1000;
            btnBorrarPlatillo.Visible = false;
            btnEditarPlatillo.Visible = false;
            btnCancelar.Visible = true;
            btnGuardarReceta.Visible = true;
            btnTutorial.Visible = true;
            btnCapturarImagen.Visible = true;
            tbRutaImagen.Visible = true;
            tbTituloReceta.ReadOnly = false;
            tbReceta.ReadOnly = false;
            tbTiempo.ReadOnly = false;
            tbIngredientes.ReadOnly = false;
        }

        private void btnBorrarPlatillo_Click(object sender, EventArgs e)
        {
            EliminarReceta();
            EliminarRegistro();
        }

        private void EliminarReceta()
        {
            btnCancelar.Visible = false;
            btnGuardarReceta.Visible = false;
            btnEditarPlatillo.Visible = false;
            btnCapturarImagen.Visible = false;
            btnTutorial.Visible = false;
            btnBorrarPlatillo.Visible = false;
            tbIngredientes.Visible = false;
            tbReceta.Visible = false;
            tbRutaImagen.Visible = false;
            tbTiempo.Visible = false;
            tbTituloReceta.Visible = false;
            pbImagenReceta.Visible = false;
        }
    }
}
