using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones del servicio de donaciones.
    /// </summary>
    public interface IDonacionService
    {
        /// <summary>Lista donaciones con filtros opcionales, de la más reciente a la más antigua.</summary>
        Task<IReadOnlyList<DonacionDto>> ObtenerTodosAsync(string? tipo, int? productoId, int? donanteId);

        /// <summary>Obtiene una donación por su id (null si no existe).</summary>
        Task<DonacionDto?> ObtenerPorIdAsync(int id);

        /// <summary>Registra una donación.</summary>
        Task<DonacionDto> CrearAsync(GuardarDonacionDto dto);

        /// <summary>Edita una donación; false si no existe.</summary>
        Task<bool> ActualizarAsync(int id, GuardarDonacionDto dto);

        /// <summary>Elimina una donación; false si no existe.</summary>
        Task<bool> EliminarAsync(int id);
    }
}