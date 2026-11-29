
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

        /// <summary>
        /// Registra un nuevo beneficiario.
        /// </summary>
        Task<BeneficiarioDto> CrearAsync(GuardarBeneficiarioDto dto);

        /// <summary>
        /// Actualiza los datos de un beneficiario existente.
        /// </summary>
        Task<bool> ActualizarAsync(int id, GuardarBeneficiarioDto dto);

        /// <summary>
        /// Elimina un beneficiario si no tiene entregas registradas.
        /// </summary>
        Task<bool> EliminarAsync(int id);
    }
}
