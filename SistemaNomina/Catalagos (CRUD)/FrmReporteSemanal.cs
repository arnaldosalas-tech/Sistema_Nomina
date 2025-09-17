using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
// Ajusta si tu modelo está en otro namespace:
using SistemaNomina;
using SistemaNomina.Models.SistemaNomina;

namespace SistemaNomina.Catalagos__CRUD_
{
    public partial class FrmReporteSemanal : Form
    {
        // ======== Datos que mostrará el reporte ========
        private List<Empleado> _datos = new List<Empleado>();

        // ======== Controles UI (creados por código para que funcione aunque el diseñador esté vacío) ========
        private ToolStrip _toolStrip;
        private ToolStripButton _btnExportar;
        private DataGridView _grid;
        private BindingSource _bs;

        // ======== Constructores ========
        public FrmReporteSemanal()
        {
            InitializeComponent();
            ConstruirUI();
            this.Load += FrmReporteSemanal_Load;
        }

        // Sobrecarga para abrir el reporte con una lista ya existente
        public FrmReporteSemanal(IEnumerable<Empleado> datos) : this()
        {
            _datos = (datos != null) ? new List<Empleado>(datos) : new List<Empleado>();
        }

        // Si prefieres setear los datos después de crear el form:
        public void SetDatos(IEnumerable<Empleado> datos)
        {
            _datos = (datos != null) ? new List<Empleado>(datos) : new List<Empleado>();
            CargarDatosEnGrid();
        }

        // ======== Construcción mínima de UI ========
        private void ConstruirUI()
        {
            // ToolStrip
            _toolStrip = new ToolStrip();
            _toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            _toolStrip.ImageScalingSize = new System.Drawing.Size(24, 24);

            _btnExportar = new ToolStripButton("Exportar");
            _btnExportar.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            // Si tienes un ícono de 24x24 en Resources, descomenta y ajusta el nombre:
            // _btnExportar.Image = Properties.Resources.export_24;

            _btnExportar.Click += BtnExportar_Click;

            _toolStrip.Items.Add(_btnExportar);
            _toolStrip.Dock = DockStyle.Top;

            // DataGridView
            _grid = new DataGridView();
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.RowHeadersVisible = false;
            _grid.AutoGenerateColumns = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // BindingSource
            _bs = new BindingSource();

            // Columnas del reporte
            var cNombre = new DataGridViewTextBoxColumn { HeaderText = "Primer Nombre", DataPropertyName = "PrimerNombre" };
            var cApellido = new DataGridViewTextBoxColumn { HeaderText = "Apellido", DataPropertyName = "ApellidoPaterno" };
            var cNss = new DataGridViewTextBoxColumn { HeaderText = "NSS", DataPropertyName = "NumeroSeguroSocial" };
            var cTipo = new DataGridViewTextBoxColumn { HeaderText = "Tipo", DataPropertyName = "Tipo" };
            var cPago = new DataGridViewTextBoxColumn { HeaderText = "Pago semanal", DataPropertyName = "PagoSemanal", DefaultCellStyle = { Format = "N2" } };
            var cDetalle = new DataGridViewTextBoxColumn { HeaderText = "Detalle", DataPropertyName = "Detalle" };

            _grid.Columns.AddRange(new DataGridViewColumn[] { cNombre, cApellido, cNss, cTipo, cPago, cDetalle });
            _grid.DataSource = _bs;

            // Agregar controles al Form
            this.Controls.Add(_grid);
            this.Controls.Add(_toolStrip);
        }

        // ======== Eventos ========
        private void FrmReporteSemanal_Load(object sender, EventArgs e)
        {
            CargarDatosEnGrid();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            ExportarCsv(_datos);
        }

        // ======== Lógica de carga y exportación ========
        private void CargarDatosEnGrid()
        {
            // Mapear Empleado -> fila de reporte (puede venir ya calculado desde FrmEmpleados)
            var lista = (_datos ?? new List<Empleado>())
                .Select(e => new ReportRow
                {
                    PrimerNombre = e.PrimerNombre,
                    ApellidoPaterno = e.ApellidoPaterno,
                    NumeroSeguroSocial = e.NumeroSeguroSocial,
                    Tipo = TipoToTexto(e.Tipo),
                    PagoSemanal = e.PagoSemanal,
                    Detalle = e.Detalle
                })
                .ToList();

            _bs.DataSource = lista;
        }

        private void ExportarCsv(List<Empleado> lista)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "reporte_semanal.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var lines = new List<string> { "Nombre,Apellido,NSS,Tipo,PagoSemanal,Detalle" };
                foreach (var e in (lista ?? new List<Empleado>()))
                {
                    lines.Add(string.Format("{0},{1},{2},{3},{4},{5}",
                        e.PrimerNombre,
                        e.ApellidoPaterno,
                        e.NumeroSeguroSocial,
                        TipoToTexto(e.Tipo),
                        e.PagoSemanal.ToString("N2"),
                        (e.Detalle ?? "").Replace(",", " ")
                    ));
                }

                File.WriteAllLines(sfd.FileName, lines, Encoding.UTF8);
                MessageBox.Show("Exportado.", "Reporte semanal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ======== Modelos auxiliares del grid ========
        private class ReportRow
        {
            public string PrimerNombre { get; set; }
            public string ApellidoPaterno { get; set; }
            public string NumeroSeguroSocial { get; set; }
            public string Tipo { get; set; }
            public decimal PagoSemanal { get; set; }
            public string Detalle { get; set; }
        }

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
