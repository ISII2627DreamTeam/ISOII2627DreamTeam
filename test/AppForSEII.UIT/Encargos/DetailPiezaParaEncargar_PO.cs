using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.Encargos
{
    // PageObject de la vista detail: /encargos/detailpiezaparaencargar?PiezaID=...
    public class DetailPiezaParaEncargar_PO : PageObject
    {
        // Elementos de la página (los id que pusimos en el .razor)
        private By nombrePieza = By.Id("NombrePieza");
        private By categoriaPieza = By.Id("CategoriaPieza");
        private By tableMateriales = By.Id("MaterialesValidos");
        private By errorPieza = By.Id("ErrorPieza");

        public DetailPiezaParaEncargar_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
        }

        // La página se pinta dos veces (pre-renderizado y luego Blazor la vuelve a cargar),
        // así que esperamos hasta que se cumpla la condición en lugar de leer a la primera
        private bool EsperarHasta(Func<IWebDriver, bool> condicion)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(condicion);
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Comprueba los datos de la pieza
        public bool CheckDatosPieza(string expectedNombre, string expectedCategoria)
        {
            return EsperarHasta(d =>
                d.FindElement(nombrePieza).Text.Contains(expectedNombre) &&
                d.FindElement(categoriaPieza).Text.Contains(expectedCategoria));
        }

        // Comprueba los materiales válidos (nombre)
        public bool CheckMateriales(List<string[]> expectedMateriales)
        {
            // Espera a que la tabla tenga el número de filas esperado
            EsperarHasta(d => d.FindElement(tableMateriales)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr")).Count == expectedMateriales.Count);

            return CheckBodyTable(expectedMateriales, tableMateriales);
        }

        // Si la pieza no existe se muestra un error
        public bool CheckErrorPieza(string expectedError)
        {
            return EsperarHasta(d => d.FindElement(errorPieza).Text.Contains(expectedError));
        }
    }
}