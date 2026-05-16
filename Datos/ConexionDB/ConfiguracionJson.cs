
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Datos.ConexionDB
{
    /// <summary>
    /// Clase responsable de cargar y gestionar la configuración desde el archivo appsettings.json.
    /// 
    /// Proporciona métodos para acceder a la cadena de conexión a la base de datos de manera centralizada.
    /// Utiliza Microsoft.Extensions.Configuration para la lectura de archivos JSON.
    /// 
    /// Nota: Requiere instalación de paquetes NuGet:
    /// - Microsoft.Extensions.Configuration
    /// - Microsoft.Extensions.Configuration.Json
    /// </summary>
    public class ConfiguracionJson
    {
        /// <summary>
        /// Variable estática que almacena la configuración cargada del archivo appsettings.json.
        /// Se inicializa una única vez en el constructor estático.
        /// </summary>
        private static IConfigurationRoot configuration;

        /// <summary>
        /// Constructor estático que se ejecuta una única vez cuando se carga la clase.
        /// 
        /// Configura el builder para:
        /// 1. Establecer el directorio base actual como ruta de búsqueda
        /// 2. Cargar el archivo "appsettings.json" con opción de recarga automática
        /// 3. Construir la configuración y almacenarla en la variable estática
        /// </summary>
        static ConfiguracionJson()
        {
            // Crear un builder de configuración
            var builder = new ConfigurationBuilder()
                // Establecer el directorio actual como base
                .SetBasePath(Directory.GetCurrentDirectory())
                // Agregar el archivo JSON de configuración (no opcional, recarga automática habilitada)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            // Construir y almacenar la configuración
            configuration = builder.Build();
        }

        /// <summary>
        /// Obtiene la cadena de conexión a la base de datos desde la configuración.
        /// 
        /// Lee los valores de ServerName, Nombre de Base de Datos, Usuario y Contraseña
        /// desde la sección "ConnectionStrings" del archivo appsettings.json
        /// y construye una cadena de conexión formateada para SQL Server.
        /// </summary>
        /// <returns>
        /// Una cadena de conexión formateada para conectarse a SQL Server con los siguientes parámetros:
        /// - Server: Nombre del servidor
        /// - Database: Nombre de la base de datos
        /// - User Id: Usuario de SQL Server
        /// - Password: Contraseña del usuario
        /// - TrustServerCertificate: Habilitado para aceptar certificados no validados
        /// </returns>
        public static string GetConnectionString()
        {
            // Obtener la sección de configuración de cadenas de conexión
            var dbSettings = configuration.GetSection("ConnectionStrings");

            // Leer los parámetros individuales de la configuración
            string server = dbSettings["Server"];
            string database = dbSettings["Database"];
            string user = dbSettings["User"];
            string password = dbSettings["Password"];
            string port = dbSettings["Port"]; // Puerto (aunque no se utiliza en la cadena de conexión actual)

            // Construir y retornar la cadena de conexión formateada
            return $"Server={server};Database={database};User Id={user};Password={password};TrustServerCertificate=true;";
        }
    }
}
