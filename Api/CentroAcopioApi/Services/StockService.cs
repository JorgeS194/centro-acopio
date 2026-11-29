using CentroAcopioApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Calcula el stock a partir de las donaciones y las entregas.
    /// Nadie más debe calcular stock fuera de esta clase.
    /// </summary>
    public class StockService : IStockService
    {
        private readonly CentroAcopioDbContext _contexto;

        public StockService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<int> ObtenerDonadoAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo)
        {
            return await _contexto.Donaciones
                .AsNoTracking()
                .Where(d => d.ProductoId == productoId && d.Talla == talla
                         && d.GrupoEdad == grupoEdad && d.Sexo == sexo)
                .SumAsync(d => (int?)d.Cantidad) ?? 0;
        }

        public async Task<int> ObtenerEntregadoAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo, int? excluirEntregaId = null)
        {
            return await _contexto.Entregas
                .AsNoTracking()
                .Where(e => e.ProductoId == productoId && e.Talla == talla
                         && e.GrupoEdad == grupoEdad && e.Sexo == sexo
                         && e.Id != excluirEntregaId)
                .SumAsync(e => (int?)e.Cantidad) ?? 0;
        }

        public async Task<int> ObtenerDisponibleAsync(
            int productoId, string? talla, string? grupoEdad, string? sexo, int? excluirEntregaId = null)
        {
            int donado = await ObtenerDonadoAsync(productoId, talla, grupoEdad, sexo);
            int entregado = await ObtenerEntregadoAsync(productoId, talla, grupoEdad, sexo, excluirEntregaId);
            return donado - entregado;
        }
    }
}