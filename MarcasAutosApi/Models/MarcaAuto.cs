using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarcasAutosApi.Models
{
    /// <summary>
    /// Entidad que representa una marca de automóvil en el sistema.
    /// </summary>
    [Table("MarcasAutos")]
    public class MarcaAuto
    {
        /// <summary>
        /// Identificador único de la marca de auto.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Nombre de la marca de automóvil.
        /// </summary>
        [Required(ErrorMessage = "El nombre de la marca es requerido")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public required string Nombre { get; set; }

        /// <summary>
        /// País de origen de la marca.
        /// </summary>
        [Required(ErrorMessage = "El país de origen es requerido")]
        [StringLength(100, ErrorMessage = "El país no puede exceder los 100 caracteres")]
        public required string PaisOrigen { get; set; }

        /// <summary>
        /// Año de fundación de la marca.
        /// </summary>
        [Range(1800, 2100, ErrorMessage = "El año de fundación debe estar entre 1800 y 2100")]
        public int? AnoFundacion { get; set; }

        /// <summary>
        /// Indica si la marca está activa en el mercado.
        /// </summary>
        public bool Activa { get; set; } = true;

        /// <summary>
        /// Fecha de creación del registro.
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
