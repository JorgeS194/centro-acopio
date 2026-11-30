namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Datos para crear o editar una entrega. Los campos de ropa van en null si el producto no es ropa.
    /// </summary>
    public class GuardarEntregaDto
    {
        public int BeneficiarioId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string? Talla { get; set; }
        public string? GrupoEdad { get; set; }
        public string? Sexo { get; set; }
    }
}
