
namespace CentroAcopioApi.Data.Filas
{
    /// <summary>
    /// Representa los totales de inventario agrupados por tipo.
    /// </summary>
    public class TotalPorTipoFila
    {
        public string Tipo { get; set; } = string.Empty;

        public int TotalDonado { get; set; }

        public int TotalEntregado { get; set; }

        public int Disponible { get; set; }
    }
}
