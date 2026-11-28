
using CentroAcopioApi.Data;
using CentroAcopioApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las operaciones de los donantes.
    /// </summary>
    public class DonanteService : IDonanteService
    {
        private readonly CentroAcopioDbContext _contexto;

        /// <summary>
        /// Inicializa el servicio con el contexto de la base de datos.
        /// </summary>
        public DonanteService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <summary>
        /// Obtiene todos los donantes ordenados por nombre.
        /// </summary>
        public async Task<IReadOnlyList<DonanteDto>> ObtenerTodosAsync()
        {
            return await _contexto.Donantes
                .AsNoTracking()
                .OrderBy(d => d.Nombre)
                .Select(d => new DonanteDto(
                    d.Id,
                    d.Cedula,
                    d.Nombre,
                    d.Telefono))
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un donante por su identificador.
        /// </summary>
        public async Task<DonanteDto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Donantes
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DonanteDto(
                    d.Id,
                    d.Cedula,
                    d.Nombre,
                    d.Telefono))
                .FirstOrDefaultAsync();
        }
    }
}
