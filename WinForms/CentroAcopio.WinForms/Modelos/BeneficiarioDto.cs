namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Beneficiario devuelto por la API.
    /// </summary>
    public class BeneficiarioDto
    {
        public int Id { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Direccion { get; set; }
    }
}
