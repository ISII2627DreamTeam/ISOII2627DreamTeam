using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraModelos3D
{
    // Pruebas funcionales del caso de uso "Comprar modelos 3D"
    public class UCCompraModelos3D_UIT : UC_UIT
    {
        private ListModelos3DParaComprar_PO listPO;
        private CrearCompraModelos3D_PO createPO;
        private DetailModelo3D_PO detailPO;

        // Id exacto del NavLink en NavMenu.razor
        private const string navMenuId = "ComprarModelos3D";

        // Datos del SeedData
        private const string modelo1Nombre = "Modelo 3D A";
        private const string modelo1Categoria = "Juguetes";
        private const string modelo1Formato = "STL";

        private const string modelo2Nombre = "Modelo 3D B";
        private const string modelo2Categoria = "Oficina";
        private const string modelo2Formato = "OBJ";

        private const string modelo3Nombre = "Modelo 3D C";
        private const string modelo3Categoria = "Mecánica";
        private const string modelo3Formato = "TresMF";

        public UCCompraModelos3D_UIT(ITestOutputHelper output) : base(output)
        {
            listPO = new ListModelos3DParaComprar_PO(_driver, _output);
            createPO = new CrearCompraModelos3D_PO(_driver, _output);
            detailPO = new DetailModelo3D_PO(_driver, _output);
        }

        // Precondición del caso de uso: el cliente ha iniciado sesión (usuario de SeedData)
        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        // Paso 1: el cliente entra en "Comprar modelos 3D" desde el menú
        private void InitialStepsForCompraModelos3D()
        {
            Precondition_perform_login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException),
                typeof(UnknownErrorException));
            wait.Until(d =>
            {
                d.FindElement(By.Id(navMenuId)).Click();
                return d.Url.Contains("listmodelos3dparacomprar");
            });

            if (!listPO.WaitForPaginaInteractiva(10))
            {
                _driver.Navigate().Refresh();
                listPO.WaitForPaginaInteractiva(30);
            }
        }

        // UC2_1: Flujo básico. Seleccionar modelo, añadir licencia, confirmar y ver detalle
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_1_FB_CompraCorrecta()
        {
            // Arrange (nombre y categoría propios para no duplicar filas en UC2_2)
            string nombreCompra = "Pieza Test Compra";
            string categoriaCompra = "TestCompra";
            string precioCompra = "12";
            string licencia = "Licencia Comercial";
            string fechaEsperada = DateTime.Today.AddYears(1).ToString("dd/MM/yyyy");
            var expectedLicencias = new List<string[]> { new string[] { licencia, fechaEsperada } };

            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.FinalizarCompra();
            createPO.RellenarDatos(nombreCompra, categoriaCompra, modelo1Formato, precioCompra);
            createPO.AddLicencia(licencia);
            createPO.Confirmar();

            // Assert
            Assert.True(detailPO.CheckDatosModelo(nombreCompra, categoriaCompra, modelo1Formato, precioCompra));
            Assert.True(detailPO.CheckLicencias(expectedLicencias));
        }

        // UC2_2: FA 2.1. Filtrar por nombre, por categoría y por ambos
        [Theory]
        [InlineData(modelo1Nombre, "", modelo1Nombre, modelo1Categoria, modelo1Formato)]
        [InlineData("", modelo2Categoria, modelo2Nombre, modelo2Categoria, modelo2Formato)]
        [InlineData(modelo3Nombre, modelo3Categoria, modelo3Nombre, modelo3Categoria, modelo3Formato)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_2_FA2_1_FiltrarModelos3D(string filtroNombre, string filtroCategoria,
            string expectedNombre, string expectedCategoria, string expectedFormato)
        {
            // Arrange
            var expectedModelos = new List<string[]> { new string[] { expectedNombre, expectedCategoria, expectedFormato } };

            // Act
            InitialStepsForCompraModelos3D();
            listPO.BuscarModelos3D(filtroNombre, filtroCategoria);

            // Assert
            Assert.True(listPO.CheckListaModelos3D(expectedModelos));
        }

        // UC2_3: FA 2.2. Ningún modelo 3D cumple el filtro
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_3_FA2_2_FiltroSinResultados()
        {
            // Act
            InitialStepsForCompraModelos3D();
            listPO.BuscarModelos3D("NoExisteXYZ", "");

            // Assert
            Assert.True(listPO.CheckNoModelos3D("No se han encontrado modelos 3D."));
        }

        // UC2_4: FA 5. Con el carrito vacío no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_4_FA5_CarritoVacio()
        {
            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.RemoveModeloDelCarrito(modelo1Nombre);

            // Assert
            Assert.False(listPO.IsFinalizarCompraVisible());
        }

        // UC2_5: FA 7.1. Faltan datos obligatorios o precio inválido
        [Theory]
        [InlineData("", modelo1Categoria, modelo1Formato, "15", "Nombre")]
        [InlineData(modelo1Nombre, "", modelo1Formato, "15", "La categoría es obligatoria")]
        [InlineData(modelo1Nombre, modelo1Categoria, modelo1Formato, "0", "Precio")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_5_FA7_1_FaltanDatosObligatorios(string nombre, string categoria,
            string formato, string precio, string expectedError)
        {
            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.FinalizarCompra();
            createPO.RellenarDatos(nombre, categoria, formato, precio);
            createPO.AddLicencia("Licencia Estandar");
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckValidationErrors(expectedError));
        }

        // UC2_6: FA 7.1. Sin licencias asociadas (error devuelto por la API)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_6_FA7_1_SinLicencias()
        {
            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.FinalizarCompra();
            createPO.Confirmar();

            // Assert
            Assert.True(createPO.CheckErrorsShown("Debe proporcionar al menos una licencia para crear el modelo 3D."));
        }

        // UC2_7: FA 7.2. Volver a la lista para modificar el modelo sin perder los datos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_7_FA7_2_ModificarModeloSinPerderDatos()
        {
            // Arrange
            string licencia = "Licencia Guardada";
            string fechaEsperada = DateTime.Today.AddYears(1).ToString("dd/MM/yyyy");
            var expectedLicencias = new List<string[]> { new string[] { licencia, fechaEsperada } };

            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.FinalizarCompra();
            createPO.AddLicencia(licencia);
            createPO.ModificarModelo();

            // Assert
            Assert.True(listPO.IsModeloEnCarrito(modelo1Nombre));

            listPO.FinalizarCompra();
            Assert.Equal(modelo1Nombre, createPO.GetNombre());
            Assert.True(createPO.CheckLicencias(expectedLicencias));
        }

        // UC2_8: FA 7.4. Aviso cuando una licencia expira en el próximo mes
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_8_FA7_4_AvisoLicenciaProximaAExpirar()
        {
            // Arrange
            string licencia = "Licencia Temporal";
            DateTime fechaProxima = DateTime.Today.AddDays(10);
            string expectedWarning = $"{licencia} (límite: {fechaProxima:dd/MM/yyyy})";

            // Act
            InitialStepsForCompraModelos3D();
            listPO.AddModelo(modelo1Nombre);
            listPO.FinalizarCompra();
            createPO.AddLicencia(licencia, fechaProxima);

            // Assert
            Assert.True(createPO.CheckWarningLicenciaExpiracion(expectedWarning));
        }

        
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EXAMEN_SPRINT3()
        {
        
            var expectedModelo1 = new List<string[]>
            {
                new string[] {modelo1Nombre, modelo1Categoria, modelo1Formato}
            };
             var expectedModelo2 = new List<string[]>
            {
                new string[] {modelo2Nombre, modelo2Categoria, modelo2Formato}
            };

            string nombreCompra = "Pieza Examen Compra";
            string categoriaCompra = "ExamenCompra";
            string precioCompra = "12";
            string licencia = "Licencia Comercial";
            string fechaEsperada = DateTime.Today.AddYears(1).ToString("dd/MM/yyyy");
            var expectedLicencias = new List<string[]> { new string[] { licencia, fechaEsperada } };

        
            //ACT

            //Inicia Sesión, se mete en CompraModelos3D...
            InitialStepsForCompraModelos3D();

            
            //Buscamos el 1º Modelo por nombre, vemos que es el esperado y lo añadimos
            listPO.BuscarModelos3D(modelo1Nombre,"");
            Assert.True(listPO.CheckListaModelos3D(expectedModelo1));
            listPO.AddModelo(modelo1Nombre);

            //Buscamos el 2º Modelo por categoria, vemos que es el esperado y lo añadimos
            listPO.BuscarModelos3D("", modelo2Categoria);
            Assert.True(listPO.CheckListaModelos3D(expectedModelo2));
            listPO.AddModelo(modelo2Nombre);

            //Comprobamos que los dos modelos estén en el carrito
            Assert.True(listPO.IsModeloEnCarrito(modelo1Nombre)); 
            Assert.True(listPO.IsModeloEnCarrito(modelo2Nombre));


            //Finalizamos la compra, pero volvemos. Quitamos el modelo1 y comprobamos que siga el 2º
            listPO.FinalizarCompra();
            createPO.ModificarModelo();
            listPO.RemoveModeloDelCarrito(modelo1Nombre);
            Assert.True(listPO.IsModeloEnCarrito(modelo2Nombre));

            //Finalizar la compra finalmente introduciendo los datos de compra
            listPO.FinalizarCompra();
            Assert.Equal(modelo2Nombre, createPO.GetNombre());
            createPO.RellenarDatos(nombreCompra,categoriaCompra, modelo2Formato, precioCompra);
            createPO.AddLicencia(licencia);
            createPO.Confirmar();

            //Comprobamos que estén bien los datos de compra y la licencia.            
            Assert.True(detailPO.CheckDatosModelo(nombreCompra,categoriaCompra,modelo2Formato,precioCompra));
            Assert.True(detailPO.CheckLicencias(expectedLicencias));



        }
    }
}