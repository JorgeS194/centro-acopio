
using CentroAcopioApi.Data;
using CentroAcopioApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las operaciones de los beneficiarios.
    /// </summary>
    public class BeneficiarioService : IBeneficiarioService
    {
        private readonly CentroAcopioDbContext _contexto;

        /// <summary>
        /// Inicializa el servicio con el contexto de la base de datos.
        /// </summary>
        public BeneficiarioService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <summary>
        /// Obtiene todos los beneficiarios ordenados por nombre.
        /// </summary>
        public async Task<IReadOnlyList<BeneficiarioDto>> ObtenerTodosAsync()
        {
            return await _contexto.Beneficiarios
                .AsNoTracking()
                .OrderBy(b => b.Nombre)
                .Select(b => new BeneficiarioDto(
                    b.Id,
                    b.Cedula,
                    b.Nombre,
                    b.Telefono,
                    b.Direccion))
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un beneficiario por su identificador.
        /// </summary>
        public async Task<BeneficiarioDto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Beneficiarios
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BeneficiarioDto(
                    b.Id,
                    b.Cedula,
                    b.Nombre,
                    b.Telefono,
                    b.Direccion))
                .FirstOrDefaultAsync();
        }
    }
}
