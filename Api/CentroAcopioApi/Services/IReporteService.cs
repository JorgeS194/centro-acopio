
using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones de consulta de reportes.
    /// </summary>
    public interface IReporteService
    {
        /// <summary>
        /// Obtiene los totales agrupados por tipo de producto.
        /// </summary>
        Task<IReadOnlyList<TotalPorTipoDto>>
            ObtenerTotalesPorTipoAsync();

        /// <summary>
        /// Obtiene las donaciones de un tipo de producto.
        /// </summary>
        Task<IReadOnlyList<DonacionDto>>
            ObtenerDonacionesPorTipoAsync(string? tipo);


        /// <summary>
        /// Obtiene las donaciones de ropa con filtros opcionales.
        /// </summary>
        Task<IReadOnlyList<DonacionDto>> ObtenerRopaAsync(
            string? talla, string? sexo);

        /// <summary>
        /// Obtiene el historial de movimientos por rango de fechas.
        /// </summary>
        Task<IReadOnlyList<MovimientoDto>> ObtenerMovimientosAsync(
            DateTime? desde, DateTime? hasta);

    }
}
