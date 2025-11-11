using MarcasAutosApi.Models;

namespace MarcasAutosApi.Services
{
    /// <summary>
    /// Interfaz que define las operaciones del servicio de marcas de autos.
    /// </summary>
    public interface IMarcaAutoService
    {
        /// <summary>
        /// Obtiene todas las marcas de autos.
        /// </summary>
        /// <returns>Lista de marcas de autos</returns>
        Task<IEnumerable<MarcaAuto>> ObtenerTodasAsync();

        /// <summary>
        /// Obtiene una marca de auto por su ID.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <returns>Marca de auto encontrada o null</returns>
        Task<MarcaAuto?> ObtenerPorIdAsync(int id);

        /// <summary>
        /// Obtiene marcas de autos activas.
        /// </summary>
        /// <returns>Lista de marcas activas</returns>
        Task<IEnumerable<MarcaAuto>> ObtenerActivasAsync();

        /// <summary>
        /// Obtiene marcas de autos por país de origen.
        /// </summary>
        /// <param name="pais">País de origen</param>
        /// <returns>Lista de marcas del país especificado</returns>
        Task<IEnumerable<MarcaAuto>> ObtenerPorPaisAsync(string pais);

        /// <summary>
        /// Crea una nueva marca de auto.
        /// </summary>
        /// <param name="marcaAuto">Marca de auto a crear</param>
        /// <returns>Marca de auto creada</returns>
        Task<MarcaAuto> CrearAsync(MarcaAuto marcaAuto);

        /// <summary>
        /// Actualiza una marca de auto existente.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <param name="marcaAuto">Datos actualizados de la marca</param>
        /// <returns>True si se actualizó correctamente, false si no existe</returns>
        Task<bool> ActualizarAsync(int id, MarcaAuto marcaAuto);

        /// <summary>
        /// Elimina una marca de auto.
        /// </summary>
        /// <param name="id">Identificador de la marca</param>
        /// <returns>True si se eliminó correctamente, false si no existe</returns>
        Task<bool> EliminarAsync(int id);

        /// <summary>
        /// Verifica si existe una marca con el nombre especificado.
        /// </summary>
        /// <param name="nombre">Nombre de la marca</param>
        /// <returns>True si existe, false en caso contrario</returns>
        Task<bool> ExisteNombreAsync(string nombre);
    }
}




