using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.EncargoImpresionDTOs;

namespace AppForSEII.UT.EncargosController_test
{
    // Pruebas unitarias del material por defecto que devuelve GetPiezasParaEncargar (FA 2.1 y FA 2.2)
    public class GetPiezasParaEncargarMaterialPorDefecto_test : AppForSEII4SqliteUT
    {
        public GetPiezasParaEncargarMaterialPorDefecto_test()
        {
            // Mismos datos que SeedData: Ids 1, 2 y 3 en el orden de inserción
            var pla = new Material("PLA Blanco", 0.05m, 10m);
            var petg = new Material("PETG Negro", 0.08m, 50m);
            var abs = new Material("ABS Rojo", 0.06m, 50m);

            var engranaje = new Pieza3D("Engranaje Helicoidal", 25.5m, (CategoriaPieza)0);
            engranaje.MaterialesValidos.Add(pla);
            engranaje.MaterialesValidos.Add(petg);

            var soporte = new Pieza3D("Soporte Pared", 50.0m, (CategoriaPieza)1);
            soporte.MaterialesValidos.Add(petg);
            soporte.MaterialesValidos.Add(abs);

            var figura = new Pieza3D("Figura articulada", 15.0m, (CategoriaPieza)2);
            figura.MaterialesValidos.Add(pla);

            _context.AddRange(new List<Material> { pla, petg, abs });
            _context.AddRange(new List<Pieza3D> { engranaje, soporte, figura });
            _context.SaveChanges();
        }

        [Theory]
        // FA 2.1: el material por defecto (PLA Blanco, 10 g) no basta para 25,5 g -> el más económico con stock: PETG Negro
        [InlineData("Engranaje", 2, "PETG Negro", true, 1)]
        // El material por defecto (PETG Negro, 50 g) basta para 50 g -> se mantiene
        [InlineData("Soporte", 2, "PETG Negro", false, 1)]
        // FA 2.2: ningún material válido tiene stock suficiente (PLA Blanco, 10 g, para 15 g)
        [InlineData("Figura", 0, null, false, 0)]
        public async Task GetPiezasParaEncargar_MaterialPorDefecto_test(string filtroNombre, int expectedMaterialId,
            string? expectedMaterial, bool expectedAlternativo, int expectedCantidadDisponible)
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;
            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.GetPiezasParaEncargar(filtroNombre, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var piezas = Assert.IsType<List<PiezaParaEncargarDTO>>(okResult.Value);
            var pieza = Assert.Single(piezas);
            Assert.Equal(expectedMaterialId, pieza.MaterialPorDefectoId);
            Assert.Equal(expectedMaterial, pieza.MaterialPorDefecto);
            Assert.Equal(expectedAlternativo, pieza.EsMaterialAlternativo);
            // Paso 2: unidades que se pueden imprimir con el stock del material (50 g / 25,5 g = 1; 50 g / 50 g = 1)
            Assert.Equal(expectedCantidadDisponible, pieza.CantidadDisponible);
        }
    }
}
