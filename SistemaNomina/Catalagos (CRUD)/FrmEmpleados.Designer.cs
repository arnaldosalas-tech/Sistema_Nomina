namespace SistemaNomina
{
    partial class FrmEmpleados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEmpleados));
            this.ucCrud1 = new SistemaNomina.UcCrud();
            this.SuspendLayout();
            // 
            // ucCrud1
            // 
            this.ucCrud1.AutoScroll = true;
            this.ucCrud1.AutoSize = true;
            this.ucCrud1.BackColor = System.Drawing.Color.White;
            this.ucCrud1.Location = new System.Drawing.Point(1, 2);
            this.ucCrud1.Name = "ucCrud1";
            this.ucCrud1.Size = new System.Drawing.Size(1138, 797);
            this.ucCrud1.TabIndex = 0;
            this.ucCrud1.Titulo = "Empleados";
            // 
            // FrmEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 797);
            this.Controls.Add(this.ucCrud1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmEmpleados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmEmpleados";
            this.Load += new System.EventHandler(this.FrmEmpleados_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UcCrud ucCrud1;
    }
}