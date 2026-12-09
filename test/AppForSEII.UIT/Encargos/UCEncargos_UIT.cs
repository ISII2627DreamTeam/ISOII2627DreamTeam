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

        // ===== Datos del SeedData =====
        // Piezas (Id, nombre, categoría)
        private const int idEngranaje = 1;
        private const string engranaje = "Engranaje Helicoidal";      // 25,5 g - Decoracion - PLA Blanco y PETG Negro
        private const string soporte = "Soporte Pared";               // 50 g   - MiniaturasYMaquetas - PETG Negro y ABS Rojo
        private const int idFigura = 3;
        private const string figura = "Figura articulada";            // 15 g   - Repuestos - PLA Blanco

        // Materiales (Id como texto, porque es el value del <option>)
        private const string idPLABlanco = "1";                       // stock 10 g
        private const string idPETGNegro = "2";                       // stock 50 g
        private const string plaBlanco = "PLA Blanco";

        public UCEncargos_UIT(ITestOutputHelper output) : base(output)
        {
            listPO = new ListPiezasParaEncargar_PO(_driver, _output);
            createPO = new CrearEncargo_PO(_driver, _output);
            detailPO = new DetailPiezaParaEncargar_PO(_driver, _output);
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

        // UC_1: flujo básico. Encargo de una pieza con un material válido y stock suficiente
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_1_FB_EncargoCorrecto()
        {
            // Act (Engranaje 25,5 g x 1 con PETG Negro: hay 50 g de stock)
            IrACrearEncargoCon(engranaje);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "Bizum");
            createPO.ElegirMaterial(idEngranaje, idPETGNegro);
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckEncargoCreado("El encargo se ha realizado correctamente."));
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
            // Act
            IrACrearEncargoCon(engranaje);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "PayPal");
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckErrorsShown("Debes elegir un material para cada pieza."));
        }

        // UC_7: no hay stock suficiente del material (Figura 15 g con PLA Blanco, que solo tiene 10 g)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_7_FA_SinStock()
        {
            // Act
            IrACrearEncargoCon(figura);
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1, Albacete, España", "666111222", "Encargo de prueba", "TarjetaCredito");
            createPO.ElegirMaterial(idFigura, idPLABlanco);
            createPO.Confirmar();

            // Assert (mensaje exacto de EncargosController)
            Assert.True(createPO.CheckErrorsShown(
                $"Error! No hay suficiente stock del material '{plaBlanco}' para imprimir 1 unidades de '{figura}'."));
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

        // UC_9: detalle de una pieza existente (Figura articulada: solo PLA Blanco)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_9_Detail_PiezaExistente()
        {
            // Arrange
            var expectedMateriales = new List<string[]> { new string[] { plaBlanco } };

            // Act
            Precondition_perform_login();
            _driver.Navigate().GoToUrl(_URI + $"encargos/detailpiezaparaencargar?PiezaID={idFigura}");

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
    }
}