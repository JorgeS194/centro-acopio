
using CentroAcopioApi.Constantes;
using CentroAcopioApi.Data;
using CentroAcopioApi.Data.Filas;
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CentroAcopioApi.Services
{
    /// <summary>
    /// Implementa las consultas de reportes mediante procedimientos almacenados.
    /// </summary>
    public class ReporteService : IReporteService
    {
        private readonly CentroAcopioDbContext _contexto;

        /// <summary>
        /// Inicializa el servicio con el contexto de la base de datos.
        /// </summary>
        public ReporteService(CentroAcopioDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <summary>
        /// Obtiene los totales agrupados por tipo de producto.
        /// </summary>
        public async Task<IReadOnlyList<TotalPorTipoDto>>
            ObtenerTotalesPorTipoAsync()
        {
            List<TotalPorTipoFila> filas = await _contexto.Database
                .SqlQuery<TotalPorTipoFila>(
                    $"EXEC dbo.usp_TotalPorTipo")
                .ToListAsync();

            return filas.Select(f => new TotalPorTipoDto(
                f.Tipo,
                f.TotalDonado,
                f.TotalEntregado,
                f.Disponible)).ToList();
        }

        /// <summary>
        /// Obtiene las donaciones de un tipo de producto.
        /// </summary>
        public async Task<IReadOnlyList<DonacionDto>>
            ObtenerDonacionesPorTipoAsync(string? tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo) ||
                !Catalogo.TIPOS.Contains(tipo))
            {
                throw new SolicitudInvalidaException(
                    "El tipo es obligatorio y debe ser Alimentos, Insumos o Ropa.");
            }

            List<DonacionFila> filas = await _contexto.Database
                .SqlQuery<DonacionFila>(
                    $"EXEC dbo.usp_DonacionesPorTipo @Tipo = {tipo}")
                .ToListAsync();

            return filas.Select(ConvertirDonacionDto).ToList();
        }


        /// <summary>
        /// Obtiene las donaciones de ropa con filtros opcionales.
        /// </summary>
        public async Task<IReadOnlyList<DonacionDto>> ObtenerRopaAsync(
            string? talla, string? sexo)
        {
            if (string.IsNullOrWhiteSpace(talla))
            {
                talla = null;
            }

            if (string.IsNullOrWhiteSpace(sexo))
            {
                sexo = null;
            }

            if (talla is not null && !Catalogo.TALLAS.Contains(talla))
            {
                throw new SolicitudInvalidaException(
                    "La talla seleccionada no es válida.");
            }

            if (sexo is not null && !Catalogo.SEXOS.Contains(sexo))
            {
                throw new SolicitudInvalidaException(
                    "El sexo debe ser Hombre, Mujer o Unisex.");
            }

            List<DonacionFila> filas = await _contexto.Database
                .SqlQuery<DonacionFila>(
                    $"EXEC dbo.usp_RopaFiltrada @Talla = {talla}, @Sexo = {sexo}")
                .ToListAsync();

            return filas.Select(ConvertirDonacionDto).ToList();
        }

        /// <summary>
        /// Obtiene el historial de movimientos por rango de fechas.
        /// </summary>
        public async Task<IReadOnlyList<MovimientoDto>> ObtenerMovimientosAsync(
            DateTime? desde, DateTime? hasta)
        {
            if (desde.HasValue && hasta.HasValue &&
                desde.Value > hasta.Value)
            {
                throw new SolicitudInvalidaException(
                    "La fecha inicial no puede ser posterior a la fecha final.");
            }

            List<MovimientoFila> filas = await _contexto.Database
                .SqlQuery<MovimientoFila>(
                    $"EXEC dbo.usp_Movimientos @Desde = {desde}, @Hasta = {hasta}")
                .ToListAsync();

            return filas.Select(f => new MovimientoDto(
                f.Fecha,
                f.Movimiento,
                f.ProductoNombre,
                f.Tipo,
                f.Cantidad,
                f.Talla,
                f.GrupoEdad,
                f.Sexo,
                f.Persona)).ToList();
        }


        // Convierte una fila de donación al DTO correspondiente.
        private static DonacionDto ConvertirDonacionDto(DonacionFila fila)
        {
            return new DonacionDto(
                fila.Id,
                fila.Fecha,
                fila.ProductoId,
                fila.ProductoNombre,
                fila.Tipo,
                fila.DonanteId,
                fila.DonanteNombre,
                fila.Descripcion,
                fila.Cantidad,
                fila.Talla,
                fila.GrupoEdad,
                fila.Sexo);
        }
    }
}
