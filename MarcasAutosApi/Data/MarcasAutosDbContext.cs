using MarcasAutosApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace MarcasAutosApi.Data
{
    /// <summary>
    /// Contexto de base de datos para la aplicación de marcas de autos.
    /// Gestiona las conexiones y operaciones con la base de datos PostgreSQL.
    /// </summary>
    public class MarcasAutosDbContext : DbContext
    {
        /// <summary>
        /// Constructor del contexto con opciones de configuración.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext</param>
        public MarcasAutosDbContext(DbContextOptions<MarcasAutosDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet que representa la tabla MarcasAutos en la base de datos.
        /// </summary>
        public DbSet<MarcaAuto> MarcasAutos { get; set; }

        /// <summary>
        /// Configura el modelo de datos y sus relaciones.
        /// También configura el Data Seed inicial.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de datos</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Data Seed: Carga inicial de datos de ejemplo
            // Usar fechas estáticas para evitar que el modelo cambie en cada build
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            
            modelBuilder.Entity<MarcaAuto>().HasData(
                new MarcaAuto
                {
                    Id = 1,
                    Nombre = "Toyota",
                    PaisOrigen = "Japón",
                    AnoFundacion = 1937,
                    Activa = true,
                    FechaCreacion = seedDate
                },
                new MarcaAuto
                {
                    Id = 2,
                    Nombre = "Ford",
                    PaisOrigen = "Estados Unidos",
                    AnoFundacion = 1903,
                    Activa = true,
                    FechaCreacion = seedDate
                },
                new MarcaAuto
                {
                    Id = 3,
                    Nombre = "Volkswagen",
                    PaisOrigen = "Alemania",
                    AnoFundacion = 1937,
                    Activa = true,
                    FechaCreacion = seedDate
                },
                new MarcaAuto
                {
                    Id = 4,
                    Nombre = "Mercedes-Benz",
                    PaisOrigen = "Alemania",
                    AnoFundacion = 1926,
                    Activa = true,
                    FechaCreacion = seedDate
                },
                new MarcaAuto
                {
                    Id = 5,
                    Nombre = "Honda",
                    PaisOrigen = "Japón",
                    AnoFundacion = 1948,
                    Activa = true,
                    FechaCreacion = seedDate
                }
            );
        }
    }
}
