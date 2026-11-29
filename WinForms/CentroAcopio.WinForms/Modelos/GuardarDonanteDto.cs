namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Datos para crear o editar un donante.
    /// </summary>
    public class GuardarDonanteDto
    {
        public string Cedula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }
}
