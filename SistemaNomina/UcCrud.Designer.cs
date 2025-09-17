namespace SistemaNomina
{
    partial class UcCrud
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnEditar = new System.Windows.Forms.TableLayoutPanel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnNuevo = new System.Windows.Forms.ToolStripButton();
            this.btnEditarr = new System.Windows.Forms.ToolStripButton();
            this.btnEliminar = new System.Windows.Forms.ToolStripButton();
            this.btnGuardar = new System.Windows.Forms.ToolStripButton();
            this.btnCancelar = new System.Windows.Forms.ToolStripButton();
            this.btnExportar = new System.Windows.Forms.ToolStripButton();
            this.txtBuscar = new System.Windows.Forms.ToolStripTextBox();
            this.btnBuscar = new System.Windows.Forms.ToolStripButton();
            this.pnlEditor = new System.Windows.Forms.Panel();
            this.gbEstado = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.gbComision = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nudTarifaComision = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.nudVentasBrutas = new System.Windows.Forms.NumericUpDown();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.gbPorHoras = new System.Windows.Forms.GroupBox();
            this.lblHorastrabajadas = new System.Windows.Forms.Label();
            this.nudHorasTrabajadas = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudSueldoPorHora = new System.Windows.Forms.NumericUpDown();
            this.gbAsalariadoComision = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.nudSalarioBase = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDown6 = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.numericUpDown7 = new System.Windows.Forms.NumericUpDown();
            this.gbAsalariado = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudSalarioSemanal = new System.Windows.Forms.NumericUpDown();
            this.gbDatosBasicos = new System.Windows.Forms.GroupBox();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNss = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.PrimerNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ApellidoPaterno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroSeguroSocial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.PagoSemanal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnEditar.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.pnlEditor.SuspendLayout();
            this.gbEstado.SuspendLayout();
            this.gbComision.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTarifaComision)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVentasBrutas)).BeginInit();
            this.gbPorHoras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHorasTrabajadas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSueldoPorHora)).BeginInit();
            this.gbAsalariadoComision.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalarioBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown7)).BeginInit();
            this.gbAsalariado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalarioSemanal)).BeginInit();
            this.gbDatosBasicos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEditar
            // 
            this.btnEditar.ColumnCount = 2;
            this.btnEditar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.btnEditar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 542F));
            this.btnEditar.Controls.Add(this.toolStrip1, 1, 0);
            this.btnEditar.Controls.Add(this.pnlEditor, 1, 1);
            this.btnEditar.Controls.Add(this.dgvDatos, 0, 1);
            this.btnEditar.Controls.Add(this.lblTitulo, 0, 0);
            this.btnEditar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnEditar.Location = new System.Drawing.Point(0, 2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.RowCount = 2;
            this.btnEditar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.btnEditar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.btnEditar.Size = new System.Drawing.Size(1232, 791);
            this.btnEditar.TabIndex = 0;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNuevo,
            this.btnEditarr,
            this.btnEliminar,
            this.btnGuardar,
            this.btnCancelar,
            this.btnExportar,
            this.txtBuscar,
            this.btnBuscar});
            this.toolStrip1.Location = new System.Drawing.Point(690, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(542, 71);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnNuevo
            // 
            this.btnNuevo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnNuevo.Image = global::SistemaNomina.Properties.Resources.ChatGPT_Image_13_sept_2025__15_35_38;
            this.btnNuevo.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(29, 68);
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnEditarr
            // 
            this.btnEditarr.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnEditarr.Image = global::SistemaNomina.Properties.Resources.ChatGPT_Image_13_sept_2025__15_36_17;
            this.btnEditarr.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnEditarr.Name = "btnEditarr";
            this.btnEditarr.Size = new System.Drawing.Size(29, 68);
            this.btnEditarr.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnEliminar.Image = global::SistemaNomina.Properties.Resources.icon_delete_distinct_24;
            this.btnEliminar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(29, 68);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnGuardar.Image = global::SistemaNomina.Properties.Resources.icon_save_24;
            this.btnGuardar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(29, 68);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnCancelar.Image = global::SistemaNomina.Properties.Resources.icon_cancel_24;
            this.btnCancelar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(29, 68);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnExportar.Image = global::SistemaNomina.Properties.Resources.icon_export_24;
            this.btnExportar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(29, 68);
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(100, 71);
            // 
            // btnBuscar
            // 
            this.btnBuscar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnBuscar.Image = global::SistemaNomina.Properties.Resources.ChatGPT_Image_13_sept_2025__15_40_23;
            this.btnBuscar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(29, 68);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // pnlEditor
            // 
            this.pnlEditor.Controls.Add(this.gbEstado);
            this.pnlEditor.Controls.Add(this.gbComision);
            this.pnlEditor.Controls.Add(this.gbPorHoras);
            this.pnlEditor.Controls.Add(this.gbAsalariadoComision);
            this.pnlEditor.Controls.Add(this.gbAsalariado);
            this.pnlEditor.Controls.Add(this.gbDatosBasicos);
            this.pnlEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditor.Location = new System.Drawing.Point(693, 74);
            this.pnlEditor.Name = "pnlEditor";
            this.pnlEditor.Size = new System.Drawing.Size(536, 714);
            this.pnlEditor.TabIndex = 3;
            // 
            // gbEstado
            // 
            this.gbEstado.Controls.Add(this.dateTimePicker1);
            this.gbEstado.Controls.Add(this.checkBox1);
            this.gbEstado.Controls.Add(this.label11);
            this.gbEstado.Controls.Add(this.label12);
            this.gbEstado.Location = new System.Drawing.Point(9, 582);
            this.gbEstado.Name = "gbEstado";
            this.gbEstado.Size = new System.Drawing.Size(513, 100);
            this.gbEstado.TabIndex = 3;
            this.gbEstado.TabStop = false;
            this.gbEstado.Text = "Estado";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(122, 56);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(252, 22);
            this.dateTimePicker1.TabIndex = 19;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(62, 27);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(95, 20);
            this.checkBox1.TabIndex = 18;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.CausesValidation = false;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(10, 61);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(106, 16);
            this.label11.TabIndex = 17;
            this.label11.Text = "Fecha ingreso";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 27);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(50, 16);
            this.label12.TabIndex = 16;
            this.label12.Text = "Activo";
            // 
            // gbComision
            // 
            this.gbComision.Controls.Add(this.label6);
            this.gbComision.Controls.Add(this.nudTarifaComision);
            this.gbComision.Controls.Add(this.label7);
            this.gbComision.Controls.Add(this.nudVentasBrutas);
            this.gbComision.Controls.Add(this.groupBox4);
            this.gbComision.Location = new System.Drawing.Point(3, 357);
            this.gbComision.Name = "gbComision";
            this.gbComision.Size = new System.Drawing.Size(519, 84);
            this.gbComision.TabIndex = 2;
            this.gbComision.TabStop = false;
            this.gbComision.Text = "Comision";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(16, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Tarifa comisión 0–1";
            // 
            // nudTarifaComision
            // 
            this.nudTarifaComision.DecimalPlaces = 2;
            this.nudTarifaComision.Location = new System.Drawing.Point(178, 48);
            this.nudTarifaComision.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudTarifaComision.Name = "nudTarifaComision";
            this.nudTarifaComision.Size = new System.Drawing.Size(120, 22);
            this.nudTarifaComision.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.CausesValidation = false;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(20, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 16);
            this.label7.TabIndex = 7;
            this.label7.Text = "Ventas brutas";
            // 
            // nudVentasBrutas
            // 
            this.nudVentasBrutas.DecimalPlaces = 2;
            this.nudVentasBrutas.Location = new System.Drawing.Point(178, 14);
            this.nudVentasBrutas.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudVentasBrutas.Name = "nudVentasBrutas";
            this.nudVentasBrutas.Size = new System.Drawing.Size(120, 22);
            this.nudVentasBrutas.TabIndex = 6;
            // 
            // groupBox4
            // 
            this.groupBox4.Location = new System.Drawing.Point(0, 97);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(200, 100);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "groupBox4";
            // 
            // gbPorHoras
            // 
            this.gbPorHoras.Controls.Add(this.lblHorastrabajadas);
            this.gbPorHoras.Controls.Add(this.nudHorasTrabajadas);
            this.gbPorHoras.Controls.Add(this.label5);
            this.gbPorHoras.Controls.Add(this.nudSueldoPorHora);
            this.gbPorHoras.Location = new System.Drawing.Point(0, 251);
            this.gbPorHoras.Name = "gbPorHoras";
            this.gbPorHoras.Size = new System.Drawing.Size(522, 100);
            this.gbPorHoras.TabIndex = 2;
            this.gbPorHoras.TabStop = false;
            this.gbPorHoras.Text = "Por Horas";
            // 
            // lblHorastrabajadas
            // 
            this.lblHorastrabajadas.AutoSize = true;
            this.lblHorastrabajadas.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorastrabajadas.Location = new System.Drawing.Point(6, 69);
            this.lblHorastrabajadas.Name = "lblHorastrabajadas";
            this.lblHorastrabajadas.Size = new System.Drawing.Size(128, 16);
            this.lblHorastrabajadas.TabIndex = 5;
            this.lblHorastrabajadas.Text = "Horas trabajadas";
            // 
            // nudHorasTrabajadas
            // 
            this.nudHorasTrabajadas.DecimalPlaces = 2;
            this.nudHorasTrabajadas.Location = new System.Drawing.Point(181, 67);
            this.nudHorasTrabajadas.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudHorasTrabajadas.Name = "nudHorasTrabajadas";
            this.nudHorasTrabajadas.Size = new System.Drawing.Size(120, 22);
            this.nudHorasTrabajadas.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "Sueldo por hora";
            // 
            // nudSueldoPorHora
            // 
            this.nudSueldoPorHora.DecimalPlaces = 2;
            this.nudSueldoPorHora.Location = new System.Drawing.Point(181, 33);
            this.nudSueldoPorHora.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSueldoPorHora.Name = "nudSueldoPorHora";
            this.nudSueldoPorHora.Size = new System.Drawing.Size(120, 22);
            this.nudSueldoPorHora.TabIndex = 2;
            // 
            // gbAsalariadoComision
            // 
            this.gbAsalariadoComision.Controls.Add(this.label10);
            this.gbAsalariadoComision.Controls.Add(this.nudSalarioBase);
            this.gbAsalariadoComision.Controls.Add(this.label8);
            this.gbAsalariadoComision.Controls.Add(this.numericUpDown6);
            this.gbAsalariadoComision.Controls.Add(this.label9);
            this.gbAsalariadoComision.Controls.Add(this.numericUpDown7);
            this.gbAsalariadoComision.Location = new System.Drawing.Point(7, 447);
            this.gbAsalariadoComision.Name = "gbAsalariadoComision";
            this.gbAsalariadoComision.Size = new System.Drawing.Size(515, 129);
            this.gbAsalariadoComision.TabIndex = 2;
            this.gbAsalariadoComision.TabStop = false;
            this.gbAsalariadoComision.Text = "Asalariado Comision";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.CausesValidation = false;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(12, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 16);
            this.label10.TabIndex = 15;
            this.label10.Text = "Salario base";
            // 
            // nudSalarioBase
            // 
            this.nudSalarioBase.DecimalPlaces = 2;
            this.nudSalarioBase.Location = new System.Drawing.Point(174, 89);
            this.nudSalarioBase.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSalarioBase.Name = "nudSalarioBase";
            this.nudSalarioBase.Size = new System.Drawing.Size(120, 22);
            this.nudSalarioBase.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(8, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(140, 16);
            this.label8.TabIndex = 13;
            this.label8.Text = "Tarifa comisión 0–1";
            // 
            // numericUpDown6
            // 
            this.numericUpDown6.DecimalPlaces = 2;
            this.numericUpDown6.Location = new System.Drawing.Point(174, 57);
            this.numericUpDown6.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDown6.Name = "numericUpDown6";
            this.numericUpDown6.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown6.TabIndex = 12;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.CausesValidation = false;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(12, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 16);
            this.label9.TabIndex = 11;
            this.label9.Text = "Ventas brutas";
            // 
            // numericUpDown7
            // 
            this.numericUpDown7.DecimalPlaces = 2;
            this.numericUpDown7.Location = new System.Drawing.Point(174, 23);
            this.numericUpDown7.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numericUpDown7.Name = "numericUpDown7";
            this.numericUpDown7.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown7.TabIndex = 10;
            // 
            // gbAsalariado
            // 
            this.gbAsalariado.Controls.Add(this.label4);
            this.gbAsalariado.Controls.Add(this.nudSalarioSemanal);
            this.gbAsalariado.Location = new System.Drawing.Point(3, 162);
            this.gbAsalariado.Name = "gbAsalariado";
            this.gbAsalariado.Size = new System.Drawing.Size(519, 83);
            this.gbAsalariado.TabIndex = 1;
            this.gbAsalariado.TabStop = false;
            this.gbAsalariado.Text = "Asalariado";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(1, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Salario semanal";
            // 
            // nudSalarioSemanal
            // 
            this.nudSalarioSemanal.DecimalPlaces = 2;
            this.nudSalarioSemanal.Location = new System.Drawing.Point(178, 45);
            this.nudSalarioSemanal.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudSalarioSemanal.Name = "nudSalarioSemanal";
            this.nudSalarioSemanal.Size = new System.Drawing.Size(120, 22);
            this.nudSalarioSemanal.TabIndex = 0;
            // 
            // gbDatosBasicos
            // 
            this.gbDatosBasicos.Controls.Add(this.cboTipo);
            this.gbDatosBasicos.Controls.Add(this.label3);
            this.gbDatosBasicos.Controls.Add(this.txtNss);
            this.gbDatosBasicos.Controls.Add(this.label2);
            this.gbDatosBasicos.Controls.Add(this.lblApellido);
            this.gbDatosBasicos.Controls.Add(this.lblNombre);
            this.gbDatosBasicos.Controls.Add(this.txtApellido);
            this.gbDatosBasicos.Controls.Add(this.txtNombre);
            this.gbDatosBasicos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbDatosBasicos.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.gbDatosBasicos.Location = new System.Drawing.Point(0, 0);
            this.gbDatosBasicos.Name = "gbDatosBasicos";
            this.gbDatosBasicos.Size = new System.Drawing.Size(536, 714);
            this.gbDatosBasicos.TabIndex = 0;
            this.gbDatosBasicos.TabStop = false;
            this.gbDatosBasicos.Text = "DatosBasicos";
            // 
            // cboTipo
            // 
            this.cboTipo.FormattingEnabled = true;
            this.cboTipo.Location = new System.Drawing.Point(81, 115);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(177, 24);
            this.cboTipo.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Tipo";
            // 
            // txtNss
            // 
            this.txtNss.Location = new System.Drawing.Point(81, 83);
            this.txtNss.Name = "txtNss";
            this.txtNss.Size = new System.Drawing.Size(312, 22);
            this.txtNss.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "NSS";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellido.Location = new System.Drawing.Point(6, 62);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(65, 16);
            this.lblApellido.TabIndex = 3;
            this.lblApellido.Text = "Apellido";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(6, 37);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(62, 16);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre";
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(81, 56);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(312, 22);
            this.txtApellido.TabIndex = 1;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(81, 33);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(312, 22);
            this.txtNombre.TabIndex = 0;
            // 
            // dgvDatos
            // 
            this.dgvDatos.AllowUserToAddRows = false;
            this.dgvDatos.AllowUserToDeleteRows = false;
            this.dgvDatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PrimerNombre,
            this.ApellidoPaterno,
            this.NumeroSeguroSocial,
            this.Tipo,
            this.PagoSemanal});
            this.dgvDatos.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvDatos.Location = new System.Drawing.Point(3, 74);
            this.dgvDatos.MultiSelect = false;
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.ReadOnly = true;
            this.dgvDatos.RowHeadersWidth = 51;
            this.dgvDatos.RowTemplate.Height = 24;
            this.dgvDatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDatos.Size = new System.Drawing.Size(684, 714);
            this.dgvDatos.TabIndex = 0;
            // 
            // PrimerNombre
            // 
            this.PrimerNombre.HeaderText = "Nombre";
            this.PrimerNombre.MinimumWidth = 6;
            this.PrimerNombre.Name = "PrimerNombre";
            this.PrimerNombre.ReadOnly = true;
            // 
            // ApellidoPaterno
            // 
            this.ApellidoPaterno.HeaderText = "Apellido";
            this.ApellidoPaterno.MinimumWidth = 6;
            this.ApellidoPaterno.Name = "ApellidoPaterno";
            this.ApellidoPaterno.ReadOnly = true;
            // 
            // NumeroSeguroSocial
            // 
            this.NumeroSeguroSocial.HeaderText = "Cedula";
            this.NumeroSeguroSocial.MinimumWidth = 6;
            this.NumeroSeguroSocial.Name = "NumeroSeguroSocial";
            this.NumeroSeguroSocial.ReadOnly = true;
            // 
            // Tipo
            // 
            this.Tipo.HeaderText = "Tipo";
            this.Tipo.MinimumWidth = 6;
            this.Tipo.Name = "Tipo";
            this.Tipo.ReadOnly = true;
            // 
            // PagoSemanal
            // 
            this.PagoSemanal.HeaderText = "Pago Semanal";
            this.PagoSemanal.MinimumWidth = 6;
            this.PagoSemanal.Name = "PagoSemanal";
            this.PagoSemanal.ReadOnly = true;
            this.PagoSemanal.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.PagoSemanal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(3, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(684, 29);
            this.lblTitulo.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // UcCrud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.btnEditar);
            this.Name = "UcCrud";
            this.Size = new System.Drawing.Size(1232, 793);
            this.btnEditar.ResumeLayout(false);
            this.btnEditar.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.pnlEditor.ResumeLayout(false);
            this.gbEstado.ResumeLayout(false);
            this.gbEstado.PerformLayout();
            this.gbComision.ResumeLayout(false);
            this.gbComision.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTarifaComision)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVentasBrutas)).EndInit();
            this.gbPorHoras.ResumeLayout(false);
            this.gbPorHoras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHorasTrabajadas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSueldoPorHora)).EndInit();
            this.gbAsalariadoComision.ResumeLayout(false);
            this.gbAsalariadoComision.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalarioBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown7)).EndInit();
            this.gbAsalariado.ResumeLayout(false);
            this.gbAsalariado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalarioSemanal)).EndInit();
            this.gbDatosBasicos.ResumeLayout(false);
            this.gbDatosBasicos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel btnEditar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnNuevo;
        private System.Windows.Forms.ToolStripButton btnEditarr;
        private System.Windows.Forms.ToolStripButton btnEliminar;
        private System.Windows.Forms.ToolStripButton btnGuardar;
        private System.Windows.Forms.ToolStripButton btnCancelar;
        private System.Windows.Forms.ToolStripButton btnExportar;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.ToolStripTextBox txtBuscar;
        private System.Windows.Forms.ToolStripButton btnBuscar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.GroupBox gbDatosBasicos;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNss;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox gbComision;
        private System.Windows.Forms.GroupBox gbPorHoras;
        private System.Windows.Forms.GroupBox gbAsalariadoComision;
        private System.Windows.Forms.GroupBox gbAsalariado;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudSalarioSemanal;
        private System.Windows.Forms.Label lblHorastrabajadas;
        private System.Windows.Forms.NumericUpDown nudHorasTrabajadas;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudSueldoPorHora;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nudTarifaComision;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudVentasBrutas;
        private System.Windows.Forms.GroupBox gbEstado;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudSalarioBase;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDown6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numericUpDown7;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrimerNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ApellidoPaterno;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroSeguroSocial;
        private System.Windows.Forms.DataGridViewComboBoxColumn Tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn PagoSemanal;
    }
}
