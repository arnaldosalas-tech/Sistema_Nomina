using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaNomina
{
    public partial class UcCrud : UserControl
    {
        public UcCrud()
        {
            InitializeComponent();

            // No ejecutes lógica de runtime en modo diseñador (evita HRESULT E_FAIL)
            if (EnDiseno) return;

            // Asegurar cableado de clicks por si el Diseñador no lo hizo
            CablearBotones();

            AplicarEstiloComun();
            HabilitarEdicion(false);

            // Doble clic en la grilla = Editar
            if (dgvDatos != null)
                dgvDatos.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0)
                        EditarClick?.Invoke(this, EventArgs.Empty);
                };
        }

        // ===== Helpers de diseño =====
        private bool EnDiseno =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime
            || DesignMode
            || (Site?.DesignMode ?? false);

        // ===== Expuestos públicamente =====
        public string Titulo
        {
            get => lblTitulo != null ? lblTitulo.Text : string.Empty;
            set { if (lblTitulo != null) lblTitulo.Text = value; }
        }

        // Panel derecho donde meterás tus campos (editor)
        public Panel EditorPanel => pnlEditor;

        // Acceso al grid por si lo necesitas en el form
        public DataGridView Grid => dgvDatos;

        // Eventos para que el Form decida qué hacer
        public event EventHandler NuevoClick;
        public event EventHandler EditarClick;
        public event EventHandler EliminarClick;
        public event EventHandler GuardarClick;
        public event EventHandler CancelarClick;
        public event EventHandler BuscarClick;
        public event EventHandler ExportarClick;   // agregado

        // Estilo común (llámalo una sola vez por form)
        public void AplicarEstiloComun()
        {
            if (dgvDatos != null)
            {
                dgvDatos.AutoGenerateColumns = false;
                dgvDatos.ReadOnly = true;
                dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDatos.MultiSelect = false;
                dgvDatos.AllowUserToAddRows = false;
                dgvDatos.AllowUserToDeleteRows = false;
                dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDatos.AlternatingRowsDefaultCellStyle.BackColor = Color.Gainsboro;
                dgvDatos.RowHeadersVisible = false;
            }

            // Estiliza item sea ToolStripButton o Button
            StyleItem(btnNuevo);
            StyleItem(btnEditarr);
            StyleItem(btnEliminar);
            StyleItem(btnGuardar);
            StyleItem(btnCancelar);
            StyleItem(btnBuscar);
            StyleItem(btnExportar);

            // Si hay un ToolStrip en el control, fija iconos a 24px
            var ts = FindControlInTree<ToolStrip>(this);
            if (ts != null) ts.ImageScalingSize = new Size(24, 24);
        }

        // Estiliza un item independientemente de si es ToolStripItem o Button normal
        private void StyleItem(object item)
        {
            if (item == null) return;

            if (item is ToolStripItem tsi)
            {
                tsi.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
                return;
            }
            if (item is Button b)
            {
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                return;
            }
        }

        // Habilitar/Deshabilitar para ToolStripItem o Button
        private void SetEnabled(object item, bool enabled)
        {
            if (item == null) return;

            if (item is ToolStripItem tsi) { tsi.Enabled = enabled; return; }
            if (item is Control c) { c.Enabled = enabled; return; }
        }

        // Click para ToolStripItem o Button
        private void WireClick(object item, EventHandler handler)
        {
            if (item == null || handler == null) return;

            if (item is ToolStripItem tsi) tsi.Click += handler;
            else if (item is Button b) b.Click += handler;
        }

        // Búsqueda recursiva de un control en el árbol
        private T FindControlInTree<T>(Control root, string name = null) where T : Control
        {
            if (root == null) return null;
            foreach (Control c in root.Controls)
            {
                if (c is T t && (name == null || c.Name == name)) return t;
                var inner = FindControlInTree<T>(c, name);
                if (inner != null) return inner;
            }
            return null;
        }

        private void TryDisplayImageAndText(ToolStripItem item)
        {
            if (item != null) item.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        }

        // Definir columnas desde cada Form
        public void ConfigurarColumnas(params DataGridViewColumn[] cols)
        {
            if (dgvDatos == null) return;
            dgvDatos.Columns.Clear();
            if (cols != null && cols.Length > 0)
                dgvDatos.Columns.AddRange(cols);
        }

        // Cargar datos en la grilla
        public void CargarDatos<T>(System.Collections.Generic.IEnumerable<T> datos)
        {
            if (dgvDatos == null) return;
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = datos?.ToList();
        }

        // Obtener el objeto seleccionado
        public object FilaSeleccionada => dgvDatos?.CurrentRow?.DataBoundItem;

        // Habilitar/deshabilitar el panel de edición y botones
        public void HabilitarEdicion(bool si)
        {
            if (pnlEditor != null) pnlEditor.Enabled = si;
            if (btnGuardar != null) btnGuardar.Enabled = si;
            if (btnCancelar != null) btnCancelar.Enabled = si;

            if (btnNuevo != null) btnNuevo.Enabled = !si;
            if (btnEditarr != null) btnEditarr.Enabled = !si;
            if (btnEliminar != null) btnEliminar.Enabled = !si;
            if (btnBuscar != null) btnBuscar.Enabled = !si;
            if (btnExportar != null) btnExportar.Enabled = !si;
        }

        // ==== propiedad para leer el texto de búsqueda ====
        // Requiere que el ToolStrip tenga un ToolStripTextBox con Name = "txtBuscar"
        public string TextoBuscar
        {
            get
            {
                try
                {
                    // 1) Si hay ToolStripTextBox llamado txtBuscar
                    var ts = FindControlInTree<ToolStrip>(this);
                    if (ts != null)
                    {
                        var ttb = ts.Items.OfType<ToolStripTextBox>()
                                          .FirstOrDefault(i => i.Name == "txtBuscar");
                        if (ttb != null) return ttb.Text ?? string.Empty;
                    }
                    // 2) Si hay un TextBox normal llamado txtBuscar
                    var tb = FindControlInTree<TextBox>(this, "txtBuscar");
                    if (tb != null) return tb.Text ?? string.Empty;
                }
                catch { }
                return string.Empty;
            }
        }


        // ====== Reenvío de handlers internos a eventos públicos ======
        private void btnNuevo_Click(object s, EventArgs e) => NuevoClick?.Invoke(this, e);
        private void btnEditar_Click(object s, EventArgs e) => EditarClick?.Invoke(this, e);
        private void btnEliminar_Click(object s, EventArgs e) => EliminarClick?.Invoke(this, e);
        private void btnGuardar_Click(object s, EventArgs e) => GuardarClick?.Invoke(this, e);
        private void btnCancelar_Click(object s, EventArgs e) => CancelarClick?.Invoke(this, e);
        private void btnBuscar_Click(object s, EventArgs e) => BuscarClick?.Invoke(this, e);
        private void btnExportar_Click(object s, EventArgs e) => ExportarClick?.Invoke(this, e);

        // ====== Asegurar cableado si el diseñador no lo hizo ======
        private void CablearBotones()
        {
            WireClick(btnNuevo, btnNuevo_Click);
            WireClick(btnEditarr, btnEditar_Click);
            WireClick(btnEliminar, btnEliminar_Click);
            WireClick(btnGuardar, btnGuardar_Click);
            WireClick(btnCancelar, btnCancelar_Click);
            WireClick(btnBuscar, btnBuscar_Click);
            WireClick(btnExportar, btnExportar_Click);
        }

        private void gbDatosBasicos_Enter(object sender, EventArgs e)
        {

        }




        // ================== NOTA DE NOMBRES ESPERADOS ==================
        // Este control asume que en el diseñador existen con estos NAMES:
        // - Label:            lblTitulo
        // - Panel (editor):   pnlEditor
        // - DataGridView:     dgvDatos
        // - ToolStripButtons: btnNuevo, btnEditar, btnEliminar, btnGuardar, btnCancelar, btnBuscar, btnExportar
        // - ToolStripTextBox: txtBuscar  (dentro del mismo ToolStrip de los botones)
    }
}
