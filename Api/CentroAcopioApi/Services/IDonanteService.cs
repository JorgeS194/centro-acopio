
using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones del servicio de donantes.
    /// </summary>
    public interface IDonanteService
    {
        /// <summary>
        /// Obtiene todos los donantes ordenados por nombre.
        /// </summary>
        Task<IReadOnlyList<DonanteDto>> ObtenerTodosAsync();

        /// <summary>
        /// Obtiene un donante por su identificador.
        /// </summary>
        Task<DonanteDto?> ObtenerPorIdAsync(int id);

        /// <summary>
        /// Registra un nuevo donante.
        /// </summary>
        Task<DonanteDto> CrearAsync(GuardarDonanteDto dto);

        /// <summary>
        /// Actualiza los datos de un donante existente.
        /// </summary>
        Task<bool> ActualizarAsync(int id, GuardarDonanteDto dto);

        /// <summary>
        /// Elimina un donante si no tiene donaciones registradas.
        /// </summary>
        Task<bool> EliminarAsync(int id);
    }

}
