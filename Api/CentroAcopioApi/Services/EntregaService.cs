using CentroAcopioApi.Models;
using CentroAcopioApi.Constantes;
using CentroAcopioApi.Data;
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las operaciones de las entregas.
    /// </summary>
    public class EntregaService : IEntregaService
    {
        private readonly CentroAcopioDbContext _contexto;
        private readonly IStockService _stock;

        /// <summary>
        /// Inicializa el servicio con el contexto y el servicio de stock.
        /// </summary>
        public EntregaService(
            CentroAcopioDbContext contexto,
            IStockService stock)
        {
            _contexto = contexto;
            _stock = stock;
        }

        /// <summary>
        /// Obtiene las entregas con filtros opcionales.
        /// </summary>
        public async Task<IReadOnlyList<EntregaDto>> ObtenerTodosAsync(
            string? tipo, int? beneficiarioId)
        {
            if (string.IsNullOrWhiteSpace(tipo))
            {
                tipo = null;
            }

            if (tipo is not null && !Catalogo.TIPOS.Contains(tipo))
            {
                throw new SolicitudInvalidaException(
                    "El tipo debe ser Alimentos, Insumos o Ropa.");
            }

            var consulta = _contexto.Entregas.AsNoTracking();

            // Filtra por tipo de producto.
            if (tipo is not null)
            {
                consulta = consulta.Where(e => e.Producto.Tipo == tipo);
            }

            // Filtra por beneficiario.
            if (beneficiarioId.HasValue)
            {
                consulta = consulta.Where(
                    e => e.BeneficiarioId == beneficiarioId.Value);
            }

            return await consulta
                .OrderByDescending(e => e.Fecha)
                .Select(e => new EntregaDto(
                    e.Id,
                    e.Fecha,
                    e.BeneficiarioId,
                    e.Beneficiario.Nombre,
                    e.ProductoId,
                    e.Producto.Nombre,
                    e.Producto.Tipo,
                    e.Cantidad,
                    e.Talla,
                    e.GrupoEdad,
                    e.Sexo))
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene una entrega por su identificador.
        /// </summary>
        public async Task<EntregaDto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Entregas
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EntregaDto(
                    e.Id,
                    e.Fecha,
                    e.BeneficiarioId,
                    e.Beneficiario.Nombre,
                    e.ProductoId,
                    e.Producto.Nombre,
                    e.Producto.Tipo,
                    e.Cantidad,
                    e.Talla,
                    e.GrupoEdad,
                    e.Sexo))
                .FirstOrDefaultAsync();
        }


        // Comprueba que el beneficiario y el producto existan
        // y valida los campos correspondientes al tipo de producto.
        private async Task<(Beneficiario Beneficiario, Producto Producto)>
            ValidarDatosAsync(GuardarEntregaDto dto)
        {
            var beneficiario = await _contexto.Beneficiarios
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == dto.BeneficiarioId);

            if (beneficiario is null)
            {
                throw new SolicitudInvalidaException(
                    "El beneficiario indicado no existe.");
            }

            var producto = await _contexto.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == dto.ProductoId);

            if (producto is null)
            {
                throw new SolicitudInvalidaException(
                    "El producto indicado no existe.");
            }

            Validaciones.ValidarCamposRopa(
                producto.Tipo,
                dto.Talla,
                dto.GrupoEdad,
                dto.Sexo);

            return (beneficiario, producto);
        }

    }
}
