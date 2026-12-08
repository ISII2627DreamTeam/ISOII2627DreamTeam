using AppForSEII.UIT.Shared;
using System.Diagnostics;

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

        // Datos del cliente de prueba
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
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                typeof(StaleElementReferenceException), typeof(UnknownErrorException));
            wait.Until(d =>
            {
                d.FindElement(By.Id("ReservarImpresoras")).Click();
                return d.Url.Contains("listimpresorasparareservar");
            });
            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript(
                "var b = document.getElementById('searchImpresoras');" +
                "return b != null && Object.keys(b).some(k => k.startsWith('_blazorEvents_'));") is true);
        }

        private void IniciarReserva(params int[] impresoras)
        {
            InitialStepsForReservaImpresora();
            foreach (int id in impresoras)
                listPO.AnadirImpresora(id);
            listPO.ReservarImpresoras();
            Assert.True(createPO.ComprobarVista());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC0_AccesoSinIniciarSesion()
        {
            // Act
            _driver.Navigate().GoToUrl(_URI + "reservasimpresora/listimpresorasparareservar");
            // Assert
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            Assert.True(wait.Until(d => d.Url.Contains("Account/Login")));
            Assert.Empty(_driver.FindElements(By.Id("TableOfImpresoras")));
        }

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
            // Act: SELECT y CREATE
            InitialStepsForReservaImpresora();
            Assert.True(listPO.ComprobarImpresoras(catalogo.ToList()));
            foreach (int id in impresoras)
            {
                listPO.AnadirImpresora(id);
                var d = catalogo[id - 1];
                Assert.True(listPO.ComprobarImpresoraEnCarrito(id, d[0], "1 hora", d[5]));
            }
            Assert.True(listPO.ComprobarNumeroImpresorasCarrito(impresoras.Length));
            Assert.True(listPO.ComprobarPrecioTotal(Precio(total)));
            listPO.ReservarImpresoras();
            Assert.True(createPO.ComprobarVista());
            Assert.True(createPO.ComprobarNumeroImpresoras(impresoras.Length));
            foreach (int id in impresoras)
                Assert.True(createPO.ComprobarImpresora(id, catalogo[id - 1], "1 hora", catalogo[id - 1][5]));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(total)));
            createPO.IntroducirDatosCliente(nombre, apellidos, direccion, pago);
            DateTime desde = DateTime.Now;
            createPO.ConfirmarReserva();
            // Assert: DETAILS
            Assert.True(detailPO.ComprobarVista());
            Assert.True(detailPO.ComprobarDatosCliente(nombre, apellidos, direccion, pagoEsperado));
            Assert.True(detailPO.ComprobarFechaReserva(desde, DateTime.Now));
            Assert.True(detailPO.ComprobarNumeroImpresoras(impresoras.Length));
            foreach (int id in impresoras)
            {
                var d = catalogo[id - 1];
                Assert.True(detailPO.ComprobarImpresora(id, d[0], d[1], d[2], d[3], "1 hora", d[4], d[5], d[5]));
            }
            Assert.True(detailPO.ComprobarPrecioTotal(Precio(total)));
        }

        // TC4: FA 2.1. No hay impresoras disponibles
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC4_FA2_1_CatalogoVacio()
        {
            // Arrange
            EjecutarSQL("""
                BEGIN TRANSACTION;
                IF OBJECT_ID('dbo.UC98_BackupImpresoras') IS NOT NULL
                   OR OBJECT_ID('dbo.UC98_BackupLineas') IS NOT NULL
                    THROW 50001, 'Existe una copia pendiente', 1;
                IF (SELECT COUNT(*) FROM dbo.Impresora3Ds) <> 3
                   OR (SELECT COUNT(*) FROM dbo.Impresora3Ds WHERE Id IN (1, 2, 3)) <> 3
                    THROW 50005, 'El catalogo inicial no es el esperado', 1;
                SELECT * INTO dbo.UC98_BackupImpresoras FROM dbo.Impresora3Ds;
                SELECT * INTO dbo.UC98_BackupLineas FROM dbo.LineaReservas;
                DELETE FROM dbo.LineaReservas;
                DELETE FROM dbo.Impresora3Ds;
                COMMIT TRANSACTION;
                """);
            try
            {
                // Act
                InitialStepsForReservaImpresora();
                // Assert
                Assert.True(listPO.ComprobarNoHayImpresoras());
                Assert.True(listPO.ComprobarBotonReservar(false));
            }
            finally
            {
                EjecutarSQL("""
                    BEGIN TRANSACTION;
                    IF OBJECT_ID('dbo.UC98_BackupImpresoras') IS NULL
                       OR OBJECT_ID('dbo.UC98_BackupLineas') IS NULL
                        THROW 50006, 'No se encuentran las copias', 1;
                    IF EXISTS (SELECT 1 FROM dbo.Impresora3Ds)
                       OR EXISTS (SELECT 1 FROM dbo.LineaReservas)
                        THROW 50002, 'El catalogo ha cambiado', 1;
                    SET IDENTITY_INSERT dbo.Impresora3Ds ON;
                    INSERT INTO dbo.Impresora3Ds
                        (Id, Nombre, Tipo, Modelo, Descripcion, PrecioKilovatioHora, PrecioReserva)
                    SELECT Id, Nombre, Tipo, Modelo, Descripcion, PrecioKilovatioHora, PrecioReserva
                    FROM dbo.UC98_BackupImpresoras;
                    SET IDENTITY_INSERT dbo.Impresora3Ds OFF;
                    INSERT INTO dbo.LineaReservas
                        (Impresora3DId, ReservaImpresoraId, TiempoReserva, PrecioSubtotal)
                    SELECT Impresora3DId, ReservaImpresoraId, TiempoReserva, PrecioSubtotal
                    FROM dbo.UC98_BackupLineas;
                    DROP TABLE dbo.UC98_BackupLineas;
                    DROP TABLE dbo.UC98_BackupImpresoras;
                    COMMIT TRANSACTION;
                    """);
            }
        }

        [Theory]
        [InlineData("UC98_TC5", impresoraA, "Todos", 1)]
        [InlineData("UC98_TC6", "", "Resina", 2)]
        [InlineData("UC98_TC7", impresoraC, "Filamento", 3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC5_TC6_TC7_FA2_2_FiltrarImpresoras(string caso, string filtroNombre,
            string filtroTipo, int id)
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

        [Theory]
        [InlineData("UC98_TC11", "", apellidos, direccion, "Nombre")]
        [InlineData("UC98_TC12", nombre, "", direccion, "Apellidos")]
        [InlineData("UC98_TC13", nombre, apellidos, "", "Dirección de facturación")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC11_TC13_FA7_1_DatosObligatorios(string caso, string n,
            string a, string d, string campo)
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
            Assert.True(listPO.ComprobarImpresoraEnCarrito(1, impresoraA, "2 horas", Precio(20)));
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

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC15_FA7_3_ModificarTiempoReserva()
        {
            // Arrange: duraciones permitidas y precios esperados
            var tiempos = new[] { ("2 horas", 20, 35), ("1 hora", 10, 25),
                ("3 horas", 30, 45), ("4 horas", 40, 55), ("5 horas", 50, 65),
                ("1 día", 240, 255), ("2 días", 480, 495) };
            // Act
            IniciarReserva(1, 2);
            Assert.True(createPO.ComprobarTiempoReserva(1, "1 hora"));
            Assert.True(createPO.ComprobarPrecioTotal(Precio(25)));
            foreach (var (tiempo, subtotal, total) in tiempos)
            {
                createPO.CambiarTiempoReserva(1, tiempo);
                // Assert
                Assert.True(createPO.ComprobarTiempoReserva(1, tiempo));
                Assert.True(createPO.ComprobarSubtotal(1, Precio(subtotal)));
                Assert.True(createPO.ComprobarTiempoReserva(2, "1 hora"));
                Assert.True(createPO.ComprobarSubtotal(2, Precio(15)));
                Assert.True(createPO.ComprobarPrecioTotal(Precio(total)));
            }
        }

        // TC22: FA 7.4. Impresora no disponible
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC98_TC22_FA7_4_ImpresoraNoDisponible()
        {
            // Arrange
            const int id = 980022;
            EjecutarSQL($"""
                IF EXISTS (SELECT 1 FROM dbo.Impresora3Ds
                           WHERE Id = {id} OR Nombre = 'Impresora Temporal FA74')
                    THROW 50003, 'La impresora temporal ya existe', 1;
                SET IDENTITY_INSERT dbo.Impresora3Ds ON;
                INSERT INTO dbo.Impresora3Ds
                    (Id, Nombre, Tipo, Modelo, Descripcion, PrecioKilovatioHora, PrecioReserva)
                VALUES ({id}, 'Impresora Temporal FA74', 0, 'Modelo prueba',
                        'Impresora temporal para pruebas', 0.10, 8.00);
                SET IDENTITY_INSERT dbo.Impresora3Ds OFF;
                """);
            try
            {
                // Act
                IniciarReserva(1, id);
                Assert.True(createPO.ComprobarNumeroImpresoras(2));
                Assert.True(createPO.ComprobarPrecioTotal(Precio(18)));
                createPO.IntroducirDatosCliente(nombre, apellidos, direccion, "PayPal");
                // Retirar la impresora antes de confirmar
                EjecutarSQL($"""
                    DELETE FROM dbo.Impresora3Ds
                    WHERE Id = {id} AND Nombre = 'Impresora Temporal FA74';
                    IF @@ROWCOUNT <> 1 THROW 50004, 'Impresora temporal no encontrada', 1;
                    """);
                createPO.ConfirmarReserva();
                // Assert
                Assert.True(listPO.ComprobarAvisoDisponibilidad($"La impresora con id {id} no existe."));
                Assert.True(listPO.ComprobarImpresoras(catalogo.ToList()));
                Assert.True(listPO.ComprobarImpresoraNoSeleccionada(id));
                Assert.True(listPO.ComprobarNumeroImpresorasCarrito(1));
                Assert.True(listPO.ComprobarImpresoraEnCarrito(1, impresoraA, "1 hora", Precio(10)));
                Assert.True(listPO.ComprobarPrecioTotal(Precio(10)));
                listPO.ReservarImpresoras();
                Assert.True(createPO.ComprobarVista());
                Assert.True(createPO.ComprobarDatosCliente(nombre, apellidos, direccion, "PayPal"));
                Assert.True(createPO.ComprobarNumeroImpresoras(1));
                Assert.True(createPO.ComprobarImpresora(1, catalogo[0], "1 hora", Precio(10)));
                Assert.True(createPO.ComprobarPrecioTotal(Precio(10)));
            }
            finally
            {
                // Limpieza si la prueba falla antes de retirar la impresora.
                EjecutarSQL($"DELETE FROM dbo.Impresora3Ds WHERE Id = {id} AND Nombre = 'Impresora Temporal FA74';");
            }
        }

        // Preparación de datos: solo se utiliza en TC4 y TC22.
        // La API y la Web deben estar conectadas a esta base local de pruebas.
        private void EjecutarSQL(string consulta)
        {
            const string bd = "AppForSEII_Web-UIT-UC98";
            string sql = "SET XACT_ABORT ON; SET NOCOUNT ON; " +
                $"IF DB_NAME() <> N'{bd}' THROW 50000, 'Base de datos incorrecta', 1; " + consulta;
            var inicio = new ProcessStartInfo("sqlcmd") { UseShellExecute = false };
            foreach (string argumento in new[] {
                "-S", @"localhost\SQLEXPRESS", "-E", "-C", "-b",
                "-d", bd, "-l", "10", "-t", "30", "-Q", sql })
                inicio.ArgumentList.Add(argumento);
            using var proceso = Process.Start(inicio)
                ?? throw new InvalidOperationException("No se pudo iniciar sqlcmd");
            proceso.WaitForExit();
            Assert.Equal(0, proceso.ExitCode);
        }
    }
}
