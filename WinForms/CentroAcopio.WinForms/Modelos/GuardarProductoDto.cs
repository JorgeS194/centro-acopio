namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Datos para crear o editar un producto.
    /// </summary>
    public class GuardarProductoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}
