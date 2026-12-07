using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios
{
    // Pruebas funcionales del caso de uso "Comprar accesorios para impresión 3D"
    public class UCCompraAccesorios_UIT : UC_UIT
    {
        private ListAccesoriosParaComprar_PO listPO;
        private CreateCompraAccesorios_PO createPO;
        private DetailCompraAccesorios_PO detailPO;

        // Datos del SeedData
        private const string boquilla = "Boquilla 0.4mm";
        private const string cama = "Cama de Cristal";
        private const string alicates = "Alicates";

        public UCCompraAccesorios_UIT(ITestOutputHelper output) : base(output)
        {
            listPO = new ListAccesoriosParaComprar_PO(_driver, _output);
            createPO = new CreateCompraAccesorios_PO(_driver, _output);
            detailPO = new DetailCompraAccesorios_PO(_driver, _output);
        }

        // Precondición del caso de uso: el cliente ha iniciado sesión
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Paso 1: el cliente entra en "Comprar accesorios" desde el menú
        private void InitialStepsForCompraAccesorios()
        {
            Precondition_perform_login();
            //pulsamos en el menú (si Blazor lo vuelve a pintar justo en ese momento, se repite el clic)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
                typeof(UnknownErrorException));
            wait.Until(d =>
            {
                d.FindElement(By.Id("CompraAccesorios")).Click();
                return d.Url.Contains("listaccesoriosparacomprar");
            });
            //esperamos a que Blazor haya conectado la página; si se ha quedado a medias, la recargamos
            if (!listPO.WaitForPaginaInteractiva(10))
            {
                _driver.Navigate().Refresh();
                listPO.WaitForPaginaInteractiva(30);
            }
        }

        // UC1_1: flujo básico. Compra de un accesorio y se muestra el detalle
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_1_FB_CompraCorrecta()
        {
            // Arrange
            var expectedLineas = new List<string[]> { new string[] { boquilla, "2" } };

            // Act
            InitialStepsForCompraAccesorios();
            listPO.AddAccesorio(boquilla);
            listPO.FinalizarCompra();
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1", "666111222", "Bizum");
            createPO.ModificarCantidad(boquilla, "2");
            createPO.Confirmar();

            // Assert
            Assert.True(detailPO.CheckDatosCompra("Peter Jackson", "Calle Mayor 1", "666111222", "Bizum"));
            Assert.True(detailPO.CheckAccesoriosComprados(expectedLineas));
        }

        // UC1_2: FA 2.2. Filtrar por nombre y por categoría
        [Theory]
        [InlineData("Boquilla", "Todas", boquilla, "Boquillas")]
        [InlineData("", "Herramientas", alicates, "Herramientas")]
        [InlineData("Cama", "BasesDeImpresion", cama, "BasesDeImpresion")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_2_FA2_2_FiltrarAccesorios(string filtroNombre, string filtroCategoria,
            string expectedNombre, string expectedCategoria)
        {
            // Arrange
            var expectedAccesorios = new List<string[]> { new string[] { expectedNombre, expectedCategoria } };

            // Act
            InitialStepsForCompraAccesorios();
            listPO.BuscarAccesorios(filtroNombre, filtroCategoria);

            // Assert
            Assert.True(listPO.CheckListaAccesorios(expectedAccesorios));
        }

        // UC1_3: FA 2.2. Ningún accesorio cumple el filtro
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_3_FA2_2_FiltroSinResultados()
        {
            // Act
            InitialStepsForCompraAccesorios();
            listPO.BuscarAccesorios("NoExiste", "Todas");

            // Assert
            Assert.True(listPO.CheckNoAccesorios("No se han encontrado accesorios."));
        }

        // UC1_4: FA 4. Con el carrito vacío no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_4_FA4_CarritoVacio()
        {
            // Act
            InitialStepsForCompraAccesorios();
            listPO.AddAccesorio(alicates);
            listPO.RemoveAccesorioDelCarrito(alicates);

            // Assert
            Assert.False(listPO.IsFinalizarCompraVisible());
        }

        // UC1_5: FA 7.1. Faltan datos obligatorios (nombre vacío)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_5_FA7_1_FaltaNombre()
        {
            // Act
            InitialStepsForCompraAccesorios();
            listPO.AddAccesorio(alicates);
            listPO.FinalizarCompra();
            createPO.RellenarDatos("", "Jackson", "Calle Mayor 1", "666111222", "PayPal");
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckValidationErrors("NombreCliente"));
        }

        // UC1_6: FA 7.2. Modificar accesorios sin perder los datos introducidos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_6_FA7_2_ModificarAccesoriosSinPerderDatos()
        {
            // Arrange
            var expectedLineas = new List<string[]> {
                new string[] { boquilla },
                new string[] { alicates }
            };

            // Act
            InitialStepsForCompraAccesorios();
            listPO.AddAccesorio(boquilla);
            listPO.FinalizarCompra();
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1", "666111222", "PayPal");
            createPO.ModificarAccesorios();
            listPO.AddAccesorio(alicates);
            listPO.FinalizarCompra();

            // Assert
            Assert.Equal("Peter", createPO.GetNombre());
            Assert.True(createPO.CheckLineas(expectedLineas));
        }

        // UC1_7: FA 3.1 / FA 7.3. Se piden más unidades de las que hay en stock
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_7_FA7_3_SinStock()
        {
            // Act
            InitialStepsForCompraAccesorios();
            listPO.AddAccesorio(alicates);
            listPO.FinalizarCompra();
            createPO.RellenarDatos("Peter", "Jackson", "Calle Mayor 1", "666111222", "TarjetaCredito");
            createPO.ModificarCantidad(alicates, "1000");
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckErrorsShown($"No hay stock suficiente para el accesorio {alicates}."));
        }
    }
}