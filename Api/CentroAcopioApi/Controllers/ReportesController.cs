
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para consultar los reportes del centro de acopio.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de reportes.
        /// </summary>
        public ReportesController(IReporteService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene los totales agrupados por tipo.
        /// </summary>
        [HttpGet("totales-por-tipo")]
        [ProducesResponseType<IReadOnlyList<TotalPorTipoDto>>(
            StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TotalPorTipoDto>>>
            ObtenerTotalesPorTipo()
        {
            return Ok(await _servicio.ObtenerTotalesPorTipoAsync());
        }

        /// <summary>
        /// Obtiene las donaciones de un tipo de producto.
        /// </summary>
        [HttpGet("donaciones-por-tipo")]
        [ProducesResponseType<IReadOnlyList<DonacionDto>>(
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<DonacionDto>>>
            ObtenerDonacionesPorTipo([FromQuery] string? tipo = null)
        {
            return Ok(await _servicio.ObtenerDonacionesPorTipoAsync(tipo));
        }

        /// <summary>
        /// Obtiene las donaciones de ropa con filtros opcionales.
        /// </summary>
        [HttpGet("ropa")]
        [ProducesResponseType<IReadOnlyList<DonacionDto>>(
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<DonacionDto>>>
            ObtenerRopa(
                [FromQuery] string? talla = null,
                [FromQuery] string? sexo = null)
        {
            return Ok(await _servicio.ObtenerRopaAsync(talla, sexo));
        }

        /// <summary>
        /// Obtiene el historial de movimientos por rango de fechas.
        /// </summary>
        [HttpGet("movimientos")]
        [ProducesResponseType<IReadOnlyList<MovimientoDto>>(
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<MovimientoDto>>>
            ObtenerMovimientos(
                [FromQuery] DateTime? desde = null,
                [FromQuery] DateTime? hasta = null)
        {
            return Ok(await _servicio.ObtenerMovimientosAsync(desde, hasta));
        }
    }
}
