#nullable disable

namespace CentroAcopio.WinForms.Presentacion
{
    partial class FrmReportes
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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.tabReportes = new System.Windows.Forms.TabControl();
            this.tpTotales = new System.Windows.Forms.TabPage();
            this.btConsultarTotales = new System.Windows.Forms.Button();
            this.lbTotalGeneral = new System.Windows.Forms.Label();
            this.dgvTotales = new System.Windows.Forms.DataGridView();
            this.tpPorTipo = new System.Windows.Forms.TabPage();
            this.lbTipoReporte = new System.Windows.Forms.Label();
            this.cmbTipoReporte = new System.Windows.Forms.ComboBox();
            this.btConsultarTipo = new System.Windows.Forms.Button();
            this.lbResultadosTipo = new System.Windows.Forms.Label();
            this.dgvPorTipo = new System.Windows.Forms.DataGridView();
            this.tpRopa = new System.Windows.Forms.TabPage();
            this.lbTallaFiltro = new System.Windows.Forms.Label();
            this.cmbTallaFiltro = new System.Windows.Forms.ComboBox();
            this.lbSexoFiltro = new System.Windows.Forms.Label();
            this.cmbSexoFiltro = new System.Windows.Forms.ComboBox();
            this.btConsultarRopa = new System.Windows.Forms.Button();
            this.lbResultadosRopa = new System.Windows.Forms.Label();
            this.dgvRopa = new System.Windows.Forms.DataGridView();
            this.tpMovimientos = new System.Windows.Forms.TabPage();
            this.lbDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lbHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btConsultarMovimientos = new System.Windows.Forms.Button();
            this.lbResultadosMovimientos = new System.Windows.Forms.Label();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();
            this.btCerrar = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.tabReportes.SuspendLayout();
            this.tpTotales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotales)).BeginInit();
            this.tpPorTipo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPorTipo)).BeginInit();
            this.tpRopa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRopa)).BeginInit();
            this.tpMovimientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Size = new System.Drawing.Size(1000, 90);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlEncabezado_Paint);
            // 
            // tabReportes
            // 
            this.tabReportes.Controls.Add(this.tpMovimientos);
            this.tabReportes.Controls.Add(this.tpRopa);
            this.tabReportes.Controls.Add(this.tpPorTipo);
            this.tabReportes.Controls.Add(this.tpTotales);
            this.tabReportes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabReportes.Location = new System.Drawing.Point(20, 104);
            this.tabReportes.SelectedIndex = 0;
            this.tabReportes.Size = new System.Drawing.Size(960, 440);
            this.tabReportes.Name = "tabReportes";
            this.tabReportes.TabIndex = 1;
            // 
            // tpTotales
            // 
            this.tpTotales.Controls.Add(this.dgvTotales);
            this.tpTotales.Controls.Add(this.lbTotalGeneral);
            this.tpTotales.Controls.Add(this.btConsultarTotales);
            this.tpTotales.BackColor = System.Drawing.Color.White;
            this.tpTotales.Location = new System.Drawing.Point(4, 30);
            this.tpTotales.Padding = new System.Windows.Forms.Padding(3);
            this.tpTotales.Size = new System.Drawing.Size(952, 406);
            this.tpTotales.Text = "Total por tipo";
            this.tpTotales.Name = "tpTotales";
            this.tpTotales.TabIndex = 0;
            // 
            // btConsultarTotales
            // 
            this.btConsultarTotales.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btConsultarTotales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsultarTotales.FlatAppearance.BorderSize = 0;
            this.btConsultarTotales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsultarTotales.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsultarTotales.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btConsultarTotales.Location = new System.Drawing.Point(16, 14);
            this.btConsultarTotales.Size = new System.Drawing.Size(170, 34);
            this.btConsultarTotales.Text = "Consultar totales";
            this.btConsultarTotales.UseVisualStyleBackColor = false;
            this.btConsultarTotales.Name = "btConsultarTotales";
            this.btConsultarTotales.TabIndex = 0;
            this.btConsultarTotales.Click += new System.EventHandler(this.btConsultarTotales_Click);
            // 
            // lbTotalGeneral
            // 
            this.lbTotalGeneral.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalGeneral.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lbTotalGeneral.Location = new System.Drawing.Point(200, 20);
            this.lbTotalGeneral.Size = new System.Drawing.Size(700, 24);
            this.lbTotalGeneral.Text = "";
            this.lbTotalGeneral.Name = "lbTotalGeneral";
            this.lbTotalGeneral.TabIndex = 1;
            // 
            // dgvTotales
            // 
            this.dgvTotales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTotales.Location = new System.Drawing.Point(16, 62);
            this.dgvTotales.RowHeadersWidth = 51;
            this.dgvTotales.Size = new System.Drawing.Size(920, 330);
            this.dgvTotales.Name = "dgvTotales";
            this.dgvTotales.TabIndex = 2;
            // 
            // tpPorTipo
            // 
            this.tpPorTipo.Controls.Add(this.dgvPorTipo);
            this.tpPorTipo.Controls.Add(this.lbResultadosTipo);
            this.tpPorTipo.Controls.Add(this.btConsultarTipo);
            this.tpPorTipo.Controls.Add(this.cmbTipoReporte);
            this.tpPorTipo.Controls.Add(this.lbTipoReporte);
            this.tpPorTipo.BackColor = System.Drawing.Color.White;
            this.tpPorTipo.Location = new System.Drawing.Point(4, 30);
            this.tpPorTipo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPorTipo.Size = new System.Drawing.Size(952, 406);
            this.tpPorTipo.Text = "Donaciones por tipo";
            this.tpPorTipo.Name = "tpPorTipo";
            this.tpPorTipo.TabIndex = 1;
            // 
            // lbTipoReporte
            // 
            this.lbTipoReporte.AutoSize = true;
            this.lbTipoReporte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTipoReporte.Location = new System.Drawing.Point(16, 22);
            this.lbTipoReporte.Size = new System.Drawing.Size(116, 19);
            this.lbTipoReporte.Text = "Tipo de donación:";
            this.lbTipoReporte.Name = "lbTipoReporte";
            this.lbTipoReporte.TabIndex = 0;
            // 
            // cmbTipoReporte
            // 
            this.cmbTipoReporte.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbTipoReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTipoReporte.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipoReporte.FormattingEnabled = true;
            this.cmbTipoReporte.Location = new System.Drawing.Point(150, 18);
            this.cmbTipoReporte.Size = new System.Drawing.Size(200, 26);
            this.cmbTipoReporte.Name = "cmbTipoReporte";
            this.cmbTipoReporte.TabIndex = 1;
            // 
            // btConsultarTipo
            // 
            this.btConsultarTipo.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btConsultarTipo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsultarTipo.FlatAppearance.BorderSize = 0;
            this.btConsultarTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsultarTipo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsultarTipo.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btConsultarTipo.Location = new System.Drawing.Point(370, 14);
            this.btConsultarTipo.Size = new System.Drawing.Size(150, 34);
            this.btConsultarTipo.Text = "Consultar";
            this.btConsultarTipo.UseVisualStyleBackColor = false;
            this.btConsultarTipo.Name = "btConsultarTipo";
            this.btConsultarTipo.TabIndex = 2;
            this.btConsultarTipo.Click += new System.EventHandler(this.btConsultarTipo_Click);
            // 
            // lbResultadosTipo
            // 
            this.lbResultadosTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResultadosTipo.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lbResultadosTipo.Location = new System.Drawing.Point(536, 20);
            this.lbResultadosTipo.Size = new System.Drawing.Size(400, 24);
            this.lbResultadosTipo.Text = "";
            this.lbResultadosTipo.Name = "lbResultadosTipo";
            this.lbResultadosTipo.TabIndex = 3;
            // 
            // dgvPorTipo
            // 
            this.dgvPorTipo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPorTipo.Location = new System.Drawing.Point(16, 62);
            this.dgvPorTipo.RowHeadersWidth = 51;
            this.dgvPorTipo.Size = new System.Drawing.Size(920, 330);
            this.dgvPorTipo.Name = "dgvPorTipo";
            this.dgvPorTipo.TabIndex = 4;
            // 
            // tpRopa
            // 
            this.tpRopa.Controls.Add(this.dgvRopa);
            this.tpRopa.Controls.Add(this.lbResultadosRopa);
            this.tpRopa.Controls.Add(this.btConsultarRopa);
            this.tpRopa.Controls.Add(this.cmbSexoFiltro);
            this.tpRopa.Controls.Add(this.lbSexoFiltro);
            this.tpRopa.Controls.Add(this.cmbTallaFiltro);
            this.tpRopa.Controls.Add(this.lbTallaFiltro);
            this.tpRopa.BackColor = System.Drawing.Color.White;
            this.tpRopa.Location = new System.Drawing.Point(4, 30);
            this.tpRopa.Padding = new System.Windows.Forms.Padding(3);
            this.tpRopa.Size = new System.Drawing.Size(952, 406);
            this.tpRopa.Text = "Ropa por talla y sexo";
            this.tpRopa.Name = "tpRopa";
            this.tpRopa.TabIndex = 2;
            // 
            // lbTallaFiltro
            // 
            this.lbTallaFiltro.AutoSize = true;
            this.lbTallaFiltro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTallaFiltro.Location = new System.Drawing.Point(16, 22);
            this.lbTallaFiltro.Size = new System.Drawing.Size(40, 19);
            this.lbTallaFiltro.Text = "Talla:";
            this.lbTallaFiltro.Name = "lbTallaFiltro";
            this.lbTallaFiltro.TabIndex = 0;
            // 
            // cmbTallaFiltro
            // 
            this.cmbTallaFiltro.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbTallaFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTallaFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTallaFiltro.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTallaFiltro.FormattingEnabled = true;
            this.cmbTallaFiltro.Location = new System.Drawing.Point(66, 18);
            this.cmbTallaFiltro.Size = new System.Drawing.Size(100, 26);
            this.cmbTallaFiltro.Name = "cmbTallaFiltro";
            this.cmbTallaFiltro.TabIndex = 1;
            // 
            // lbSexoFiltro
            // 
            this.lbSexoFiltro.AutoSize = true;
            this.lbSexoFiltro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSexoFiltro.Location = new System.Drawing.Point(190, 22);
            this.lbSexoFiltro.Size = new System.Drawing.Size(38, 19);
            this.lbSexoFiltro.Text = "Sexo:";
            this.lbSexoFiltro.Name = "lbSexoFiltro";
            this.lbSexoFiltro.TabIndex = 2;
            // 
            // cmbSexoFiltro
            // 
            this.cmbSexoFiltro.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbSexoFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexoFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSexoFiltro.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSexoFiltro.FormattingEnabled = true;
            this.cmbSexoFiltro.Location = new System.Drawing.Point(240, 18);
            this.cmbSexoFiltro.Size = new System.Drawing.Size(120, 26);
            this.cmbSexoFiltro.Name = "cmbSexoFiltro";
            this.cmbSexoFiltro.TabIndex = 3;
            // 
            // btConsultarRopa
            // 
            this.btConsultarRopa.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btConsultarRopa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsultarRopa.FlatAppearance.BorderSize = 0;
            this.btConsultarRopa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsultarRopa.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsultarRopa.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btConsultarRopa.Location = new System.Drawing.Point(380, 14);
            this.btConsultarRopa.Size = new System.Drawing.Size(150, 34);
            this.btConsultarRopa.Text = "Consultar";
            this.btConsultarRopa.UseVisualStyleBackColor = false;
            this.btConsultarRopa.Name = "btConsultarRopa";
            this.btConsultarRopa.TabIndex = 4;
            this.btConsultarRopa.Click += new System.EventHandler(this.btConsultarRopa_Click);
            // 
            // lbResultadosRopa
            // 
            this.lbResultadosRopa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResultadosRopa.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lbResultadosRopa.Location = new System.Drawing.Point(546, 20);
            this.lbResultadosRopa.Size = new System.Drawing.Size(390, 24);
            this.lbResultadosRopa.Text = "";
            this.lbResultadosRopa.Name = "lbResultadosRopa";
            this.lbResultadosRopa.TabIndex = 5;
            // 
            // dgvRopa
            // 
            this.dgvRopa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRopa.Location = new System.Drawing.Point(16, 62);
            this.dgvRopa.RowHeadersWidth = 51;
            this.dgvRopa.Size = new System.Drawing.Size(920, 330);
            this.dgvRopa.Name = "dgvRopa";
            this.dgvRopa.TabIndex = 6;
            // 
            // tpMovimientos
            // 
            this.tpMovimientos.Controls.Add(this.dgvMovimientos);
            this.tpMovimientos.Controls.Add(this.lbResultadosMovimientos);
            this.tpMovimientos.Controls.Add(this.btConsultarMovimientos);
            this.tpMovimientos.Controls.Add(this.dtpHasta);
            this.tpMovimientos.Controls.Add(this.lbHasta);
            this.tpMovimientos.Controls.Add(this.dtpDesde);
            this.tpMovimientos.Controls.Add(this.lbDesde);
            this.tpMovimientos.BackColor = System.Drawing.Color.White;
            this.tpMovimientos.Location = new System.Drawing.Point(4, 30);
            this.tpMovimientos.Padding = new System.Windows.Forms.Padding(3);
            this.tpMovimientos.Size = new System.Drawing.Size(952, 406);
            this.tpMovimientos.Text = "Movimientos";
            this.tpMovimientos.Name = "tpMovimientos";
            this.tpMovimientos.TabIndex = 3;
            // 
            // lbDesde
            // 
            this.lbDesde.AutoSize = true;
            this.lbDesde.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDesde.Location = new System.Drawing.Point(16, 22);
            this.lbDesde.Size = new System.Drawing.Size(48, 19);
            this.lbDesde.Text = "Desde:";
            this.lbDesde.Name = "lbDesde";
            this.lbDesde.TabIndex = 0;
            // 
            // dtpDesde
            // 
            this.dtpDesde.Checked = false;
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(70, 18);
            this.dtpDesde.ShowCheckBox = true;
            this.dtpDesde.Size = new System.Drawing.Size(150, 26);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.TabIndex = 1;
            // 
            // lbHasta
            // 
            this.lbHasta.AutoSize = true;
            this.lbHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHasta.Location = new System.Drawing.Point(240, 22);
            this.lbHasta.Size = new System.Drawing.Size(46, 19);
            this.lbHasta.Text = "Hasta:";
            this.lbHasta.Name = "lbHasta";
            this.lbHasta.TabIndex = 2;
            // 
            // dtpHasta
            // 
            this.dtpHasta.Checked = false;
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(294, 18);
            this.dtpHasta.ShowCheckBox = true;
            this.dtpHasta.Size = new System.Drawing.Size(150, 26);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.TabIndex = 3;
            // 
            // btConsultarMovimientos
            // 
            this.btConsultarMovimientos.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btConsultarMovimientos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsultarMovimientos.FlatAppearance.BorderSize = 0;
            this.btConsultarMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsultarMovimientos.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsultarMovimientos.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btConsultarMovimientos.Location = new System.Drawing.Point(464, 14);
            this.btConsultarMovimientos.Size = new System.Drawing.Size(150, 34);
            this.btConsultarMovimientos.Text = "Consultar";
            this.btConsultarMovimientos.UseVisualStyleBackColor = false;
            this.btConsultarMovimientos.Name = "btConsultarMovimientos";
            this.btConsultarMovimientos.TabIndex = 4;
            this.btConsultarMovimientos.Click += new System.EventHandler(this.btConsultarMovimientos_Click);
            // 
            // lbResultadosMovimientos
            // 
            this.lbResultadosMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResultadosMovimientos.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lbResultadosMovimientos.Location = new System.Drawing.Point(630, 20);
            this.lbResultadosMovimientos.Size = new System.Drawing.Size(306, 24);
            this.lbResultadosMovimientos.Text = "";
            this.lbResultadosMovimientos.Name = "lbResultadosMovimientos";
            this.lbResultadosMovimientos.TabIndex = 5;
            // 
            // dgvMovimientos
            // 
            this.dgvMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimientos.Location = new System.Drawing.Point(16, 62);
            this.dgvMovimientos.RowHeadersWidth = 51;
            this.dgvMovimientos.Size = new System.Drawing.Size(920, 330);
            this.dgvMovimientos.Name = "dgvMovimientos";
            this.dgvMovimientos.TabIndex = 6;
            // 
            // btCerrar
            // 
            this.btCerrar.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btCerrar.FlatAppearance.BorderSize = 0;
            this.btCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCerrar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCerrar.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btCerrar.Location = new System.Drawing.Point(830, 556);
            this.btCerrar.Size = new System.Drawing.Size(150, 36);
            this.btCerrar.Text = "Cerrar";
            this.btCerrar.UseVisualStyleBackColor = false;
            this.btCerrar.Name = "btCerrar";
            this.btCerrar.TabIndex = 2;
            this.btCerrar.Click += new System.EventHandler(this.btCerrar_Click);
            // 
            // FrmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(232, 244, 242);
            this.ClientSize = new System.Drawing.Size(1000, 612);
            this.Controls.Add(this.btCerrar);
            this.Controls.Add(this.tabReportes);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Centro de Acopio - Reportes";
            this.Load += new System.EventHandler(this.FrmReportes_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.tabReportes.ResumeLayout(false);
            this.tpTotales.ResumeLayout(false);
            this.tpTotales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotales)).EndInit();
            this.tpPorTipo.ResumeLayout(false);
            this.tpPorTipo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPorTipo)).EndInit();
            this.tpRopa.ResumeLayout(false);
            this.tpRopa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRopa)).EndInit();
            this.tpMovimientos.ResumeLayout(false);
            this.tpMovimientos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.TabControl tabReportes;
        private System.Windows.Forms.TabPage tpTotales;
        private System.Windows.Forms.Button btConsultarTotales;
        private System.Windows.Forms.Label lbTotalGeneral;
        private System.Windows.Forms.DataGridView dgvTotales;
        private System.Windows.Forms.TabPage tpPorTipo;
        private System.Windows.Forms.Label lbTipoReporte;
        private System.Windows.Forms.ComboBox cmbTipoReporte;
        private System.Windows.Forms.Button btConsultarTipo;
        private System.Windows.Forms.Label lbResultadosTipo;
        private System.Windows.Forms.DataGridView dgvPorTipo;
        private System.Windows.Forms.TabPage tpRopa;
        private System.Windows.Forms.Label lbTallaFiltro;
        private System.Windows.Forms.ComboBox cmbTallaFiltro;
        private System.Windows.Forms.Label lbSexoFiltro;
        private System.Windows.Forms.ComboBox cmbSexoFiltro;
        private System.Windows.Forms.Button btConsultarRopa;
        private System.Windows.Forms.Label lbResultadosRopa;
        private System.Windows.Forms.DataGridView dgvRopa;
        private System.Windows.Forms.TabPage tpMovimientos;
        private System.Windows.Forms.Label lbDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lbHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btConsultarMovimientos;
        private System.Windows.Forms.Label lbResultadosMovimientos;
        private System.Windows.Forms.DataGridView dgvMovimientos;
        private System.Windows.Forms.Button btCerrar;
    }
}
