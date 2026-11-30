using System.Globalization;
using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Registro de donaciones: tipo, producto, donante (o anónimo), descripción y cantidad; si es ropa, también talla, grupo de edad y sexo.
    /// Solo habla con la API mediante ApiClient.
    /// </summary>
    public partial class FrmDonaciones : Form
    {
        private const string VACIO = "—";   // texto que se muestra cuando un dato no aplica

        private int? _idSeleccionado;   // null = se está creando; un número = se está editando ese registro
        private bool _cargando;         // true mientras el código llena listas o campos: evita reaccionar a esos cambios

        public FrmDonaciones()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmDonaciones_Load(object sender, EventArgs e)
        {
            // Todas las listas empiezan vacías: el usuario debe elegir.
            Controles.LlenarCombo(cmbTipo, Catalogo.TIPOS);
            Controles.LlenarCombo(cmbTalla, Catalogo.TALLAS);
            Controles.LlenarCombo(cmbGrupoEdad, Catalogo.GRUPOS_EDAD);
            Controles.LlenarCombo(cmbSexo, Catalogo.SEXOS);

            try
            {
                await CargarDonantesAsync();
                await CargarAsync();
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        // ---------------------------------------------------------------
        // Botones
        // ---------------------------------------------------------------

        private async void btGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            btGuardar.Enabled = false;

            try
            {
                GuardarDonacionDto dto = LeerFormulario();

                if (_idSeleccionado == null)
                {
                    await ApiClient.CrearAsync<DonacionDto>("api/donaciones", dto);
                }
                else
                {
                    await ApiClient.ActualizarAsync($"api/donaciones/{_idSeleccionado}", dto);
                }

                Mensajes.MostrarInformacion("La donación se guardó correctamente.");
                LimpiarCampos();
                await CargarAsync();
            }
            catch (ApiException ex)
            {
                // Si la API rechaza la operación (por ejemplo, stock insuficiente) se muestra su mensaje tal como llega.
                await ManejarErrorAsync(ex);
            }
            finally
            {
                btGuardar.Enabled = true;
            }
        }

        private async void btEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                Mensajes.MostrarAdvertencia("Seleccione una donación de la lista para eliminarla.");
                return;
            }

            if (!Mensajes.Confirmar("¿Desea eliminar la donación seleccionada?"))
            {
                return;
            }

            btEliminar.Enabled = false;

            try
            {
                await ApiClient.EliminarAsync($"api/donaciones/{_idSeleccionado}");

                Mensajes.MostrarInformacion("La donación se eliminó correctamente.");
                LimpiarCampos();
                await CargarAsync();
            }
            catch (ApiException ex)
            {
                await ManejarErrorAsync(ex);
            }
            finally
            {
                btEliminar.Enabled = true;
            }
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------------------------------------------------------
        // Listas desplegables
        // ---------------------------------------------------------------

        // Al elegir el tipo se cargan los productos de ese tipo y, si es ropa, se muestran los datos de la prenda.
        private async void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            ActualizarPanelRopa();

            try
            {
                await CargarProductosAsync(cmbTipo.SelectedItem as string);
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private async Task CargarDonantesAsync()
        {
            List<DonanteDto> donantes = await ApiClient.ObtenerAsync<List<DonanteDto>>("api/donantes") ?? new List<DonanteDto>();

            // Primera opción: la donación anónima (se envía donanteId = null).
            donantes.Insert(0, new DonanteDto { Id = 0, Nombre = Catalogo.ANONIMO });

            cmbDonante.DisplayMember = "Nombre";
            cmbDonante.ValueMember = "Id";
            cmbDonante.DataSource = donantes;
            cmbDonante.SelectedIndex = -1;   // sin selección: el usuario debe elegir
        }

        private async Task CargarProductosAsync(string? tipo)
        {
            cmbProducto.DataSource = null;

            if (tipo == null)
            {
                return;
            }

            List<ProductoDto> productos = await ApiClient.ObtenerAsync<List<ProductoDto>>(
                ApiClient.ConstruirRuta("api/productos", ("tipo", tipo))) ?? new List<ProductoDto>();

            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";
            cmbProducto.DataSource = productos;
            cmbProducto.SelectedIndex = -1;   // sin selección: el usuario debe elegir

            if (productos.Count == 0)
            {
                Mensajes.MostrarAdvertencia("No hay productos de tipo " + tipo + ". Regístrelos primero en la pantalla de Productos.");
            }
        }

        // Los datos de la prenda solo se ven (y se exigen) cuando el tipo es Ropa.
        private void ActualizarPanelRopa()
        {
            bool esRopa = (cmbTipo.SelectedItem as string) == Catalogo.ROPA;

            pnlRopa.Visible = esRopa;

            if (!esRopa)
            {
                cmbTalla.SelectedIndex = -1;
                cmbGrupoEdad.SelectedIndex = -1;
                cmbSexo.SelectedIndex = -1;
            }
        }

        // ---------------------------------------------------------------
        // Grilla
        // ---------------------------------------------------------------

        // Al seleccionar una fila se llenan los campos para poder editarla o eliminarla.
        private async void grilla_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || grilla.SelectedRows.Count == 0)
            {
                return;
            }

            DonacionDto? donacion = grilla.SelectedRows[0].DataBoundItem as DonacionDto;

            if (donacion == null)
            {
                return;
            }

            try
            {
                await MostrarDonacionAsync(donacion);
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private async Task MostrarDonacionAsync(DonacionDto donacion)
        {
            _cargando = true;

            try
            {
                _idSeleccionado = donacion.Id;

                cmbTipo.SelectedItem = donacion.Tipo;
                ActualizarPanelRopa();
                await CargarProductosAsync(donacion.Tipo);

                cmbProducto.SelectedValue = donacion.ProductoId;
                cmbDonante.SelectedValue = donacion.DonanteId ?? 0;
                txtDescripcion.Text = donacion.Descripcion;
                txtCantidad.Text = donacion.Cantidad.ToString(CultureInfo.InvariantCulture);
                cmbTalla.SelectedItem = donacion.Talla;
                cmbGrupoEdad.SelectedItem = donacion.GrupoEdad;
                cmbSexo.SelectedItem = donacion.Sexo;
            }
            finally
            {
                _cargando = false;
            }
        }

        private async Task CargarAsync()
        {
            List<DonacionDto> donaciones = await ApiClient.ObtenerAsync<List<DonacionDto>>("api/donaciones") ?? new List<DonacionDto>();

            _cargando = true;
            grilla.DataSource = donaciones;
            grilla.ClearSelection();
            _cargando = false;
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "N.°", DataPropertyName = "Id", FillWeight = 30 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 70 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProducto", HeaderText = "Producto", DataPropertyName = "ProductoNombre", FillWeight = 80 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 55 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDonante", HeaderText = "Donante", DataPropertyName = "DonanteNombre", FillWeight = 80 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDescripcion", HeaderText = "Descripción", DataPropertyName = "Descripcion", FillWeight = 110 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad", FillWeight = 50 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTalla", HeaderText = "Talla", DataPropertyName = "Talla", FillWeight = 35 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGrupoEdad", HeaderText = "Prenda de", DataPropertyName = "GrupoEdad", FillWeight = 50 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSexo", HeaderText = "Sexo", DataPropertyName = "Sexo", FillWeight = 50 });

            grilla.Columns["colId"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grilla.Columns["colCantidad"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grilla.Columns["colFecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            grilla.Columns["colTalla"]!.DefaultCellStyle.NullValue = VACIO;
            grilla.Columns["colGrupoEdad"]!.DefaultCellStyle.NullValue = VACIO;
            grilla.Columns["colSexo"]!.DefaultCellStyle.NullValue = VACIO;
            grilla.Columns["colDonante"]!.DefaultCellStyle.NullValue = Catalogo.ANONIMO;

            Estilo.AplicarEstiloGrilla(grilla);
        }

        // ---------------------------------------------------------------
        // Validación al escribir (la validación completa la hace la API)
        // ---------------------------------------------------------------

        // Descripción: letras, espacios y solo los signos . , ( )
        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, c => char.IsLetter(c) || " .,()".IndexOf(c) >= 0);
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, char.IsDigit);
        }

        // ---------------------------------------------------------------
        // Métodos de apoyo
        // ---------------------------------------------------------------

        // Evita enviar datos obviamente incompletos. Las reglas de negocio (por ejemplo, el stock) las valida la API.
        private bool ValidarCampos()
        {
            if (cmbTipo.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el tipo de producto.");
                cmbTipo.Focus();
                return false;
            }

            if (cmbProducto.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el producto.");
                cmbProducto.Focus();
                return false;
            }

            if (cmbDonante.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione un donante o la opción Anónimo.");
                cmbDonante.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese la descripción de la donación.");
                txtDescripcion.Focus();
                return false;
            }

            if (!int.TryParse(txtCantidad.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out _))
            {
                Mensajes.MostrarAdvertencia("Ingrese la cantidad (solo números).");
                txtCantidad.Focus();
                return false;
            }

            if (pnlRopa.Visible)
            {
                if (cmbTalla.SelectedIndex < 0)
                {
                    Mensajes.MostrarAdvertencia("Seleccione la talla de la prenda.");
                    cmbTalla.Focus();
                    return false;
                }

                if (cmbGrupoEdad.SelectedIndex < 0)
                {
                    Mensajes.MostrarAdvertencia("Seleccione si la prenda es de niño o de adulto.");
                    cmbGrupoEdad.Focus();
                    return false;
                }

                if (cmbSexo.SelectedIndex < 0)
                {
                    Mensajes.MostrarAdvertencia("Seleccione el sexo de la prenda.");
                    cmbSexo.Focus();
                    return false;
                }
            }

            return true;
        }

        // Arma el objeto que se envía a la API. Los campos de ropa solo viajan si el producto es ropa.
        private GuardarDonacionDto LeerFormulario()
        {
            bool esRopa = pnlRopa.Visible;

            return new GuardarDonacionDto
            {
                ProductoId = cmbProducto.SelectedValue is int idProducto ? idProducto : 0,
                DonanteId = cmbDonante.SelectedValue is int idDonante && idDonante != 0 ? idDonante : null,   // 0 = Anónimo
                Descripcion = txtDescripcion.Text.Trim(),
                Cantidad = int.Parse(txtCantidad.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture),
                Talla = esRopa ? cmbTalla.SelectedItem as string : null,
                GrupoEdad = esRopa ? cmbGrupoEdad.SelectedItem as string : null,
                Sexo = esRopa ? cmbSexo.SelectedItem as string : null
            };
        }

        private void LimpiarCampos()
        {
            _idSeleccionado = null;

            _cargando = true;
            cmbTipo.SelectedIndex = -1;
            cmbProducto.DataSource = null;
            cmbDonante.SelectedIndex = -1;
            txtDescripcion.Clear();
            txtCantidad.Clear();
            ActualizarPanelRopa();   // también oculta y reinicia los datos de la prenda
            _cargando = false;

            grilla.ClearSelection();
            cmbTipo.Focus();
        }

        // Muestra el error de la API; si el registro ya no existe (404) actualiza la lista.
        private async Task ManejarErrorAsync(ApiException ex)
        {
            Mensajes.MostrarError(ex);

            if (ex.Estado == 400)
            {
                cmbTipo.Focus();
            }
            else if (ex.Estado == 404)
            {
                LimpiarCampos();

                try
                {
                    await CargarAsync();
                }
                catch (ApiException errorAlRecargar)
                {
                    Mensajes.MostrarError(errorAlRecargar);
                }
            }
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Donaciones");
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarTarjeta(e.Graphics, pnlDatos, Estilo.Primario);
        }

        private void pnlRopa_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarTarjeta(e.Graphics, pnlRopa, Estilo.Acento);
        }
    }
}
