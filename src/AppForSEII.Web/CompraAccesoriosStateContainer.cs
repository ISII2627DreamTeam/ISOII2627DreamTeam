using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    //"Define un servicio". Una clase C# que guarda el carrito
    public class CompraAccesoriosStateContainer
    {
        // la compra (el carrito) se crea al crear el servicio
        public CompraAccesorioDTO Compra { get; private set; } = new CompraAccesorioDTO()
        {
            Lineas = new List<LineaCompraAccesorioDTO>()
        };

        // "Añádelo con duplicados". Si el accesorio ya está, se añade otra línea
        public void AddAccesorioToCompra(AccesorioDTO accesorio)
        {
            var linea = Compra.Lineas.FirstOrDefault(l => l.NombreAccesorio == accesorio.Nombre);
            if(linea != null)
            {
                linea.Cantidad++;
            }
            else
            {
                Compra.Lineas.Add(new LineaCompraAccesorioDTO()
                {
                    AccesorioId = accesorio.Id,
                    NombreAccesorio = accesorio.Nombre,
                    Categoria = accesorio.Categoria,
                    Compatibilidad = accesorio.Compatibilidad,
                    PrecioUnidad = accesorio.Precio,
                    Cantidad = 1
                });  
            }
              
        }

        // "Elimina un item"
        public void RemoveLineaCompra(LineaCompraAccesorioDTO linea)
        {
            Compra.Lineas.Remove(linea);
        }

        // "Limpiar el carrito"
        public void ClearCarrito()
        {
            Compra.Lineas.Clear();
        }
    }
}