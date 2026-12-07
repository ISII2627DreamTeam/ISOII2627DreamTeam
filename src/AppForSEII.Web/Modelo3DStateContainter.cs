using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class Modelo3DStateContainer
    {
        // Objeto que se enviará al método POST (PostModelo3D)
        public Modelo3DDetailDTO Modelo3D { get; private set; } = new Modelo3DDetailDTO()
        {
            Licencias = new List<LicenciaModelo3DDTO>()
        };

        // Indica si ya hay un modelo seleccionado en el carrito
        public bool HasSelectedModelo => !string.IsNullOrEmpty(Modelo3D.Nombre);

        // Selecciona un modelo desde la vista Select
        public void SelectModelo3D(Modelo3DDTO modelo)
        {
            Modelo3D.Nombre = modelo.Nombre;
            Modelo3D.Categoria = modelo.Categoría;
            Modelo3D.Formato = modelo.Formato;
            Modelo3D.Precio = modelo.Precio;
        }

        // Quita el modelo seleccionado y limpia sus licencias
        public void ClearCarrito()
        {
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

        // Reinicia el objeto completo cuando el POST se guarda en BD
        public void Modelo3DProcessed()
        {
            Modelo3D = new Modelo3DDetailDTO()
            {
                Licencias = new List<LicenciaModelo3DDTO>()
            };
        }
    }
}