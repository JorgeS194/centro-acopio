
using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Controlador para consultar el inventario.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioController : ControllerBase
    {
        private readonly IInventarioService _servicio;

        /// <summary>
        /// Inicializa el controlador con el servicio de inventario.
        /// </summary>
        public InventarioController(IInventarioService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>
        /// Obtiene el inventario con un filtro opcional por tipo.
        /// </summary>
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<InventarioDto>>(
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<InventarioDto>>> ObtenerTodos(
            [FromQuery] string? tipo = null)
        {
            return Ok(await _servicio.ObtenerTodosAsync(tipo));
        }
    }
}
