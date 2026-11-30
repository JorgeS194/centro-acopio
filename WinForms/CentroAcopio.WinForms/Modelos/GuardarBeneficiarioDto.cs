namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Datos para crear o editar un beneficiario.
    /// </summary>
    public class GuardarBeneficiarioDto
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Direccion { get; set; }
    }
}
