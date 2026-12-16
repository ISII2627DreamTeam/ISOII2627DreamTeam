using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.CompraModelos3D
{
    // PageObject de la vista select: /compramodelos3d/listmodelos3dparacomprar
    public class ListModelos3DParaComprar_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By inputNombre = By.Id("inputNombre");
        private By inputCategoria = By.Id("inputCategoria");
        private By buttonBuscar = By.Id("searchModelos3D");
        private By tableOfModelos3D = By.Id("TableOfModelos3D");
        private By noModelos3D = By.Id("NoModelos3D");
        private By buttonFinalizarCompra = By.Id("finalizarCompraButton");

        public ListModelos3DParaComprar_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Espera a que Blazor conecte los eventos interactivos del botón Buscar (_blazorEvents_)
        public bool WaitForPaginaInteractiva(int segundos)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(segundos));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript(
                    "var b = document.getElementById('searchModelos3D');" +
                    "return b != null && Object.keys(b).some(k => k.startsWith('_blazorEvents_'));"));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // FA 2.1: filtrar por nombre y categoría y pulsar Buscar
        public void BuscarModelos3D(string nombre, string categoria)
        {
            WaitForBeingVisible(inputNombre);
            EscribirFiltro(inputNombre, nombre);
            EscribirFiltro(inputCategoria, categoria);
            _driver.FindElement(buttonBuscar).Click();
        }

        // Selecciona todo y borra para que Blazor dispare @bind incluso al vaciar un filtro previo
        private void EscribirFiltro(By campo, string texto)
        {
            var el = _driver.FindElement(campo);
            el.Click();
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(Keys.Backspace);
            if (texto != "")
                el.SendKeys(texto);
            el.SendKeys(Keys.Tab);
        }

        // Comprueba las filas de la tabla de modelos 3D (esperando también a que cambie el contenido tras filtrar)
        public bool CheckListaModelos3D(List<string[]> expectedModelos)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                wait.Until(d =>
                {
                    var rows = d.FindElement(tableOfModelos3D)
                        .FindElement(By.TagName("tbody"))
                        .FindElements(By.TagName("tr"));
                    return rows.Count == expectedModelos.Count &&
                           (expectedModelos.Count == 0 || rows[0].Text.Contains(expectedModelos[0][0]));
                });
            }
            catch (WebDriverTimeoutException) { }

            return CheckBodyTable(expectedModelos, tableOfModelos3D);
        }

        // FA 2.2: comprueba el mensaje cuando no se encuentran modelos 3D
        public bool CheckNoModelos3D(string expectedMessage)
        {
            WaitForBeingVisible(noModelos3D);
            return _driver.FindElement(noModelos3D).Text.Contains(expectedMessage);
        }

        // Paso 3: pulsa "Añadir" del modelo (id dinámico modeloToBuy_Nombre)
        public void AddModelo(string nombre)
        {
            By buttonAdd = By.Id($"modeloToBuy_{nombre}");
            WaitForBeingClickable(buttonAdd);
            _driver.FindElement(buttonAdd).Click();
            WaitForBeingVisible(By.Id($"removeModelo_{nombre}"));
        }

        // Quita un modelo del carrito (id dinámico removeModelo_Nombre)
        public void RemoveModeloDelCarrito(string nombre)
        {
            By buttonRemove = By.Id($"removeModelo_{nombre}");
            WaitForBeingClickable(buttonRemove);
            _driver.FindElement(buttonRemove).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElements(buttonRemove).Count == 0);
        }

        // FA 5: si el carrito está vacío el botón "Finalizar compra" no se ve
        public bool IsFinalizarCompraVisible()
        {
            try
            {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(5))
                    .Until(d => !d.FindElement(buttonFinalizarCompra).Displayed);
            }
            catch (WebDriverTimeoutException) { }

            return _driver.FindElement(buttonFinalizarCompra).Displayed;
        }

        // FA 7.2: comprueba si un modelo sigue seleccionado en el carrito
        public bool IsModeloEnCarrito(string nombre)
        {
            try
            {
                By buttonRemove = By.Id($"removeModelo_{nombre}");
                WaitForBeingVisible(buttonRemove);
                return _driver.FindElement(buttonRemove).Displayed;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Paso 4: pasar a la vista de crear la compra
        public void FinalizarCompra()
        {
            WaitForBeingClickable(buttonFinalizarCompra);
            _driver.FindElement(buttonFinalizarCompra).Click();
        }
    }
}