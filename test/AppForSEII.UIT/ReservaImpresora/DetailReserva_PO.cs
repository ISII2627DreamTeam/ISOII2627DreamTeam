using AppForSEII.UIT.Shared;
using System;
using System.Globalization;
using System.Linq;

namespace AppForSEII.UIT.ReservaImpresora
{
    public class DetailReserva_PO : PageObject
    {
        // Localizadores de los elementos de la interfaz
        private readonly By _titulo = By.XPath(
            "//h3[normalize-space()='Reserva realizada']");

        private readonly By _nombreApellidos = By.Id("NombreApellidos");
        private readonly By _direccionFacturacion = By.Id("DireccionFacturacion");
        private readonly By _metodoPago = By.Id("MetodoPago");
        private readonly By _fechaReserva = By.Id("FechaReserva");
        private readonly By _impresorasReservadas = By.Id("ImpresorasReservadas");
        private readonly By _precioTotal = By.Id("PrecioTotal");

        // Constructor
        public DetailReserva_PO(
            IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        // Localizador dinámico de una impresora reservada
        private By LineaImpresora(int id)
        {
            return By.Id($"Linea_{id}");
        }

        // Comprobar que la reserva se ha realizado
        public bool ComprobarVista()
        {
            return EsperarComprobacion(() =>
                new Uri(_driver.Url).AbsolutePath ==
                "/reservasimpresora/detailreservaimpresora" &&
                _driver.FindElement(_titulo).Displayed &&
                _driver.FindElement(_impresorasReservadas).Displayed);
        }

        // Comprobar los datos del cliente y el método de pago
        public bool ComprobarDatosCliente(
            string nombre, string apellidos,
            string direccion, string metodoPago)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_nombreApellidos).Text ==
                    $"{nombre} {apellidos}" &&
                _driver.FindElement(_direccionFacturacion).Text ==
                    direccion &&
                _driver.FindElement(_metodoPago).Text ==
                    metodoPago);
        }

        // Comprobar la fecha y hora de la reserva
        public bool ComprobarFechaReserva(
            DateTime desde, DateTime hasta)
        {
            return EsperarComprobacion(() =>
            {
                string fechaActual =
                    _driver.FindElement(_fechaReserva).Text;

                if (!DateTime.TryParseExact(
                    fechaActual,
                    "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fecha))
                {
                    return false;
                }

                // La interfaz solo muestra horas y minutos
                DateTime inicio = desde.Date
                    .AddHours(desde.Hour)
                    .AddMinutes(desde.Minute);

                DateTime fin = hasta.Date
                    .AddHours(hasta.Hour)
                    .AddMinutes(hasta.Minute);

                return fecha >= inicio && fecha <= fin;
            });
        }

        // Comprobar todos los datos de una impresora reservada
        public bool ComprobarImpresora(
            int id, string nombre, string modelo,
            string tipo, string descripcion, string tiempo,
            string precioKWh, string precioReserva,
            string subtotal)
        {
            return EsperarComprobacion(() =>
            {
                var datosActuales = _driver
                    .FindElement(LineaImpresora(id))
                    .FindElements(By.TagName("td"))
                    .Select(celda => celda.Text)
                    .ToArray();

                string[] datosEsperados =
                {
                    nombre,
                    modelo,
                    tipo,
                    descripcion,
                    tiempo,
                    precioKWh,
                    precioReserva,
                    subtotal
                };

                return datosActuales.SequenceEqual(datosEsperados);
            });
        }

        // Comprobar el número de impresoras reservadas
        public bool ComprobarNumeroImpresoras(int numeroEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_impresorasReservadas)
                    .FindElement(By.TagName("tbody"))
                    .FindElements(By.TagName("tr"))
                    .Count == numeroEsperado);
        }

        // Comprobar el precio total de la reserva
        public bool ComprobarPrecioTotal(string precioEsperado)
        {
            return EsperarComprobacion(() =>
                _driver.FindElement(_precioTotal).Text ==
                precioEsperado);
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