
using Datos.ConexionDB;
using System;
using System.Data.SqlClient;
using System.IO;

namespace Datos.CreacionDB
{
    /// <summary>
    /// Clase responsable de inicializar la base de datos ejecutando un script SQL.
    /// 
    /// Lee el archivo "init.sql" desde el directorio base de la aplicación,
    /// divide el contenido usando "GO" como delimitador y ejecuta cada comando
    /// en la base de datos mediante una conexión SQL Server.
    /// 
    /// "GO" es un delimitador especial de SQL Server que indica el fin de un lote de comandos.
    /// Esta clase permite ejecutar scripts complejos con múltiples comandos separados por GO.
    /// </summary>
    public class InicializarDB
    {
        /// <summary>
        /// Instancia privada de ConexionDatos utilizada para obtener conexiones a la base de datos.
        /// Se inicializa en la declaración del campo y se reutiliza en todos los métodos.
        /// </summary>
        private readonly ConexionDatos _conexionDb = new ConexionDatos();

        /// <summary>
        /// Ejecuta el script SQL almacenado en el archivo "init.sql" para inicializar la base de datos.
        /// 
        /// Este método realiza los siguientes pasos:
        /// 1. Construye la ruta completa del archivo "init.sql" desde el directorio base de la aplicación
        /// 2. Lee todo el contenido del archivo SQL en una cadena
        /// 3. Divide el contenido en comandos individuales usando "GO" como separador
        /// 4. Abre una conexión a la base de datos
        /// 5. Ejecuta cada comando SQL de forma secuencial sin esperar resultados (ExecuteNonQuery)
        /// 6. Cierra automáticamente la conexión al salir del bloque using
        /// 
        /// Precondiciones:
        /// - El archivo "init.sql" debe existir en el directorio base de la aplicación
        /// - La conexión a la base de datos debe estar disponible y configurada correctamente
        /// - Los comandos SQL en el script deben ser válidos
        /// 
        /// Excepciones que puede lanzar:
        /// - FileNotFoundException: Si el archivo "init.sql" no existe
        /// - SqlException: Si ocurre un error al ejecutar los comandos SQL
        /// - IOException: Si hay problemas al leer el archivo
        /// </summary>
        /// <exception cref="FileNotFoundException">Lanzada cuando el archivo init.sql no se encuentra en el directorio base.</exception>
        /// <exception cref="SqlException">Lanzada cuando ocurre un error durante la ejecución de los comandos SQL.</exception>
        public void EjecutarScript()
        {
            // Construir la ruta completa del archivo init.sql en el directorio base de la aplicación
            string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "init.sql");
            
            // Leer todo el contenido del archivo SQL como una cadena de texto
            string scriptDB = File.ReadAllText(rutaArchivo);

            // Dividir el contenido del script usando "GO" como delimitador
            // GO es un separador de lotes especial de SQL Server
            // RemoveEmptyEntries elimina las entradas vacías resultantes de la división
            string[] comandos = scriptDB.Split(new[] { "GO" }, StringSplitOptions.RemoveEmptyEntries);

            // Crear una conexión a la base de datos usando el bloque using para garantizar su cierre
            using (SqlConnection conn = _conexionDb.ConexionDa())
            {
                // Abrir la conexión a la base de datos
                conn.Open();
                
                // Iterar sobre cada comando SQL del script
                foreach (string comando in comandos)
                {
                    // Crear un comando SQL con la conexión abierta usando el bloque using
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        // Ejecutar el comando sin esperar resultados (operación no consultiva como CREATE, INSERT, UPDATE, DELETE)
                        cmd.ExecuteNonQuery();
                    }
                }
            }

        }
    }
}
