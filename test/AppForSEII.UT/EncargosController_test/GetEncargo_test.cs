using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.EncargoParaCrearDTOs;
using AppForSEII.API.DTOs.EncargoDetalleDTOs;

namespace AppForSEII.UT.EncargosController_test
{
    // Pruebas unitarias del método GET GetEncargo (paso 7: vista del encargo realizado)
    public class GetEncargo_test : AppForSEII4SqliteUT
    {
        public GetEncargo_test()
        {
            // Material 1: ABS Rojo (0,06 €/g, 500 g). Pieza 1: Soporte Pared (50 g), válida con ABS Rojo.
            var abs = new Material("ABS Rojo", 0.06m, 500m);
            var soporte = new Pieza3D("Soporte Pared", 50.0m, (CategoriaPieza)1);
            soporte.MaterialesValidos.Add(abs);

            _context.Add(abs);
            _context.Add(soporte);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetEncargo_Existe_test()
        {
            // Arrange: se crea un encargo con el POST del propio controlador (2 unidades de la pieza 1 con el material 1)
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;
            var controller = new EncargosController(_context, logger);

            var encargoParaCrear = new EncargoParaCrearDTO(
                "Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba",
                MetodoPago.Bizum, new List<LineaEncargoParaCrearDTO> { new LineaEncargoParaCrearDTO(1, 1, 2) });
            var postResult = await controller.PostEncargoImpresion(encargoParaCrear);
            var created = Assert.IsType<CreatedAtActionResult>(postResult.Result);
            var encargoCreado = Assert.IsType<EncargoParaCrearDTO>(created.Value);

            // Act
            var result = await controller.GetEncargo(encargoCreado.Id);

            // Assert: 50 g x 0,06 €/g = 3,00 € por unidad; 2 unidades = 6,00 €
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actual = Assert.IsType<EncargoDetalleDTO>(okResult.Value);

            // La fecha la pone la API con DateTime.Now, así que se toma la del resultado
            var expected = new EncargoDetalleDTO(
                encargoCreado.Id, "Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba",
                MetodoPago.Bizum, actual.FechaEncargo, 6.00m,
                new List<LineaEncargoDetalleDTO>
                {
                    new LineaEncargoDetalleDTO("Soporte Pared", (CategoriaPieza)1, 50.0m, "ABS Rojo", 2, 3.00m, 6.00m)
                });

            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task GetEncargo_NoExiste_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;
            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.GetEncargo(9999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
