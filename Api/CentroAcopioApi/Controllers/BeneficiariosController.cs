
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para administrar los beneficiarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BeneficiariosController : ControllerBase
    {
        private readonly IBeneficiarioService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de beneficiarios.
        /// </summary>
        public BeneficiariosController(IBeneficiarioService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene todos los beneficiarios.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<BeneficiarioDto>>(
            StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<BeneficiarioDto>>> ObtenerTodos()
        {
            return Ok(await _servicio.ObtenerTodosAsync());
        }

        /// <summary>
        /// Obtiene un beneficiario por su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<BeneficiarioDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BeneficiarioDto>> ObtenerPorId(int id)
        {
            var beneficiario = await _servicio.ObtenerPorIdAsync(id);

            if (beneficiario is null)
            {
                return NotFound();
            }

            return Ok(beneficiario);
        }

        /// <summary>
        /// Registra un nuevo beneficiario.
        /// </summary>
        [HttpPost]
        [ProducesResponseType<BeneficiarioDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<BeneficiarioDto>> Crear(
            GuardarBeneficiarioDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = creado.Id },
                creado);
        }

        /// <summary>
        /// Actualiza un beneficiario existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Actualizar(
            int id, GuardarBeneficiarioDto dto)
        {
            bool actualizado = await _servicio.ActualizarAsync(id, dto);

            return actualizado ? NoContent() : NotFound();
        }

        /// <summary>
        /// Elimina un beneficiario que no tiene entregas registradas.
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
