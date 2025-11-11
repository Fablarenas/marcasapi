using MarcasAutosApi.Models;
using MarcasAutosApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MarcasAutosApi.Controllers
{
    /// <summary>
    /// Controlador para gestionar las marcas de autos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class MarcasAutoController : ControllerBase
    {
        private readonly IMarcaAutoService _marcaAutoService;
        private readonly ILogger<MarcasAutoController> _logger;

        /// <summary>
        /// Constructor con inyección de dependencias.
        /// </summary>
        /// <param name="marcaAutoService">Servicio de marcas de autos</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public MarcasAutoController(IMarcaAutoService marcaAutoService, ILogger<MarcasAutoController> logger)
        {
            _marcaAutoService = marcaAutoService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las marcas de autos.
        /// </summary>
        /// <returns>Lista de marcas de autos</returns>
        /// <response code="200">Retorna la lista de marcas de autos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<MarcaAuto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MarcaAuto>>> GetAll()
        {
            try
            {
                var marcas = await _marcaAutoService.ObtenerTodasAsync();
                return Ok(marcas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las marcas de autos");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una marca de auto por su ID.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <returns>Marca de auto encontrada</returns>
        /// <response code="200">Retorna la marca de auto</response>
        /// <response code="404">Marca no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MarcaAuto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MarcaAuto>> GetById(int id)
        {
            try
            {
                var marca = await _marcaAutoService.ObtenerPorIdAsync(id);
                if (marca == null)
                {
                    return NotFound(new { message = $"Marca con ID {id} no encontrada" });
                }
                return Ok(marca);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la marca de auto con ID: {Id}", id);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene marcas de autos activas.
        /// </summary>
        /// <returns>Lista de marcas activas</returns>
        /// <response code="200">Retorna la lista de marcas activas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("activas")]
        [ProducesResponseType(typeof(IEnumerable<MarcaAuto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MarcaAuto>>> GetActivas()
        {
            try
            {
                var marcas = await _marcaAutoService.ObtenerActivasAsync();
                return Ok(marcas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las marcas activas");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene marcas de autos por país de origen.
        /// </summary>
        /// <param name="pais">País de origen</param>
        /// <returns>Lista de marcas del país especificado</returns>
        /// <response code="200">Retorna la lista de marcas del país</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("pais/{pais}")]
        [ProducesResponseType(typeof(IEnumerable<MarcaAuto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MarcaAuto>>> GetByPais(string pais)
        {
            try
            {
                var marcas = await _marcaAutoService.ObtenerPorPaisAsync(pais);
                return Ok(marcas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las marcas del país: {Pais}", pais);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Crea una nueva marca de auto.
        /// </summary>
        /// <param name="marcaAuto">Datos de la marca a crear</param>
        /// <returns>Marca de auto creada</returns>
        /// <response code="201">Marca creada exitosamente</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(MarcaAuto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MarcaAuto>> Create([FromBody] MarcaAuto marcaAuto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var marcaCreada = await _marcaAutoService.CrearAsync(marcaAuto);
                return CreatedAtAction(nameof(GetById), new { id = marcaCreada.Id }, marcaCreada);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear marca");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la marca de auto");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza una marca de auto existente.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <param name="marcaAuto">Datos actualizados de la marca</param>
        /// <returns>Sin contenido</returns>
        /// <response code="204">Marca actualizada exitosamente</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="404">Marca no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] MarcaAuto marcaAuto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var actualizado = await _marcaAutoService.ActualizarAsync(id, marcaAuto);
                if (!actualizado)
                {
                    return NotFound(new { message = $"Marca con ID {id} no encontrada" });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar marca");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la marca de auto con ID: {Id}", id);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Elimina una marca de auto.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <returns>Sin contenido</returns>
        /// <response code="204">Marca eliminada exitosamente</response>
        /// <response code="404">Marca no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _marcaAutoService.EliminarAsync(id);
                if (!eliminado)
                {
                    return NotFound(new { message = $"Marca con ID {id} no encontrada" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la marca de auto con ID: {Id}", id);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
