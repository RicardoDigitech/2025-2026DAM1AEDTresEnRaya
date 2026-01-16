namespace _2025_2026_DAM_1A_ED_Tres_En_Raya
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
            this.lblTurno = new System.Windows.Forms.Label();
            this.imgTurno = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgTurno)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTurno
            // 
            this.lblTurno.AutoSize = true;
            this.lblTurno.Location = new System.Drawing.Point(12, 9);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(60, 13);
            this.lblTurno.TabIndex = 0;
            this.lblTurno.Text = "Turno de X";
            this.lblTurno.Click += new System.EventHandler(this.lblTurno_Click);
            // 
            // imgTurno
            // 
            this.imgTurno.Image = global::_2025_2026_DAM_1A_ED_Tres_En_Raya.Properties.Resources.X;
            this.imgTurno.Location = new System.Drawing.Point(272, 12);
            this.imgTurno.Name = "imgTurno";
            this.imgTurno.Size = new System.Drawing.Size(100, 100);
            this.imgTurno.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgTurno.TabIndex = 1;
            this.imgTurno.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 461);
            this.Controls.Add(this.imgTurno);
            this.Controls.Add(this.lblTurno);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.imgTurno)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTurno;
        private System.Windows.Forms.PictureBox imgTurno;
    }
}

