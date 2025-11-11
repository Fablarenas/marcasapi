using MarcasAutosApi.Data;
using MarcasAutosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutosApi.Services
{
    /// <summary>
    /// Servicio que implementa la lógica de negocio para las marcas de autos.
    /// </summary>
    public class MarcaAutoService : IMarcaAutoService
    {
        private readonly MarcasAutosDbContext _context;
        private readonly ILogger<MarcaAutoService> _logger;

        /// <summary>
        /// Constructor con inyección de dependencias.
        /// </summary>
        /// <param name="context">Contexto de base de datos</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public MarcaAutoService(MarcasAutosDbContext context, ILogger<MarcaAutoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MarcaAuto>> ObtenerTodasAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo todas las marcas de autos");
                return await _context.MarcasAutos
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las marcas de autos");
                throw;
            }
        }

        public async Task<MarcaAuto?> ObtenerPorIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo marca de auto con ID: {Id}", id);
                return await _context.MarcasAutos.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la marca de auto con ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<MarcaAuto>> ObtenerActivasAsync()
        {
            try
            {
                _logger.LogInformation("Obteniendo marcas de autos activas");
                return await _context.MarcasAutos
                    .Where(m => m.Activa)
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las marcas de autos activas");
                throw;
            }
        }

        public async Task<IEnumerable<MarcaAuto>> ObtenerPorPaisAsync(string pais)
        {
            try
            {
                _logger.LogInformation("Obteniendo marcas de autos del país: {Pais}", pais);
                return await _context.MarcasAutos
                    .Where(m => m.PaisOrigen.ToLower() == pais.ToLower())
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las marcas de autos del país: {Pais}", pais);
                throw;
            }
        }

        public async Task<MarcaAuto> CrearAsync(MarcaAuto marcaAuto)
        {
            try
            {
                _logger.LogInformation("Creando nueva marca de auto: {Nombre}", marcaAuto.Nombre);
                
                // Validar que no exista una marca con el mismo nombre
                if (await ExisteNombreAsync(marcaAuto.Nombre))
                {
                    _logger.LogWarning("Ya existe una marca con el nombre: {Nombre}", marcaAuto.Nombre);
                    throw new InvalidOperationException($"Ya existe una marca con el nombre '{marcaAuto.Nombre}'");
                }

                marcaAuto.FechaCreacion = DateTime.UtcNow;
                _context.MarcasAutos.Add(marcaAuto);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Marca de auto creada exitosamente con ID: {Id}", marcaAuto.Id);
                return marcaAuto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la marca de auto: {Nombre}", marcaAuto.Nombre);
                throw;
            }
        }

        public async Task<bool> ActualizarAsync(int id, MarcaAuto marcaAuto)
        {
            try
            {
                _logger.LogInformation("Actualizando marca de auto con ID: {Id}", id);
                
                var marcaExistente = await _context.MarcasAutos.FindAsync(id);
                if (marcaExistente == null)
                {
                    _logger.LogWarning("No se encontró la marca de auto con ID: {Id}", id);
                    return false;
                }

                // Validar que no exista otra marca con el mismo nombre
                var existeOtraMarca = await _context.MarcasAutos
                    .AnyAsync(m => m.Nombre.ToLower() == marcaAuto.Nombre.ToLower() && m.Id != id);
                
                if (existeOtraMarca)
                {
                    _logger.LogWarning("Ya existe otra marca con el nombre: {Nombre}", marcaAuto.Nombre);
                    throw new InvalidOperationException($"Ya existe otra marca con el nombre '{marcaAuto.Nombre}'");
                }

                // Actualizar propiedades
                marcaExistente.Nombre = marcaAuto.Nombre;
                marcaExistente.PaisOrigen = marcaAuto.PaisOrigen;
                marcaExistente.AnoFundacion = marcaAuto.AnoFundacion;
                marcaExistente.Activa = marcaAuto.Activa;

                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Marca de auto actualizada exitosamente con ID: {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la marca de auto con ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                _logger.LogInformation("Eliminando marca de auto con ID: {Id}", id);
                
                var marcaAuto = await _context.MarcasAutos.FindAsync(id);
                if (marcaAuto == null)
                {
                    _logger.LogWarning("No se encontró la marca de auto con ID: {Id}", id);
                    return false;
                }

                _context.MarcasAutos.Remove(marcaAuto);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Marca de auto eliminada exitosamente con ID: {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la marca de auto con ID: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            try
            {
                return await _context.MarcasAutos
                    .AnyAsync(m => m.Nombre.ToLower() == nombre.ToLower());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar existencia del nombre: {Nombre}", nombre);
                throw;
            }
        }
    }
}




