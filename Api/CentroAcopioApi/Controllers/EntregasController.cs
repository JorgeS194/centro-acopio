
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para administrar las entregas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EntregasController : ControllerBase
    {
        private readonly IEntregaService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de entregas.
        /// </summary>
        public EntregasController(IEntregaService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene las entregas con filtros opcionales.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<EntregaDto>>(
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<EntregaDto>>>
            ObtenerTodos(
                [FromQuery] string? tipo = null,
                [FromQuery] int? beneficiarioId = null)
        {
            return Ok(await _servicio.ObtenerTodosAsync(
                tipo, beneficiarioId));
        }

        /// <summary>
        /// Obtiene una entrega por su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<EntregaDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntregaDto>> ObtenerPorId(int id)
        {
            var entrega = await _servicio.ObtenerPorIdAsync(id);

            if (entrega is null)
            {
                return NotFound();
            }

            return Ok(entrega);
        }

        /// <summary>
        /// Registra una nueva entrega.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<EntregaDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EntregaDto>> Crear(
            GuardarEntregaDto dto)
        {
            var creada = await _servicio.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creada.Id },
                creada);
        }

        /// <summary>
        /// Actualiza una entrega existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Actualizar(
            int id, GuardarEntregaDto dto)
        {
            bool actualizado = await _servicio.ActualizarAsync(id, dto);

            return actualizado ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina una entrega existente.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _servicio.EliminarAsync(id);

            return eliminado ? NoContent() : NotFound();
        }
    }
}