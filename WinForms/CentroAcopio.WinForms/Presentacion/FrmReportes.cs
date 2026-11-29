using System.Globalization;
using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Reportes del centro de acopio en cuatro pestañas: totales por tipo, donaciones por tipo,
    /// ropa por talla y sexo, y movimientos por fecha. Todos los datos vienen de la API.
    /// </summary>
    public partial class FrmReportes : Form
    {
        private const string VACIO = "—";                // texto que se muestra cuando un dato no aplica
        private const string FORMATO_FECHA_API = "yyyy-MM-dd";   // formato de fecha que espera la API

        public FrmReportes()
        {
            InitializeComponent();
            ConfigurarGrillas();
        }

        private async void FrmReportes_Load(object sender, EventArgs e)
        {
            // Las listas empiezan vacías: el usuario debe elegir.
            Controles.LlenarCombo(cmbTipoReporte, Catalogo.TIPOS);
            Controles.LlenarCombo(cmbTallaFiltro, Catalogo.TALLAS, true);
            Controles.LlenarCombo(cmbSexoFiltro, Catalogo.SEXOS, true);

            // Las fechas son opcionales: empiezan sin marcar.
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            await ConsultarTotalesAsync();
        }

        // ---------------------------------------------------------------
        // Botones
        // ---------------------------------------------------------------

        private async void btConsultarTotales_Click(object sender, EventArgs e)
        {
            await ConsultarTotalesAsync();
        }

        private async void btConsultarTipo_Click(object sender, EventArgs e)
        {
            // El tipo es obligatorio: la API responde 400 si no se envía.
            if (cmbTipoReporte.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el tipo de producto.");
                cmbTipoReporte.Focus();
                return;
            }

            btConsultarTipo.Enabled = false;

            try
            {
                string ruta = ApiClient.ConstruirRuta("api/reportes/donaciones-por-tipo", ("tipo", cmbTipoReporte.SelectedItem as string));
                List<DonacionDto> donaciones = await ApiClient.ObtenerAsync<List<DonacionDto>>(ruta) ?? new List<DonacionDto>();

                MostrarDonaciones(dgvPorTipo, lbResultadosTipo, donaciones, "No hay donaciones de ese tipo.");
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                btConsultarTipo.Enabled = true;
            }
        }

        private async void btConsultarRopa_Click(object sender, EventArgs e)
        {
            if (cmbTallaFiltro.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione la talla (o la opción Todos).");
                cmbTallaFiltro.Focus();
                return;
            }

            if (cmbSexoFiltro.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el sexo (o la opción Todos).");
                cmbSexoFiltro.Focus();
                return;
            }

            btConsultarRopa.Enabled = false;

            try
            {
                // "Todos" se traduce a no enviar el parámetro.
                string ruta = ApiClient.ConstruirRuta("api/reportes/ropa",
                    ("talla", Controles.ValorFiltro(cmbTallaFiltro)),
                    ("sexo", Controles.ValorFiltro(cmbSexoFiltro)));
                List<DonacionDto> donaciones = await ApiClient.ObtenerAsync<List<DonacionDto>>(ruta) ?? new List<DonacionDto>();

                MostrarDonaciones(dgvRopa, lbResultadosRopa, donaciones, "No hay donaciones de ropa con ese filtro.");
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                btConsultarRopa.Enabled = true;
            }
        }

        private async void btConsultarMovimientos_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Checked && dtpHasta.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                Mensajes.MostrarAdvertencia("La fecha inicial no puede ser posterior a la fecha final.");
                dtpDesde.Focus();
                return;
            }

            btConsultarMovimientos.Enabled = false;

            try
            {
                // Solo se envían las fechas que el usuario marcó.
                string? desde = dtpDesde.Checked ? dtpDesde.Value.ToString(FORMATO_FECHA_API, CultureInfo.InvariantCulture) : null;
                string? hasta = dtpHasta.Checked ? dtpHasta.Value.ToString(FORMATO_FECHA_API, CultureInfo.InvariantCulture) : null;

                string ruta = ApiClient.ConstruirRuta("api/reportes/movimientos", ("desde", desde), ("hasta", hasta));
                List<MovimientoDto> movimientos = await ApiClient.ObtenerAsync<List<MovimientoDto>>(ruta) ?? new List<MovimientoDto>();

                dgvMovimientos.DataSource = movimientos;
                dgvMovimientos.ClearSelection();
                lbResultadosMovimientos.Text = movimientos.Count == 0
                    ? "No hay movimientos en ese periodo."
                    : "Movimientos encontrados: " + movimientos.Count;
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                btConsultarMovimientos.Enabled = true;
            }
        }

        private void btCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------------------------------------------------------
        // Métodos de apoyo
        // ---------------------------------------------------------------

        private async Task ConsultarTotalesAsync()
        {
            btConsultarTotales.Enabled = false;

            try
            {
                List<TotalPorTipoDto> totales = await ApiClient.ObtenerAsync<List<TotalPorTipoDto>>("api/reportes/totales-por-tipo") ?? new List<TotalPorTipoDto>();

                dgvTotales.DataSource = totales;
                dgvTotales.ClearSelection();

                // El total general se suma aquí en el cliente.
                int totalGeneral = totales.Sum(t => t.TotalDonado);
                lbTotalGeneral.Text = "Total general donado: " + totalGeneral;
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
            finally
            {
                btConsultarTotales.Enabled = true;
            }
        }

        private static void MostrarDonaciones(DataGridView grilla, Label resumen, List<DonacionDto> donaciones, string mensajeVacio)
        {
            grilla.DataSource = donaciones;
            grilla.ClearSelection();
            resumen.Text = donaciones.Count == 0
                ? mensajeVacio
                : "Donaciones encontradas: " + donaciones.Count;
        }

        private void ConfigurarGrillas()
        {
            // Pestaña 1: totales por tipo
            dgvTotales.AutoGenerateColumns = false;
            dgvTotales.Columns.Clear();
            dgvTotales.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 80 });
            dgvTotales.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonado", HeaderText = "Donado", DataPropertyName = "TotalDonado", FillWeight = 60 });
            dgvTotales.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEntregado", HeaderText = "Entregado", DataPropertyName = "TotalEntregado", FillWeight = 60 });
            dgvTotales.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDisponible", HeaderText = "Disponible", DataPropertyName = "Disponible", FillWeight = 60 });
            foreach (string nombre in new[] { "colDonado", "colEntregado", "colDisponible" })
            {
                dgvTotales.Columns[nombre]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            Estilo.AplicarEstiloGrilla(dgvTotales);

            // Pestañas 2 y 3: donaciones (mismas columnas)
            ConfigurarGrillaDonaciones(dgvPorTipo);
            ConfigurarGrillaDonaciones(dgvRopa);

            // Pestaña 4: movimientos
            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.Columns.Clear();
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 70 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMovimiento", HeaderText = "Movimiento", DataPropertyName = "Movimiento", FillWeight = 60 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProducto", HeaderText = "Producto", DataPropertyName = "ProductoNombre", FillWeight = 90 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 55 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad", FillWeight = 50 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTalla", HeaderText = "Talla", DataPropertyName = "Talla", FillWeight = 35 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGrupoEdad", HeaderText = "Prenda de", DataPropertyName = "GrupoEdad", FillWeight = 50 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSexo", HeaderText = "Sexo", DataPropertyName = "Sexo", FillWeight = 50 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPersona", HeaderText = "Persona", DataPropertyName = "Persona", FillWeight = 90 });
            dgvMovimientos.Columns["colFecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvMovimientos.Columns["colCantidad"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (string nombre in new[] { "colTalla", "colGrupoEdad", "colSexo" })
            {
                dgvMovimientos.Columns[nombre]!.DefaultCellStyle.NullValue = VACIO;
            }

            Estilo.AplicarEstiloGrilla(dgvMovimientos);
        }

        private static void ConfigurarGrillaDonaciones(DataGridView grilla)
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 70 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProducto", HeaderText = "Producto", DataPropertyName = "ProductoNombre", FillWeight = 90 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 55 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonante", HeaderText = "Donante", DataPropertyName = "DonanteNombre", FillWeight = 80 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDescripcion", HeaderText = "Descripción", DataPropertyName = "Descripcion", FillWeight = 110 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad", FillWeight = 50 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTalla", HeaderText = "Talla", DataPropertyName = "Talla", FillWeight = 35 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGrupoEdad", HeaderText = "Prenda de", DataPropertyName = "GrupoEdad", FillWeight = 50 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSexo", HeaderText = "Sexo", DataPropertyName = "Sexo", FillWeight = 50 });
            grilla.Columns["colFecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            grilla.Columns["colCantidad"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grilla.Columns["colDonante"]!.DefaultCellStyle.NullValue = Catalogo.ANONIMO;

            foreach (string nombre in new[] { "colTalla", "colGrupoEdad", "colSexo" })
            {
                grilla.Columns[nombre]!.DefaultCellStyle.NullValue = VACIO;
            }

            Estilo.AplicarEstiloGrilla(grilla);
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Reportes");
        }
    }
}
