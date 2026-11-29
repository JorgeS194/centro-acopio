using CentroAcopioApi.Models;
using CentroAcopioApi.Exceptions;
using Microsoft.Data.SqlClient;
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


        /// <summary>
        /// Registra un nuevo donante.
        /// </summary>
        public async Task<DonanteDto> CrearAsync(GuardarDonanteDto dto)
        {
            string cedula = dto.Cedula.Trim();

            await ValidarCedulaUnicaAsync(cedula, 0);

            var donante = new Donante
            {
                Cedula = cedula,
                Nombre = dto.Nombre.Trim(),
                Telefono = dto.Telefono.Trim()
            };

            _contexto.Donantes.Add(donante);

            await GuardarCambiosAsync();

            return new DonanteDto(
                donante.Id,
                donante.Cedula,
                donante.Nombre,
                donante.Telefono);
        }


        /// <summary>
        /// Actualiza los datos de un donante existente.
        /// </summary>
        public async Task<bool> ActualizarAsync(
            int id, GuardarDonanteDto dto)
        {
            var donante = await _contexto.Donantes.FindAsync(id);

            if (donante is null)
            {
                return false;
            }

            string cedula = dto.Cedula.Trim();

            // Excluye al propio donante de la validación.
            await ValidarCedulaUnicaAsync(cedula, id);

            donante.Cedula = cedula;
            donante.Nombre = dto.Nombre.Trim();
            donante.Telefono = dto.Telefono.Trim();

            await GuardarCambiosAsync();

            return true;
        }


        /// <summary>
        /// Elimina un donante si no tiene donaciones registradas.
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            var donante = await _contexto.Donantes.FindAsync(id);

            if (donante is null)
            {
                return false;
            }

            // Comprueba si el donante tiene donaciones registradas.
            bool tieneDonaciones = await _contexto.Donaciones
                .AnyAsync(d => d.DonanteId == id);

            if (tieneDonaciones)
            {
                throw new ConflictoException(
                    "No se puede eliminar el donante porque tiene donaciones registradas.");
            }

            _contexto.Donantes.Remove(donante);

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      sqlEx.Number == 547)
            {
                throw new ConflictoException(
                    "No se puede eliminar el donante porque tiene donaciones registradas.");
            }

            return true;
        }



        // Comprueba que la cédula no pertenezca a otro donante.
        private async Task ValidarCedulaUnicaAsync(
            string cedula, int idExcluir)
        {
            bool cedulaRepetida = await _contexto.Donantes
                .AnyAsync(d => d.Cedula == cedula &&
                              d.Id != idExcluir);

            if (cedulaRepetida)
            {
                throw new ConflictoException(
                    "Ya existe un donante con esa cédula.");
            }
        }

        // Guarda los cambios y controla los errores SQL por duplicados.
        private async Task GuardarCambiosAsync()
        {
            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                throw new ConflictoException(
                    "Ya existe un donante con esa cédula.");
            }
        }

    }
}
