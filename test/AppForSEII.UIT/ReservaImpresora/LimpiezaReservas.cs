using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace AppForSEII.UIT.ReservaImpresora
{
    public sealed class LimpiezaReservas
    {
        private static readonly string carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AppForSEII", "UC98");

        private static readonly string pendiente =
            Path.Combine(carpeta, "pendiente.txt");

        private readonly Guid id = Guid.NewGuid();
        private FileStream? bloqueo;

        public string Marca => $" (UIT-98-{id:N})";

        // Preparar la ejecución de cada prueba
        public async Task IniciarAsync()
        {
            Directory.CreateDirectory(carpeta);

            bloqueo = File.Open(
                Path.Combine(carpeta, "ejecucion.lock"),
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare.None);

            try
            {
                // Recuperar una prueba anterior interrumpida
                if (File.Exists(pendiente))
                {
                    var anterior = Guid.ParseExact(
                        File.ReadAllText(pendiente), "N");

                    await BorrarAsync(anterior);
                }

                File.WriteAllText(pendiente, id.ToString("N"));
            }
            catch
            {
                bloqueo.Dispose();
                bloqueo = null;
                throw;
            }
        }

        // Limpiar los datos al finalizar cada prueba
        public async Task FinalizarAsync()
        {
            if (bloqueo == null)
                return;

            try
            {
                await BorrarAsync(id);
                File.Delete(pendiente);
            }
            finally
            {
                bloqueo.Dispose();
                bloqueo = null;
            }
        }

        // Obtener la configuración de la API
        private static string ObtenerConexion()
        {
            if (Environment.GetEnvironmentVariable("DBConnection2Use")
                is "SQLite" or "AzureSQL")
            {
                throw new InvalidOperationException(
                    "Las pruebas requieren SQL Server local.");
            }

            DirectoryInfo? directorio =
                new DirectoryInfo(AppContext.BaseDirectory);

            while (directorio != null &&
                !File.Exists(Path.Combine(
                    directorio.FullName, "AppForSEII.slnx")))
            {
                directorio = directorio.Parent;
            }

            if (directorio == null)
                throw new InvalidOperationException(
                    "No se encuentra la carpeta del proyecto.");

            string rutaAPI = Path.Combine(
                directorio.FullName, "src", "AppForSEII.API");

            var configuracion = new ConfigurationBuilder()
                .SetBasePath(rutaAPI)
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            string conexion = Environment.GetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection")
                ?? configuracion.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encuentra la conexión de la API.");

            // Comprobar que se utiliza un servidor local
            var sql = new SqlConnectionStringBuilder(conexion);

            string servidor = sql.DataSource.Trim();

            if (servidor.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
                servidor = servidor.Substring(4);

            servidor = servidor.Split('\\', ',')[0];

            string[] servidoresLocales =
            {
                "localhost", ".", "(local)", "(localdb)",
                "127.0.0.1", Environment.MachineName
            };

            if (!servidoresLocales.Contains(
                servidor, StringComparer.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(sql.InitialCatalog))
            {
                throw new InvalidOperationException(
                    "La limpieza requiere una base de datos local identificada.");
            }

            return conexion;
        }

        // Eliminar exclusivamente las reservas de esta prueba
        private static async Task BorrarAsync(Guid identificador)
        {
            string marca = $" (UIT-98-{identificador:N})";

            using var conexion = new SqlConnection(ObtenerConexion());
            using var comando = conexion.CreateCommand();

            comando.CommandText = """
                DELETE FROM dbo.ReservaImpresoras
                WHERE (NombreCliente = N'Pedro'
                       AND ApellidosCliente = N'García López'
                       AND DireccionFacturacion = @pedro)
                   OR (NombreCliente = N'Elena'
                       AND ApellidosCliente = N'Navarro'
                       AND DireccionFacturacion = @elena);
                """;

            comando.Parameters.Add("@pedro", SqlDbType.NVarChar, 200).Value =
                "Calle Mayor 25, Albacete" + marca;

            comando.Parameters.Add("@elena", SqlDbType.NVarChar, 200).Value =
                "Calle Mayor 10" + marca;

            await conexion.OpenAsync();
            await comando.ExecuteNonQueryAsync();
        }
    }
}