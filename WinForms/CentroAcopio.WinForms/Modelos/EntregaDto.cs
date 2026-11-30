namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Entrega devuelta por la API.
    /// </summary>
    public class EntregaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int BeneficiarioId { get; set; }
        public string BeneficiarioNombre { get; set; } = string.Empty;
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string? Talla { get; set; }
        public string? GrupoEdad { get; set; }
        public string? Sexo { get; set; }
    }
}
