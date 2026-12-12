using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // Servicio que guarda el carrito del encargo entre páginas
    public class EncargoStateContainer
    {
        // El encargo (carrito) se crea al crear el servicio
        public EncargoParaCrearDTO Encargo { get; private set; } = new EncargoParaCrearDTO()
        {
            LineasEncargo = new List<LineaEncargoParaCrearDTO>()
        };

        // Piezas elegidas, para mostrar su nombre, peso y material en el carrito
        public List<PiezaParaEncargarDTO> Piezas { get; private set; } = new List<PiezaParaEncargarDTO>();

        // FA 7.4: mensaje de falta de material que se muestra al volver a la vista de selección de piezas
        public string? MensajeStock { get; set; }

        // Añade la pieza sin duplicados
        public void AddPiezaToEncargo(PiezaParaEncargarDTO pieza)
        {
            if (!Encargo.LineasEncargo.Any(l => l.PiezaId == pieza.Id))
            {
                Encargo.LineasEncargo.Add(new LineaEncargoParaCrearDTO()
                {
                    PiezaId = pieza.Id,
                    // FA 2.1: se preselecciona el material por defecto (o el alternativo más económico).
                    // FA 2.2: si la pieza no tiene material disponible queda a 0 y el cliente deberá elegir otro.
                    MaterialId = pieza.MaterialPorDefectoId,
                    Cantidad = 1
                });
                Piezas.Add(pieza);
            }
        }

        // Elimina una pieza del carrito
        public void RemovePieza(PiezaParaEncargarDTO pieza)
        {
            var linea = Encargo.LineasEncargo.FirstOrDefault(l => l.PiezaId == pieza.Id);
            if (linea != null)
                Encargo.LineasEncargo.Remove(linea);
            Piezas.Remove(pieza);
        }

        // Vacía el carrito
        public void ClearCarrito()
        {
            Encargo.LineasEncargo.Clear();
            Piezas.Clear();
            MensajeStock = null;
        }
    }
}
