using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Servicio que mantiene el carrito de reservas entre páginas
    public class ReservaImpresoraStateContainer
    {
        public ReservaImpresoraDTO Reserva { get; private set; } = new ReservaImpresoraDTO()
        {
            Lineas = new List<LineaReservaDTO>()
        };

        // Aviso de impresoras que ya no están disponibles
        public string AvisoDisponibilidad { get; set; } = "";

        // Añade una impresora sin duplicados y con una hora por defecto
        public void AddImpresoraToReserva(Impresora3DDTO impresora)
        {
            if (!Reserva.Lineas.Any(l => l.Impresora3DId == impresora.Id))
            {
                Reserva.Lineas.Add(new LineaReservaDTO()
                {
                    Impresora3DId = impresora.Id,
                    NombreImpresora = impresora.Nombre,
                    Modelo = impresora.Modelo,
                    Tipo = impresora.Tipo,
                    Descripcion = impresora.Descripcion,
                    PrecioKilovatioHora = impresora.PrecioKilovatioHora,
                    PrecioReserva = impresora.PrecioReserva,
                    TiempoReserva = TiempoReserva.UnaHora
                });
            }

            CalcularPrecioTotal();
        }

        // Elimina una impresora del carrito
        public void RemoveLineaReserva(LineaReservaDTO linea)
        {
            Reserva.Lineas.Remove(linea);
            CalcularPrecioTotal();
        }

        // Calcula los subtotales y el total según el tiempo de reserva
        public void CalcularPrecioTotal()
        {
            decimal total = 0m;

            foreach (var linea in Reserva.Lineas)
            {
                int horas = linea.TiempoReserva switch
                {
                    TiempoReserva.UnaHora => 1,
                    TiempoReserva.DosHoras => 2,
                    TiempoReserva.TresHoras => 3,
                    TiempoReserva.CuatroHoras => 4,
                    TiempoReserva.CincoHoras => 5,
                    TiempoReserva.UnDia => 24,
                    TiempoReserva.DosDias => 48,
                    _ => 1
                };

                decimal subtotal = (decimal)linea.PrecioReserva * horas;
                linea.PrecioSubtotal = (double)subtotal;
                total += subtotal;
            }

            Reserva.PrecioTotal = (double)total;
        }

        // Vacía el carrito sin perder los datos del cliente
        public void ClearCarrito()
        {
            Reserva.Lineas.Clear();
            CalcularPrecioTotal();
        }

        // Reinicia la reserva después de confirmarla correctamente
        public void ReservaProcesada()
        {
            Reserva = new ReservaImpresoraDTO()
            {
                Lineas = new List<LineaReservaDTO>()
            };

            AvisoDisponibilidad = "";
        }
    }
}