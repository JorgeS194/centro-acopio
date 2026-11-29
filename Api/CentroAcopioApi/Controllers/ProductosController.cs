using CentroAcopioApi.DTOs;
using CentroAcopioApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CentroAcopioApi.Controllers
{
    /// <summary>
    /// Endpoints CRUD del catálogo de productos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _servicio;

        public ProductosController(IProductoService servicio)
        {
            _servicio = servicio;
        }

        // GET /api/productos?tipo=
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<ProductoDto>>> ObtenerTodos([FromQuery] string? tipo)
        {
            return Ok(await _servicio.ObtenerTodosAsync(tipo));
        }

        // GET /api/productos/{id}
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductoDto>> ObtenerPorId(int id)
        {
            var producto = await _servicio.ObtenerPorIdAsync(id);
            return producto is null ? NotFound() : Ok(producto);
        }

        // POST /api/productos
        [HttpPost]
        [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ProductoDto>> Crear(GuardarProductoDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        // PUT /api/productos/{id}
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Actualizar(int id, GuardarProductoDto dto)
        {
            bool actualizado = await _servicio.ActualizarAsync(id, dto);
            return actualizado ? NoContent() : NotFound();
        }

        // DELETE /api/productos/{id}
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