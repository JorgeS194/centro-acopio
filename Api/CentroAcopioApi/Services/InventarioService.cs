
using CentroAcopioApi.Constantes;
using CentroAcopioApi.Data;
using CentroAcopioApi.Data.Filas;
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las consultas del inventario.
    /// </summary>
    public class InventarioService : IInventarioService
    {
        private readonly CentroAcopioDbContext _contexto;

        /// <summary>
        /// Inicializa el servicio con el contexto de la base de datos.
        /// </summary>
        public InventarioService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <summary>
        /// Obtiene el inventario mediante el procedimiento almacenado.
        /// </summary>
        public async Task<IReadOnlyList<InventarioDto>> ObtenerTodosAsync(
            string? tipo)
        {
            // Un filtro vacío permite consultar todos los tipos.
            if (string.IsNullOrWhiteSpace(tipo))
            {
                tipo = null;
            }

            // Valida el tipo utilizando el catálogo compartido.
            if (tipo is not null && !Catalogo.TIPOS.Contains(tipo))
            {
                throw new SolicitudInvalidaException(
                    "El tipo debe ser Alimentos, Insumos o Ropa.");
            }

            List<InventarioFila> filas = await _contexto.Database
                .SqlQuery<InventarioFila>(
                    $"EXEC dbo.usp_Inventario @Tipo = {tipo}")
                .ToListAsync();

            return filas.Select(f => new InventarioDto(
                f.ProductoId,
                f.ProductoNombre,
                f.Tipo,
                f.Talla,
                f.GrupoEdad,
                f.Sexo,
                f.TotalDonado,
                f.TotalEntregado,
                f.Disponible)).ToList();
        }
    }
}
