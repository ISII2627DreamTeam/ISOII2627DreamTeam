using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargos
{
    // PageObject de la vista POST: /encargos/crearencargo
    public class CrearEncargo_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("Nombre");
        private By inputApellidos = By.Id("Apellidos");
        private By inputDireccion = By.Id("Direccion");
        private By inputTelefono = By.Id("Telefono");
        private By inputDescripcion = By.Id("Descripcion");
        private By selectMetodoPago = By.Id("MetodoPago");
        private By tableOfLineas = By.Id("TableOfLineas");
        private By buttonModificarPiezas = By.Id("ModificarPiezas");
        private By buttonConfirmar = By.Id("Submit");
        private By errorsShown = By.Id("ErrorsShown");
        private By encargoCreado = By.Id("EncargoCreado");
        // Mensajes de error que pinta <ValidationSummary>
        private By validationErrors = By.ClassName("validation-message");

        public CrearEncargo_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Rellenar los datos del cliente
        public void RellenarDatos(string nombre, string apellidos, string direccion, string telefono,
            string descripcion, string metodoPago)
        {
            WaitForBeingVisible(inputNombre);
            Escribir(inputNombre, nombre);
            Escribir(inputApellidos, apellidos);
            Escribir(inputDireccion, direccion);
            Escribir(inputTelefono, telefono);
            Escribir(inputDescripcion, descripcion);
            new SelectElement(_driver.FindElement(selectMetodoPago)).SelectByValue(metodoPago);
        }

        // Escribe en un campo solo si hay texto (así podemos dejar campos vacíos)
        private void Escribir(By campo, string texto)
        {
            _driver.FindElement(campo).Clear();
            if (texto != "")
                _driver.FindElement(campo).SendKeys(texto);
        }

        // Elegir el material de una pieza (id dinámico material_PiezaId, valor = Id del material)
        public void ElegirMaterial(int piezaId, string materialId)
        {
            By selectMaterial = By.Id($"material_{piezaId}");
            WaitForBeingVisible(selectMaterial);

            // Los materiales se piden a la API al abrir la página: esperamos a que llegue la opción
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(d => new SelectElement(d.FindElement(selectMaterial)).Options
                .Any(o => o.GetDomProperty("value") == materialId));

            new SelectElement(_driver.FindElement(selectMaterial)).SelectByValue(materialId);
        }

        // Cambiar las unidades de una pieza (id dinámico cantidad_PiezaId)
        public void ModificarCantidad(int piezaId, string cantidad)
        {
            By inputCantidad = By.Id($"cantidad_{piezaId}");
            WaitForBeingVisible(inputCantidad);
            _driver.FindElement(inputCantidad).Clear();
            _driver.FindElement(inputCantidad).SendKeys(cantidad);
        }

        // Comprueba las piezas del carrito (nombre)
        public bool CheckLineas(List<string[]> expectedLineas)
        {
            return CheckBodyTable(expectedLineas, tableOfLineas);
        }

        // Devuelve lo escrito en el campo Nombre (no se pierden los datos al modificar piezas)
        public string GetNombre()
        {
            WaitForBeingVisible(inputNombre);
            return _driver.FindElement(inputNombre).GetDomProperty("value") ?? "";
        }

        // Pulsar "Confirmar encargo"
        public void Confirmar()
        {
            WaitForBeingClickable(buttonConfirmar);
            _driver.FindElement(buttonConfirmar).Click();
        }

        // Volver a la lista de piezas
        public void ModificarPiezas()
        {
            WaitForBeingClickable(buttonModificarPiezas);
            _driver.FindElement(buttonModificarPiezas).Click();
        }

        // Errores de validación del formulario (datos obligatorios)
        public bool CheckValidationErrors(string expectedError)
        {
            WaitForBeingVisible(validationErrors);
            return _driver.FindElement(validationErrors).Text.Contains(expectedError);
        }

        // Errores de la página o devueltos por la API
        public bool CheckErrorsShown(string expectedError)
        {
            WaitForBeingVisible(errorsShown);
            return _driver.FindElement(errorsShown).Text.Contains(expectedError);
        }

        // Mensaje de encargo realizado
        public bool CheckEncargoCreado(string expectedMessage)
        {
            WaitForBeingVisible(encargoCreado);
            return _driver.FindElement(encargoCreado).Text.Contains(expectedMessage);
        }
    }
}