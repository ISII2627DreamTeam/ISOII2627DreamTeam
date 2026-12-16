using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservaImpresora
{
    public class UCReservaImpresora_UIT : UC_UIT
    {
        private readonly ListImpresorasParaReservar_PO listPO;
        private readonly CreateReserva_PO createPO;
        private readonly DetailReserva_PO detailPO;

        // Datos del SeedData
        private const string impresoraA = "Impresora 3D A";
        private const string impresoraB = "Impresora 3D B";
        private const string impresoraC = "Impresora 3D C";

        // Datos del cliente
        private const string nombre = "Pedro";
        private const string apellidos = "García López";
        private const string direccion = "Calle Mayor 25, Albacete";

        // Catálogo esperado
        private readonly string[][] catalogo = {
            new[] { impresoraA, "Modelo A", "Filamento",
                "Impresora 3D de alta calidad para prototipos y producción en serie.", Precio(0.15m), Precio(10) },
            new[] { impresoraB, "Modelo B", "Resina",
                "Impresora 3D de resina para detalles finos y acabados suaves.", Precio(0.20m), Precio(15) },
            new[] { impresoraC, "Modelo C", "Filamento",
                "Impresora 3D de bajo costo para uso educativo.", Precio(0.10m), Precio(5) }
        };

        public UCReservaImpresora_UIT(ITestOutputHelper output) : base(output)
        {
            listPO = new ListImpresorasParaReservar_PO(_driver, _output);
            createPO = new CreateReserva_PO(_driver, _output);
            detailPO = new DetailReserva_PO(_driver, _output);
        }

        private static string Precio(decimal importe) => importe.ToString("N2") + " €";

        private void Precondition_perform_login()
        {
            Perform_login("peter@uclm.es", "OtherPass12$");
        }

        private void InitialStepsForReservaImpresora()
        {
            Precondition_perform_login();
            AbrirCatalogo();
        }

        private void AbrirCatalogo()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(UnknownErrorException));

            // Esperar a que el usuario haya iniciado sesión
            wait.Until(d => d.FindElements(
                By.CssSelector("form[action*='Account/Logout']")).Any());

            // Acceder al catálogo de impresoras
            wait.Until(d =>
            {
                var enlace = d.FindElement(By.Id("ReservarImpresoras"));
                return enlace.Displayed && enlace.Enabled;
            });

            _driver.FindElement(By.Id("ReservarImpresoras")).Click();

            // Esperar a que se cargue la página
            wait.Until(d => new Uri(d.Url).AbsolutePath.Contains(
                "listimpresorasparareservar",
                StringComparison.OrdinalIgnoreCase));

            // Comprobar el resultado de la carga del catálogo
            wait.Until(d =>
                d.FindElements(By.Id("TableOfImpresoras")).Any(e => e.Displayed) ||
                d.FindElements(By.Id("NoImpresoras")).Any(e => e.Displayed) ||
                d.FindElements(By.Id("ErrorImpresoras")).Any(e => e.Displayed));

            var error = _driver.FindElements(By.Id("ErrorImpresoras"))
                .FirstOrDefault(e => e.Displayed);

            Assert.True(error == null, error?.Text);
        }

        private void IniciarReserva(params int[] impresoras)
        {
            InitialStepsForReservaImpresora();

            foreach (int id in impresoras)
                listPO.AnadirImpresora(id);

            listPO.ReservarImpresoras();
            Assert.True(createPO.ComprobarVista());
        }

        // TC0: Acceso sin iniciar sesión
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC0_AccesoSinIniciarSesion()
        {
            // Act
            _driver.Navigate().GoToUrl(
                _URI + "reservasimpresora/listimpresorasparareservar");

            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            Assert.True(wait.Until(d => d.Url.Contains("Account/Login")));
            Assert.Empty(_driver.FindElements(By.Id("TableOfImpresoras")));
        }

        // TC1, TC2 y TC3: Flujo básico
        [Theory]
        [InlineData("UC98_TC1", "Tarjeta de crédito", "TarjetaCredito", 25, new int[] { 1, 2 })]
        [InlineData("UC98_TC2", "PayPal", "PayPal", 10, new int[] { 1 })]
        [InlineData("UC98_TC3", "Bizum", "Bizum", 5, new int[] { 3 })]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC1_TC3_FB_ReservaCorrecta(string caso, string pago,
            string pagoEsperado, int total, int[] impresoras)
        {
            // Arrange
            _output.WriteLine(caso);
            string direccionPrueba = direccion + " (UIT-98)";

            // Act: SELECT
            InitialStepsForReservaImpresora();
            Assert.True(listPO.ComprobarImpresoras(catalogo.ToList()));

            foreach (int id in impresoras)
            {
                listPO.AnadirImpresora(id);
                var d = catalogo[id - 1];

                Assert.True(listPO.ComprobarImpresoraEnCarrito(
                    id, d[0], "1 hora", d[5]));
            }

            Assert.True(listPO.ComprobarNumeroImpresorasCarrito(impresoras.Length));
            Assert.True(listPO.ComprobarPrecioTotal(Precio(total)));

            listPO.ReservarImpresoras();

            // CREATE
            Assert.True(createPO.ComprobarVista());
            Assert.True(createPO.ComprobarNumeroImpresoras(impresoras.Length));

            foreach (int id in impresoras)
                Assert.True(createPO.ComprobarImpresora(
                    id, catalogo[id - 1], "1 hora", catalogo[id - 1][5]));

            Assert.True(createPO.ComprobarPrecioTotal(Precio(total)));

            createPO.IntroducirDatosCliente(nombre, apellidos, direccionPrueba, pago);
            DateTime desde = DateTime.Now;
            createPO.ConfirmarReserva();

            // Assert: DETAILS
            Assert.True(detailPO.ComprobarVista());
            Assert.True(detailPO.ComprobarDatosCliente(
                nombre, apellidos, direccionPrueba, pagoEsperado));

            Assert.True(detailPO.ComprobarFechaReserva(desde, DateTime.Now));
            Assert.True(detailPO.ComprobarNumeroImpresoras(impresoras.Length));

            foreach (int id in impresoras)
            {
                var d = catalogo[id - 1];

                Assert.True(detailPO.ComprobarImpresora(id, d[0], d[1],
                    d[2], d[3], "1 hora", d[4], d[5], d[5]));
            }

            Assert.True(detailPO.ComprobarPrecioTotal(Precio(total)));
        }

        // TC4: FA 2.1. No hay impresoras disponibles
        // Requiere ejecutar previamente dbo.ReservaImpresoras.Ocupar.sql
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC4_FA2_1_SinImpresorasDisponibles()
        {
            // Act
            InitialStepsForReservaImpresora();

            // Assert
            Assert.True(listPO.ComprobarNoHayImpresoras());
            Assert.True(listPO.ComprobarBotonReservar(false));
        }

        // TC5, TC6 y TC7: FA 2.2. Filtrar impresoras
        [Theory]
        [InlineData("UC98_TC5", impresoraA, "Todos", 1)]
        [InlineData("UC98_TC6", "", "Resina", 2)]
        [InlineData("UC98_TC7", impresoraC, "Filamento", 3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC5_TC6_TC7_FA2_2_FiltrarImpresoras(string caso,
            string filtroNombre, string filtroTipo, int id)
        {
            // Arrange
            _output.WriteLine(caso);
            var esperadas = new List<string[]> { catalogo[id - 1] };

            // Act
            InitialStepsForReservaImpresora();
            listPO.BuscarImpresoras(filtroNombre, filtroTipo);

            // Assert
            Assert.True(listPO.ComprobarImpresoras(esperadas));
        }

        // TC8: FA 2.2. Filtro sin resultados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC8_FA2_2_FiltroSinResultados()
        {
            // Act
            InitialStepsForReservaImpresora();
            listPO.BuscarImpresoras(impresoraA, "Resina");

            // Assert
            Assert.True(listPO.ComprobarNoHayImpresoras());
        }

        // TC9: FA 5. Carrito vacío
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC9_FA5_CarritoVacio()
        {
            // Act
            InitialStepsForReservaImpresora();
            listPO.AnadirImpresora(1);
            listPO.EliminarImpresora(1);

            // Assert
            Assert.True(listPO.ComprobarCarritoVacio());
            Assert.True(listPO.ComprobarNumeroImpresorasCarrito(0));
            Assert.True(listPO.ComprobarPrecioTotal(Precio(0)));
            Assert.True(listPO.ComprobarBotonReservar(false));
        }

        // TC11, TC12 y TC13: FA 7.1. Datos obligatorios
        [Theory]
        [InlineData("UC98_TC11", "", apellidos, direccion, "Nombre")]
        [InlineData("UC98_TC12", nombre, "", direccion, "Apellidos")]
        [InlineData("UC98_TC13", nombre, apellidos, "", "Dirección de facturación")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC11_TC13_FA7_1_DatosObligatorios(string caso,
            string n, string a, string d, string campo)
        {
            // Arrange
            _output.WriteLine(caso);
            string error = "Debe completar los campos obligatorios: " + campo;

            // Act
            IniciarReserva(1);
            createPO.IntroducirDatosCliente(n, a, d, "PayPal");
            createPO.ConfirmarReserva();

            // Assert
            Assert.True(createPO.ComprobarMensajeError(error));
            Assert.True(createPO.ComprobarVista());
            Assert.True(createPO.ComprobarDatosCliente(n, a, d, "PayPal"));
            Assert.True(createPO.ComprobarNumeroImpresoras(1));
            Assert.True(createPO.ComprobarImpresora(1, catalogo[0], "1 hora", Precio(10)));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(10)));
        }

        // TC14: FA 7.2. Modificar impresoras
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC14_FA7_2_ModificarImpresoras()
        {
            // Act
            IniciarReserva(1, 2);
            createPO.IntroducirDatosCliente(nombre, apellidos, direccion, "PayPal");
            createPO.CambiarTiempoReserva(1, "2 horas");

            Assert.True(createPO.ComprobarPrecioTotal(Precio(35)));

            createPO.ModificarImpresoras();

            Assert.True(listPO.ComprobarImpresoraEnCarrito(
                1, impresoraA, "2 horas", Precio(20)));

            listPO.EliminarImpresora(2);
            listPO.AnadirImpresora(3);
            listPO.ReservarImpresoras();

            // Assert
            Assert.True(createPO.ComprobarVista());
            Assert.True(createPO.ComprobarDatosCliente(nombre, apellidos, direccion, "PayPal"));
            Assert.True(createPO.ComprobarNumeroImpresoras(2));
            Assert.True(createPO.ComprobarImpresora(1, catalogo[0], "2 horas", Precio(20)));
            Assert.True(createPO.ComprobarImpresora(3, catalogo[2], "1 hora", Precio(5)));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(25)));
        }

        // TC15 a TC21: FA 7.3. Modificar tiempo de reserva
        [Theory]
        [InlineData("UC98_TC15", "1 hora", 10, 25)]
        [InlineData("UC98_TC16", "2 horas", 20, 35)]
        [InlineData("UC98_TC17", "3 horas", 30, 45)]
        [InlineData("UC98_TC18", "4 horas", 40, 55)]
        [InlineData("UC98_TC19", "5 horas", 50, 65)]
        [InlineData("UC98_TC20", "1 día", 240, 255)]
        [InlineData("UC98_TC21", "2 días", 480, 495)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC15_TC21_FA7_3_ModificarTiempoReserva(
            string caso, string tiempo, int subtotal, int total)
        {
            // Arrange
            _output.WriteLine(caso);
            IniciarReserva(1, 2);

            Assert.True(createPO.ComprobarTiempoReserva(1, "1 hora"));
            Assert.True(createPO.ComprobarTiempoReserva(2, "1 hora"));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(25)));

            // Para volver a 1 hora, primero cambiamos la duración inicial
            if (tiempo == "1 hora")
            {
                createPO.CambiarTiempoReserva(1, "2 horas");
                Assert.True(createPO.ComprobarTiempoReserva(1, "2 horas"));
                Assert.True(createPO.ComprobarPrecioTotal(Precio(35)));
            }

            // Act
            createPO.CambiarTiempoReserva(1, tiempo);

            // Assert
            Assert.True(createPO.ComprobarTiempoReserva(1, tiempo));
            Assert.True(createPO.ComprobarSubtotal(1, Precio(subtotal)));
            Assert.True(createPO.ComprobarTiempoReserva(2, "1 hora"));
            Assert.True(createPO.ComprobarSubtotal(2, Precio(15)));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(total)));
        }

        // TC22: FA 7.4. Impresora no disponible
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC22_FA7_4_ImpresoraNoDisponible()
        {
            // Arrange
            string direccionPrueba = direccion + " (UIT-98)";

            IniciarReserva(1, 2);
            Assert.True(createPO.ComprobarImpresora(2, catalogo[1], "1 hora", Precio(15)));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(25)));

            createPO.IntroducirDatosCliente(nombre, apellidos, direccionPrueba, "PayPal");

            // Act: Elena reserva B antes que Peter
            ReservarBConOtroUsuario();
            createPO.ConfirmarReserva();

            // Assert
            Assert.True(listPO.ComprobarAvisoDisponibilidad(
                $"La impresora {impresoraB} ya no está disponible."));

            Assert.True(listPO.ComprobarImpresoraNoSeleccionada(2));
            Assert.True(listPO.ComprobarNumeroImpresorasCarrito(1));
            Assert.True(listPO.ComprobarImpresoraEnCarrito(1, impresoraA, "1 hora", Precio(10)));
            Assert.True(listPO.ComprobarPrecioTotal(Precio(10)));

            listPO.ReservarImpresoras();

            Assert.True(createPO.ComprobarVista());
            Assert.True(createPO.ComprobarDatosCliente(nombre, apellidos, direccionPrueba, "PayPal"));
            Assert.True(createPO.ComprobarNumeroImpresoras(1));
            Assert.True(createPO.ComprobarImpresora(1, catalogo[0], "1 hora", Precio(10)));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(10)));
        }

        // Segundo usuario que reserva la impresora B
        private void ReservarBConOtroUsuario()
        {
            using var elena = new UCReservaImpresora_UIT(_output);

            elena.Perform_login("elena@uclm.es", "Password1234%");
            elena.AbrirCatalogo();

            elena.listPO.AnadirImpresora(2);
            elena.listPO.ReservarImpresoras();

            Assert.True(elena.createPO.ComprobarVista());

            string direccionElena = "Calle Mayor 10 (UIT-98)";

            elena.createPO.IntroducirDatosCliente(
                "Elena", "Navarro", direccionElena, "PayPal");

            elena.createPO.ConfirmarReserva();

            // Comprobar que Elena ha reservado correctamente
            Assert.True(elena.detailPO.ComprobarVista());

            Assert.True(elena.detailPO.ComprobarDatosCliente(
                "Elena", "Navarro", direccionElena, "PayPal"));

            Assert.True(elena.detailPO.ComprobarNumeroImpresoras(1));

            var datos = catalogo[1];

            Assert.True(elena.detailPO.ComprobarImpresora(2, datos[0], datos[1],
                datos[2], datos[3], "1 hora", datos[4], datos[5], Precio(15)));

            Assert.True(elena.detailPO.ComprobarPrecioTotal(Precio(15)));
        }

        //Examen
         // TC5, TC6 y TC7: FA 2.2. Filtrar impresoras
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC23_Examen()
        {
            // Arrange
            _output.WriteLine("UC98_TC23");
            var esperadas = new List<string[]> { catalogo[1] };
            string direccionPrueba = direccion + " (UIT-98)";


            // Act
            InitialStepsForReservaImpresora();
            listPO.BuscarImpresoras("", "Resina");

            // Assert
            Assert.True(listPO.ComprobarImpresoras(esperadas));
            

             listPO.AnadirImpresora(2);
                var d = catalogo[1];

                Assert.True(listPO.ComprobarImpresoraEnCarrito(
                    2, d[0], "1 hora", d[5]));
                    Assert.True(listPO.ComprobarPrecioTotal(Precio(15)));

                     var esperadas2 = new List<string[]> { catalogo[0] };
                     listPO.BuscarImpresoras(impresoraA, "Todos");

            // Assert
            Assert.True(listPO.ComprobarImpresoras(esperadas2));
            
             listPO.AnadirImpresora(1);
                var d2 = catalogo[0];

                Assert.True(listPO.ComprobarImpresoraEnCarrito(
                    1, d2[0], "1 hora", d2[5]));
                Assert.True(listPO.ComprobarPrecioTotal(Precio(25)));

                listPO.ReservarImpresoras();
                createPO.ModificarImpresoras();
                

            listPO.EliminarImpresora(2);
            Assert.True(listPO.ComprobarImpresoraEnCarrito(
                1, impresoraA, "1 hora", Precio(10)));

            listPO.ReservarImpresoras(); 
             createPO.IntroducirDatosCliente(nombre, apellidos, direccionPrueba, "Bizum");
            DateTime desde = DateTime.Now;
            createPO.ConfirmarReserva(); 

            Assert.True(detailPO.ComprobarVista());
            Assert.True(detailPO.ComprobarDatosCliente(
                nombre, apellidos, direccionPrueba, "Bizum"));

            Assert.True(detailPO.ComprobarFechaReserva(desde, DateTime.Now));
            Assert.True(detailPO.ComprobarNumeroImpresoras(1));
            Assert.True(detailPO.ComprobarPrecioTotal(Precio(10)));
                

        }

        
    }
}