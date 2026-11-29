using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Mantenimiento de donantes (cédula, nombre y teléfono). Solo habla con la API mediante ApiClient.
    /// </summary>
    public partial class FrmDonantes : Form
    {
        private int? _idSeleccionado;   // null = se está creando; un número = se está editando ese donante
        private bool _cargando;         // true mientras el código llena la grilla: evita reaccionar a esos cambios

        public FrmDonantes()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmDonantes_Load(object sender, EventArgs e)
        {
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
                GuardarDonanteDto dto = new GuardarDonanteDto
                {
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                if (_idSeleccionado == null)
                {
                    await ApiClient.CrearAsync<DonanteDto>("api/donantes", dto);
                }
                else
                {
                    await ApiClient.ActualizarAsync($"api/donantes/{_idSeleccionado}", dto);
                }

                Mensajes.MostrarInformacion("El donante se guardó correctamente.");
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
                Mensajes.MostrarAdvertencia("Seleccione un donante de la lista para eliminarlo.");
                return;
            }

            if (!Mensajes.Confirmar("¿Desea eliminar el donante seleccionado?"))
            {
                return;
            }

            btEliminar.Enabled = false;

            try
            {
                await ApiClient.EliminarAsync($"api/donantes/{_idSeleccionado}");

                Mensajes.MostrarInformacion("El donante se eliminó correctamente.");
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

            DonanteDto? donante = grilla.SelectedRows[0].DataBoundItem as DonanteDto;

            if (donante == null)
            {
                return;
            }

            _idSeleccionado = donante.Id;
            txtCedula.Text = donante.Cedula;
            txtNombre.Text = donante.Nombre;
            txtTelefono.Text = donante.Telefono;
        }

        private async Task CargarAsync()
        {
            List<DonanteDto> donantes = await ApiClient.ObtenerAsync<List<DonanteDto>>("api/donantes") ?? new List<DonanteDto>();

            _cargando = true;
            grilla.DataSource = donantes;
            grilla.ClearSelection();
            _cargando = false;
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "N.°", DataPropertyName = "Id", FillWeight = 30 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCedula", HeaderText = "Cédula", DataPropertyName = "Cedula", FillWeight = 70 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", HeaderText = "Nombre", DataPropertyName = "Nombre", FillWeight = 130 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTelefono", HeaderText = "Teléfono", DataPropertyName = "Telefono", FillWeight = 70 });

            grilla.Columns["colId"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Estilo.AplicarEstiloGrilla(grilla);
        }

        // ---------------------------------------------------------------
        // Validación al escribir (la validación completa la hace la API)
        // ---------------------------------------------------------------

        // Cédula: dígitos, guion y las letras de las cédulas especiales (PE, E, N). Las minúsculas pasan a mayúsculas.
        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            char caracter = char.ToUpperInvariant(e.KeyChar);

            if (!char.IsDigit(caracter) && caracter != '-' && "PEN".IndexOf(caracter) < 0)
            {
                e.Handled = true;
                return;
            }

            e.KeyChar = caracter;
        }

        // Nombre: letras (con tildes y ñ), espacios, guion y apóstrofe.
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'');
        }

        // Teléfono: solo dígitos.
        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, char.IsDigit);
        }

        // ---------------------------------------------------------------
        // Métodos de apoyo
        // ---------------------------------------------------------------

        // Evita enviar datos obviamente incompletos; las demás reglas las valida la API.
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese la cédula del donante.");
                txtCedula.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese el nombre del donante.");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese el teléfono del donante.");
                txtTelefono.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            _idSeleccionado = null;
            txtCedula.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            grilla.ClearSelection();
            txtCedula.Focus();
        }

        // Muestra el error de la API; si el registro ya no existe (404) actualiza la lista.
        private async Task ManejarErrorAsync(ApiException ex)
        {
            Mensajes.MostrarError(ex);

            if (ex.Estado == 400)
            {
                txtCedula.Focus();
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
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Donantes");
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarTarjeta(e.Graphics, pnlDatos, Estilo.Primario);
        }
    }
}
