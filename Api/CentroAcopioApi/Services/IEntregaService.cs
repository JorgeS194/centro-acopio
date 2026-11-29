
using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones del servicio de entregas.
    /// </summary>
    public interface IEntregaService
    {
        /// <summary>
        /// Obtiene las entregas con filtros opcionales
        /// por tipo de producto y beneficiario.
        /// </summary>
        Task<IReadOnlyList<EntregaDto>> ObtenerTodosAsync(
            string? tipo, int? beneficiarioId);

        /// <summary>
        /// Obtiene una entrega por su identificador.
        /// </summary>
        Task<EntregaDto?> ObtenerPorIdAsync(int id);

        /// <summary>
        /// Registra una entrega comprobando el stock disponible.
        /// </summary>
        Task<EntregaDto> CrearAsync(GuardarEntregaDto dto);

        /// <summary>
        /// Actualiza una entrega comprobando el stock disponible.
        /// </summary>
        Task<bool> ActualizarAsync(int id, GuardarEntregaDto dto);

        /// <summary>
        /// Elimina una entrega existente.
        /// </summary>
        Task<bool> EliminarAsync(int id);
    }
}
