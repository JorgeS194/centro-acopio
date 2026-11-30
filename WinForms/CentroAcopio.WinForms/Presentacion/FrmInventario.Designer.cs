#nullable disable

namespace CentroAcopio.WinForms.Presentacion
{
    partial class FrmInventario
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
            this.lbTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.btConsultar = new System.Windows.Forms.Button();
            this.btQuitarFiltro = new System.Windows.Forms.Button();
            this.lbResultados = new System.Windows.Forms.Label();
            this.grilla = new System.Windows.Forms.DataGridView();
            this.btCerrar = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Size = new System.Drawing.Size(900, 90);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlEncabezado_Paint);
            // 
            // lbTipo
            // 
            this.lbTipo.AutoSize = true;
            this.lbTipo.Location = new System.Drawing.Point(20, 114);
            this.lbTipo.Size = new System.Drawing.Size(34, 17);
            this.lbTipo.Text = "Tipo:";
            this.lbTipo.Name = "lbTipo";
            this.lbTipo.TabIndex = 1;
            // 
            // cmbTipo
            // 
            this.cmbTipo.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(70, 110);
            this.cmbTipo.Size = new System.Drawing.Size(200, 26);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.TabIndex = 2;
            // 
            // btConsultar
            // 
            this.btConsultar.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btConsultar.FlatAppearance.BorderSize = 0;
            this.btConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btConsultar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btConsultar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btConsultar.Location = new System.Drawing.Point(290, 106);
            this.btConsultar.Size = new System.Drawing.Size(130, 34);
            this.btConsultar.Text = "Consultar";
            this.btConsultar.UseVisualStyleBackColor = false;
            this.btConsultar.Name = "btConsultar";
            this.btConsultar.TabIndex = 3;
            this.btConsultar.Click += new System.EventHandler(this.btConsultar_Click);
            // 
            // btQuitarFiltro
            // 
            this.btQuitarFiltro.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btQuitarFiltro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btQuitarFiltro.FlatAppearance.BorderSize = 0;
            this.btQuitarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btQuitarFiltro.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btQuitarFiltro.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btQuitarFiltro.Location = new System.Drawing.Point(430, 106);
            this.btQuitarFiltro.Size = new System.Drawing.Size(130, 34);
            this.btQuitarFiltro.Text = "Quitar filtro";
            this.btQuitarFiltro.UseVisualStyleBackColor = false;
            this.btQuitarFiltro.Name = "btQuitarFiltro";
            this.btQuitarFiltro.TabIndex = 4;
            this.btQuitarFiltro.Click += new System.EventHandler(this.btQuitarFiltro_Click);
            // 
            // lbResultados
            // 
            this.lbResultados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbResultados.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lbResultados.Location = new System.Drawing.Point(580, 112);
            this.lbResultados.Size = new System.Drawing.Size(300, 24);
            this.lbResultados.Text = "";
            this.lbResultados.Name = "lbResultados";
            this.lbResultados.TabIndex = 5;
            // 
            // grilla
            // 
            this.grilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grilla.Location = new System.Drawing.Point(20, 152);
            this.grilla.RowHeadersWidth = 51;
            this.grilla.Size = new System.Drawing.Size(860, 388);
            this.grilla.Name = "grilla";
            this.grilla.TabIndex = 6;
            // 
            // btCerrar
            // 
            this.btCerrar.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btCerrar.FlatAppearance.BorderSize = 0;
            this.btCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCerrar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCerrar.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btCerrar.Location = new System.Drawing.Point(730, 550);
            this.btCerrar.Size = new System.Drawing.Size(150, 36);
            this.btCerrar.Text = "Cerrar";
            this.btCerrar.UseVisualStyleBackColor = false;
            this.btCerrar.Name = "btCerrar";
            this.btCerrar.TabIndex = 7;
            this.btCerrar.Click += new System.EventHandler(this.btCerrar_Click);
            // 
            // FrmInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(232, 244, 242);
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btCerrar);
            this.Controls.Add(this.grilla);
            this.Controls.Add(this.lbResultados);
            this.Controls.Add(this.btQuitarFiltro);
            this.Controls.Add(this.btConsultar);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.lbTipo);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmInventario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Centro de Acopio - Inventario";
            this.Load += new System.EventHandler(this.FrmInventario_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lbTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Button btConsultar;
        private System.Windows.Forms.Button btQuitarFiltro;
        private System.Windows.Forms.Label lbResultados;
        private System.Windows.Forms.DataGridView grilla;
        private System.Windows.Forms.Button btCerrar;
    }
}
