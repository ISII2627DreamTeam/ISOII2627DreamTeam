using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargos
{
    // PageObject de la vista select: /encargos/listpiezasparaencargar
    public class ListPiezasParaEncargar_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("inputNombre");
        private By selectCategoria = By.Id("selectCategoria");
        private By buttonBuscar = By.Id("searchPiezas");
        private By tableOfPiezas = By.Id("TableOfPiezas");
        private By noPiezas = By.Id("NoPiezas");
        private By buttonFinalizarEncargo = By.Id("finalizarEncargoButton");
        private By errorStock = By.Id("ErrorStock");

        public ListPiezasParaEncargar_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Blazor primero envía la página pre-renderizada (sus botones todavía no funcionan)
        // y al conectarse la vuelve a pintar. Cuando el botón Buscar tiene "_blazorEvents_",
        // la página ya es interactiva.
        public bool WaitForPaginaInteractiva(int segundos)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(segundos));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript(
                    "var b = document.getElementById('searchPiezas');" +
                    "return b != null && Object.keys(b).some(k => k.startsWith('_blazorEvents_'));") is true);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Filtrar por nombre y categoría y pulsar Buscar
        public void BuscarPiezas(string nombre, string categoria)
        {
            WaitForBeingVisible(inputNombre);
            _driver.FindElement(inputNombre).Clear();
            _driver.FindElement(inputNombre).SendKeys(nombre);

            // SelectElement sirve para elegir una opción de un <select>
            new SelectElement(_driver.FindElement(selectCategoria)).SelectByValue(categoria);

            _driver.FindElement(buttonBuscar).Click();
        }

        // Comprueba las filas de la tabla de piezas (nombre y categoría)
        public bool CheckListaPiezas(List<string[]> expectedPiezas)
        {
            // Espera a que la tabla tenga el número de filas esperado (la búsqueda es asíncrona)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                wait.Until(d => d.FindElement(tableOfPiezas)
                    .FindElement(By.TagName("tbody"))
                    .FindElements(By.TagName("tr")).Count == expectedPiezas.Count);
            }
            catch (WebDriverTimeoutException) { }

            return CheckBodyTable(expectedPiezas, tableOfPiezas);
        }

        // Comprueba que sale el mensaje de "no hay piezas"
        public bool CheckNoPiezas(string expectedMessage)
        {
            WaitForBeingVisible(noPiezas);
            return _driver.FindElement(noPiezas).Text.Contains(expectedMessage);
        }

        // Pulsa "Añadir" de la pieza (id dinámico addPieza_Nombre)
        public void AddPieza(string nombre)
        {
            By buttonAdd = By.Id($"addPieza_{nombre}");
            WaitForBeingClickable(buttonAdd);
            _driver.FindElement(buttonAdd).Click();
        }

        // Quita una pieza del carrito (id dinámico removePieza_Nombre)
        public void RemovePiezaDelCarrito(string nombre)
        {
            By buttonRemove = By.Id($"removePieza_{nombre}");
            WaitForBeingClickable(buttonRemove);
            _driver.FindElement(buttonRemove).Click();
        }

        // Si el carrito está vacío el botón "Finalizar encargo" no se ve
        public bool IsFinalizarEncargoVisible()
        {
            // Da tiempo a que Blazor vuelva a pintar el carrito
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(5))
                    .Until(d => !d.FindElement(buttonFinalizarEncargo).Displayed);
            }
            catch (WebDriverTimeoutException) { }

            return _driver.FindElement(buttonFinalizarEncargo).Displayed;
        }

        // FA 2.1 / FA 2.2: comprueba el texto de la columna Material de una pieza (id dinámico material_Nombre)
        public bool CheckMaterialPieza(string nombrePieza, string expectedTexto)
        {
            By celdaMaterial = By.Id($"material_{nombrePieza}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => d.FindElement(celdaMaterial).Text.Contains(expectedTexto));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Abre la vista de detalle de una pieza desde su enlace (id dinámico detallePieza_Nombre)
        public void VerDetallePieza(string nombre)
        {
            By enlaceDetalle = By.Id($"detallePieza_{nombre}");
            WaitForBeingClickable(enlaceDetalle);
            _driver.FindElement(enlaceDetalle).Click();
        }

        // FA 7.4: mensaje de falta de material al volver a la vista de selección
        public bool CheckErrorStock(string expectedError)
        {
            WaitForBeingVisible(errorStock);
            return _driver.FindElement(errorStock).Text.Contains(expectedError);
        }

        // Pasar a la vista de crear el encargo
        public void FinalizarEncargo()
        {
            WaitForBeingClickable(buttonFinalizarEncargo);
            _driver.FindElement(buttonFinalizarEncargo).Click();
        }
    }
}