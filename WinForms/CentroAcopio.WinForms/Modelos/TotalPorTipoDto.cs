namespace CentroAcopio.WinForms.Modelos
{
    /// <summary>
    /// Fila del reporte de totales por tipo.
    /// </summary>
    public class TotalPorTipoDto
    {
        public string Tipo { get; set; } = string.Empty;
        public int TotalDonado { get; set; }
        public int TotalEntregado { get; set; }
        public int Disponible { get; set; }
    }
}
