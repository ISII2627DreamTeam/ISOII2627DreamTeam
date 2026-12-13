using AppForSEII.UIT.Shared;
using System;
using System.Linq;

namespace AppForSEII.UIT.ReservaImpresora
{
    public class CreateReserva_PO : PageObject
    {
        // Localizadores de los elementos de la interfaz
        private readonly By _nombre = By.Id("Nombre");
        private readonly By _apellidos = By.Id("Apellidos");
        private readonly By _direccionFacturacion = By.Id("DireccionFacturacion");
        private readonly By _metodoPago = By.Id("MetodoPago");
        private readonly By _tableOfLineas = By.Id("TableOfLineas");
        private readonly By _precioTotal = By.Id("PrecioTotal");
        private readonly By _modificarImpresoras = By.Id("ModificarImpresoras");
        private readonly By _submit = By.Id("Submit");
        private readonly By _errorsShown = By.Id("ErrorsShown");

        // Constructor
        public CreateReserva_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Localizadores dinámicos
        private By TiempoReserva(int id)
        {
            return By.Id($"tiempo_{id}");
        }

        private By Subtotal(int id)
        {
            return By.Id($"Subtotal_{id}");
        }

        private By LineaImpresora(int id)
        {
            return By.Id($"Linea_{id}");
        }

        // Introducir los datos del cliente
        public void IntroducirDatosCliente(
            string nombre, string apellidos,
            string direccion, string metodoPago)
        {
            IntroducirTexto(_nombre, nombre);
            IntroducirTexto(_apellidos, apellidos);
            IntroducirTexto(_direccionFacturacion, direccion);

            WaitForBeingClickable(_metodoPago);

            var select = new SelectElement(
                _driver.FindElement(_metodoPago));

            select.SelectByText(metodoPago);
        }

        // Introducir texto en un campo del formulario
        private void IntroducirTexto(By localizador, string texto)
        {
            WaitForBeingClickable(localizador);

            var elemento = _driver.FindElement(localizador);
            elemento.Clear();

            if (!string.IsNullOrEmpty(texto))
            {
                elemento.SendKeys(texto);
            }

            elemento.SendKeys(Keys.Tab);
        }

        // Cambiar la duración de una reserva
        public void CambiarTiempoReserva(int id, string tiempo)
        {
            WaitForBeingClickable(TiempoReserva(id));

            var select = new SelectElement(
                _driver.FindElement(TiempoReserva(id)));

            select.SelectByText(tiempo);
        }

        // Volver a SELECT para modificar las impresoras
        public void ModificarImpresoras()
        {
            WaitForBeingClickable(_modificarImpresoras);
            _driver.FindElement(_modificarImpresoras).Click();
        }

        // Confirmar la reserva
        public void ConfirmarReserva()
        {
            WaitForBeingClickable(_submit);
            _driver.FindElement(_submit).Click();
        }

        // Comprobar que se muestra la vista CREATE
        public bool ComprobarVista()
        {
            return EsperarComprobacion(() =>
                new Uri(_driver.Url).AbsolutePath ==
                "/reservasimpresora/createreservaimpresora" &&
                _driver.FindElement(_nombre).Displayed);
        }

        // Comprobar los datos del cliente
        public bool ComprobarDatosCliente(
            string nombre, string apellidos,
            string direccion, string metodoPago)
        {
            return EsperarComprobacion(() =>
            {
                var select = new SelectElement(
                    _driver.FindElement(_metodoPago));

                return _driver.FindElement(_nombre)
                           .GetAttribute("value") == nombre &&
                       _driver.FindElement(_apellidos)
                           .GetAttribute("value") == apellidos &&
                       _driver.FindElement(_direccionFacturacion)
                           .GetAttribute("value") == direccion &&
                       select.SelectedOption.Text == metodoPago;
            });
        }

        // Comprobar los datos de una impresora seleccionada
        public bool ComprobarImpresora(
            int id, string[] datosEsperados,
            string tiempo, string subtotal)
        {
            return EsperarComprobacion(() =>
            {
                var celdas = _driver.FindElement(LineaImpresora(id))
                    .FindElements(By.TagName("td"));

                if (celdas.Count != 8)
                {
                    return false;
                }

                var datosActuales = celdas
                    .Take(6)
                    .Select(celda => celda.Text)
                    .ToArray();

                var select = new SelectElement(
                    _driver.FindElement(TiempoReserva(id)));

                return datosActuales.SequenceEqual(datosEsperados) &&
                       select.SelectedOption.Text == tiempo &&
                       celdas[7].Text == subtotal;
            });
        }

        // Comprobar el número de impresoras seleccionadas
        public bool ComprobarNumeroImpresoras(int numeroEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_tableOfLineas)
                    .FindElement(By.TagName("tbody"))
                    .FindElements(By.TagName("tr"))
                    .Count == numeroEsperado);
        }

        // Comprobar que una impresora no está seleccionada
        public bool ComprobarImpresoraNoSeleccionada(int id)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_tableOfLineas).Displayed &&
                _driver.FindElements(LineaImpresora(id)).Count == 0);
        }

        // Comprobar el tiempo de reserva
        public bool ComprobarTiempoReserva(int id, string tiempo)
        {
            return EsperarComprobacion(() =>
            {
                var select = new SelectElement(
                    _driver.FindElement(TiempoReserva(id)));

                return select.SelectedOption.Text == tiempo;
            });
        }

        // Comprobar el subtotal de una impresora
        public bool ComprobarSubtotal(int id, string subtotalEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(Subtotal(id)).Text ==
                subtotalEsperado);
        }

        // Comprobar el precio total de la reserva
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_precioTotal).Text ==
                precioEsperado);
        }

        // Comprobar los mensajes de error
        public bool ComprobarMensajeError(string mensajeEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_errorsShown).Displayed &&
                _driver.FindElement(_errorsShown).Text ==
                mensajeEsperado);
        }

        // Comprobar el estado del botón de confirmación
        public bool ComprobarBotonConfirmar(bool habilitado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_submit).Enabled == habilitado);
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