
namespace FormPracticaMenuBD1_cs
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnRefrescarMenu = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCrearReceta = new System.Windows.Forms.Button();
            this.pnlMenuReceta = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.btnRefrescarMenu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(182, 653);
            this.panel1.TabIndex = 0;
            // 
            // btnRefrescarMenu
            // 
            this.btnRefrescarMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRefrescarMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRefrescarMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefrescarMenu.ForeColor = System.Drawing.Color.Navy;
            this.btnRefrescarMenu.Location = new System.Drawing.Point(0, 0);
            this.btnRefrescarMenu.Name = "btnRefrescarMenu";
            this.btnRefrescarMenu.Size = new System.Drawing.Size(182, 29);
            this.btnRefrescarMenu.TabIndex = 0;
            this.btnRefrescarMenu.Text = "Refrescar";
            this.btnRefrescarMenu.UseVisualStyleBackColor = false;
            this.btnRefrescarMenu.Click += new System.EventHandler(this.btnRefrescarMenu_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Controls.Add(this.btnCrearReceta);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1020, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(182, 653);
            this.panel2.TabIndex = 1;
            // 
            // btnCrearReceta
            // 
            this.btnCrearReceta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnCrearReceta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCrearReceta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearReceta.ForeColor = System.Drawing.Color.Maroon;
            this.btnCrearReceta.Location = new System.Drawing.Point(0, 0);
            this.btnCrearReceta.Name = "btnCrearReceta";
            this.btnCrearReceta.Size = new System.Drawing.Size(182, 37);
            this.btnCrearReceta.TabIndex = 0;
            this.btnCrearReceta.Text = "Crear receta";
            this.btnCrearReceta.UseVisualStyleBackColor = false;
            this.btnCrearReceta.Click += new System.EventHandler(this.btnCrearReceta_Click);
            // 
            // pnlMenuReceta
            // 
            this.pnlMenuReceta.AutoScroll = true;
            this.pnlMenuReceta.BackColor = System.Drawing.Color.Purple;
            this.pnlMenuReceta.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlMenuReceta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuReceta.Location = new System.Drawing.Point(182, 0);
            this.pnlMenuReceta.Name = "pnlMenuReceta";
            this.pnlMenuReceta.Size = new System.Drawing.Size(838, 653);
            this.pnlMenuReceta.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 653);
            this.Controls.Add(this.pnlMenuReceta);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel pnlMenuReceta;
        private System.Windows.Forms.Button btnCrearReceta;
        private System.Windows.Forms.Button btnRefrescarMenu;
    }
}

