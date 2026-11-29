#nullable disable

namespace CentroAcopio.WinForms.Presentacion
{
    partial class FrmMenuPrincipal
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
            this.btProductos = new System.Windows.Forms.Button();
            this.btDonantes = new System.Windows.Forms.Button();
            this.btBeneficiarios = new System.Windows.Forms.Button();
            this.btDonaciones = new System.Windows.Forms.Button();
            this.btEntregas = new System.Windows.Forms.Button();
            this.btInventario = new System.Windows.Forms.Button();
            this.btReportes = new System.Windows.Forms.Button();
            this.btSalir = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Size = new System.Drawing.Size(560, 90);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlEncabezado_Paint);
            // 
            // btProductos
            // 
            this.btProductos.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btProductos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btProductos.FlatAppearance.BorderSize = 0;
            this.btProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btProductos.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btProductos.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btProductos.Location = new System.Drawing.Point(40, 120);
            this.btProductos.Size = new System.Drawing.Size(230, 56);
            this.btProductos.Text = "Productos";
            this.btProductos.UseVisualStyleBackColor = false;
            this.btProductos.Name = "btProductos";
            this.btProductos.TabIndex = 1;
            this.btProductos.Click += new System.EventHandler(this.btProductos_Click);
            // 
            // btDonantes
            // 
            this.btDonantes.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btDonantes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDonantes.FlatAppearance.BorderSize = 0;
            this.btDonantes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btDonantes.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDonantes.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btDonantes.Location = new System.Drawing.Point(290, 120);
            this.btDonantes.Size = new System.Drawing.Size(230, 56);
            this.btDonantes.Text = "Donantes";
            this.btDonantes.UseVisualStyleBackColor = false;
            this.btDonantes.Name = "btDonantes";
            this.btDonantes.TabIndex = 2;
            this.btDonantes.Click += new System.EventHandler(this.btDonantes_Click);
            // 
            // btBeneficiarios
            // 
            this.btBeneficiarios.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btBeneficiarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btBeneficiarios.FlatAppearance.BorderSize = 0;
            this.btBeneficiarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btBeneficiarios.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBeneficiarios.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btBeneficiarios.Location = new System.Drawing.Point(40, 190);
            this.btBeneficiarios.Size = new System.Drawing.Size(230, 56);
            this.btBeneficiarios.Text = "Beneficiarios";
            this.btBeneficiarios.UseVisualStyleBackColor = false;
            this.btBeneficiarios.Name = "btBeneficiarios";
            this.btBeneficiarios.TabIndex = 3;
            this.btBeneficiarios.Click += new System.EventHandler(this.btBeneficiarios_Click);
            // 
            // btDonaciones
            // 
            this.btDonaciones.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btDonaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btDonaciones.FlatAppearance.BorderSize = 0;
            this.btDonaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btDonaciones.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDonaciones.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btDonaciones.Location = new System.Drawing.Point(290, 190);
            this.btDonaciones.Size = new System.Drawing.Size(230, 56);
            this.btDonaciones.Text = "Donaciones";
            this.btDonaciones.UseVisualStyleBackColor = false;
            this.btDonaciones.Name = "btDonaciones";
            this.btDonaciones.TabIndex = 4;
            this.btDonaciones.Click += new System.EventHandler(this.btDonaciones_Click);
            // 
            // btEntregas
            // 
            this.btEntregas.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btEntregas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btEntregas.FlatAppearance.BorderSize = 0;
            this.btEntregas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btEntregas.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEntregas.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btEntregas.Location = new System.Drawing.Point(40, 260);
            this.btEntregas.Size = new System.Drawing.Size(230, 56);
            this.btEntregas.Text = "Entregas";
            this.btEntregas.UseVisualStyleBackColor = false;
            this.btEntregas.Name = "btEntregas";
            this.btEntregas.TabIndex = 5;
            this.btEntregas.Click += new System.EventHandler(this.btEntregas_Click);
            // 
            // btInventario
            // 
            this.btInventario.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btInventario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btInventario.FlatAppearance.BorderSize = 0;
            this.btInventario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btInventario.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btInventario.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btInventario.Location = new System.Drawing.Point(290, 260);
            this.btInventario.Size = new System.Drawing.Size(230, 56);
            this.btInventario.Text = "Inventario";
            this.btInventario.UseVisualStyleBackColor = false;
            this.btInventario.Name = "btInventario";
            this.btInventario.TabIndex = 6;
            this.btInventario.Click += new System.EventHandler(this.btInventario_Click);
            // 
            // btReportes
            // 
            this.btReportes.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btReportes.FlatAppearance.BorderSize = 0;
            this.btReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btReportes.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReportes.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btReportes.Location = new System.Drawing.Point(40, 330);
            this.btReportes.Size = new System.Drawing.Size(230, 56);
            this.btReportes.Text = "Reportes";
            this.btReportes.UseVisualStyleBackColor = false;
            this.btReportes.Name = "btReportes";
            this.btReportes.TabIndex = 7;
            this.btReportes.Click += new System.EventHandler(this.btReportes_Click);
            // 
            // btSalir
            // 
            this.btSalir.BackColor = System.Drawing.Color.FromArgb(178, 214, 210);
            this.btSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btSalir.FlatAppearance.BorderSize = 0;
            this.btSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btSalir.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSalir.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.btSalir.Location = new System.Drawing.Point(290, 330);
            this.btSalir.Size = new System.Drawing.Size(230, 56);
            this.btSalir.Text = "Salir";
            this.btSalir.UseVisualStyleBackColor = false;
            this.btSalir.Name = "btSalir";
            this.btSalir.TabIndex = 8;
            this.btSalir.Click += new System.EventHandler(this.btSalir_Click);
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(232, 244, 242);
            this.ClientSize = new System.Drawing.Size(560, 424);
            this.Controls.Add(this.btSalir);
            this.Controls.Add(this.btReportes);
            this.Controls.Add(this.btInventario);
            this.Controls.Add(this.btEntregas);
            this.Controls.Add(this.btDonaciones);
            this.Controls.Add(this.btBeneficiarios);
            this.Controls.Add(this.btDonantes);
            this.Controls.Add(this.btProductos);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(33, 53, 60);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Centro de Acopio - Menú principal";
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Button btProductos;
        private System.Windows.Forms.Button btDonantes;
        private System.Windows.Forms.Button btBeneficiarios;
        private System.Windows.Forms.Button btDonaciones;
        private System.Windows.Forms.Button btEntregas;
        private System.Windows.Forms.Button btInventario;
        private System.Windows.Forms.Button btReportes;
        private System.Windows.Forms.Button btSalir;
    }
}
