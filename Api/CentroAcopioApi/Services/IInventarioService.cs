
using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones de consulta del inventario.
    /// </summary>
    public interface IInventarioService
    {
        /// <summary>
        /// Obtiene el inventario con un filtro opcional por tipo.
        /// </summary>
        Task<IReadOnlyList<InventarioDto>> ObtenerTodosAsync(string? tipo);
    }
}
