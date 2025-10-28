using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video.DirectShow;
using AForge.Video;
using System.Drawing.Imaging;

namespace FormPracticaMenuBD1_cs
{
    public partial class Form3 : Form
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

        private string Path = @"C:\Users\Ernesto Vazquez O\Source\Repos\FormPracticaMenuBD1-cs\FormPracticaMenuBD1-cs\";

        private bool HayDispositivos = false;
        private FilterInfoCollection MiDispositivo;
        private VideoCaptureDevice MiWebCam;

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            CargaDispositivos();
        }

        public void CargaDispositivos()
        {
            MiDispositivo = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (MiDispositivo.Count >0)
            {
                HayDispositivos = true;
                for (int i=0;i<MiDispositivo.Count;i++)
                {
                    cbDispositivos.Items.Add(MiDispositivo[i].Name.ToString());
                }
                cbDispositivos.Text = MiDispositivo[0].Name.ToString();
            }
            else
            {
                HayDispositivos = false;
            }
        }

        public void CerrarWebCam()
        {
            if(MiWebCam!=null && MiWebCam.IsRunning)
            {
                MiWebCam.SignalToStop();
                MiWebCam = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CerrarWebCam();
            int i = cbDispositivos.SelectedIndex;
            string nombreVideo = MiDispositivo[i].MonikerString;
            MiWebCam = new VideoCaptureDevice(nombreVideo);
            MiWebCam.NewFrame += new NewFrameEventHandler(Capturando);
            MiWebCam.Start();
            MessageBox.Show("WebCam iniciada", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Capturando(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap imagen = (Bitmap)eventArgs.Frame.Clone();
            pbWebCam.Image = imagen;
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            CerrarWebCam();
            MessageBox.Show("Conexion con WebCam terminada.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MiWebCam != null && MiWebCam.IsRunning)
            {
                try
                {
                    pbCaptura.Image = pbWebCam.Image;
                    pbCaptura.Image.Save(Path + "receta1.Bmp", ImageFormat.Bmp);
                    MessageBox.Show("Captura guardada.", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al intentar guardar la captura: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}