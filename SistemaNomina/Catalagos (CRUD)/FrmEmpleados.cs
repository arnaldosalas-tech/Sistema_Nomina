using SistemaNomina.Models.SistemaNomina; // modelos
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Text;               // <-- nuevo (CSV)
using System.Globalization;      // <-- nuevo (parse numérico flexible)

namespace SistemaNomina
{
    public partial class FrmEmpleados : Form
    {
        // ==================== DATOS ====================
        private readonly List<Empleado> _datos = new List<Empleado>(); // base
        private List<Empleado> _vista = null;                           // null = sin filtro

        // ===== Persistencia JSON (Newtonsoft) =====
        private static string RutaDatos
        {
            get
            {
                string baseDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "SistemaNomina");
                return Path.Combine(baseDir, "empleados.json");
            }
        }

        private static readonly JsonSerializerSettings JsonOpts = new JsonSerializerSettings
        {
            Formatting = Newtonsoft.Json.Formatting.Indented,
            Converters = new List<JsonConverter> { new StringEnumConverter() } // guarda TipoEmpleado como texto
        };

        // ==================== CONTROLES DEL EDITOR ====================
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtNss;
        private ComboBox cboTipo;

        private Label lblSalarioSemanal, lblSueldoPorHora, lblHorasTrabajadas, lblVentasBrutas, lblTarifaComision, lblSalarioBase;
        private NumericUpDown nudSalarioSemanal, nudSueldoPorHora, nudHorasTrabajadas, nudVentasBrutas, nudTarifaComision, nudSalarioBase;

        public FrmEmpleados()
        {
            InitializeComponent();
            this.Load += FrmEmpleados_Load;                 // lógica en Load
            this.FormClosing += (s, e) => GuardarEnDisco(); // guarda al cerrar
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            // 1) Título + estilo de la plantilla
            ucCrud1.Titulo = "Empleados";
            ucCrud1.AplicarEstiloComun();

            // 2) Definir columnas del grid (¡incluye PagoSemanal!)
            var colNombre = new DataGridViewTextBoxColumn { HeaderText = "Primer Nombre", DataPropertyName = "PrimerNombre" };
            var colApellido = new DataGridViewTextBoxColumn { HeaderText = "Apellido", DataPropertyName = "ApellidoPaterno" };
            var colNss = new DataGridViewTextBoxColumn { HeaderText = "NSS", DataPropertyName = "NumeroSeguroSocial" };
            var colTipo = new DataGridViewTextBoxColumn { HeaderText = "Tipo", DataPropertyName = "Tipo" };
            var colPago = new DataGridViewTextBoxColumn { HeaderText = "Pago semanal", DataPropertyName = "PagoSemanal", DefaultCellStyle = { Format = "N2" } };
            ucCrud1.ConfigurarColumnas(colNombre, colApellido, colNss, colTipo, colPago);

            // 3) Usar los controles del DISEÑADOR
            TomarControlesDelEditor();
            ActualizarVisibilidadPorTipo();
            ucCrud1.HabilitarEdicion(false);

            // 4) Cargar datos persistidos (y ejemplos si está vacío)
            CargarDesdeDisco();

            if (_datos.Count == 0) // ejemplos sólo si no hay datos guardados
            {
                _datos.Add(new Empleado { PrimerNombre = "Ana", ApellidoPaterno = "Gómez", NumeroSeguroSocial = "001-1234567-8", Tipo = TipoEmpleado.Asalariado, SalarioSemanal = 650m });
                CalculadoraNomina.Calcular(_datos[_datos.Count - 1]);
                _datos.Add(new Empleado { PrimerNombre = "Luis", ApellidoPaterno = "Pérez", NumeroSeguroSocial = "001-7654321-0", Tipo = TipoEmpleado.PorHoras, SueldoPorHora = 120m, HorasTrabajadas = 45m });
                CalculadoraNomina.Calcular(_datos[_datos.Count - 1]);
                GuardarEnDisco();
            }

            RefrescarGrid();

            // 5) Conectar botones del UcCrud
            ConectarEventosCrud();

            // 6) Menú contextual (Importar/Exportar) y atajo Ctrl+I
            ConfigurarMenuContextual();
            this.KeyPreview = true;
            this.KeyDown += (s, ev) => { if (ev.Control && ev.KeyCode == Keys.I) ImportarCsv(); };
        }

