using AppForSEII.UIT.Shared;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AppForSEII.UIT.Encargos
{
    // Pruebas funcionales del caso de uso "Encargar impresión de piezas 3D"
    public class UCEncargos_UIT : UC_UIT
    {
        private ListPiezasParaEncargar_PO listPO;
        private CrearEncargo_PO createPO;
        private DetailPiezaParaEncargar_PO detailPO;
        private DetailEncargo_PO detailEncargoPO;

        // ===== Datos del SeedData =====
        // Piezas (Id, nombre, categoría)
        private const int idEngranaje = 1;
        private const string engranaje = "Engranaje Helicoidal";      // 25,5 g - Decoracion - PLA Blanco y PETG Negro
        private const int idSoporte = 2;
        private const string soporte = "Soporte Pared";               // 50 g   - MiniaturasYMaquetas - PETG Negro y ABS Rojo
        private const int idFigura = 3;
        private const string figura = "Figura articulada";            // 15 g   - Repuestos - PLA Blanco

        // Materiales (Id como texto, porque es el value del <option>)
        private const string idPETGNegro = "2";                       // 0,08 €/g - stock 50 g
        private const string idABSRojo = "3";                         // 0,06 €/g - stock 50 g
        private const string plaBlanco = "PLA Blanco";                // 0,05 €/g - stock 10 g
        private const string petgNegro = "PETG Negro";

        public UCEncargos_UIT(ITestOutputHelper output) : base(output)
        {
            listPO = new ListPiezasParaEncargar_PO(_driver, _output);
            createPO = new CrearEncargo_PO(_driver, _output);
            detailPO = new DetailPiezaParaEncargar_PO(_driver, _output);
            detailEncargoPO = new DetailEncargo_PO(_driver, _output);
        }

        // Precondición del caso de uso: el cliente ha iniciado sesión
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
            // Esperamos a que el login termine (la web nos saca de la página de Login).
            // Si no esperamos, el siguiente clic cancela el login y la prueba falla.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));
        }

        // El cliente entra en "Encargar piezas" desde el menú
        private void InitialStepsForEncargos()
        {
            Precondition_perform_login();
            //pulsamos en el menú (si Blazor todavía no ha conectado la página, se repite el clic)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
                typeof(UnknownErrorException), typeof(ElementClickInterceptedException));
            try
            {
                wait.Until(d =>
                {
                    d.FindElement(By.Id("EncargarPiezas")).Click();
                    return d.Url.Contains("encargos/listpiezasparaencargar");
                });
            }
            catch (WebDriverTimeoutException)
            {
                // si el menú no ha respondido, abrimos la página directamente
                _driver.Navigate().GoToUrl(_URI + "encargos/listpiezasparaencargar");
            }
            //esperamos a que Blazor haya conectado la página; si se ha quedado a medias, la recargamos
            if (!listPO.WaitForPaginaInteractiva(15))
            {
                _driver.Navigate().Refresh();
                listPO.WaitForPaginaInteractiva(30);
            }
        }

        // Añade una pieza al carrito y pasa a la vista de crear el encargo
        private void IrACrearEncargoCon(string pieza)
        {
            InitialStepsForEncargos();
            listPO.AddPieza(pieza);
            listPO.FinalizarEncargo();
        }

        // UC_1: flujo básico. Encargo de una pieza con un material válido y stock suficiente,
        // y se muestra la vista del encargo realizado (paso 7)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_1_FB_EncargoCorrecto()
        {
            // Act (Soporte 50 g x 1 con ABS Rojo: hay 50 g de stock).
            // Se usa ABS Rojo para no gastar el PETG Negro del que dependen UC_7 y UC_11.
            IrACrearEncargoCon(soporte);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "Bizum");
            createPO.ElegirMaterial(idSoporte, idABSRojo);
            createPO.Confirmar();

            // Assert: vista del encargo realizado (50 g x 0,06 €/g = 3,00 €)
            var expectedPiezas = new List<string[]> {
                new string[] { soporte, "MiniaturasYMaquetas", "50 g", "ABS Rojo", "1", "3,00 €", "3,00 €" }
            };
            Assert.True(detailEncargoPO.CheckDatosEncargo("Peter Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Bizum"));
            Assert.True(detailEncargoPO.CheckPiezas(expectedPiezas));
            Assert.True(detailEncargoPO.CheckPrecioTotal("3,00 €"));
        }

        // UC_2: filtrar por nombre y por categoría
        [Theory]
        [InlineData("Engranaje", "Todas", engranaje, "Decoracion")]
        [InlineData("", "MiniaturasYMaquetas", soporte, "MiniaturasYMaquetas")]
        [InlineData("", "Repuestos", figura, "Repuestos")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_2_FA_FiltrarPiezas(string filtroNombre, string filtroCategoria,
            string expectedNombre, string expectedCategoria)
        {
            // Arrange
            var expectedPiezas = new List<string[]> { new string[] { expectedNombre, expectedCategoria } };

            // Act
            InitialStepsForEncargos();
            listPO.BuscarPiezas(filtroNombre, filtroCategoria);

            // Assert
            Assert.True(listPO.CheckListaPiezas(expectedPiezas));
        }

        // UC_3: ninguna pieza cumple el filtro
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_3_FA_FiltroSinResultados()
        {
            // Act
            InitialStepsForEncargos();
            listPO.BuscarPiezas("NoExiste", "Todas");

            // Assert
            Assert.True(listPO.CheckNoPiezas("No se han encontrado piezas."));
        }

        // UC_4: con el carrito vacío no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_4_FA_CarritoVacio()
        {
            // Act
            InitialStepsForEncargos();
            listPO.AddPieza(engranaje);
            listPO.RemovePiezaDelCarrito(engranaje);

            // Assert
            Assert.False(listPO.IsFinalizarEncargoVisible());
        }

        // UC_5: faltan datos obligatorios (nombre vacío)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_5_FA_FaltaNombre()
        {
            // Act
            IrACrearEncargoCon(engranaje);
            createPO.RellenarDatos("", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "PayPal");
            createPO.ElegirMaterial(idEngranaje, idPETGNegro);
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckValidationErrors("NombreCliente"));
        }

        // UC_6: no se elige material para la pieza
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_6_FA_SinMaterial()
        {
            // Act (Figura articulada no tiene ningún material disponible, así que no llega material preseleccionado)
            IrACrearEncargoCon(figura);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "PayPal");
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckErrorsShown("Debes elegir un material para cada pieza."));
        }

        // UC_7: FA 7.4. No hay material suficiente al confirmar: se avisa y se vuelve a la selección de piezas
        // (Engranaje 25,5 g x 2 = 51 g con PETG Negro, que solo tiene 50 g)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_7_FA7_4_SinStockVuelveASeleccion()
        {
            // Act
            IrACrearEncargoCon(engranaje);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "TarjetaCredito");
            createPO.ElegirMaterial(idEngranaje, idPETGNegro);
            createPO.ModificarCantidad(idEngranaje, "2");
            createPO.Confirmar();

            // Assert: se vuelve a la vista de selección con el aviso (mensaje exacto de EncargosController)
            // y el carrito se conserva, así que se puede volver a finalizar el encargo
            Assert.True(listPO.CheckErrorStock(
                $"Error! No hay suficiente stock del material '{petgNegro}' para imprimir 2 unidades de '{engranaje}'."));
            Assert.True(listPO.IsFinalizarEncargoVisible());
        }

        // UC_8: modificar piezas sin perder los datos introducidos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_8_FA_ModificarPiezasSinPerderDatos()
        {
            // Arrange
            var expectedLineas = new List<string[]> {
                new string[] { engranaje },
                new string[] { soporte }
            };

            // Act
            IrACrearEncargoCon(engranaje);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "PayPal");
            createPO.ModificarPiezas();
            listPO.AddPieza(soporte);
            listPO.FinalizarEncargo();

            // Assert
            Assert.Equal("Peter", createPO.GetNombre());
            Assert.True(createPO.CheckLineas(expectedLineas));
        }

        // UC_9: detalle de una pieza existente desde su enlace en la lista (Figura articulada: solo PLA Blanco)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_9_Detail_PiezaExistente()
        {
            // Arrange
            var expectedMateriales = new List<string[]> { new string[] { plaBlanco } };

            // Act
            InitialStepsForEncargos();
            listPO.VerDetallePieza(figura);

            // Assert
            Assert.True(detailPO.CheckDatosPieza(figura, "Repuestos"));
            Assert.True(detailPO.CheckMateriales(expectedMateriales));
        }

        // UC_10: detalle de una pieza que no existe
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_10_Detail_PiezaNoExiste()
        {
            // Act
            Precondition_perform_login();
            _driver.Navigate().GoToUrl(_URI + "encargos/detailpiezaparaencargar?PiezaID=9999");

            // Assert
            Assert.True(detailPO.CheckErrorPieza("No existe ninguna pieza con id = 9999"));
        }

        // UC_11: FA 2.1. El material por defecto no tiene stock y se muestra el más económico disponible
        // (Engranaje: su material por defecto, PLA Blanco, tiene 10 g y necesita 25,5 g -> se muestra PETG Negro)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_11_FA2_1_MaterialAlternativo()
        {
            // Act
            InitialStepsForEncargos();

            // Assert
            Assert.True(listPO.CheckMaterialPieza(engranaje, petgNegro));
            Assert.True(listPO.CheckMaterialPieza(engranaje, "(material por defecto sin stock)"));
        }

        // UC_12: FA 2.2. Ningún material válido de la pieza tiene stock y se notifica al usuario
        // (Figura articulada solo admite PLA Blanco: necesita 15 g y hay 10 g)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_12_FA2_2_SinMaterialDisponible()
        {
            // Act
            InitialStepsForEncargos();

            // Assert
            Assert.True(listPO.CheckMaterialPieza(figura, "Sin material disponible"));
        }

        // UC_13: FA 7.3. Al cambiar el material se actualizan el precio por unidad y el precio total
        // (Soporte 50 g: con PETG Negro 50 x 0,08 = 4,00 €; con ABS Rojo 50 x 0,06 = 3,00 €)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_13_FA7_3_CambiarMaterialActualizaPrecio()
        {
            // Act
            IrACrearEncargoCon(soporte);
            createPO.ElegirMaterial(idSoporte, idPETGNegro);
            bool precioConPETG = createPO.CheckPrecioUnidad(idSoporte, "4,00 €");
            createPO.ElegirMaterial(idSoporte, idABSRojo);

            // Assert
            Assert.True(precioConPETG);
            Assert.True(createPO.CheckPrecioUnidad(idSoporte, "3,00 €"));
            Assert.True(createPO.CheckPrecioTotal("3,00 €"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_14_ExamenSPR3()
        {   //Arrange
            var expectedEngranaje = new List<string[]> {new string[] {engranaje, "Decoracion"}};
            var expectedSoporte = new List<string[]> {new string[] {soporte, "MiniaturasYMaquetas"}};
            var expectedPiezas = new List<string[]> {new string[] { soporte, "MiniaturasYMaquetas", "50 g", "ABS Rojo", "1", "3,00 €", "3,00 €" }};

            //Act

            InitialStepsForEncargos();
            listPO.BuscarPiezas("Engranaje", "Todas");
            Assert.True(listPO.CheckListaPiezas(expectedEngranaje));
            listPO.AddPieza(engranaje);

            listPO.BuscarPiezas("", "MiniaturasYMaquetas");
            Assert.True(listPO.CheckListaPiezas(expectedSoporte));
            listPO.AddPieza(soporte);
            listPO.FinalizarEncargo();

            createPO.ModificarPiezas();
            listPO.RemovePiezaDelCarrito(engranaje);

            listPO.FinalizarEncargo();
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "PayPal");
            createPO.ElegirMaterial(idSoporte, idABSRojo);
            createPO.Confirmar();

            //Assert

            Assert.True(detailEncargoPO.CheckPiezas(expectedPiezas));
            Assert.True(detailEncargoPO.CheckPrecioTotal("3,00 €"));
        }
    }



}
