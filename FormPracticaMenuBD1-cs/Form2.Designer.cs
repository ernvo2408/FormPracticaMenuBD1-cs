
namespace FormPracticaMenuBD1_cs
{
    partial class Form2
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
            this.pnlControlReceta = new System.Windows.Forms.Panel();
            this.btnBorrarPlatillo = new System.Windows.Forms.Button();
            this.btnEditarPlatillo = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardarReceta = new System.Windows.Forms.Button();
            this.btnTutorial = new System.Windows.Forms.Button();
            this.btnCapturarImagen = new System.Windows.Forms.Button();
            this.pnlReceta = new System.Windows.Forms.Panel();
            this.tbRutaImagen = new System.Windows.Forms.TextBox();
            this.tbReceta = new System.Windows.Forms.TextBox();
            this.tbIngredientes = new System.Windows.Forms.TextBox();
            this.tbTiempo = new System.Windows.Forms.TextBox();
            this.tbTituloReceta = new System.Windows.Forms.TextBox();
            this.pbImagenReceta = new System.Windows.Forms.PictureBox();
            this.pnlControlReceta.SuspendLayout();
            this.pnlReceta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagenReceta)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlControlReceta
            // 
            this.pnlControlReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlControlReceta.Controls.Add(this.btnBorrarPlatillo);
            this.pnlControlReceta.Controls.Add(this.btnEditarPlatillo);
            this.pnlControlReceta.Controls.Add(this.btnCancelar);
            this.pnlControlReceta.Controls.Add(this.btnGuardarReceta);
            this.pnlControlReceta.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlControlReceta.Location = new System.Drawing.Point(0, 0);
            this.pnlControlReceta.Name = "pnlControlReceta";
            this.pnlControlReceta.Size = new System.Drawing.Size(1202, 72);
            this.pnlControlReceta.TabIndex = 0;
            // 
            // btnBorrarPlatillo
            // 
            this.btnBorrarPlatillo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBorrarPlatillo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrarPlatillo.Location = new System.Drawing.Point(247, 23);
            this.btnBorrarPlatillo.Name = "btnBorrarPlatillo";
            this.btnBorrarPlatillo.Size = new System.Drawing.Size(166, 33);
            this.btnBorrarPlatillo.TabIndex = 3;
            this.btnBorrarPlatillo.Text = "Borrar platillo";
            this.btnBorrarPlatillo.UseVisualStyleBackColor = false;
            this.btnBorrarPlatillo.Click += new System.EventHandler(this.btnBorrarPlatillo_Click);
            // 
            // btnEditarPlatillo
            // 
            this.btnEditarPlatillo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnEditarPlatillo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarPlatillo.ForeColor = System.Drawing.Color.Maroon;
            this.btnEditarPlatillo.Location = new System.Drawing.Point(30, 23);
            this.btnEditarPlatillo.Name = "btnEditarPlatillo";
            this.btnEditarPlatillo.Size = new System.Drawing.Size(165, 33);
            this.btnEditarPlatillo.TabIndex = 2;
            this.btnEditarPlatillo.Text = "Editar platillo";
            this.btnEditarPlatillo.UseVisualStyleBackColor = false;
            this.btnEditarPlatillo.Click += new System.EventHandler(this.btnEditarPlatillo_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Gray;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.Blue;
            this.btnCancelar.Location = new System.Drawing.Point(965, 23);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(115, 34);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardarReceta
            // 
            this.btnGuardarReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnGuardarReceta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarReceta.ForeColor = System.Drawing.Color.Gold;
            this.btnGuardarReceta.Location = new System.Drawing.Point(725, 23);
            this.btnGuardarReceta.Name = "btnGuardarReceta";
            this.btnGuardarReceta.Size = new System.Drawing.Size(204, 33);
            this.btnGuardarReceta.TabIndex = 0;
            this.btnGuardarReceta.Text = "Guardar platillo";
            this.btnGuardarReceta.UseVisualStyleBackColor = false;
            this.btnGuardarReceta.Click += new System.EventHandler(this.btnGuardarReceta_Click);
            // 
            // btnTutorial
            // 
            this.btnTutorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.btnTutorial.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTutorial.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnTutorial.Location = new System.Drawing.Point(30, 20);
            this.btnTutorial.Name = "btnTutorial";
            this.btnTutorial.Size = new System.Drawing.Size(115, 33);
            this.btnTutorial.TabIndex = 3;
            this.btnTutorial.Text = "Tutorial";
            this.btnTutorial.UseVisualStyleBackColor = false;
            this.btnTutorial.Click += new System.EventHandler(this.btnTutorial_Click);
            // 
            // btnCapturarImagen
            // 
            this.btnCapturarImagen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnCapturarImagen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapturarImagen.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnCapturarImagen.Location = new System.Drawing.Point(30, 82);
            this.btnCapturarImagen.Name = "btnCapturarImagen";
            this.btnCapturarImagen.Size = new System.Drawing.Size(262, 33);
            this.btnCapturarImagen.TabIndex = 2;
            this.btnCapturarImagen.Text = "Capturar foto del platillo";
            this.btnCapturarImagen.UseVisualStyleBackColor = false;
            this.btnCapturarImagen.Click += new System.EventHandler(this.btnCapturarImagen_Click);
            // 
            // pnlReceta
            // 
            this.pnlReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.pnlReceta.Controls.Add(this.tbRutaImagen);
            this.pnlReceta.Controls.Add(this.btnCapturarImagen);
            this.pnlReceta.Controls.Add(this.btnTutorial);
            this.pnlReceta.Controls.Add(this.tbReceta);
            this.pnlReceta.Controls.Add(this.tbIngredientes);
            this.pnlReceta.Controls.Add(this.tbTiempo);
            this.pnlReceta.Controls.Add(this.tbTituloReceta);
            this.pnlReceta.Controls.Add(this.pbImagenReceta);
            this.pnlReceta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReceta.Location = new System.Drawing.Point(0, 72);
            this.pnlReceta.Name = "pnlReceta";
            this.pnlReceta.Size = new System.Drawing.Size(1202, 581);
            this.pnlReceta.TabIndex = 1;
            this.pnlReceta.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // tbRutaImagen
            // 
            this.tbRutaImagen.Location = new System.Drawing.Point(30, 147);
            this.tbRutaImagen.Multiline = true;
            this.tbRutaImagen.Name = "tbRutaImagen";
            this.tbRutaImagen.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbRutaImagen.Size = new System.Drawing.Size(470, 22);
            this.tbRutaImagen.TabIndex = 5;
            // 
            // tbReceta
            // 
            this.tbReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tbReceta.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbReceta.Location = new System.Drawing.Point(30, 344);
            this.tbReceta.MaximumSize = new System.Drawing.Size(1160, 225);
            this.tbReceta.Multiline = true;
            this.tbReceta.Name = "tbReceta";
            this.tbReceta.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbReceta.Size = new System.Drawing.Size(1160, 225);
            this.tbReceta.TabIndex = 4;
            this.tbReceta.UseSystemPasswordChar = true;
            // 
            // tbIngredientes
            // 
            this.tbIngredientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.tbIngredientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbIngredientes.Location = new System.Drawing.Point(546, 163);
            this.tbIngredientes.MaximumSize = new System.Drawing.Size(644, 153);
            this.tbIngredientes.Multiline = true;
            this.tbIngredientes.Name = "tbIngredientes";
            this.tbIngredientes.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbIngredientes.Size = new System.Drawing.Size(644, 153);
            this.tbIngredientes.TabIndex = 3;
            // 
            // tbTiempo
            // 
            this.tbTiempo.BackColor = System.Drawing.SystemColors.Info;
            this.tbTiempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTiempo.Location = new System.Drawing.Point(546, 101);
            this.tbTiempo.MaximumSize = new System.Drawing.Size(644, 40);
            this.tbTiempo.Multiline = true;
            this.tbTiempo.Name = "tbTiempo";
            this.tbTiempo.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbTiempo.Size = new System.Drawing.Size(644, 40);
            this.tbTiempo.TabIndex = 2;
            // 
            // tbTituloReceta
            // 
            this.tbTituloReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tbTituloReceta.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTituloReceta.Location = new System.Drawing.Point(546, 20);
            this.tbTituloReceta.MaximumSize = new System.Drawing.Size(644, 50);
            this.tbTituloReceta.Multiline = true;
            this.tbTituloReceta.Name = "tbTituloReceta";
            this.tbTituloReceta.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbTituloReceta.Size = new System.Drawing.Size(644, 50);
            this.tbTituloReceta.TabIndex = 1;
            // 
            // pbImagenReceta
            // 
            this.pbImagenReceta.Location = new System.Drawing.Point(30, 20);
            this.pbImagenReceta.Name = "pbImagenReceta";
            this.pbImagenReceta.Size = new System.Drawing.Size(470, 296);
            this.pbImagenReceta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImagenReceta.TabIndex = 0;
            this.pbImagenReceta.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1202, 653);
            this.Controls.Add(this.pnlReceta);
            this.Controls.Add(this.pnlControlReceta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receta";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.pnlControlReceta.ResumeLayout(false);
            this.pnlReceta.ResumeLayout(false);
            this.pnlReceta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagenReceta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlControlReceta;
        private System.Windows.Forms.Button btnCapturarImagen;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardarReceta;
        private System.Windows.Forms.Panel pnlReceta;
        private System.Windows.Forms.TextBox tbIngredientes;
        private System.Windows.Forms.TextBox tbTiempo;
        private System.Windows.Forms.TextBox tbTituloReceta;
        private System.Windows.Forms.PictureBox pbImagenReceta;
        private System.Windows.Forms.TextBox tbRutaImagen;
        private System.Windows.Forms.TextBox tbReceta;
        private System.Windows.Forms.Button btnTutorial;
        private System.Windows.Forms.Button btnBorrarPlatillo;
        private System.Windows.Forms.Button btnEditarPlatillo;
    }
}