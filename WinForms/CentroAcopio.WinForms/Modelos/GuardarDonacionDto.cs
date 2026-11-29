namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Datos para crear o editar una donación. Los campos de ropa van en null si el producto no es ropa.
    /// </summary>
    public class GuardarDonacionDto
    {
        public int ProductoId { get; set; }
        public int? DonanteId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string? Talla { get; set; }
        public string? GrupoEdad { get; set; }
        public string? Sexo { get; set; }
    }
}
