#nullable disable

namespace CentroAcopio.WinForms.Presentacion
{
    partial class FrmDonaciones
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
            this.pnlDatos = new System.Windows.Forms.Panel();
            this.lbTituloDatos = new System.Windows.Forms.Label();
            this.lbTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lbProducto = new System.Windows.Forms.Label();
            this.cmbProducto = new System.Windows.Forms.ComboBox();
            this.lbDonante = new System.Windows.Forms.Label();
            this.cmbDonante = new System.Windows.Forms.ComboBox();
            this.lbCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.lbDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.pnlRopa = new System.Windows.Forms.Panel();
            this.lbTituloRopa = new System.Windows.Forms.Label();
            this.lbTalla = new System.Windows.Forms.Label();
            this.cmbTalla = new System.Windows.Forms.ComboBox();
            this.lbGrupoEdad = new System.Windows.Forms.Label();
            this.cmbGrupoEdad = new System.Windows.Forms.ComboBox();
            this.lbSexo = new System.Windows.Forms.Label();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.btGuardar = new System.Windows.Forms.Button();
            this.btLimpiar = new System.Windows.Forms.Button();
            this.btEliminar = new System.Windows.Forms.Button();
            this.btCerrar = new System.Windows.Forms.Button();
            this.grilla = new System.Windows.Forms.DataGridView();
            this.pnlEncabezado.SuspendLayout();
            this.pnlDatos.SuspendLayout();
            this.pnlRopa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).BeginInit();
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
            // pnlDatos
            // 
            this.pnlDatos.Controls.Add(this.txtDescripcion);
            this.pnlDatos.Controls.Add(this.lbDescripcion);
            this.pnlDatos.Controls.Add(this.txtCantidad);
            this.pnlDatos.Controls.Add(this.lbCantidad);
            this.pnlDatos.Controls.Add(this.cmbDonante);
            this.pnlDatos.Controls.Add(this.lbDonante);
            this.pnlDatos.Controls.Add(this.cmbProducto);
            this.pnlDatos.Controls.Add(this.lbProducto);
            this.pnlDatos.Controls.Add(this.cmbTipo);
            this.pnlDatos.Controls.Add(this.lbTipo);
            this.pnlDatos.Controls.Add(this.lbTituloDatos);
            this.pnlDatos.BackColor = System.Drawing.Color.White;
            this.pnlDatos.Location = new System.Drawing.Point(20, 104);
            this.pnlDatos.Size = new System.Drawing.Size(610, 200);
            this.pnlDatos.Name = "pnlDatos";
            this.pnlDatos.TabIndex = 1;
            this.pnlDatos.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDatos_Paint);
            // 
            // lbTituloDatos
            // 
            this.lbTituloDatos.AutoSize = true;
            this.lbTituloDatos.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTituloDatos.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lbTituloDatos.Location = new System.Drawing.Point(16, 14);
            this.lbTituloDatos.Size = new System.Drawing.Size(150, 20);
            this.lbTituloDatos.Text = "DATOS DE LA DONACIÓN";
            this.lbTituloDatos.Name = "lbTituloDatos";
            this.lbTituloDatos.TabIndex = 0;
            // 
            // lbTipo
            // 
            this.lbTipo.AutoSize = true;
            this.lbTipo.Location = new System.Drawing.Point(16, 50);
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
            this.cmbTipo.Location = new System.Drawing.Point(110, 46);
            this.cmbTipo.Size = new System.Drawing.Size(170, 26);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.TabIndex = 2;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lbProducto
            // 
            this.lbProducto.AutoSize = true;
            this.lbProducto.Location = new System.Drawing.Point(300, 50);
            this.lbProducto.Size = new System.Drawing.Size(62, 17);
            this.lbProducto.Text = "Producto:";
            this.lbProducto.Name = "lbProducto";
            this.lbProducto.TabIndex = 3;
            // 
            // cmbProducto
            // 
            this.cmbProducto.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbProducto.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProducto.FormattingEnabled = true;
            this.cmbProducto.Location = new System.Drawing.Point(385, 46);
            this.cmbProducto.Size = new System.Drawing.Size(205, 26);
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.TabIndex = 4;
            // 
            // lbDonante
            // 
            this.lbDonante.AutoSize = true;
            this.lbDonante.Location = new System.Drawing.Point(16, 90);
            this.lbDonante.Size = new System.Drawing.Size(80, 17);
            this.lbDonante.Text = "Donante:";
            this.lbDonante.Name = "lbDonante";
            this.lbDonante.TabIndex = 5;
            // 
            // cmbDonante
            // 
            this.cmbDonante.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbDonante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDonante.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDonante.FormattingEnabled = true;
            this.cmbDonante.Location = new System.Drawing.Point(110, 86);
            this.cmbDonante.Size = new System.Drawing.Size(170, 26);
            this.cmbDonante.Name = "cmbDonante";
            this.cmbDonante.TabIndex = 6;
            // 
            // lbCantidad
            // 
            this.lbCantidad.AutoSize = true;
            this.lbCantidad.Location = new System.Drawing.Point(300, 90);
            this.lbCantidad.Size = new System.Drawing.Size(58, 17);
            this.lbCantidad.Text = "Cantidad:";
            this.lbCantidad.Name = "lbCantidad";
            this.lbCantidad.TabIndex = 7;
            // 
            // txtCantidad
            // 
            this.txtCantidad.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.txtCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCantidad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCantidad.Location = new System.Drawing.Point(385, 86);
            this.txtCantidad.MaxLength = 5;
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(100, 26);
            this.txtCantidad.TabIndex = 8;
            this.txtCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCantidad_KeyPress);
            // 
            // lbDescripcion
            // 
            this.lbDescripcion.AutoSize = true;
            this.lbDescripcion.Location = new System.Drawing.Point(16, 130);
            this.lbDescripcion.Size = new System.Drawing.Size(75, 17);
            this.lbDescripcion.Text = "Descripción:";
            this.lbDescripcion.Name = "lbDescripcion";
            this.lbDescripcion.TabIndex = 9;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.txtDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripcion.Location = new System.Drawing.Point(110, 126);
            this.txtDescripcion.MaxLength = 250;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.Size = new System.Drawing.Size(480, 58);
            this.txtDescripcion.TabIndex = 10;
            this.txtDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDescripcion_KeyPress);
            // 
            // pnlRopa
            // 
            this.pnlRopa.Controls.Add(this.cmbSexo);
            this.pnlRopa.Controls.Add(this.lbSexo);
            this.pnlRopa.Controls.Add(this.cmbGrupoEdad);
            this.pnlRopa.Controls.Add(this.lbGrupoEdad);
            this.pnlRopa.Controls.Add(this.cmbTalla);
            this.pnlRopa.Controls.Add(this.lbTalla);
            this.pnlRopa.Controls.Add(this.lbTituloRopa);
            this.pnlRopa.BackColor = System.Drawing.Color.White;
            this.pnlRopa.Location = new System.Drawing.Point(650, 104);
            this.pnlRopa.Size = new System.Drawing.Size(330, 200);
            this.pnlRopa.Visible = false;
            this.pnlRopa.Name = "pnlRopa";
            this.pnlRopa.TabIndex = 2;
            this.pnlRopa.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRopa_Paint);
            // 
            // lbTituloRopa
            // 
            this.lbTituloRopa.AutoSize = true;
            this.lbTituloRopa.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTituloRopa.ForeColor = System.Drawing.Color.FromArgb(230, 126, 0);
            this.lbTituloRopa.Location = new System.Drawing.Point(16, 14);
            this.lbTituloRopa.Size = new System.Drawing.Size(150, 20);
            this.lbTituloRopa.Text = "DATOS DE LA PRENDA";
            this.lbTituloRopa.Name = "lbTituloRopa";
            this.lbTituloRopa.TabIndex = 0;
            // 
            // lbTalla
            // 
            this.lbTalla.AutoSize = true;
            this.lbTalla.Location = new System.Drawing.Point(16, 50);
            this.lbTalla.Size = new System.Drawing.Size(37, 17);
            this.lbTalla.Text = "Talla:";
            this.lbTalla.Name = "lbTalla";
            this.lbTalla.TabIndex = 1;
            // 
            // cmbTalla
            // 
            this.cmbTalla.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbTalla.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTalla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTalla.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTalla.FormattingEnabled = true;
            this.cmbTalla.Location = new System.Drawing.Point(110, 46);
            this.cmbTalla.Size = new System.Drawing.Size(150, 26);
            this.cmbTalla.Name = "cmbTalla";
            this.cmbTalla.TabIndex = 2;
            // 
            // lbGrupoEdad
            // 
            this.lbGrupoEdad.AutoSize = true;
            this.lbGrupoEdad.Location = new System.Drawing.Point(16, 90);
            this.lbGrupoEdad.Size = new System.Drawing.Size(62, 17);
            this.lbGrupoEdad.Text = "Prenda de:";
            this.lbGrupoEdad.Name = "lbGrupoEdad";
            this.lbGrupoEdad.TabIndex = 3;
            // 
            // cmbGrupoEdad
            // 
            this.cmbGrupoEdad.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbGrupoEdad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrupoEdad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGrupoEdad.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGrupoEdad.FormattingEnabled = true;
            this.cmbGrupoEdad.Location = new System.Drawing.Point(110, 86);
            this.cmbGrupoEdad.Size = new System.Drawing.Size(150, 26);
            this.cmbGrupoEdad.Name = "cmbGrupoEdad";
            this.cmbGrupoEdad.TabIndex = 4;
            // 
            // lbSexo
            // 
            this.lbSexo.AutoSize = true;
            this.lbSexo.Location = new System.Drawing.Point(16, 130);
            this.lbSexo.Size = new System.Drawing.Size(36, 17);
            this.lbSexo.Text = "Sexo:";
            this.lbSexo.Name = "lbSexo";
            this.lbSexo.TabIndex = 5;
            // 
            // cmbSexo
            // 
            this.cmbSexo.BackColor = System.Drawing.Color.FromArgb(245, 250, 250);
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSexo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSexo.FormattingEnabled = true;
            this.cmbSexo.Location = new System.Drawing.Point(110, 126);
            this.cmbSexo.Size = new System.Drawing.Size(150, 26);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.TabIndex = 6;
            // 
            // btGuardar
            // 
            this.btGuardar.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btGuardar.FlatAppearance.BorderSize = 0;
            this.btGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btGuardar.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btGuardar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btGuardar.Location = new System.Drawing.Point(20, 316);
            this.btGuardar.Size = new System.Drawing.Size(200, 40);
            this.btGuardar.Text = "Guardar donación";
            this.btGuardar.UseVisualStyleBackColor = false;
            this.btGuardar.Name = "btGuardar";
            this.btGuardar.TabIndex = 3;
            this.btGuardar.Click += new System.EventHandler(this.btGuardar_Click);
            // 
            // btLimpiar
            // 
            this.btLimpiar.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btLimpiar.FlatAppearance.BorderSize = 0;
            this.btLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btLimpiar.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLimpiar.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btLimpiar.Location = new System.Drawing.Point(230, 316);
            this.btLimpiar.Size = new System.Drawing.Size(140, 40);
            this.btLimpiar.Text = "Nuevo / Limpiar";
            this.btLimpiar.UseVisualStyleBackColor = false;
            this.btLimpiar.Name = "btLimpiar";
            this.btLimpiar.TabIndex = 4;
            this.btLimpiar.Click += new System.EventHandler(this.btLimpiar_Click);
            // 
            // btEliminar
            // 
            this.btEliminar.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btEliminar.FlatAppearance.BorderSize = 0;
            this.btEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btEliminar.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEliminar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btEliminar.Location = new System.Drawing.Point(380, 316);
            this.btEliminar.Size = new System.Drawing.Size(120, 40);
            this.btEliminar.Text = "Eliminar";
            this.btEliminar.UseVisualStyleBackColor = false;
            this.btEliminar.Name = "btEliminar";
            this.btEliminar.TabIndex = 5;
            this.btEliminar.Click += new System.EventHandler(this.btEliminar_Click);
            // 
            // btCerrar
            // 
            this.btCerrar.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btCerrar.FlatAppearance.BorderSize = 0;
            this.btCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCerrar.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCerrar.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btCerrar.Location = new System.Drawing.Point(860, 316);
            this.btCerrar.Size = new System.Drawing.Size(120, 40);
            this.btCerrar.Text = "Cerrar";
            this.btCerrar.UseVisualStyleBackColor = false;
            this.btCerrar.Name = "btCerrar";
            this.btCerrar.TabIndex = 6;
            this.btCerrar.Click += new System.EventHandler(this.btCerrar_Click);
            // 
            // grilla
            // 
            this.grilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grilla.Location = new System.Drawing.Point(20, 368);
            this.grilla.RowHeadersWidth = 51;
            this.grilla.Size = new System.Drawing.Size(960, 252);
            this.grilla.Name = "grilla";
            this.grilla.TabIndex = 7;
            this.grilla.SelectionChanged += new System.EventHandler(this.grilla_SelectionChanged);
            // 
            // FrmDonaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(232, 244, 242);
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.grilla);
            this.Controls.Add(this.btCerrar);
            this.Controls.Add(this.btEliminar);
            this.Controls.Add(this.btLimpiar);
            this.Controls.Add(this.btGuardar);
            this.Controls.Add(this.pnlRopa);
            this.Controls.Add(this.pnlDatos);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDonaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Centro de Acopio - Donaciones";
            this.Load += new System.EventHandler(this.FrmDonaciones_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlDatos.ResumeLayout(false);
            this.pnlDatos.PerformLayout();
            this.pnlRopa.ResumeLayout(false);
            this.pnlRopa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilla)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Panel pnlDatos;
        private System.Windows.Forms.Label lbTituloDatos;
        private System.Windows.Forms.Label lbTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lbProducto;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Label lbDonante;
        private System.Windows.Forms.ComboBox cmbDonante;
        private System.Windows.Forms.Label lbCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Label lbDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Panel pnlRopa;
        private System.Windows.Forms.Label lbTituloRopa;
        private System.Windows.Forms.Label lbTalla;
        private System.Windows.Forms.ComboBox cmbTalla;
        private System.Windows.Forms.Label lbGrupoEdad;
        private System.Windows.Forms.ComboBox cmbGrupoEdad;
        private System.Windows.Forms.Label lbSexo;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.Button btGuardar;
        private System.Windows.Forms.Button btLimpiar;
        private System.Windows.Forms.Button btEliminar;
        private System.Windows.Forms.Button btCerrar;
        private System.Windows.Forms.DataGridView grilla;
    }
}
