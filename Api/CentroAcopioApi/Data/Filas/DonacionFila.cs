
namespace CentroAcopioApi.Data.Filas
{
    /// <summary>
    /// Representa una donación devuelta por los procedimientos de reportes.
    /// </summary>
    public class DonacionFila
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int ProductoId { get; set; }

        public string ProductoNombre { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public int? DonanteId { get; set; }

        public string? DonanteNombre { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public int Cantidad { get; set; }

        public string? Talla { get; set; }

        public string? GrupoEdad { get; set; }

        public string? Sexo { get; set; }
    }
}
