using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Mantenimiento de productos (nombre y tipo). Solo habla con la API mediante ApiClient.
    /// </summary>
    public partial class FrmProductos : Form
    {
        private int? _idSeleccionado;   // null = se está creando; un número = se está editando ese producto
        private bool _cargando;         // true mientras el código llena la grilla: evita reaccionar a esos cambios

        public FrmProductos()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmProductos_Load(object sender, EventArgs e)
        {
            // La lista empieza vacía: el usuario debe elegir.
            Controles.LlenarCombo(cmbTipo, Catalogo.TIPOS);

            try
            {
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
                GuardarProductoDto dto = new GuardarProductoDto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Tipo = cmbTipo.SelectedItem as string ?? string.Empty
                };

                if (_idSeleccionado == null)
                {
                    await ApiClient.CrearAsync<ProductoDto>("api/productos", dto);
                }
                else
                {
                    await ApiClient.ActualizarAsync($"api/productos/{_idSeleccionado}", dto);
                }

                Mensajes.MostrarInformacion("El producto se guardó correctamente.");
                LimpiarCampos();
                await CargarAsync();
            }
            catch (ApiException ex)
            {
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
                Mensajes.MostrarAdvertencia("Seleccione un producto de la lista para eliminarlo.");
                return;
            }

            if (!Mensajes.Confirmar("¿Desea eliminar el producto seleccionado?"))
            {
                return;
            }

            btEliminar.Enabled = false;

            try
            {
                await ApiClient.EliminarAsync($"api/productos/{_idSeleccionado}");

                Mensajes.MostrarInformacion("El producto se eliminó correctamente.");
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
        // Grilla
        // ---------------------------------------------------------------

        // Al seleccionar una fila se llenan los campos para poder editarla o eliminarla.
        private void grilla_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando || grilla.SelectedRows.Count == 0)
            {
                return;
            }

            ProductoDto? producto = grilla.SelectedRows[0].DataBoundItem as ProductoDto;

            if (producto == null)
            {
                return;
            }

            _idSeleccionado = producto.Id;
            txtNombre.Text = producto.Nombre;
            cmbTipo.SelectedItem = producto.Tipo;
        }

        private async Task CargarAsync()
        {
            List<ProductoDto> productos = await ApiClient.ObtenerAsync<List<ProductoDto>>("api/productos") ?? new List<ProductoDto>();

            _cargando = true;
            grilla.DataSource = productos;
            grilla.ClearSelection();
            _cargando = false;
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "N.°", DataPropertyName = "Id", FillWeight = 30 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", HeaderText = "Nombre", DataPropertyName = "Nombre", FillWeight = 150 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 70 });

            grilla.Columns["colId"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Estilo.AplicarEstiloGrilla(grilla);
        }

        // ---------------------------------------------------------------
        // Validación al escribir (la validación completa la hace la API)
        // ---------------------------------------------------------------

        // Nombre del producto: letras (con tildes y ñ), números, espacios y guion.
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, c => char.IsLetterOrDigit(c) || c == ' ' || c == '-');
        }

        // ---------------------------------------------------------------
        // Métodos de apoyo
        // ---------------------------------------------------------------

        // Evita enviar datos obviamente incompletos; las demás reglas las valida la API.
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese el nombre del producto.");
                txtNombre.Focus();
                return false;
            }

            if (cmbTipo.SelectedIndex < 0)
            {
                Mensajes.MostrarAdvertencia("Seleccione el tipo de producto.");
                cmbTipo.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            _idSeleccionado = null;
            txtNombre.Clear();
            cmbTipo.SelectedIndex = -1;
            grilla.ClearSelection();
            txtNombre.Focus();
        }

        // Muestra el error de la API; si el registro ya no existe (404) actualiza la lista.
        private async Task ManejarErrorAsync(ApiException ex)
        {
            Mensajes.MostrarError(ex);

            if (ex.Estado == 400)
            {
                txtNombre.Focus();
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
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Productos");
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarTarjeta(e.Graphics, pnlDatos, Estilo.Primario);
        }
    }
}
