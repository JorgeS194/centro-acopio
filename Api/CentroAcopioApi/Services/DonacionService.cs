using System.Linq.Expressions;
using CentroAcopioApi.Data;
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Exceptions;
using CentroAcopioApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las operaciones de las donaciones, incluido el control
    /// de stock al editar o eliminar.
    /// </summary>
    public class DonacionService : IDonacionService
    {
        private readonly CentroAcopioDbContext _contexto;
        private readonly IStockService _stock;

        // Convierte una Donacion en DonacionDto (EF lo traduce a SQL con los JOIN).
        private static readonly Expression<Func<Donacion, DonacionDto>> _aDto = d =>
            new DonacionDto(
                d.Id, d.Fecha, d.ProductoId, d.Producto.Nombre, d.Producto.Tipo,
                d.DonanteId, d.Donante != null ? d.Donante.Nombre : null,
                d.Descripcion, d.Cantidad, d.Talla, d.GrupoEdad, d.Sexo);

        /// <summary>
        /// Inicializa el servicio con el contexto y el servicio de stock.
        /// </summary>
        public DonacionService(CentroAcopioDbContext contexto, IStockService stock)
        {
            _contexto = contexto;
            _stock = stock;
        }

        /// <summary>
        /// Lista donaciones con filtros opcionales, ordenadas por fecha descendente.
        /// </summary>
        public async Task<IReadOnlyList<DonacionDto>> ObtenerTodosAsync(
            string? tipo, int? productoId, int? donanteId)
        {
            IQueryable<Donacion> consulta = _contexto.Donaciones.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                string tipoLimpio = tipo.Trim();
                consulta = consulta.Where(d => d.Producto.Tipo == tipoLimpio);
            }

            if (productoId.HasValue)
            {
                consulta = consulta.Where(d => d.ProductoId == productoId.Value);
            }

            if (donanteId.HasValue)
            {
                consulta = consulta.Where(d => d.DonanteId == donanteId.Value);
            }

            return await consulta
                .OrderByDescending(d => d.Fecha)
                .ThenByDescending(d => d.Id)
                .Select(_aDto)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene una donación por su id; devuelve null si no existe.
        /// </summary>
        public async Task<DonacionDto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Donaciones
                .AsNoTracking()
                .Where(d => d.Id == id)
                .Select(_aDto)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Registra una donación. Fecha = ahora; donanteId null = anónima.
        /// </summary>
        public async Task<DonacionDto> CrearAsync(GuardarDonacionDto dto)
        {
            string descripcion = await ValidarDatosAsync(dto);

            var donacion = new Donacion
            {
                Fecha = DateTime.Now,
                ProductoId = dto.ProductoId,
                DonanteId = dto.DonanteId,
                Descripcion = descripcion,
                Cantidad = dto.Cantidad,
                Talla = dto.Talla,
                GrupoEdad = dto.GrupoEdad,
                Sexo = dto.Sexo
            };

            _contexto.Donaciones.Add(donacion);
            await _contexto.SaveChangesAsync();

            // Se vuelve a consultar para traer el nombre del producto y del donante.
            return (await ObtenerPorIdAsync(donacion.Id))!;
        }

        /// <summary>
        /// Edita una donación. Si el cambio dejaría el stock en negativo, responde 409.
        /// </summary>
        public async Task<bool> ActualizarAsync(int id, GuardarDonacionDto dto)
        {
            var donacion = await _contexto.Donaciones.FindAsync(id);

            if (donacion is null)
            {
                return false; // Primero el 404: si no existe, no se valida nada más.
            }

            string descripcion = await ValidarDatosAsync(dto);

            // OJO: esto se calcula con la clave ORIGINAL, antes de asignar los datos nuevos.
            int resultante = await CalcularStockSinDonacionAsync(donacion);

            bool claveCambio = donacion.ProductoId != dto.ProductoId
                || donacion.Talla != dto.Talla
                || donacion.GrupoEdad != dto.GrupoEdad
                || donacion.Sexo != dto.Sexo;

            // Si la clave no cambió, la cantidad nueva vuelve a sumar al mismo artículo.
            // Si cambió, esa cantidad va a otro artículo y el original se queda sin ella.
            if (!claveCambio)
            {
                resultante += dto.Cantidad;
            }

            if (resultante < 0)
            {
                throw new ConflictoException(
                    $"No se puede modificar la donación: el inventario de ese artículo quedaría en {resultante}.");
            }

            donacion.ProductoId = dto.ProductoId;
            donacion.DonanteId = dto.DonanteId;
            donacion.Descripcion = descripcion;
            donacion.Cantidad = dto.Cantidad;
            donacion.Talla = dto.Talla;
            donacion.GrupoEdad = dto.GrupoEdad;
            donacion.Sexo = dto.Sexo;
            // La fecha original no cambia.

            await _contexto.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina una donación. Si el stock quedaría en negativo, responde 409.
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            var donacion = await _contexto.Donaciones.FindAsync(id);

            if (donacion is null)
            {
                return false;
            }

            int resultante = await CalcularStockSinDonacionAsync(donacion);

            if (resultante < 0)
            {
                throw new ConflictoException(
                    $"No se puede eliminar la donación: el inventario de ese artículo quedaría en {resultante}.");
            }

            _contexto.Donaciones.Remove(donacion);
            await _contexto.SaveChangesAsync();
            return true;
        }

        // Valida los datos de entrada en el orden de la guía y devuelve la descripción limpia.
        private async Task<string> ValidarDatosAsync(GuardarDonacionDto dto)
        {
            // 1. El producto debe existir (se necesita su tipo).
            string? tipoProducto = await _contexto.Productos
                .AsNoTracking()
                .Where(p => p.Id == dto.ProductoId)
                .Select(p => p.Tipo)
                .FirstOrDefaultAsync();

            if (tipoProducto is null)
            {
                throw new SolicitudInvalidaException("El producto indicado no existe.");
            }

            // 2. Si viene donante, debe existir (null = donación anónima).
            if (dto.DonanteId.HasValue)
            {
                bool donanteExiste = await _contexto.Donantes
                    .AnyAsync(d => d.Id == dto.DonanteId.Value);

                if (!donanteExiste)
                {
                    throw new SolicitudInvalidaException("El donante indicado no existe.");
                }
            }

            // 3. Campos de ropa coherentes con el tipo del producto.
            Validaciones.ValidarCamposRopa(tipoProducto, dto.Talla, dto.GrupoEdad, dto.Sexo);

            // 4. Descripción (devuelve el texto limpio).
            return Validaciones.ValidarDescripcion(dto.Descripcion);
        }

        // Stock que quedaría de ese artículo si esta donación no existiera:
        // donado - cantidad de esta donación - entregado.
        private async Task<int> CalcularStockSinDonacionAsync(Donacion donacion)
        {
            int donado = await _stock.ObtenerDonadoAsync(
                donacion.ProductoId, donacion.Talla, donacion.GrupoEdad, donacion.Sexo);

            int entregado = await _stock.ObtenerEntregadoAsync(
                donacion.ProductoId, donacion.Talla, donacion.GrupoEdad, donacion.Sexo);

            return donado - donacion.Cantidad - entregado;
        }
    }
}