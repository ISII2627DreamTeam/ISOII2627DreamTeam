using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.CompraModelos3D
{
    // PageObject de la vista detail: /compramodelos3d/detailmodelo3d
    public class DetailModelo3D_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By nombreModelo = By.Id("NombreModelo");
        private By categoriaModelo = By.Id("CategoriaModelo");
        private By formatoModelo = By.Id("FormatoModelo");
        private By precioModelo = By.Id("PrecioModelo");
        private By tableLicencias = By.Id("LicenciasModelo");
        private By errorModelo3D = By.Id("ErrorModelo3D");

        public DetailModelo3D_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // Paso 7: comprueba los datos del modelo 3D mostrados en el detalle
        public bool CheckDatosModelo(string expectedNombre, string expectedCategoria,
            string expectedFormato, string expectedPrecio)
        {
            WaitForBeingVisible(nombreModelo);
            bool result = true;

            result = result && _driver.FindElement(nombreModelo).Text.Contains(expectedNombre);
            result = result && _driver.FindElement(categoriaModelo).Text.Contains(expectedCategoria);
            result = result && _driver.FindElement(formatoModelo).Text.Contains(expectedFormato);
            result = result && _driver.FindElement(precioModelo).Text.Contains(expectedPrecio);

            return result;
        }

        // Comprueba las licencias asociadas al modelo 3D
        public bool CheckLicencias(List<string[]> expectedLicencias)
        {
            return CheckBodyTable(expectedLicencias, tableLicencias);
        }

        // Comprueba el error si el modelo 3D no existe (404)
        public bool CheckErrorModelo(string expectedError)
        {
            WaitForBeingVisible(errorModelo3D);
            return _driver.FindElement(errorModelo3D).Text.Contains(expectedError);
        }
    }
}