using CentroAcopioApi.Models;
using CentroAcopioApi.Exceptions;
using Microsoft.Data.SqlClient;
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


        /// <summary>
        /// Registra un nuevo beneficiario.
        /// </summary>
        public async Task<BeneficiarioDto> CrearAsync(GuardarBeneficiarioDto dto)
        {
            string cedula = dto.Cedula.Trim();

            await ValidarCedulaUnicaAsync(cedula, 0);

            var beneficiario = new Beneficiario
            {
                Cedula = cedula,
                Nombre = dto.Nombre.Trim(),
                Telefono = dto.Telefono.Trim(),
                Direccion = string.IsNullOrWhiteSpace(dto.Direccion)
                    ? null
                    : dto.Direccion.Trim()
            };

            _contexto.Beneficiarios.Add(beneficiario);

            await GuardarCambiosAsync();

            return new BeneficiarioDto(
                beneficiario.Id,
                beneficiario.Cedula,
                beneficiario.Nombre,
                beneficiario.Telefono,
                beneficiario.Direccion);
        }


        /// <summary>
        /// Actualiza los datos de un beneficiario existente.
        /// </summary>
        public async Task<bool> ActualizarAsync(
            int id, GuardarBeneficiarioDto dto)
        {
            var beneficiario = await _contexto.Beneficiarios.FindAsync(id);

            if (beneficiario is null)
            {
                return false;
            }

            string cedula = dto.Cedula.Trim();

            // Excluye al propio beneficiario de la validación.
            await ValidarCedulaUnicaAsync(cedula, id);

            beneficiario.Cedula = cedula;
            beneficiario.Nombre = dto.Nombre.Trim();
            beneficiario.Telefono = dto.Telefono.Trim();
            beneficiario.Direccion = string.IsNullOrWhiteSpace(dto.Direccion)
                ? null
                : dto.Direccion.Trim();

            await GuardarCambiosAsync();

            return true;
        }


        /// <summary>
        /// Elimina un beneficiario si no tiene entregas registradas.
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            var beneficiario = await _contexto.Beneficiarios.FindAsync(id);

            if (beneficiario is null)
            {
                return false;
            }

            // Comprueba si el beneficiario tiene entregas registradas.
            bool tieneEntregas = await _contexto.Entregas
                .AnyAsync(e => e.BeneficiarioId == id);

            if (tieneEntregas)
            {
                throw new ConflictoException(
                    "No se puede eliminar el beneficiario porque tiene entregas registradas.");
            }

            _contexto.Beneficiarios.Remove(beneficiario);

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      sqlEx.Number == 547)
            {
                throw new ConflictoException(
                    "No se puede eliminar el beneficiario porque tiene entregas registradas.");
            }

            return true;
        }



        // Comprueba que la cédula no pertenezca a otro beneficiario.
        private async Task ValidarCedulaUnicaAsync(
            string cedula, int idExcluir)
        {
            bool cedulaRepetida = await _contexto.Beneficiarios
                .AnyAsync(b => b.Cedula == cedula &&
                              b.Id != idExcluir);

            if (cedulaRepetida)
            {
                throw new ConflictoException(
                    "Ya existe un beneficiario con esa cédula.");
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
                    "Ya existe un beneficiario con esa cédula.");
            }
        }

    }
}
