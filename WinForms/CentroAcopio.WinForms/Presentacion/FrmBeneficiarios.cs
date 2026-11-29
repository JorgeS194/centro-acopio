using CentroAcopio.WinForms.Modelos;
using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Mantenimiento de beneficiarios (cédula, nombre, teléfono y dirección opcional). Solo habla con la API mediante ApiClient.
    /// </summary>
    public partial class FrmBeneficiarios : Form
    {
        private int? _idSeleccionado;   // null = se está creando; un número = se está editando ese beneficiario
        private bool _cargando;         // true mientras el código llena la grilla: evita reaccionar a esos cambios

        public FrmBeneficiarios()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        private async void FrmBeneficiarios_Load(object sender, EventArgs e)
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
                GuardarBeneficiarioDto dto = new GuardarBeneficiarioDto
                {
                    Cedula = txtCedula.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? null : txtDireccion.Text.Trim()   // opcional: vacío viaja como null
                };

                if (_idSeleccionado == null)
                {
                    await ApiClient.CrearAsync<BeneficiarioDto>("api/beneficiarios", dto);
                }
                else
                {
                    await ApiClient.ActualizarAsync($"api/beneficiarios/{_idSeleccionado}", dto);
                }

                Mensajes.MostrarInformacion("El beneficiario se guardó correctamente.");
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
                Mensajes.MostrarAdvertencia("Seleccione un beneficiario de la lista para eliminarlo.");
                return;
            }

            if (!Mensajes.Confirmar("¿Desea eliminar el beneficiario seleccionado?"))
            {
                return;
            }

            btEliminar.Enabled = false;

            try
            {
                await ApiClient.EliminarAsync($"api/beneficiarios/{_idSeleccionado}");

                Mensajes.MostrarInformacion("El beneficiario se eliminó correctamente.");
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

            BeneficiarioDto? beneficiario = grilla.SelectedRows[0].DataBoundItem as BeneficiarioDto;

            if (beneficiario == null)
            {
                return;
            }

            _idSeleccionado = beneficiario.Id;
            txtCedula.Text = beneficiario.Cedula;
            txtNombre.Text = beneficiario.Nombre;
            txtTelefono.Text = beneficiario.Telefono;
            txtDireccion.Text = beneficiario.Direccion ?? string.Empty;
        }

        private async Task CargarAsync()
        {
            List<BeneficiarioDto> beneficiarios = await ApiClient.ObtenerAsync<List<BeneficiarioDto>>("api/beneficiarios") ?? new List<BeneficiarioDto>();

            _cargando = true;
            grilla.DataSource = beneficiarios;
            grilla.ClearSelection();
            _cargando = false;
        }

        private void ConfigurarGrilla()
        {
            grilla.AutoGenerateColumns = false;
            grilla.Columns.Clear();

            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "N.°", DataPropertyName = "Id", FillWeight = 30 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCedula", HeaderText = "Cédula", DataPropertyName = "Cedula", FillWeight = 70 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", HeaderText = "Nombre", DataPropertyName = "Nombre", FillWeight = 120 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTelefono", HeaderText = "Teléfono", DataPropertyName = "Telefono", FillWeight = 65 });
            grilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDireccion", HeaderText = "Dirección", DataPropertyName = "Direccion", FillWeight = 120 });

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

        // Dirección (opcional): letras, números, espacios y los signos . , - # / ( )
        private void txtDireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            Controles.FiltrarTecla(e, c => char.IsLetterOrDigit(c) || " .,-#/()".IndexOf(c) >= 0);
        }

        // ---------------------------------------------------------------
        // Métodos de apoyo
        // ---------------------------------------------------------------

        // Evita enviar datos obviamente incompletos; las demás reglas las valida la API.
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese la cédula del beneficiario.");
                txtCedula.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese el nombre del beneficiario.");
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                Mensajes.MostrarAdvertencia("Ingrese el teléfono del beneficiario.");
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
            txtDireccion.Clear();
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
            Estilo.DibujarEncabezado(e.Graphics, pnlEncabezado.ClientRectangle, "Centro de Acopio", "Beneficiarios");
        }

        private void pnlDatos_Paint(object sender, PaintEventArgs e)
        {
            Estilo.DibujarTarjeta(e.Graphics, pnlDatos, Estilo.Primario);
        }
    }
}
