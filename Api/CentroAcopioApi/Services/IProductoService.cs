using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Contrato del servicio de productos.
    /// </summary>
    public interface IProductoService
    {
        Task<IReadOnlyList<ProductoDto>> ObtenerTodosAsync(string? tipo);
        Task<ProductoDto?> ObtenerPorIdAsync(int id);
        Task<ProductoDto> CrearAsync(GuardarProductoDto dto);
        Task<bool> ActualizarAsync(int id, GuardarProductoDto dto);
        Task<bool> EliminarAsync(int id);
    }
}