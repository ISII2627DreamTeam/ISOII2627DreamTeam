using AppForSEII.UIT.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.UIT.ReservaImpresora
{
    public class ListImpresorasParaReservar_PO : PageObject
    {
        // Localizadores de los elementos de la interfaz
        private readonly By _inputNombre = By.Id("inputNombre");
        private readonly By _selectTipo = By.Id("selectTipo");
        private readonly By _searchImpresoras = By.Id("searchImpresoras");
        private readonly By _tableOfImpresoras = By.Id("TableOfImpresoras");
        private readonly By _noImpresoras = By.Id("NoImpresoras");
        private readonly By _carritoVacio = By.Id("CarritoVacio");
        private readonly By _precioTotal = By.Id("PrecioTotal");
        private readonly By _reservarImpresorasButton = By.Id("reservarImpresorasButton");
        private readonly By _avisoDisponibilidad = By.Id("AvisoDisponibilidad");

        // Constructor
        public ListImpresorasParaReservar_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Localizadores dinámicos
        private By BotonAnadir(int id)
        {
            return By.Id($"addImpresora_{id}");
        }

        private By BotonEliminar(int id)
        {
            return By.Id($"removeLinea_{id}");
        }

        private By ImpresoraCarrito(int id)
        {
            return By.Id($"Carrito_{id}");
        }

        // Buscar impresoras por nombre y tipo
        public void BuscarImpresoras(string nombre, string tipo)
        {
            WaitForBeingClickable(_inputNombre);

            var input = _driver.FindElement(_inputNombre);
            input.Clear();

            if (!string.IsNullOrEmpty(nombre))
            {
                input.SendKeys(nombre);
            }

            var select = new SelectElement(
                _driver.FindElement(_selectTipo));

            select.SelectByText(tipo);

            WaitForBeingClickable(_searchImpresoras);
            _driver.FindElement(_searchImpresoras).Click();
        }

        // Añadir una impresora al carrito
        public void AnadirImpresora(int id)
        {
            WaitForBeingClickable(BotonAnadir(id));
            _driver.FindElement(BotonAnadir(id)).Click();

            WaitForBeingVisible(ImpresoraCarrito(id));
        }

        // Eliminar una impresora del carrito
        public void EliminarImpresora(int id)
        {
            WaitForBeingClickable(BotonEliminar(id));
            _driver.FindElement(BotonEliminar(id)).Click();

            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.Until(d =>
                d.FindElements(ImpresoraCarrito(id)).Count == 0);
        }

        // Continuar a la vista CREATE
        public void ReservarImpresoras()
        {
            WaitForBeingClickable(_reservarImpresorasButton);
            _driver.FindElement(_reservarImpresorasButton).Click();
        }

        // Comprobar el catálogo de impresoras
        public bool ComprobarImpresoras(
            List<string[]> impresorasEsperadas)
        {
            return EsperarComprobacion(() =>
                CheckBodyTable(
                    impresorasEsperadas,
                    _tableOfImpresoras));
        }

        // Comprobar que no hay impresoras disponibles
        public bool ComprobarNoHayImpresoras()
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_noImpresoras).Displayed &&
                _driver.FindElement(_noImpresoras).Text ==
                "No hay impresoras disponibles para reservar." &&
                _driver.FindElements(_tableOfImpresoras).Count == 0);
        }

        // Comprobar que el carrito está vacío
        public bool ComprobarCarritoVacio()
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_carritoVacio).Displayed &&
                _driver.FindElement(_carritoVacio).Text ==
                "No hay impresoras seleccionadas.");
        }

        // Comprobar los datos de una impresora del carrito
        public bool ComprobarImpresoraEnCarrito(
            int id, string nombre, string tiempo, string subtotal)
        {
            return EsperarComprobacion(() =>
            {
                var impresora = _driver.FindElement(
                    ImpresoraCarrito(id));

                var datos = impresora
                    .FindElements(By.TagName("p"))
                    .Select(elemento => elemento.Text)
                    .ToList();

                return datos.Count == 3 &&
                       datos[0] == nombre &&
                       datos[1] == $"Tiempo: {tiempo}" &&
                       datos[2] == $"Subtotal: {subtotal}";
            });
        }

        // Comprobar que una impresora no está en el carrito
        public bool ComprobarImpresoraNoSeleccionada(int id)
        {
            return EsperarComprobacion(() =>
                _driver.FindElements(ImpresoraCarrito(id)).Count == 0);
        }

        // Comprobar el número de impresoras seleccionadas
        public bool ComprobarNumeroImpresorasCarrito(
            int numeroEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElements(
                    By.CssSelector("div[id^='Carrito_']"))
                    .Count == numeroEsperado);
        }

        // Comprobar el precio total
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_precioTotal).Text ==
                $"Precio total: {precioEsperado}");
        }

        // Comprobar el estado del botón Reservar impresoras
        public bool ComprobarBotonReservar(bool habilitado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(
                    _reservarImpresorasButton).Enabled == habilitado);
        }

        // Comprobar el aviso de impresoras no disponibles
        public bool ComprobarAvisoDisponibilidad(
            string mensajeEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_avisoDisponibilidad).Displayed &&
                _driver.FindElement(_avisoDisponibilidad).Text
                    .Contains(mensajeEsperado));
        }

        // Esperar a que Blazor actualice la interfaz
        private bool EsperarComprobacion(Func<bool> comprobacion)
        {
            var wait = new WebDriverWait(
                _driver, TimeSpan.FromSeconds(30));

            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException));

            try
            {
                return wait.Until(d => comprobacion());
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine(
                    "No se ha obtenido el resultado esperado.");

                return false;
            }
        }
    }
}