        // ---- Buscar controles por Name dentro del EditorPanel ----
        private T FindCtrl<T>(string name) where T : Control
        {
            var matches = ucCrud1.EditorPanel.Controls.Find(name, true);
            return matches.OfType<T>().FirstOrDefault();
        }
        private TextBox TX(string n) => FindCtrl<TextBox>(n);
        private ComboBox CB(string n) => FindCtrl<ComboBox>(n);
        private NumericUpDown NU(string n) => FindCtrl<NumericUpDown>(n);
        private GroupBox GB(string n) => FindCtrl<GroupBox>(n);

        // ---- Recorrer todo el árbol de controles ----
        private IEnumerable<Control> AllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var n in AllControls(c))
                    yield return n;
            }
        }

        // ---- Buscar control por la etiqueta cercana (Plan B si el Name no coincide) ----
        private T FindByLabelSibling<T>(string labelStartsWith) where T : Control
        {
            var all = AllControls(ucCrud1.EditorPanel).ToList();
            var lbl = all.OfType<Label>()
                         .FirstOrDefault(l => (l.Text ?? "")
                             .Trim().StartsWith(labelStartsWith, StringComparison.InvariantCultureIgnoreCase));
            if (lbl == null) return null;

            var siblings = lbl.Parent != null ? lbl.Parent.Controls : ucCrud1.EditorPanel.Controls;
            return siblings.OfType<T>()
                           .OrderBy(t => Math.Abs(t.Top - lbl.Top))
                           .ThenBy(t => t.Left)
                           .FirstOrDefault();
        }

        // ---- Toma referencias a LOS CONTROLES DEL DISEÑADOR ----
        private void TomarControlesDelEditor()
        {
            // Textos y combo (intenta por Name; si falla, por etiqueta)
            txtNombre = TX("txtNombre") ?? FindByLabelSibling<TextBox>("Nombre");
            txtApellido = TX("txtApellido") ?? TX("txtApellidos") ?? FindByLabelSibling<TextBox>("Apell");
            txtNss = TX("txtNss") ?? FindByLabelSibling<TextBox>("NSS");
            cboTipo = CB("cboTipo") ?? FindByLabelSibling<ComboBox>("Tipo");

            if (cboTipo != null)
            {
                if (cboTipo.Items.Count == 0)
                    cboTipo.Items.AddRange(new object[] { "Asalariado", "Por Horas", "Por Comisión", "Asalariado por Comisión" });
                cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
                if (cboTipo.SelectedIndex < 0) cboTipo.SelectedIndex = 0;
                cboTipo.SelectedIndexChanged += (s, e) => ActualizarVisibilidadPorTipo();
            }

            // Numéricos por tipo (por Name primero; si no, por etiqueta)
            nudSalarioSemanal = NU("nudSalarioSemanal") ?? FindByLabelSibling<NumericUpDown>("Salario semanal");
            nudSueldoPorHora = NU("nudSueldoPorHora") ?? FindByLabelSibling<NumericUpDown>("Sueldo");
            nudHorasTrabajadas = NU("nudHorasTrabajadas") ?? FindByLabelSibling<NumericUpDown>("Horas");
            nudVentasBrutas = NU("nudVentasBrutas") ?? FindByLabelSibling<NumericUpDown>("Ventas");
            nudTarifaComision = NU("nudTarifaComision") ?? FindByLabelSibling<NumericUpDown>("Tarifa");
            nudSalarioBase = NU("nudSalarioBase") ?? FindByLabelSibling<NumericUpDown>("Salario base");

            // Formateos útiles
            if (nudTarifaComision != null) { nudTarifaComision.DecimalPlaces = 2; nudTarifaComision.Maximum = 1; }
            if (nudHorasTrabajadas != null) nudHorasTrabajadas.DecimalPlaces = 2;
        }

        // ---- Mostrar/ocultar GROUPBOX del diseñador según el tipo ----
        private static string Normaliza(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.ToLower();
            s = s.Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");
            return s;
        }

        private void ActualizarVisibilidadPorTipo()
        {
            string tipoTxt = (cboTipo != null && cboTipo.SelectedItem != null)
                ? Normaliza(cboTipo.SelectedItem.ToString())
                : "asalariado";

            bool esAsal = tipoTxt.Contains("asalariado") && !tipoTxt.Contains("comision");
            bool esHoras = tipoTxt.Contains("por horas");
            bool esCom = tipoTxt.Contains("comision") && !tipoTxt.Contains("asalariado");
            bool esAsalCom = tipoTxt.Contains("asalariado por comision");

            var gbAsalariado = GB("gbAsalariado");
            var gbPorHoras = GB("gbPorHoras");
            var gbComision = GB("gbComision");
            var gbAsalariadoComision = GB("gbAsalariadoComision");
            var gbEstado = GB("gbEstado");

            if (gbAsalariado != null) gbAsalariado.Visible = esAsal;
            if (gbPorHoras != null) gbPorHoras.Visible = esHoras;
            if (gbComision != null) gbComision.Visible = esCom;
            if (gbAsalariadoComision != null) gbAsalariadoComision.Visible = esAsalCom;
            if (gbEstado != null) gbEstado.Visible = true;
        }

        // ==================== (Opcional) CONSTRUCCIÓN DEL EDITOR POR CÓDIGO ====================
        // (No se llama en Load)
        private void ConstruirEditorEmpleado()
        {
            var tlp = new TableLayoutPanel();
            tlp.Dock = DockStyle.Fill;
            tlp.ColumnCount = 2;
            tlp.AutoSize = true;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            Func<string, Label> L = texto => new Label { Text = texto, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 0) };
            Func<NumericUpDown> N = () => new NumericUpDown { DecimalPlaces = 2, Maximum = 100000000, ThousandsSeparator = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, Width = 160 };

            txtNombre = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Name = "txtNombre" };
            txtApellido = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Name = "txtApellido" };
            txtNss = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Name = "txtNss" };
            cboTipo = new ComboBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList, Name = "cboTipo" };
            cboTipo.Items.AddRange(new object[] { "Asalariado", "Por Horas", "Por Comisión", "Asalariado por Comisión" });
            cboTipo.SelectedIndex = 0;
            cboTipo.SelectedIndexChanged += (s, e) => ActualizarVisibilidadPorTipo();

            tlp.Controls.Add(L("Primer Nombre:"), 0, 0); tlp.Controls.Add(txtNombre, 1, 0);
            tlp.Controls.Add(L("Apellido:"), 0, 1); tlp.Controls.Add(txtApellido, 1, 1);
            tlp.Controls.Add(L("NSS:"), 0, 2); tlp.Controls.Add(txtNss, 1, 2);
            tlp.Controls.Add(L("Tipo:"), 0, 3); tlp.Controls.Add(cboTipo, 1, 3);

            lblSalarioSemanal = L("Salario semanal:"); nudSalarioSemanal = N(); nudSalarioSemanal.Name = "nudSalarioSemanal";
            lblSueldoPorHora = L("Sueldo por hora:"); nudSueldoPorHora = N(); nudSueldoPorHora.Name = "nudSueldoPorHora";
            lblHorasTrabajadas = L("Horas trabajadas:"); nudHorasTrabajadas = N(); nudHorasTrabajadas.Name = "nudHorasTrabajadas"; nudHorasTrabajadas.DecimalPlaces = 2;
            lblVentasBrutas = L("Ventas brutas:"); nudVentasBrutas = N(); nudVentasBrutas.Name = "nudVentasBrutas";
            lblTarifaComision = L("Tarifa comisión (0–1):"); nudTarifaComision = N(); nudTarifaComision.Name = "nudTarifaComision"; nudTarifaComision.DecimalPlaces = 2; nudTarifaComision.Maximum = 1;
            lblSalarioBase = L("Salario base:"); nudSalarioBase = N(); nudSalarioBase.Name = "nudSalarioBase";

            tlp.Controls.Add(lblSalarioSemanal, 0, 4); tlp.Controls.Add(nudSalarioSemanal, 1, 4);
            tlp.Controls.Add(lblSueldoPorHora, 0, 5); tlp.Controls.Add(nudSueldoPorHora, 1, 5);
            tlp.Controls.Add(lblHorasTrabajadas, 0, 6); tlp.Controls.Add(nudHorasTrabajadas, 1, 6);
            tlp.Controls.Add(lblVentasBrutas, 0, 7); tlp.Controls.Add(nudVentasBrutas, 1, 7);
            tlp.Controls.Add(lblTarifaComision, 0, 8); tlp.Controls.Add(nudTarifaComision, 1, 8);
            tlp.Controls.Add(lblSalarioBase, 0, 9); tlp.Controls.Add(nudSalarioBase, 1, 9);

            ucCrud1.EditorPanel.Controls.Clear();
            ucCrud1.EditorPanel.Controls.Add(tlp);

            ActualizarVisibilidadPorTipo();
            ucCrud1.HabilitarEdicion(false);
        }

        private void SetVisible(Control l, Control c, bool vis) { if (l != null) l.Visible = vis; if (c != null) c.Visible = vis; }

        // ==================== BOTONES DEL UCCRUD ====================
        private void ConectarEventosCrud()
        {
            ucCrud1.NuevoClick += (s, e) =>
            {
                LimpiarEditor();
                ucCrud1.HabilitarEdicion(true);
                if (txtNombre != null) txtNombre.Focus();
            };

            ucCrud1.EditarClick += (s, e) =>
            {
                var sel = ucCrud1.FilaSeleccionada as Empleado;
                if (sel == null) return;
                CargarEditor(sel);
                ucCrud1.HabilitarEdicion(true);
            };

            ucCrud1.GuardarClick += (s, e) =>
            {
                if (!Validar()) return;

                var emp = LeerEditorDesdeUI();
                CalculadoraNomina.Calcular(emp); // llena PagoSemanal y Detalle

                int idx = _datos.FindIndex(x => (x.NumeroSeguroSocial ?? "") == (emp.NumeroSeguroSocial ?? ""));
                if (idx >= 0) _datos[idx] = emp; else _datos.Add(emp);

                GuardarEnDisco();  // persistir
                OrdenarLista();    // <-- ordenar siempre
                ucCrud1.HabilitarEdicion(false);
                LimpiarEditor();
                RefrescarGrid();
            };

            ucCrud1.EliminarClick += (s, e) =>
            {
                var sel = ucCrud1.FilaSeleccionada as Empleado;
                if (sel == null) return;

                if (MessageBox.Show("¿Eliminar el empleado seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                _datos.RemoveAll(x => (x.NumeroSeguroSocial ?? "") == (sel.NumeroSeguroSocial ?? ""));

                GuardarEnDisco();  // persistir
                OrdenarLista();    // <-- ordenar siempre
                RefrescarGrid();
            };

            ucCrud1.CancelarClick += (s, e) =>
            {
                ucCrud1.HabilitarEdicion(false);
                LimpiarEditor();
            };

            ucCrud1.BuscarClick += (s, e) =>
            {
                string q = (ucCrud1.TextoBuscar ?? "").Trim().ToLower();
                _vista = string.IsNullOrEmpty(q) ? null :
                    _datos.Where(x =>
                        (x.PrimerNombre ?? "").ToLower().Contains(q) ||
                        (x.ApellidoPaterno ?? "").ToLower().Contains(q) ||
                        (x.NumeroSeguroSocial ?? "").ToLower().Contains(q)
                    ).ToList();
                RefrescarGrid();
            };

            // Exportar CSV (ya lo tenías)
            ucCrud1.ExportarClick += (s, e) => ExportarCsv(_vista ?? _datos);
        }

        // ==================== UTILIDADES EDITOR ====================
        private void LimpiarEditor()
        {
            if (txtNombre != null) txtNombre.Text = "";
            if (txtApellido != null) txtApellido.Text = "";
            if (txtNss != null) txtNss.Text = "";
            if (cboTipo != null && cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;

            if (nudSalarioSemanal != null) nudSalarioSemanal.Value = 0;
            if (nudSueldoPorHora != null) nudSueldoPorHora.Value = 0;
            if (nudHorasTrabajadas != null) nudHorasTrabajadas.Value = 0;
            if (nudVentasBrutas != null) nudVentasBrutas.Value = 0;
            if (nudTarifaComision != null) nudTarifaComision.Value = 0;
            if (nudSalarioBase != null) nudSalarioBase.Value = 0;
            ActualizarVisibilidadPorTipo();
        }

        private void CargarEditor(Empleado e)
        {
            if (txtNombre != null) txtNombre.Text = e.PrimerNombre ?? "";
            if (txtApellido != null) txtApellido.Text = e.ApellidoPaterno ?? "";
            if (txtNss != null) txtNss.Text = e.NumeroSeguroSocial ?? "";

            if (cboTipo != null)
            {
                string texto = TipoToTexto(e.Tipo);
                int i = cboTipo.FindStringExact(texto);
                cboTipo.SelectedIndex = i >= 0 ? i : 0;
            }

            if (e.Tipo == TipoEmpleado.Asalariado && nudSalarioSemanal != null)
                nudSalarioSemanal.Value = e.SalarioSemanal ?? 0;

            if (e.Tipo == TipoEmpleado.PorHoras)
            {
                if (nudSueldoPorHora != null) nudSueldoPorHora.Value = e.SueldoPorHora ?? 0;
                if (nudHorasTrabajadas != null) nudHorasTrabajadas.Value = e.HorasTrabajadas ?? 0;
            }

            if (e.Tipo == TipoEmpleado.Comision || e.Tipo == TipoEmpleado.AsalariadoPorComision)
            {
                if (nudVentasBrutas != null) nudVentasBrutas.Value = e.VentasBrutas ?? 0;
                if (nudTarifaComision != null) nudTarifaComision.Value = e.TarifaComision ?? 0;
            }

            if (e.Tipo == TipoEmpleado.AsalariadoPorComision && nudSalarioBase != null)
                nudSalarioBase.Value = e.SalarioBase ?? 0;

            ActualizarVisibilidadPorTipo();
        }

        private Empleado LeerEditorDesdeUI()
        {
            var emp = new Empleado();

            emp.PrimerNombre = (txtNombre != null ? txtNombre.Text : "").Trim();
            emp.ApellidoPaterno = (txtApellido != null ? txtApellido.Text : "").Trim();
            emp.NumeroSeguroSocial = (txtNss != null ? txtNss.Text : "").Trim();

            string t = (cboTipo != null && cboTipo.SelectedItem != null ? cboTipo.SelectedItem.ToString() : "Asalariado");
            t = Normaliza(t);
            if (t.Contains("por horas")) emp.Tipo = TipoEmpleado.PorHoras;
            else if (t.Contains("asalariado") && t.Contains("comision")) emp.Tipo = TipoEmpleado.AsalariadoPorComision;
            else if (t.Contains("comision")) emp.Tipo = TipoEmpleado.Comision;
            else emp.Tipo = TipoEmpleado.Asalariado;

            if (emp.Tipo == TipoEmpleado.Asalariado && nudSalarioSemanal != null)
                emp.SalarioSemanal = nudSalarioSemanal.Value;

            if (emp.Tipo == TipoEmpleado.PorHoras)
            {
                if (nudSueldoPorHora != null) emp.SueldoPorHora = nudSueldoPorHora.Value;
                if (nudHorasTrabajadas != null) emp.HorasTrabajadas = nudHorasTrabajadas.Value;
            }

            if (emp.Tipo == TipoEmpleado.Comision || emp.Tipo == TipoEmpleado.AsalariadoPorComision)
            {
                if (nudVentasBrutas != null) emp.VentasBrutas = nudVentasBrutas.Value;
                if (nudTarifaComision != null) emp.TarifaComision = nudTarifaComision.Value;
            }

            if (emp.Tipo == TipoEmpleado.AsalariadoPorComision && nudSalarioBase != null)
                emp.SalarioBase = nudSalarioBase.Value;

            return emp;
        }

        private bool Validar()
        {
            // Reconfirma por si no tomó referencia al cargar
            txtApellido = txtApellido ?? TX("txtApellido") ?? TX("txtApellidos") ?? FindByLabelSibling<TextBox>("Apell");
            txtNss = txtNss ?? TX("txtNss") ?? FindByLabelSibling<TextBox>("NSS");

            if (txtApellido == null || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("El apellido es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (txtApellido != null) txtApellido.Focus();
                return false;
            }
            if (txtNss == null || string.IsNullOrWhiteSpace(txtNss.Text))
            {
                MessageBox.Show("El NSS es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (txtNss != null) txtNss.Focus();
                return false;
            }
            return true;
        }

        // ==================== REFRESCAR / BUSCAR / EXPORTAR ====================
        private void RefrescarGrid()
        {
            var src = _vista ?? _datos;
            ucCrud1.CargarDatos(src);
        }

        private void ExportarCsv(List<Empleado> lista)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "reporte_semanal.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var lineas = new List<string> { "Nombre,Apellido,NSS,Tipo,PagoSemanal,Detalle" };
                foreach (var e in lista)
                {
                    lineas.Add(string.Format("{0},{1},{2},{3},{4},{5}",
                        e.PrimerNombre,
                        e.ApellidoPaterno,
                        e.NumeroSeguroSocial,
                        TipoToTexto(e.Tipo),
                        e.PagoSemanal.ToString("N2"),
                        (e.Detalle ?? "").Replace(",", " ")
                    ));
                }
                File.WriteAllLines(sfd.FileName, lineas, System.Text.Encoding.UTF8);
                MessageBox.Show("Exportado.");
            }
        }

        // ==================== PERSISTENCIA (Newtonsoft.Json) ====================
        private void CargarDesdeDisco()
        {
            try
            {
                if (!File.Exists(RutaDatos)) return;
                var json = File.ReadAllText(RutaDatos);
                var lista = JsonConvert.DeserializeObject<List<Empleado>>(json, JsonOpts);
                if (lista == null) lista = new List<Empleado>();

                _datos.Clear();
                _datos.AddRange(lista);

                // recalcula por si algún dato no trae PagoSemanal
                foreach (var e in _datos) CalculadoraNomina.Calcular(e);
                OrdenarLista(); // <-- siempre mantener orden
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar datos: " + ex.Message);
            }
        }

        private void GuardarEnDisco()
        {
            try
            {
                string dir = Path.GetDirectoryName(RutaDatos);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                var json = JsonConvert.SerializeObject(_datos, JsonOpts);
                File.WriteAllText(RutaDatos, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar datos: " + ex.Message);
            }
        }

        // ==================== ORDEN / IMPORTACIÓN CSV ====================
        // Orden base de la lista: Apellido -> Nombre -> NSS
        private void OrdenarLista()
        {
            var ordenada = _datos
                .OrderBy(x => (x.ApellidoPaterno ?? "").Trim(), StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(x => (x.PrimerNombre ?? "").Trim(), StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(x => (x.NumeroSeguroSocial ?? "").Trim(), StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            _datos.Clear();
            _datos.AddRange(ordenada);
        }

        // Menú contextual en el grid (clic derecho)
        private void ConfigurarMenuContextual()
        {
            var cms = new ContextMenuStrip();
            var mImport = new ToolStripMenuItem("Importar CSV…");
            var mExport = new ToolStripMenuItem("Exportar CSV…");

            mImport.Click += (s, e) => ImportarCsv();
            mExport.Click += (s, e) => ExportarCsv(_vista ?? _datos);

            cms.Items.Add(mImport);
            cms.Items.Add(mExport);

            var grid = ucCrud1.Grid;
            if (grid != null) grid.ContextMenuStrip = cms;
        }

        // Importar CSV: fusiona por NSS, recalcula RF-2 y ordena
        private void ImportarCsv()
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                Title = "Selecciona el archivo CSV de empleados"
            })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;

                string[] lineas = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                if (lineas.Length == 0) { MessageBox.Show("El archivo está vacío."); return; }

                // cabecera
                string[] head = SplitCsvLine(lineas[0]);
                int iNombre = IndexOfCol(head, new[] { "Nombre", "Primer Nombre", "PrimerNombre" });
                int iApellido = IndexOfCol(head, new[] { "Apellido", "Apellidos", "ApellidoPaterno" });
                int iNss = IndexOfCol(head, new[] { "NSS", "NumeroSeguroSocial", "NoSeguroSocial" });
                int iTipo = IndexOfCol(head, new[] { "Tipo" });
                int iSalSem = IndexOfCol(head, new[] { "SalarioSemanal", "Salario semanal" });
                int iSuelHora = IndexOfCol(head, new[] { "SueldoPorHora", "Sueldo por hora" });
                int iHoras = IndexOfCol(head, new[] { "HorasTrabajadas", "Horas trabajadas" });
                int iVentas = IndexOfCol(head, new[] { "VentasBrutas", "Ventas brutas" });
                int iTarifa = IndexOfCol(head, new[] { "TarifaComision", "Tarifa comisión", "Tarifa" });
                int iBase = IndexOfCol(head, new[] { "SalarioBase", "Salario base" });

                int importados = 0, actualizados = 0, saltados = 0;

                for (int i = 1; i < lineas.Length; i++)
                {
                    var raw = lineas[i];
                    if (string.IsNullOrWhiteSpace(raw)) continue;

                    string[] cols = SplitCsvLine(raw);
                    // NSS es clave para fusionar; si falta, se salta
                    string nss = SafeCol(cols, iNss).Trim();
                    if (string.IsNullOrEmpty(nss)) { saltados++; continue; }

                    var emp = new Empleado();
                    emp.PrimerNombre = SafeCol(cols, iNombre).Trim();
                    emp.ApellidoPaterno = SafeCol(cols, iApellido).Trim();
                    emp.NumeroSeguroSocial = nss;

                    // Tipo
                    string ttxt = SafeCol(cols, iTipo);
                    emp.Tipo = ParseTipoEmpleado(ttxt);

                    // Valores numéricos (solo los que aplican al tipo)
                    decimal v;
                    if (emp.Tipo == TipoEmpleado.Asalariado && TryParseDecimal(SafeCol(cols, iSalSem), out v))
                        emp.SalarioSemanal = v;

                    if (emp.Tipo == TipoEmpleado.PorHoras)
                    {
                        if (TryParseDecimal(SafeCol(cols, iSuelHora), out v)) emp.SueldoPorHora = v;
                        if (TryParseDecimal(SafeCol(cols, iHoras), out v)) emp.HorasTrabajadas = v;
                    }

                    if (emp.Tipo == TipoEmpleado.Comision || emp.Tipo == TipoEmpleado.AsalariadoPorComision)
                    {
                        if (TryParseDecimal(SafeCol(cols, iVentas), out v)) emp.VentasBrutas = v;
                        if (TryParseDecimal(SafeCol(cols, iTarifa), out v)) emp.TarifaComision = v; // 0..1
                    }

                    if (emp.Tipo == TipoEmpleado.AsalariadoPorComision && TryParseDecimal(SafeCol(cols, iBase), out v))
                        emp.SalarioBase = v;

                    // Calcula pago según RF-2
                    CalculadoraNomina.Calcular(emp);

                    // Fusiona por NSS (actualiza si existe)
                    int idx = _datos.FindIndex(x => (x.NumeroSeguroSocial ?? "") == emp.NumeroSeguroSocial);
                    if (idx >= 0) { _datos[idx] = emp; actualizados++; }
                    else { _datos.Add(emp); importados++; }
                }

                OrdenarLista();
                GuardarEnDisco();
                RefrescarGrid();

                MessageBox.Show(
                    string.Format("Importación completada.\nNuevos: {0}\nActualizados: {1}\nSaltados (sin NSS): {2}",
                    importados, actualizados, saltados),
                    "CSV importado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // === utilidades de CSV / parse ===
        private static int IndexOfCol(string[] header, string[] opciones)
        {
            if (header == null) return -1;
            for (int i = 0; i < header.Length; i++)
            {
                string h = (header[i] ?? "").Trim();
                foreach (var op in opciones)
                    if (h.Equals(op, StringComparison.InvariantCultureIgnoreCase))
                        return i;
            }
            return -1;
        }

        private static string SafeCol(string[] row, int idx)
        {
            if (row == null || idx < 0 || idx >= row.Length) return "";
            return row[idx] ?? "";
        }

        private static string[] SplitCsvLine(string line)
        {
            // Parser simple con soporte de comillas dobles y comas dentro de comillas
            var res = new List<string>();
            if (line == null) return new string[0];

            bool inQuotes = false;
            var sb = new StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '\"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"') { sb.Append('\"'); i++; }
                    else { inQuotes = !inQuotes; }
                }
                else if (c == ',' && !inQuotes)
                {
                    res.Add(sb.ToString());
                    sb.Length = 0;
                }
                else
                {
                    sb.Append(c);
                }
            }
            res.Add(sb.ToString());
            return res.ToArray();
        }

        private static bool TryParseDecimal(string s, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(s)) return false;

            // Intenta invariante (punto) y cultura actual (coma, etc.)
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                return true;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
                return true;

            // fallback: cambia coma↔punto
            string swapped = s.Replace(',', '.');
            return decimal.TryParse(swapped, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }

        private static TipoEmpleado ParseTipoEmpleado(string txt)
        {
            string t = Normaliza(txt);
            if (t.Contains("por horas")) return TipoEmpleado.PorHoras;
            if (t.Contains("asalariado") && t.Contains("comision")) return TipoEmpleado.AsalariadoPorComision;
            if (t.Contains("comision")) return TipoEmpleado.Comision;
            return TipoEmpleado.Asalariado;
        }

        // ==================== MAPEO Tipo <-> Texto ====================
        private static string TipoToTexto(TipoEmpleado t)
        {
            switch (t)
            {
                case TipoEmpleado.Asalariado: return "Asalariado";
                case TipoEmpleado.PorHoras: return "Por Horas";
                case TipoEmpleado.Comision: return "Por Comisión";
                case TipoEmpleado.AsalariadoPorComision: return "Asalariado por Comisión";
                default: return "Asalariado";
            }
        }
    }
}
