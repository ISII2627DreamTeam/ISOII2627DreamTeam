using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargos
{
    // PageObject de la vista del encargo realizado (paso 7): /encargos/detailencargo?EncargoID=...
    public class DetailEncargo_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By nombreApellidos = By.Id("NombreApellidos");
        private By direccionEnvio = By.Id("DireccionEnvio");
        private By numeroTelefono = By.Id("NumeroTelefono");
        private By metodoPago = By.Id("MetodoPago");
        private By tablePiezas = By.Id("PiezasEncargadas");
        private By precioTotal = By.Id("PrecioTotal");

        public DetailEncargo_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // La página se pinta dos veces (pre-renderizado y luego Blazor la vuelve a cargar),
        // así que esperamos hasta que se cumpla la condición en lugar de leer a la primera
        private bool EsperarHasta(Func<IWebDriver, bool> condicion)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(condicion);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Comprueba los datos del cliente y el método de pago
        public bool CheckDatosEncargo(string expectedNombreApellidos, string expectedDireccion,
            string expectedTelefono, string expectedMetodoPago)
        {
            return EsperarHasta(d =>
                d.FindElement(nombreApellidos).Text.Contains(expectedNombreApellidos) &&
                d.FindElement(direccionEnvio).Text.Contains(expectedDireccion) &&
                d.FindElement(numeroTelefono).Text.Contains(expectedTelefono) &&
                d.FindElement(metodoPago).Text.Contains(expectedMetodoPago));
        }

        // Comprueba las piezas encargadas (pieza, categoría, peso, material, cantidad, precio por unidad...)
        public bool CheckPiezas(List<string[]> expectedPiezas)
        {
            EsperarHasta(d => d.FindElement(tablePiezas)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr")).Count == expectedPiezas.Count);

            return CheckBodyTable(expectedPiezas, tablePiezas);
        }

        // Comprueba el precio total del encargo
        public bool CheckPrecioTotal(string expectedPrecio)
        {
            return EsperarHasta(d => d.FindElement(precioTotal).Text.Contains(expectedPrecio));
        }
    }
}
