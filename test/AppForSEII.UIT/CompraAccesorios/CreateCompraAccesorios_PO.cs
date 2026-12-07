using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios
{
    // PageObject de la vista POST: /compraaccesorios/crearcompraaccesorios
    public class CreateCompraAccesorios_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("Nombre");
        private By inputApellidos = By.Id("Apellidos");
        private By inputDireccion = By.Id("Direccion");
        private By inputTelefono = By.Id("Telefono");
        private By selectMetodoPago = By.Id("MetodoPago");
        private By tableOfLineas = By.Id("TableOfLineas");
        private By buttonModificarAccesorios = By.Id("ModificarAccesorios");
        private By buttonConfirmar = By.Id("Submit");
        private By errorsShown = By.Id("ErrorsShown");
        // Mensajes de error que pinta <ValidationSummary>
        private By validationErrors = By.ClassName("validation-message");

        public CreateCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Paso 5: rellenar los datos del cliente
        public void RellenarDatos(string nombre, string apellidos, string direccion, string telefono, string metodoPago)
        {
            WaitForBeingVisible(inputNombre);
            Escribir(inputNombre, nombre);
            Escribir(inputApellidos, apellidos);
            Escribir(inputDireccion, direccion);
            Escribir(inputTelefono, telefono);
            new SelectElement(_driver.FindElement(selectMetodoPago)).SelectByValue(metodoPago);
        }

        // Escribe en un campo solo si hay texto (así podemos dejar campos vacíos en FA 7.1)
        private void Escribir(By campo, string texto)
        {
            _driver.FindElement(campo).Clear();
            if (texto != "")
                _driver.FindElement(campo).SendKeys(texto);
        }

        // FA 5 / FA 3.1: cambiar las unidades de un accesorio
        public void ModificarCantidad(string nombreAccesorio, string cantidad)
        {
            // id dinámico de la vista: cantidad_NombreAccesorio
            By inputCantidad = By.Id($"cantidad_{nombreAccesorio}");
            WaitForBeingVisible(inputCantidad);
            _driver.FindElement(inputCantidad).Clear();
            _driver.FindElement(inputCantidad).SendKeys(cantidad);
        }

        // Comprueba los accesorios del carrito (nombre)
        public bool CheckLineas(List<string[]> expectedLineas)
        {
            return CheckBodyTable(expectedLineas, tableOfLineas);
        }

        // Devuelve lo escrito en el campo Nombre (FA 7.2: no se pierden los datos)
        public string GetNombre()
        {
            WaitForBeingVisible(inputNombre);
            return _driver.FindElement(inputNombre).GetDomProperty("value") ?? "";
        }

        // Paso 6: pulsar "Confirmar y pagar"
        public void Confirmar()
        {
            WaitForBeingClickable(buttonConfirmar);
            _driver.FindElement(buttonConfirmar).Click();
        }

        // FA 4: con el carrito vacío el botón está desactivado
        public bool IsConfirmarEnabled()
        {
            WaitForBeingVisible(buttonConfirmar);
            return _driver.FindElement(buttonConfirmar).Enabled;
        }

        // FA 7.2: volver a la lista de accesorios
        public void ModificarAccesorios()
        {
            WaitForBeingClickable(buttonModificarAccesorios);
            _driver.FindElement(buttonModificarAccesorios).Click();
        }

        // FA 7.1: errores de validación del formulario (datos obligatorios)
        public bool CheckValidationErrors(string expectedError)
        {
            WaitForBeingVisible(validationErrors);
            return _driver.FindElement(validationErrors).Text.Contains(expectedError);
        }

        // FA 3.1 / 7.3: errores devueltos por la API (sin stock)
        public bool CheckErrorsShown(string expectedError)
        {
            WaitForBeingVisible(errorsShown);
            return _driver.FindElement(errorsShown).Text.Contains(expectedError);
        }
    }
}