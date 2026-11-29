
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para administrar los donantes.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DonantesController : ControllerBase
    {
        private readonly IDonanteService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de donantes.
        /// </summary>
        public DonantesController(IDonanteService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene todos los donantes.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<DonanteDto>>(
            StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<DonanteDto>>> ObtenerTodos()
        {
            return Ok(await _servicio.ObtenerTodosAsync());
        }

        /// <summary>
        /// Obtiene un donante por su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<DonanteDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DonanteDto>> ObtenerPorId(int id)
        {
            var donante = await _servicio.ObtenerPorIdAsync(id);

            if (donante is null)
            {
                return NotFound();
            }

            return Ok(donante);
        }

        /// <summary>
        /// Registra un nuevo donante.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<DonanteDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DonanteDto>> Crear(
            GuardarDonanteDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creado.Id },
                creado);
        }

        /// <summary>
        /// Actualiza un donante existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Actualizar(
            int id, GuardarDonanteDto dto)
        {
            bool actualizado = await _servicio.ActualizarAsync(id, dto);

            return actualizado ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina un donante que no tiene donaciones registradas.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _servicio.EliminarAsync(id);

            return eliminado ? NoContent() : NotFound();
        }
    }
}
