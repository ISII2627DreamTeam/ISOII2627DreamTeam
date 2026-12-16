using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class Modelo3DStateContainer
    {
        // Lista de modelos 3D en el carrito (permite tener varios a la vez)
        public List<Modelo3DDTO> Carrito { get; private set; } = new List<Modelo3DDTO>();

        // Objeto que se enviará al método POST (PostModelo3D)
        public Modelo3DDetailDTO Modelo3D { get; private set; } = new Modelo3DDetailDTO()
        {
            Licencias = new List<LicenciaModelo3DDTO>()
        };

        // Indica si ya hay algún modelo seleccionado en el carrito
        public bool HasSelectedModelo => Carrito.Any();

        // Añade un modelo al carrito desde la vista Select sin duplicados
        public void SelectModelo3D(Modelo3DDTO modelo)
        {
            if (!Carrito.Any(m => m.Nombre == modelo.Nombre))
            {
                Carrito.Add(modelo);
                SyncModelo3D(modelo);
            }
        }

        // Quita solo ese modelo del carrito y deja el restante cargado en Modelo3D
        public void RemoveModeloFromCarrito(Modelo3DDTO modelo)
        {
            Carrito.RemoveAll(m => m.Nombre == modelo.Nombre);

            if (Carrito.Any())
            {
                SyncModelo3D(Carrito.First());
            }
            else
            {
                ClearCarrito();
            }
        }

        // Copia los datos del modelo al DTO que usa CrearCompraModelos3D
        private void SyncModelo3D(Modelo3DDTO modelo)
        {
            Modelo3D.Nombre = modelo.Nombre;
            Modelo3D.Categoria = modelo.Categoría;
            Modelo3D.Formato = modelo.Formato;
            Modelo3D.Precio = modelo.Precio;
        }

        // Vacía el carrito y limpia sus licencias
        public void ClearCarrito()
        {
            Carrito.Clear();
            Modelo3D.Nombre = string.Empty;
            Modelo3D.Categoria = string.Empty;
            Modelo3D.Precio = 0;
            Modelo3D.Licencias.Clear();
        }

        // Añade una licencia sin duplicados por nombre
        public void AddLicenciaToModelo3D(LicenciaModelo3DDTO licencia)
        {
            if (!Modelo3D.Licencias.Any(l => l.Nombre == licencia.Nombre))
            {
                Modelo3D.Licencias.Add(new LicenciaModelo3DDTO()
                {
                    Id = licencia.Id,
                    Nombre = licencia.Nombre,
                    FechaExpiracion = licencia.FechaExpiracion
                });
            }
        }

        // Elimina una licencia de la lista
        public void RemoveLicenciaFromModelo3D(LicenciaModelo3DDTO licencia)
        {
            Modelo3D.Licencias.Remove(licencia);
        }

        // Reinicia el carrito y el objeto completo cuando el POST se guarda en BD
        public void Modelo3DProcessed()
        {
            Carrito.Clear();
            Modelo3D = new Modelo3DDetailDTO()
            {
                Licencias = new List<LicenciaModelo3DDTO>()
            };
        }
    }
}