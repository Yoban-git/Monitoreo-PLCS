using System.Data.SqlClient;

namespace Datos.ConexionDB
{
    /// <summary>
    /// Clase encargada de crear y gestionar las conexiones a la base de datos SQL Server.
    /// 
    /// Proporciona un método para obtener una instancia de SqlConnection configurada
    /// con los parámetros almacenados en el archivo appsettings.json a través de la clase ConfiguracionJson.
    /// </summary>
    public class ConexionDatos
    {
        /// <summary>
        /// Crea y retorna una nueva conexión a la base de datos SQL Server.
        /// 
        /// Este método:
        /// 1. Obtiene la cadena de conexión desde la clase ConfiguracionJson
        /// 2. Instancia un nuevo objeto SqlConnection con dicha cadena
        /// 3. Retorna la conexión lista para ser utilizada
        /// 
        /// Nota: La conexión retornada debe ser abierta antes de ejecutar comandos.
        /// Se recomienda usar la conexión dentro de un bloque 'using' para garantizar su cierre y liberación de recursos.
        /// </summary>
        /// <returns>
        /// Una nueva instancia de SqlConnection configurada con los parámetros de conexión
        /// especificados en appsettings.json (servidor, base de datos, usuario y contraseña).
        /// </returns>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// ConexionDatos conexionDatos = new ConexionDatos();
        /// using (SqlConnection conn = conexionDatos.ConexionDa())
        /// {
        ///     conn.Open();
        ///     // Ejecutar comandos SQL
        /// }
        /// </code>
        /// </example>
        public SqlConnection ConexionDa()
        {
            // Obtener la cadena de conexión desde la configuración JSON
            string cadenaConexion = ConfiguracionJson.GetConnectionString();
            
            // Crear una nueva instancia de SqlConnection con la cadena de conexión
            SqlConnection conexionDb = new SqlConnection(cadenaConexion);
            
            // Retornar la conexión creada
            return conexionDb;
        }
    }
}
