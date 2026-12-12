using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraModelos3D
{
    // PageObject de la vista POST: /compramodelos3d/crearcompramodelos3d
    public class CrearCompraModelos3D_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("Nombre");
        private By inputCategoria = By.Id("Categoria");
        private By selectFormato = By.Id("Formato");
        private By inputPrecio = By.Id("Precio");

        private By inputNombreLicencia = By.Id("NombreLicencia");
        private By inputFechaLicencia = By.Id("FechaExpiracionLicencia");
        private By buttonAddLicencia = By.Id("AddLicenciaButton");
        private By tableOfLicencias = By.Id("TableOfLicencias");

        private By buttonModificarModelo = By.Id("ModificarModelo");
        private By buttonConfirmar = By.Id("Submit");
        private By errorsShown = By.Id("ErrorsShown");
        // Mensajes de error que pinta <ValidationSummary>
        private By validationErrors = By.ClassName("validation-message");
        private By warningLicenciaExpiracion = By.Id("WarningLicenciaExpiracion");

        public CrearCompraModelos3D_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Paso 5: rellenar o modificar los datos del modelo 3D
        public void RellenarDatos(string nombre, string categoria, string formato, string precio)
        {
            WaitForBeingVisible(inputNombre);
            Escribir(inputNombre, nombre);
            Escribir(inputCategoria, categoria);
            if (formato != "")
                new SelectElement(_driver.FindElement(selectFormato)).SelectByValue(formato);
            Escribir(inputPrecio, precio);
        }

        // Selecciona todo y borra para que Blazor dispare @bind incluso al dejar un campo vacío
        private void Escribir(By campo, string texto)
        {
            var el = _driver.FindElement(campo);
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(Keys.Backspace);
            if (texto != "")
                el.SendKeys(texto);
            el.SendKeys(Keys.Tab);
        }

        // Añade una licencia a la tabla (opcionalmente indicando fecha de expiración)
        public void AddLicencia(string nombreLicencia, DateTime? fechaExpiracion = null)
        {
            WaitForBeingVisible(inputNombreLicencia);
            Escribir(inputNombreLicencia, nombreLicencia);

            if (fechaExpiracion.HasValue)
            {
                InputDateInDatePicker(inputFechaLicencia, fechaExpiracion.Value);
                _driver.FindElement(inputFechaLicencia).SendKeys(Keys.Tab);
            }

            WaitForBeingClickable(buttonAddLicencia);
            _driver.FindElement(buttonAddLicencia).Click();

            if (!string.IsNullOrWhiteSpace(nombreLicencia))
            {
                WaitForBeingVisible(By.Id($"Licencia_{nombreLicencia}"));
            }
        }

        // Quita una licencia de la tabla
        public void RemoveLicencia(string nombreLicencia)
        {
            By buttonRemove = By.Id($"removeLicencia_{nombreLicencia}");
            WaitForBeingClickable(buttonRemove);
            _driver.FindElement(buttonRemove).Click();
        }

        // Comprueba las licencias mostradas en la tabla
        public bool CheckLicencias(List<string[]> expectedLicencias)
        {
            return CheckBodyTable(expectedLicencias, tableOfLicencias);
        }

        // Devuelve el valor actual del campo Nombre (FA 7.2: no se pierden los datos)
        public string GetNombre()
        {
            WaitForBeingVisible(inputNombre);
            return _driver.FindElement(inputNombre).GetDomProperty("value") ?? "";
        }

        // Paso 6: pulsar "Confirmar compra"
        public void Confirmar()
        {
            WaitForBeingClickable(buttonConfirmar);
            _driver.FindElement(buttonConfirmar).Click();
        }

        // FA 7.2: volver a la lista de modelos 3D
        public void ModificarModelo()
        {
            WaitForBeingClickable(buttonModificarModelo);
            _driver.FindElement(buttonModificarModelo).Click();
        }

        // FA 7.1: errores de validación del formulario (ValidationSummary o API si aplica validación server-side)
        public bool CheckValidationErrors(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            try
            {
                return wait.Until(d =>
                {
                    var valMessages = d.FindElements(validationErrors);
                    if (valMessages.Any(e => e.Displayed && e.Text.Contains(expectedError, StringComparison.OrdinalIgnoreCase)))
                        return true;

                    var apiErrors = d.FindElements(errorsShown);
                    if (apiErrors.Any(e => e.Displayed && e.Text.Contains(expectedError, StringComparison.OrdinalIgnoreCase)))
                        return true;

                    return false;
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine($"No se encontró el error de validación esperado: '{expectedError}'");
                return false;
            }
        }

        // FA 7.1 (sin licencias): errores devueltos por la API (#ErrorsShown)
        public bool CheckErrorsShown(string expectedError)
        {
            WaitForBeingVisible(errorsShown);
            return _driver.FindElement(errorsShown).Text.Contains(expectedError);
        }

        // FA 7.4: aviso de licencia próxima a expirar
        public bool CheckWarningLicenciaExpiracion(string expectedWarning)
        {
            WaitForBeingVisible(warningLicenciaExpiracion);
            return _driver.FindElement(warningLicenciaExpiracion).Text.Contains(expectedWarning);
        }
    }
}