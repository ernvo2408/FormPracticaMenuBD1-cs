
namespace FormPracticaMenuBD1_cs
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbDispositivos = new System.Windows.Forms.ComboBox();
            this.pbWebCam = new System.Windows.Forms.PictureBox();
            this.btnPrenderCamara = new System.Windows.Forms.Button();
            this.pbCaptura = new System.Windows.Forms.PictureBox();
            this.btnGuardarImagen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbWebCam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCaptura)).BeginInit();
            this.SuspendLayout();
            // 
            // cbDispositivos
            // 
            this.cbDispositivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cbDispositivos.FormattingEnabled = true;
            this.cbDispositivos.Location = new System.Drawing.Point(43, 39);
            this.cbDispositivos.Name = "cbDispositivos";
            this.cbDispositivos.Size = new System.Drawing.Size(368, 24);
            this.cbDispositivos.TabIndex = 0;
            // 
            // pbWebCam
            // 
            this.pbWebCam.Location = new System.Drawing.Point(43, 94);
            this.pbWebCam.Name = "pbWebCam";
            this.pbWebCam.Size = new System.Drawing.Size(540, 495);
            this.pbWebCam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbWebCam.TabIndex = 1;
            this.pbWebCam.TabStop = false;
            // 
            // btnPrenderCamara
            // 
            this.btnPrenderCamara.BackColor = System.Drawing.Color.Gold;
            this.btnPrenderCamara.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrenderCamara.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrenderCamara.Location = new System.Drawing.Point(435, 32);
            this.btnPrenderCamara.Name = "btnPrenderCamara";
            this.btnPrenderCamara.Size = new System.Drawing.Size(186, 35);
            this.btnPrenderCamara.TabIndex = 2;
            this.btnPrenderCamara.Text = "Prender camara";
            this.btnPrenderCamara.UseVisualStyleBackColor = false;
            this.btnPrenderCamara.Click += new System.EventHandler(this.button1_Click);
            // 
            // pbCaptura
            // 
            this.pbCaptura.Location = new System.Drawing.Point(626, 94);
            this.pbCaptura.Name = "pbCaptura";
            this.pbCaptura.Size = new System.Drawing.Size(540, 495);
            this.pbCaptura.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCaptura.TabIndex = 3;
            this.pbCaptura.TabStop = false;
            // 
            // btnGuardarImagen
            // 
            this.btnGuardarImagen.BackColor = System.Drawing.Color.Thistle;
            this.btnGuardarImagen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarImagen.ForeColor = System.Drawing.Color.Navy;
            this.btnGuardarImagen.Location = new System.Drawing.Point(963, 30);
            this.btnGuardarImagen.Name = "btnGuardarImagen";
            this.btnGuardarImagen.Size = new System.Drawing.Size(203, 38);
            this.btnGuardarImagen.TabIndex = 4;
            this.btnGuardarImagen.Text = "Guardar imagen";
            this.btnGuardarImagen.UseVisualStyleBackColor = false;
            this.btnGuardarImagen.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1202, 653);
            this.Controls.Add(this.btnGuardarImagen);
            this.Controls.Add(this.pbCaptura);
            this.Controls.Add(this.btnPrenderCamara);
            this.Controls.Add(this.pbWebCam);
            this.Controls.Add(this.cbDispositivos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form3_FormClosed);
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbWebCam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCaptura)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbDispositivos;
        private System.Windows.Forms.PictureBox pbWebCam;
        private System.Windows.Forms.Button btnPrenderCamara;
        private System.Windows.Forms.PictureBox pbCaptura;
        private System.Windows.Forms.Button btnGuardarImagen;
    }
}