using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para administrar las donaciones.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DonacionesController : ControllerBase
    {
        private readonly IDonacionService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de donaciones.
        /// </summary>
        public DonacionesController(IDonacionService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Lista las donaciones. Filtros opcionales: tipo, productoId y donanteId.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<DonacionDto>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<DonacionDto>>> ObtenerTodos(
            [FromQuery] string? tipo,
            [FromQuery] int? productoId,
            [FromQuery] int? donanteId)
        {
            return Ok(await _servicio.ObtenerTodosAsync(tipo, productoId, donanteId));
        }

        /// <summary>
        /// Obtiene una donación por su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<DonacionDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DonacionDto>> ObtenerPorId(int id)
        {
            var donacion = await _servicio.ObtenerPorIdAsync(id);
            return donacion is null ? NotFound() : Ok(donacion);
        }

        /// <summary>
        /// Registra una donación.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<DonacionDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DonacionDto>> Crear(GuardarDonacionDto dto)
        {
            var creada = await _servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
        }

        /// <summary>
        /// Edita una donación existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Actualizar(int id, GuardarDonacionDto dto)
        {
            bool actualizada = await _servicio.ActualizarAsync(id, dto);
            return actualizada ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina una donación si no deja el inventario en negativo.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminada = await _servicio.EliminarAsync(id);
            return eliminada ? NoContent() : NotFound();
        }
    }
}