namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Fila del reporte de movimientos (donaciones y entregas).
    /// </summary>
    public class MovimientoDto
    {
        public DateTime Fecha { get; set; }
        public string Movimiento { get; set; } = string.Empty;
        public string ProductoNombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string? Talla { get; set; }
        public string? GrupoEdad { get; set; }
        public string? Sexo { get; set; }
        public string Persona { get; set; } = string.Empty;
    }
}
