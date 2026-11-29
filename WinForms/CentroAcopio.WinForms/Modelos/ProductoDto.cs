namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Producto devuelto por la API.
    /// </summary>
    public class ProductoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
    }
}
