using System.Globalization;
using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Registro de entregas: beneficiario, tipo, producto y cantidad; si es ropa, también talla, grupo de edad y sexo.
    /// Solo habla con la API mediante ApiClient.
    /// </summary>
    public partial class FrmEntregas : Form
    {
        private const string VACIO = "—";   // texto que se muestra cuando un dato no aplica

        private int? _idSeleccionado;   // null = se está creando; un número = se está editando ese registro
        private bool _cargando;         // true mientras el código llena listas o campos: evita reaccionar a esos cambios

        public FrmEntregas()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmEntregas_Load(object sender, EventArgs e)
        {
            // Todas las listas empiezan vacías: el usuario debe elegir.
            Controles.LlenarCombo(cmbTipo, Catalogo.TIPOS);
            Controles.LlenarCombo(cmbTalla, Catalogo.TALLAS);
            Controles.LlenarCombo(cmbGrupoEdad, Catalogo.GRUPOS_EDAD);
            Controles.LlenarCombo(cmbSexo, Catalogo.SEXOS);

            try
            {
                await CargarBeneficiariosAsync();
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
                GuardarEntregaDto dto = LeerFormulario();

                if (_idSeleccionado == null)
                {
                    await ApiClient.CrearAsync<EntregaDto>("api/entregas", dto);
                }
                else
                {
                    await ApiClient.ActualizarAsync($"api/entregas/{_idSeleccionado}", dto);
                }

                Mensajes.MostrarInformacion("La entrega se guardó correctamente.");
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
                Mensajes.MostrarAdvertencia("Seleccione una entrega de la lista para eliminarla.");
                return;
            }

            if (!Mensajes.Confirmar("¿Desea eliminar la entrega seleccionada?"))
            {
                return;
            }

            btEliminar.Enabled = false;

            try
            {
                await ApiClient.EliminarAsync($"api/entregas/{_idSeleccionado}");

                Mensajes.MostrarInformacion("La entrega se eliminó correctamente.");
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

        private async Task CargarBeneficiariosAsync()
        {
            List<BeneficiarioDto> beneficiarios = await ApiClient.ObtenerAsync<List<BeneficiarioDto>>("api/beneficiarios") ?? new List<BeneficiarioDto>();

            cmbBeneficiario.DisplayMember = "Nombre";
            cmbBeneficiario.ValueMember = "Id";
            cmbBeneficiario.DataSource = beneficiarios;
            cmbBeneficiario.SelectedIndex = -1;   // sin selección: el usuario debe elegir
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

            EntregaDto? entrega = grilla.SelectedRows[0].DataBoundItem as EntregaDto;

            if (entrega == null)
            {
                return;
            }

            try
            {
                await MostrarEntregaAsync(entrega);
            }
            catch (ApiException ex)
            {
                Mensajes.MostrarError(ex);
            }
        }

        private async Task MostrarEntregaAsync(EntregaDto entrega)
        {
            _cargando = true;

            try
            {
                _idSeleccionado = entrega.Id;

                cmbTipo.SelectedItem = entrega.Tipo;
                ActualizarPanelRopa();
                await CargarProductosAsync(entrega.Tipo);

                cmbProducto.SelectedValue = entrega.ProductoId;
                cmbBeneficiario.SelectedValue = entrega.BeneficiarioId;
                txtCantidad.Text = entrega.Cantidad.ToString(CultureInfo.InvariantCulture);
                cmbTalla.SelectedItem = entrega.Talla;
                cmbGrupoEdad.SelectedItem = entrega.GrupoEdad;
                cmbSexo.SelectedItem = entrega.Sexo;
            }
            finally
            {
                _cargando = false;
            }
        }

        private async Task CargarAsync()
        {
            List<EntregaDto> entregas = await ApiClient.ObtenerAsync<List<EntregaDto>>("api/entregas") ?? new List<EntregaDto>();

            _cargando = true;
            grilla.DataSource = entregas;
            grilla.ClearSelection();
            _cargando = false;
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "N.°", DataPropertyName = "Id", FillWeight = 30 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFecha", HeaderText = "Fecha", DataPropertyName = "Fecha", FillWeight = 70 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBeneficiario", HeaderText = "Beneficiario", DataPropertyName = "BeneficiarioNombre", FillWeight = 100 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colProducto", HeaderText = "Producto", DataPropertyName = "ProductoNombre", FillWeight = 90 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 55 });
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

            Estilo.AplicarEstiloGrilla(grilla);
        }

        // ---------------------------------------------------------------
        // Validación al escribir (la validación completa la hace la API)
        // ---------------------------------------------------------------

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

            if (cmbBeneficiario.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el beneficiario.");
                cmbBeneficiario.Focus();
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
        private GuardarEntregaDto LeerFormulario()
        {
            bool esRopa = pnlRopa.Visible;

            return new GuardarEntregaDto
            {
                ProductoId = cmbProducto.SelectedValue is int idProducto ? idProducto : 0,
                BeneficiarioId = cmbBeneficiario.SelectedValue is int idBeneficiario ? idBeneficiario : 0,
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
            cmbBeneficiario.SelectedIndex = -1;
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
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Entregas");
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
