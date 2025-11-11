using FluentAssertions;
using MarcasAutosApi.Controllers;
using MarcasAutosApi.Models;
using MarcasAutosApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MarcasAutosApi.Tests.Controllers
{
    /// <summary>
    /// Tests unitarios para el controlador MarcasAutoController
    /// </summary>
    public class MarcasAutoControllerTests
    {
        private readonly Mock<IMarcaAutoService> _serviceMock;
        private readonly Mock<ILogger<MarcasAutoController>> _loggerMock;
        private readonly MarcasAutoController _controller;

        public MarcasAutoControllerTests()
        {
            _serviceMock = new Mock<IMarcaAutoService>();
            _loggerMock = new Mock<ILogger<MarcasAutoController>>();
            _controller = new MarcasAutoController(_serviceMock.Object, _loggerMock.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_DebeRetornarOkConListaDeMarcas()
        {
            // Arrange
            var marcasEsperadas = new List<MarcaAuto>
            {
                new MarcaAuto { Id = 1, Nombre = "Toyota", PaisOrigen = "Japón", Activa = true },
                new MarcaAuto { Id = 2, Nombre = "Ford", PaisOrigen = "Estados Unidos", Activa = true }
            };
            _serviceMock.Setup(s => s.ObtenerTodasAsync()).ReturnsAsync(marcasEsperadas);

            // Act
            var resultado = await _controller.GetAll();

            // Assert
            var okResult = resultado.Result.Should().BeOfType<OkObjectResult>().Subject;
            var marcas = okResult.Value.Should().BeAssignableTo<IEnumerable<MarcaAuto>>().Subject;
            marcas.Should().HaveCount(2);
            marcas.Should().BeEquivalentTo(marcasEsperadas);
        }

        [Fact]
        public async Task GetAll_CuandoOcurreError_DebeRetornar500()
        {
            // Arrange
            _serviceMock.Setup(s => s.ObtenerTodasAsync()).ThrowsAsync(new Exception("Error de base de datos"));

            // Act
            var resultado = await _controller.GetAll();

            // Assert
            var statusResult = resultado.Result.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_ConIdValido_DebeRetornarOkConMarca()
        {
            // Arrange
            var idBuscado = 1;
            var marcaEsperada = new MarcaAuto 
            { 
                Id = idBuscado, 
                Nombre = "Toyota", 
                PaisOrigen = "Japón", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.ObtenerPorIdAsync(idBuscado)).ReturnsAsync(marcaEsperada);

            // Act
            var resultado = await _controller.GetById(idBuscado);

            // Assert
            var okResult = resultado.Result.Should().BeOfType<OkObjectResult>().Subject;
            var marca = okResult.Value.Should().BeOfType<MarcaAuto>().Subject;
            marca.Should().BeEquivalentTo(marcaEsperada);
        }

        [Fact]
        public async Task GetById_ConIdInvalido_DebeRetornarNotFound()
        {
            // Arrange
            var idInvalido = 999;
            _serviceMock.Setup(s => s.ObtenerPorIdAsync(idInvalido)).ReturnsAsync((MarcaAuto?)null);

            // Act
            var resultado = await _controller.GetById(idInvalido);

            // Assert
            resultado.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task GetById_CuandoOcurreError_DebeRetornar500()
        {
            // Arrange
            var id = 1;
            _serviceMock.Setup(s => s.ObtenerPorIdAsync(id)).ThrowsAsync(new Exception("Error de base de datos"));

            // Act
            var resultado = await _controller.GetById(id);

            // Assert
            var statusResult = resultado.Result.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region GetActivas Tests

        [Fact]
        public async Task GetActivas_DebeRetornarOkConMarcasActivas()
        {
            // Arrange
            var marcasActivas = new List<MarcaAuto>
            {
                new MarcaAuto { Id = 1, Nombre = "Toyota", PaisOrigen = "Japón", Activa = true },
                new MarcaAuto { Id = 2, Nombre = "Ford", PaisOrigen = "Estados Unidos", Activa = true }
            };
            _serviceMock.Setup(s => s.ObtenerActivasAsync()).ReturnsAsync(marcasActivas);

            // Act
            var resultado = await _controller.GetActivas();

            // Assert
            var okResult = resultado.Result.Should().BeOfType<OkObjectResult>().Subject;
            var marcas = okResult.Value.Should().BeAssignableTo<IEnumerable<MarcaAuto>>().Subject;
            marcas.Should().HaveCount(2);
            marcas.Should().OnlyContain(m => m.Activa);
        }

        #endregion

        #region GetByPais Tests

        [Fact]
        public async Task GetByPais_DebeRetornarOkConMarcasDelPais()
        {
            // Arrange
            var pais = "Japón";
            var marcasDelPais = new List<MarcaAuto>
            {
                new MarcaAuto { Id = 1, Nombre = "Toyota", PaisOrigen = pais, Activa = true },
                new MarcaAuto { Id = 2, Nombre = "Honda", PaisOrigen = pais, Activa = true }
            };
            _serviceMock.Setup(s => s.ObtenerPorPaisAsync(pais)).ReturnsAsync(marcasDelPais);

            // Act
            var resultado = await _controller.GetByPais(pais);

            // Assert
            var okResult = resultado.Result.Should().BeOfType<OkObjectResult>().Subject;
            var marcas = okResult.Value.Should().BeAssignableTo<IEnumerable<MarcaAuto>>().Subject;
            marcas.Should().HaveCount(2);
            marcas.Should().OnlyContain(m => m.PaisOrigen == pais);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ConDatosValidos_DebeRetornarCreatedAtAction()
        {
            // Arrange
            var nuevaMarca = new MarcaAuto 
            { 
                Nombre = "BMW", 
                PaisOrigen = "Alemania", 
                AnoFundacion = 1916,
                Activa = true 
            };
            var marcaCreada = new MarcaAuto 
            { 
                Id = 1, 
                Nombre = "BMW", 
                PaisOrigen = "Alemania", 
                AnoFundacion = 1916,
                Activa = true,
                FechaCreacion = DateTime.UtcNow
            };
            _serviceMock.Setup(s => s.CrearAsync(nuevaMarca)).ReturnsAsync(marcaCreada);

            // Act
            var resultado = await _controller.Create(nuevaMarca);

            // Assert
            var createdResult = resultado.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(_controller.GetById));
            createdResult.RouteValues!["id"].Should().Be(marcaCreada.Id);
            var marca = createdResult.Value.Should().BeOfType<MarcaAuto>().Subject;
            marca.Should().BeEquivalentTo(marcaCreada);
        }

        [Fact]
        public async Task Create_ConModelStateInvalido_DebeRetornarBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Nombre", "El nombre es requerido");
            var marcaInvalida = new MarcaAuto { Nombre = "", PaisOrigen = "País", Activa = true };

            // Act
            var resultado = await _controller.Create(marcaInvalida);

            // Assert
            resultado.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_ConNombreDuplicado_DebeRetornarBadRequest()
        {
            // Arrange
            var marcaDuplicada = new MarcaAuto 
            { 
                Nombre = "Toyota", 
                PaisOrigen = "Japón", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.CrearAsync(marcaDuplicada))
                .ThrowsAsync(new InvalidOperationException("Ya existe una marca con el nombre 'Toyota'"));

            // Act
            var resultado = await _controller.Create(marcaDuplicada);

            // Assert
            resultado.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Create_CuandoOcurreError_DebeRetornar500()
        {
            // Arrange
            var nuevaMarca = new MarcaAuto 
            { 
                Nombre = "BMW", 
                PaisOrigen = "Alemania", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.CrearAsync(nuevaMarca)).ThrowsAsync(new Exception("Error de base de datos"));

            // Act
            var resultado = await _controller.Create(nuevaMarca);

            // Assert
            var statusResult = resultado.Result.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task Update_ConDatosValidos_DebeRetornarNoContent()
        {
            // Arrange
            var idActualizar = 1;
            var marcaActualizada = new MarcaAuto 
            { 
                Nombre = "Toyota Motors", 
                PaisOrigen = "Japón", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.ActualizarAsync(idActualizar, marcaActualizada)).ReturnsAsync(true);

            // Act
            var resultado = await _controller.Update(idActualizar, marcaActualizada);

            // Assert
            resultado.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task Update_ConIdInvalido_DebeRetornarNotFound()
        {
            // Arrange
            var idInvalido = 999;
            var marcaActualizada = new MarcaAuto 
            { 
                Nombre = "Marca", 
                PaisOrigen = "País", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.ActualizarAsync(idInvalido, marcaActualizada)).ReturnsAsync(false);

            // Act
            var resultado = await _controller.Update(idInvalido, marcaActualizada);

            // Assert
            resultado.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task Update_ConModelStateInvalido_DebeRetornarBadRequest()
        {
            // Arrange
            var id = 1;
            _controller.ModelState.AddModelError("Nombre", "El nombre es requerido");
            var marcaInvalida = new MarcaAuto { Nombre = "", PaisOrigen = "País", Activa = true };

            // Act
            var resultado = await _controller.Update(id, marcaInvalida);

            // Assert
            resultado.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Update_ConNombreDuplicado_DebeRetornarBadRequest()
        {
            // Arrange
            var id = 1;
            var marcaConNombreDuplicado = new MarcaAuto 
            { 
                Nombre = "Ford", 
                PaisOrigen = "Japón", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.ActualizarAsync(id, marcaConNombreDuplicado))
                .ThrowsAsync(new InvalidOperationException("Ya existe otra marca con el nombre 'Ford'"));

            // Act
            var resultado = await _controller.Update(id, marcaConNombreDuplicado);

            // Assert
            resultado.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Update_CuandoOcurreError_DebeRetornar500()
        {
            // Arrange
            var id = 1;
            var marcaActualizada = new MarcaAuto 
            { 
                Nombre = "Toyota", 
                PaisOrigen = "Japón", 
                Activa = true 
            };
            _serviceMock.Setup(s => s.ActualizarAsync(id, marcaActualizada))
                .ThrowsAsync(new Exception("Error de base de datos"));

            // Act
            var resultado = await _controller.Update(id, marcaActualizada);

            // Assert
            var statusResult = resultado.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_ConIdValido_DebeRetornarNoContent()
        {
            // Arrange
            var idEliminar = 1;
            _serviceMock.Setup(s => s.EliminarAsync(idEliminar)).ReturnsAsync(true);

            // Act
            var resultado = await _controller.Delete(idEliminar);

            // Assert
            resultado.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task Delete_ConIdInvalido_DebeRetornarNotFound()
        {
            // Arrange
            var idInvalido = 999;
            _serviceMock.Setup(s => s.EliminarAsync(idInvalido)).ReturnsAsync(false);

            // Act
            var resultado = await _controller.Delete(idInvalido);

            // Assert
            resultado.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task Delete_CuandoOcurreError_DebeRetornar500()
        {
            // Arrange
            var id = 1;
            _serviceMock.Setup(s => s.EliminarAsync(id)).ThrowsAsync(new Exception("Error de base de datos"));

            // Act
            var resultado = await _controller.Delete(id);

            // Assert
            var statusResult = resultado.Should().BeOfType<ObjectResult>().Subject;
            statusResult.StatusCode.Should().Be(500);
        }

        #endregion
    }
}




