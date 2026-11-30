namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Menú principal: un botón por pantalla. Cada pantalla se abre como ventana modal.
    /// </summary>
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btProductos_Click(object sender, EventArgs e)
        {
            Abrir(new FrmProductos());
        }

        private void btDonantes_Click(object sender, EventArgs e)
        {
            Abrir(new FrmDonantes());
        }

        private void btBeneficiarios_Click(object sender, EventArgs e)
        {
            Abrir(new FrmBeneficiarios());
        }

        private void btDonaciones_Click(object sender, EventArgs e)
        {
            Abrir(new FrmDonaciones());
        }

        private void btEntregas_Click(object sender, EventArgs e)
        {
            Abrir(new FrmEntregas());
        }

        private void btInventario_Click(object sender, EventArgs e)
        {
            Abrir(new FrmInventario());
        }

        private void btReportes_Click(object sender, EventArgs e)
        {
            Abrir(new FrmReportes());
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Muestra el formulario como ventana modal y libera sus recursos al cerrarlo.
        private void Abrir(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Menú principal");
        }
    }
}
