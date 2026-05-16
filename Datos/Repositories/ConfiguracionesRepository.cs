

using Datos.ConexionDB;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar el acceso a datos de las configuraciones de la aplicación.
    /// 
    /// Implementa el patrón Repository para centralizar la lógica de acceso a datos relacionada
    /// con las configuraciones almacenadas en la base de datos.
    /// 
    /// Las configuraciones se recuperan mediante el procedimiento almacenado "sp_Configuraciones"
    /// que retorna un conjunto de parámetros clave-valor que controlan el comportamiento de la aplicación.
    /// </summary>
    public class ConfiguracionesRepository
    {
        /// <summary>
        /// Instancia privada de ConexionDatos utilizada para obtener conexiones a la base de datos.
        /// Se inicializa una única vez y se reutiliza en todos los métodos del repositorio.
        /// </summary>
        private readonly ConexionDatos _conexionDb = new ConexionDatos();

        /// <summary>
        /// Recupera una lista completa de todas las configuraciones de la aplicación desde la base de datos.
        /// 
        /// Este método:
        /// 1. Ejecuta el procedimiento almacenado "sp_Configuraciones" en la base de datos
        /// 2. Lee cada registro retornado del procedimiento
        /// 3. Mapea cada registro a un objeto de tipo Configuraciones
        /// 4. Retorna una lista con todas las configuraciones
        /// 
        /// Campos mapeados desde la base de datos:
        /// - Id: Identificador único de la configuración
        /// - Clave: Nombre o clave de la configuración (ej: "TimeoutPLC")
        /// - Valor: Valor de la configuración (ej: "30000")
        /// - TipoValor: Tipo de dato del valor (ej: "int", "string", "bool")
        /// 
        /// La conexión se abre automáticamente, se ejecuta la consulta y se cierra
        /// de forma segura mediante el uso de bloques using.
        /// </summary>
        /// <returns>
        /// Una lista de objetos Configuraciones con todas las configuraciones disponibles
        /// en la base de datos. Si no hay configuraciones, retorna una lista vacía.
        /// </returns>
        /// <exception cref="SqlException">Lanzada si ocurre un error al ejecutar el procedimiento almacenado.</exception>
        /// <exception cref="InvalidOperationException">Lanzada si la conexión no se puede abrir correctamente.</exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// ConfiguracionesRepository repo = new ConfiguracionesRepository();
        /// List&lt;Configuraciones&gt; configuraciones = repo.ListaConfiguraciones();
        /// foreach (var config in configuraciones)
        /// {
        ///     Console.WriteLine($"Clave: {config.Clave}, Valor: {config.Valor}");
        /// }
        /// </code>
        /// </example>
        public List<Configuraciones> ListaConfiguraciones()
        {
            // Crear una lista para almacenar las configuraciones recuperadas
            var lista = new List<Configuraciones>();
            
            // Crear la conexión a la base de datos usando bloque using para asegurar su cierre
            using (SqlConnection conn = _conexionDb.ConexionDa())
            // Crear el comando SQL usando bloque using para asegurar su liberación de recursos
            using (SqlCommand cmd = new SqlCommand("sp_Configuraciones", conn))
            {
                // Especificar que el comando es un procedimiento almacenado (no un texto SQL directo)
                cmd.CommandType = CommandType.StoredProcedure;
                
                // Abrir la conexión a la base de datos
                conn.Open();
                
                // Ejecutar el procedimiento almacenado y obtener un lector de datos
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Iterar sobre cada fila retornada por el procedimiento almacenado
                    while (reader.Read())
                    {
                        // Crear una nueva instancia de Configuraciones con los datos del registro actual
                        lista.Add(new Configuraciones
                        {
                            // Leer el campo Id y convertirlo a entero
                            Id = Convert.ToInt32(reader["Id"]),
                            // Leer el campo Clave como texto
                            Clave = reader["Clave"].ToString(),
                            // Leer el campo Valor como texto
                            Valor = reader["Valor"].ToString(),
                            // Leer el campo TipoValor como texto
                            TipoValor = reader["TipoValor"].ToString()
                        });
                    }
                }
            }
            
            // Retornar la lista con todas las configuraciones recuperadas
            return lista;
        }
    }
}
