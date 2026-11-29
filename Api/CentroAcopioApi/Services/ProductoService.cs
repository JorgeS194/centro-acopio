using CentroAcopioApi.Constantes;
using CentroAcopioApi.Data;
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Exceptions;
using CentroAcopioApi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Lógica de negocio del catálogo de productos.
    /// </summary>
    public class ProductoService : IProductoService
    {
        private readonly CentroAcopioDbContext _contexto;

        public ProductoService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <summary>GET: lista ordenada por nombre, con filtro opcional por tipo.</summary>
        public async Task<IReadOnlyList<ProductoDto>> ObtenerTodosAsync(string? tipo)
        {
            // Un tipo vacío significa "sin filtro" (Todos).
            string? tipoFiltro = string.IsNullOrWhiteSpace(tipo) ? null : tipo.Trim();

            if (tipoFiltro is not null)
            {
                ValidarTipo(tipoFiltro);
            }

            return await _contexto.Productos
                .AsNoTracking()
                .Where(p => tipoFiltro == null || p.Tipo == tipoFiltro)
                .OrderBy(p => p.Nombre)
                .Select(p => new ProductoDto(p.Id, p.Nombre, p.Tipo))
                .ToListAsync();
        }

        /// <summary>GET por id: devuelve null si no existe (el controller responde 404).</summary>
        public async Task<ProductoDto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Productos
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProductoDto(p.Id, p.Nombre, p.Tipo))
                .FirstOrDefaultAsync();
        }

        /// <summary>POST: crea el producto. Nombre repetido → 409; tipo inválido → 400.</summary>
        public async Task<ProductoDto> CrearAsync(GuardarProductoDto dto)
        {
            string nombre = dto.Nombre.Trim();
            string tipo = dto.Tipo.Trim();

            ValidarTipo(tipo);
            await ValidarNombreUnicoAsync(nombre, 0);

            var producto = new Producto { Nombre = nombre, Tipo = tipo };
            _contexto.Productos.Add(producto);
            await GuardarCambiosAsync();

            return new ProductoDto(producto.Id, producto.Nombre, producto.Tipo);
        }

        /// <summary>PUT: actualiza si existe; si no, devuelve false (404).</summary>
        public async Task<bool> ActualizarAsync(int id, GuardarProductoDto dto)
        {
            var producto = await _contexto.Productos.FindAsync(id);
            if (producto is null)
            {
                return false;
            }

            string nombre = dto.Nombre.Trim();
            string tipo = dto.Tipo.Trim();

            ValidarTipo(tipo);
            await ValidarNombreUnicoAsync(nombre, id);

            // Cambiar el tipo de un producto con movimientos rompería el inventario.
            if (producto.Tipo != tipo && await TieneMovimientosAsync(id))
            {
                throw new ConflictoException(
                    "No se puede cambiar el tipo de un producto que ya tiene movimientos.");
            }

            producto.Nombre = nombre;
            producto.Tipo = tipo;
            await GuardarCambiosAsync();
            return true;
        }

        /// <summary>DELETE: bloquea con 409 si tiene donaciones o entregas.</summary>
        public async Task<bool> EliminarAsync(int id)
        {
            var producto = await _contexto.Productos.FindAsync(id);
            if (producto is null)
            {
                return false;
            }

            if (await TieneMovimientosAsync(id))
            {
                throw new ConflictoException(
                    "No se puede eliminar el producto porque tiene donaciones o entregas registradas.");
            }

            _contexto.Productos.Remove(producto);

            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sql && sql.Number == 547)
            {
                // Protege si alguien registró un movimiento justo después de la revisión.
                throw new ConflictoException(
                    "No se puede eliminar el producto porque tiene donaciones o entregas registradas.");
            }

            return true;
        }

        // ───────── Métodos privados de apoyo ─────────

        private static void ValidarTipo(string tipo)
        {
            if (!Catalogo.TIPOS.Contains(tipo))
            {
                throw new SolicitudInvalidaException(
                    "El tipo debe ser Alimentos, Insumos o Ropa.");
            }
        }

        private async Task ValidarNombreUnicoAsync(string nombre, int idExcluir)
        {
            bool repetido = await _contexto.Productos
                .AnyAsync(p => p.Nombre == nombre && p.Id != idExcluir);

            if (repetido)
            {
                throw new ConflictoException("Ya existe un producto con ese nombre.");
            }
        }

        private async Task<bool> TieneMovimientosAsync(int productoId)
        {
            return await _contexto.Donaciones.AnyAsync(d => d.ProductoId == productoId)
                || await _contexto.Entregas.AnyAsync(e => e.ProductoId == productoId);
        }

        // Guarda y traduce el error de UNIQUE de SQL Server (2601/2627) a un 409.
        private async Task GuardarCambiosAsync()
        {
            try
            {
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sql &&
                (sql.Number == 2601 || sql.Number == 2627))
            {
                throw new ConflictoException("Ya existe un producto con ese nombre.");
            }
        }
    }
}