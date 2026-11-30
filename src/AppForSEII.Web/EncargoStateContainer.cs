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

        // Piezas elegidas, para mostrar su nombre en el carrito
        public List<PiezaParaEncargarDTO> Piezas { get; private set; } = new List<PiezaParaEncargarDTO>();

        // Añade la pieza sin duplicados
        public void AddPiezaToEncargo(PiezaParaEncargarDTO pieza)
        {
            if (!Encargo.LineasEncargo.Any(l => l.PiezaId == pieza.Id))
            {
                Encargo.LineasEncargo.Add(new LineaEncargoParaCrearDTO()
                {
                    PiezaId = pieza.Id,
                    Cantidad = 1
                    // MaterialId se elegirá en la página de crear el encargo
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
        }
    }
}