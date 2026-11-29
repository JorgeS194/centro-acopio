namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Stock de un producto (en ropa, por talla, grupo de edad y sexo).
    /// </summary>
    public class InventarioDto
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? Talla { get; set; }
        public string? GrupoEdad { get; set; }
        public string? Sexo { get; set; }
        public int TotalDonado { get; set; }
        public int TotalEntregado { get; set; }
        public int Disponible { get; set; }
    }
}
