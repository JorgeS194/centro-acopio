using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Consulta del inventario: total donado, entregado y disponible por producto.
    /// Es solo de lectura; el stock lo calcula la API.
    /// </summary>
    public partial class FrmInventario : Form
    {
        private const string VACIO = "—";   // texto que se muestra cuando un dato no aplica

        public FrmInventario()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmInventario_Load(object sender, EventArgs e)
        {
            Controles.LlenarCombo(cmbTipo, Catalogo.TIPOS);   // empieza vacío = sin filtro
            await ConsultarAsync();
        }

        private async void btConsultar_Click(object sender, EventArgs e)
        {
            await ConsultarAsync();
        }

        // Quita el filtro de tipo y vuelve a mostrar todo el inventario.
        private async void btQuitarFiltro_Click(object sender, EventArgs e)
        {
            cmbTipo.SelectedIndex = -1;
            await ConsultarAsync();
        }

        private void btCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async Task ConsultarAsync()
        {
            btConsultar.Enabled = false;

            try
            {
                string ruta = ApiClient.ConstruirRuta("api/inventario", ("tipo", cmbTipo.SelectedItem as string));
                List<InventarioDto> inventario = await ApiClient.ObtenerAsync<List<InventarioDto>>(ruta) ?? new List<InventarioDto>();

                grilla.DataSource = inventario;
                grilla.ClearSelection();
                lbResultados.Text = inventario.Count == 0
                    ? "No hay productos en el inventario."
                    : "Productos encontrados: " + inventario.Count;
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                btConsultar.Enabled = true;
            }
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProducto", HeaderText = "Producto", DataPropertyName = "ProductoNombre", FillWeight = 100 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 60 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTalla", HeaderText = "Talla", DataPropertyName = "Talla", FillWeight = 40 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGrupoEdad", HeaderText = "Prenda de", DataPropertyName = "GrupoEdad", FillWeight = 55 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSexo", HeaderText = "Sexo", DataPropertyName = "Sexo", FillWeight = 55 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonado", HeaderText = "Donado", DataPropertyName = "TotalDonado", FillWeight = 50 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEntregado", HeaderText = "Entregado", DataPropertyName = "TotalEntregado", FillWeight = 55 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDisponible", HeaderText = "Disponible", DataPropertyName = "Disponible", FillWeight = 55 });

            foreach (string nombre in new[] { "colTalla", "colGrupoEdad", "colSexo" })
            {
                grilla.Columns[nombre]!.DefaultCellStyle.NullValue = VACIO;
            }

            foreach (string nombre in new[] { "colDonado", "colEntregado", "colDisponible" })
            {
                grilla.Columns[nombre]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            Estilo.AplicarEstiloGrilla(grilla);
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Inventario");
        }
    }
}
