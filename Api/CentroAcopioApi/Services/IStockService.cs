namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Única fuente de verdad del stock. La clave de stock es
    /// producto + talla + grupoEdad + sexo (en artículos que no son ropa,
    /// los tres últimos son null). Disponible = donado - entregado.
    /// </summary>
    public interface IStockService
    {
        /// <summary>Total donado para la clave de stock.</summary>
        Task<int> ObtenerDonadoAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo);

        /// <summary>Total entregado para la clave de stock (puede excluir una entrega, útil al editarla).</summary>
        Task<int> ObtenerEntregadoAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo, int? excluirEntregaId = null);

        /// <summary>Stock disponible = donado - entregado (puede excluir una entrega).</summary>
        Task<int> ObtenerDisponibleAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo, int? excluirEntregaId = null);
    }
}