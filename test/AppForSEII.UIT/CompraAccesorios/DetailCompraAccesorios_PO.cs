using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios
{
    // PageObject de la vista detail: /compraaccesorios/detailcompraaccesorios
    public class DetailCompraAccesorios_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By nombreApellidos = By.Id("NombreApellidos");
        private By direccionEnvio = By.Id("DireccionEnvio");
        private By numeroTelefono = By.Id("NumeroTelefono");
        private By metodoPago = By.Id("MetodoPago");
        private By tableAccesoriosComprados = By.Id("AccesoriosComprados");
        private By errorCompra = By.Id("ErrorCompra");

        public DetailCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Paso 7: comprueba los datos del cliente que muestra el detalle
        public bool CheckDatosCompra(string expectedNombreApellidos, string expectedDireccion,
            string expectedTelefono, string expectedMetodoPago)
        {
            WaitForBeingVisible(nombreApellidos);
            bool result = true;

            result = result && _driver.FindElement(nombreApellidos).Text.Contains(expectedNombreApellidos);
            result = result && _driver.FindElement(direccionEnvio).Text.Contains(expectedDireccion);
            result = result && _driver.FindElement(numeroTelefono).Text.Contains(expectedTelefono);
            result = result && _driver.FindElement(metodoPago).Text.Contains(expectedMetodoPago);

            return result;
        }

        // Comprueba las líneas compradas (nombre y cantidad)
        public bool CheckAccesoriosComprados(List<string[]> expectedLineas)
        {
            return CheckBodyTable(expectedLineas, tableAccesoriosComprados);
        }

        // Si la compra no existe se muestra un error
        public bool CheckErrorCompra(string expectedError)
        {
            WaitForBeingVisible(errorCompra);
            return _driver.FindElement(errorCompra).Text.Contains(expectedError);
        }
    }
}