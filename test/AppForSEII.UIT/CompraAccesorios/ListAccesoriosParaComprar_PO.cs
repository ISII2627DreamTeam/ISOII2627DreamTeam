using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios
{
    // PageObject de la vista select: /compraaccesorios/listaccesoriosparacomprar
    public class ListAccesoriosParaComprar_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("inputNombre");
        private By selectCategoria = By.Id("selectCategoria");
        private By buttonBuscar = By.Id("searchAccesorios");
        private By tableOfAccesorios = By.Id("TableOfAccesorios");
        private By noAccesorios = By.Id("NoAccesorios");
        private By buttonFinalizarCompra = By.Id("finalizarCompraButton");

        public ListAccesoriosParaComprar_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Blazor primero envía la página pre-renderizada (sus botones todavía no funcionan)
        // y al conectarse la vuelve a pintar. Blazor marca los botones con @onclick con una
        // propiedad "_blazorEvents_": cuando el botón Buscar la tiene, la página ya es interactiva.
        public bool WaitForPaginaInteractiva(int segundos)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(segundos));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
                    "var b = document.getElementById('searchAccesorios');" +
                    "return b != null && Object.keys(b).some(k => k.startsWith('_blazorEvents_'));"));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Paso 2 / FA 2.2: filtrar por nombre y categoría y pulsar Buscar
        public void BuscarAccesorios(string nombre, string categoria)
        {
            WaitForBeingVisible(inputNombre);
            _driver.FindElement(inputNombre).Clear();
            _driver.FindElement(inputNombre).SendKeys(nombre);

            // SelectElement sirve para elegir una opción de un <select>
            new SelectElement(_driver.FindElement(selectCategoria)).SelectByValue(categoria);

            _driver.FindElement(buttonBuscar).Click();
        }

        // Comprueba las filas de la tabla de accesorios (nombre y categoría)
        public bool CheckListaAccesorios(List<string[]> expectedAccesorios)
        {
            // Espera a que la tabla tenga el número de filas esperado (la búsqueda es asíncrona)
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                wait.Until(d => d.FindElement(tableOfAccesorios)
                    .FindElement(By.TagName("tbody"))
                    .FindElements(By.TagName("tr")).Count == expectedAccesorios.Count);
            }
            catch (WebDriverTimeoutException) { }

            return CheckBodyTable(expectedAccesorios, tableOfAccesorios);
        }

        // Comprueba que sale el mensaje de "no hay accesorios"
        public bool CheckNoAccesorios(string expectedMessage)
        {
            WaitForBeingVisible(noAccesorios);
            return _driver.FindElement(noAccesorios).Text.Contains(expectedMessage);
        }

        // Paso 3: pulsa "Añadir" del accesorio (id dinámico addAccesorio_Nombre)
        public void AddAccesorio(string nombre)
        {
            By buttonAdd = By.Id($"addAccesorio_{nombre}");
            WaitForBeingClickable(buttonAdd);
            _driver.FindElement(buttonAdd).Click();
        }

        // Quita un accesorio del carrito (id dinámico removeAccesorio_Nombre)
        public void RemoveAccesorioDelCarrito(string nombre)
        {
            By buttonRemove = By.Id($"removeAccesorio_{nombre}");
            WaitForBeingClickable(buttonRemove);
            _driver.FindElement(buttonRemove).Click();
        }

        // FA 4: si el carrito está vacío el botón "Finalizar compra" no se ve
        public bool IsFinalizarCompraVisible()
        {
            // Da tiempo a que Blazor vuelva a pintar el carrito
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(5))
                    .Until(d => !d.FindElement(buttonFinalizarCompra).Displayed);
            }
            catch (WebDriverTimeoutException) { }

            return _driver.FindElement(buttonFinalizarCompra).Displayed;
        }

        // Paso 4: pasar a la vista de crear la compra
        public void FinalizarCompra()
        {
            WaitForBeingClickable(buttonFinalizarCompra);
            _driver.FindElement(buttonFinalizarCompra).Click();
        }
    }
}