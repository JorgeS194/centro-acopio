
using CentroAcopioApi.DTOs;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Define las operaciones del servicio de beneficiarios.
    /// </summary>
    public interface IBeneficiarioService
    {
        /// <summary>
        /// Obtiene todos los beneficiarios ordenados por nombre.
        /// </summary>
        Task<IReadOnlyList<BeneficiarioDto>> ObtenerTodosAsync();

        /// <summary>
        /// Obtiene un beneficiario por su identificador.
        /// </summary>
        Task<BeneficiarioDto?> ObtenerPorIdAsync(int id);
    }
}
