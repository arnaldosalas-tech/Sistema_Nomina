using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaNomina
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
                if (f is T) { f.Activate(); return; }

            var frm = new T { MdiParent = this, WindowState = FormWindowState.Maximized };
            frm.Show();
        }

        // Ejemplos de uso en el click del menú o ToolStrip:
        private void empleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmEmpleados>();
        }
        private void tsbProcesoNomina_Click(object sender, EventArgs e)
        {
            AbrirFormulario<FrmNominaProceso>();
        }

    }
}
