using FluentAssertions;
using MarcasAutosApi.Data;
using MarcasAutosApi.Models;
using MarcasAutosApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MarcasAutosApi.Tests.Services
{
    /// <summary>
    /// Tests unitarios para el servicio MarcaAutoService
    /// </summary>
    public class MarcaAutoServiceTests : IDisposable
    {
        private readonly MarcasAutosDbContext _context;
        private readonly Mock<ILogger<MarcaAutoService>> _loggerMock;
        private readonly MarcaAutoService _service;

        public MarcaAutoServiceTests()
        {
            // Configurar base de datos en memoria
            var options = new DbContextOptionsBuilder<MarcasAutosDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new MarcasAutosDbContext(options);
            _loggerMock = new Mock<ILogger<MarcaAutoService>>();
            _service = new MarcaAutoService(_context, _loggerMock.Object);

            // Seed inicial de datos de prueba
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var marcas = new List<MarcaAuto>
            {
                new MarcaAuto
                {
                    Id = 1,
                    Nombre = "Toyota",
                    PaisOrigen = "Japón",
                    AnoFundacion = 1937,
                    Activa = true,
                    FechaCreacion = DateTime.UtcNow
                },
                new MarcaAuto
                {
                    Id = 2,
                    Nombre = "Ford",
                    PaisOrigen = "Estados Unidos",
                    AnoFundacion = 1903,
                    Activa = true,
                    FechaCreacion = DateTime.UtcNow
                },
                new MarcaAuto
                {
                    Id = 3,
                    Nombre = "Volkswagen",
                    PaisOrigen = "Alemania",
                    AnoFundacion = 1937,
                    Activa = false,
                    FechaCreacion = DateTime.UtcNow
                }
            };

            _context.MarcasAutos.AddRange(marcas);
            _context.SaveChanges();
        }

        [Fact]
        public async Task ObtenerTodasAsync_DebeRetornarTodasLasMarcas()
        {
            // Act
            var resultado = await _service.ObtenerTodasAsync();

            // Assert
            resultado.Should().NotBeNull();
            resultado.Should().HaveCount(3);
            resultado.Should().BeInAscendingOrder(m => m.Nombre);
        }

        [Fact]
        public async Task ObtenerPorIdAsync_ConIdValido_DebeRetornarMarca()
        {
            // Arrange
            var idBuscado = 1;

            // Act
            var resultado = await _service.ObtenerPorIdAsync(idBuscado);

            // Assert
            resultado.Should().NotBeNull();
            resultado!.Id.Should().Be(idBuscado);
            resultado.Nombre.Should().Be("Toyota");
        }

        [Fact]
        public async Task ObtenerPorIdAsync_ConIdInvalido_DebeRetornarNull()
        {
            // Arrange
            var idInvalido = 999;

            // Act
            var resultado = await _service.ObtenerPorIdAsync(idInvalido);

            // Assert
            resultado.Should().BeNull();
        }

        [Fact]
        public async Task ObtenerActivasAsync_DebeRetornarSoloMarcasActivas()
        {
            // Act
            var resultado = await _service.ObtenerActivasAsync();

            // Assert
            resultado.Should().NotBeNull();
            resultado.Should().HaveCount(2);
            resultado.Should().OnlyContain(m => m.Activa == true);
        }

        [Fact]
        public async Task ObtenerPorPaisAsync_DebeRetornarMarcasDelPais()
        {
            // Arrange
            var pais = "Alemania";

            // Act
            var resultado = await _service.ObtenerPorPaisAsync(pais);

            // Assert
            resultado.Should().NotBeNull();
            resultado.Should().HaveCount(1);
            resultado.First().PaisOrigen.Should().Be(pais);
        }

        [Fact]
        public async Task ObtenerPorPaisAsync_ConPaisSinMarcas_DebeRetornarListaVacia()
        {
            // Arrange
            var pais = "Francia";

            // Act
            var resultado = await _service.ObtenerPorPaisAsync(pais);

            // Assert
            resultado.Should().NotBeNull();
            resultado.Should().BeEmpty();
        }

        [Fact]
        public async Task CrearAsync_ConDatosValidos_DebeCrearMarca()
        {
            // Arrange
            var nuevaMarca = new MarcaAuto
            {
                Nombre = "BMW",
                PaisOrigen = "Alemania",
                AnoFundacion = 1916,
                Activa = true
            };

            // Act
            var resultado = await _service.CrearAsync(nuevaMarca);

            // Assert
            resultado.Should().NotBeNull();
            resultado.Id.Should().BeGreaterThan(0);
            resultado.Nombre.Should().Be("BMW");
            resultado.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
            
            var marcaEnBd = await _context.MarcasAutos.FindAsync(resultado.Id);
            marcaEnBd.Should().NotBeNull();
        }

        [Fact]
        public async Task CrearAsync_ConNombreDuplicado_DebeLanzarExcepcion()
        {
            // Arrange
            var marcaDuplicada = new MarcaAuto
            {
                Nombre = "Toyota", // Ya existe en la BD
                PaisOrigen = "Japón",
                AnoFundacion = 1937,
                Activa = true
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.CrearAsync(marcaDuplicada)
            );
        }

        [Fact]
        public async Task ActualizarAsync_ConIdValido_DebeActualizarMarca()
        {
            // Arrange
            var idActualizar = 1;
            var marcaActualizada = new MarcaAuto
            {
                Nombre = "Toyota Motors",
                PaisOrigen = "Japón",
                AnoFundacion = 1937,
                Activa = true
            };

            // Act
            var resultado = await _service.ActualizarAsync(idActualizar, marcaActualizada);

            // Assert
            resultado.Should().BeTrue();
            
            var marcaEnBd = await _context.MarcasAutos.FindAsync(idActualizar);
            marcaEnBd.Should().NotBeNull();
            marcaEnBd!.Nombre.Should().Be("Toyota Motors");
        }

        [Fact]
        public async Task ActualizarAsync_ConIdInvalido_DebeRetornarFalse()
        {
            // Arrange
            var idInvalido = 999;
            var marcaActualizada = new MarcaAuto
            {
                Nombre = "Marca Inexistente",
                PaisOrigen = "País",
                Activa = true
            };

            // Act
            var resultado = await _service.ActualizarAsync(idInvalido, marcaActualizada);

            // Assert
            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task ActualizarAsync_ConNombreDuplicado_DebeLanzarExcepcion()
        {
            // Arrange
            var idActualizar = 1;
            var marcaConNombreDuplicado = new MarcaAuto
            {
                Nombre = "Ford", // Ya existe otra marca con este nombre
                PaisOrigen = "Japón",
                AnoFundacion = 1937,
                Activa = true
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.ActualizarAsync(idActualizar, marcaConNombreDuplicado)
            );
        }

        [Fact]
        public async Task EliminarAsync_ConIdValido_DebeEliminarMarca()
        {
            // Arrange
            var idEliminar = 1;

            // Act
            var resultado = await _service.EliminarAsync(idEliminar);

            // Assert
            resultado.Should().BeTrue();
            
            var marcaEnBd = await _context.MarcasAutos.FindAsync(idEliminar);
            marcaEnBd.Should().BeNull();
        }

        [Fact]
        public async Task EliminarAsync_ConIdInvalido_DebeRetornarFalse()
        {
            // Arrange
            var idInvalido = 999;

            // Act
            var resultado = await _service.EliminarAsync(idInvalido);

            // Assert
            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task ExisteNombreAsync_ConNombreExistente_DebeRetornarTrue()
        {
            // Arrange
            var nombreExistente = "Toyota";

            // Act
            var resultado = await _service.ExisteNombreAsync(nombreExistente);

            // Assert
            resultado.Should().BeTrue();
        }

        [Fact]
        public async Task ExisteNombreAsync_ConNombreInexistente_DebeRetornarFalse()
        {
            // Arrange
            var nombreInexistente = "Ferrari";

            // Act
            var resultado = await _service.ExisteNombreAsync(nombreInexistente);

            // Assert
            resultado.Should().BeFalse();
        }

        [Fact]
        public async Task ExisteNombreAsync_CaseInsensitive_DebeRetornarTrue()
        {
            // Arrange
            var nombreEnMayusculas = "TOYOTA";

            // Act
            var resultado = await _service.ExisteNombreAsync(nombreEnMayusculas);

            // Assert
            resultado.Should().BeTrue();
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}




