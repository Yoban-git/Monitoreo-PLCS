using Datos.ConexionDB;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar el acceso a datos de los dispositivos PLC (Controladores Lógicos Programables).
    /// 
    /// Implementa el patrón Repository para centralizar la lógica de acceso a datos relacionada
    /// con la gestión de PLCs, incluyendo obtención de listados, actualización de estados
    /// y consulta del número de registros en cada dispositivo.
    /// </summary>
    public class PLCsRepository
    {
        /// <summary>
        /// Instancia privada de ConexionDatos utilizada para obtener conexiones a la base de datos.
        /// Se inicializa una única vez y se reutiliza en todos los métodos del repositorio.
        /// </summary>
        private readonly ConexionDatos _conexionDb = new ConexionDatos();

        /// <summary>
        /// Recupera una lista completa de todos los dispositivos PLC registrados en la base de datos.
        /// 
        /// Este método:
        /// 1. Ejecuta el procedimiento almacenado "sp_ListarPLCs"
        /// 2. Lee cada registro retornado del procedimiento
        /// 3. Mapea cada registro a un objeto de tipo PLCs
        /// 4. Retorna una lista con todos los PLCs disponibles
        /// 
        /// Campos mapeados desde la base de datos:
        /// - Id: Identificador único del PLC
        /// - DireccionIP: Dirección IP del dispositivo PLC
        /// - Estado: Estado actual del PLC (ej: "Activo", "Inactivo", "Error")
        /// 
        /// La conexión se abre automáticamente, se ejecuta la consulta y se cierra
        /// de forma segura mediante el uso de bloques using.
        /// </summary>
        /// <returns>
        /// Una lista de objetos PLCs con todos los dispositivos PLC disponibles
        /// en la base de datos. Si no hay PLCs registrados, retorna una lista vacía.
        /// </returns>
        /// <exception cref="SqlException">Lanzada si ocurre un error al ejecutar el procedimiento almacenado.</exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// PLCsRepository repo = new PLCsRepository();
        /// List&lt;PLCs&gt; plcs = repo.ListaPLCs();
        /// foreach (var plc in plcs)
        /// {
        ///     Console.WriteLine($"PLC Id: {plc.Id}, IP: {plc.DireccionIP}, Estado: {plc.Estado}");
        /// }
        /// </code>
        /// </example>
        public List<PLCs> ListaPLCs()
        {
            // Crear una lista para almacenar los PLCs recuperados
            var lista = new List<PLCs>();

            // Crear la conexión a la base de datos usando bloque using para asegurar su cierre
            using (SqlConnection conn = _conexionDb.ConexionDa())
            // Crear el comando SQL usando el procedimiento almacenado "sp_ListarPLCs"
            using (SqlCommand cmd = new SqlCommand("sp_ListarPLCs", conn))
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
                        // Crear una nueva instancia de PLCs con los datos del registro actual
                        lista.Add(new PLCs
                        {
                            // Leer el campo Id y convertirlo a entero
                            Id = Convert.ToInt32(reader["Id"]),
                            // Leer el campo DireccionIP como texto
                            DireccionIP = reader["DireccionIP"].ToString(),
                            // Leer el campo Estado como texto
                            Estado = reader["Estado"].ToString(),
                            N_Registros = Convert.ToInt32(reader["n_registros"])
                        });
                    }
                }
            }
            
            // Retornar la lista con todos los PLCs recuperados
            return lista;
        }

        /// <summary>
        /// Actualiza el estado de un dispositivo PLC específico en la base de datos.
        /// 
        /// Este método:
        /// 1. Ejecuta el procedimiento almacenado "sp_ActualizarEstado"
        /// 2. Pasa el ID del PLC y el nuevo estado como parámetros
        /// 3. Actualiza el registro en la base de datos
        /// 4. Maneja cualquier excepción y la re-lanza con contexto
        /// 
        /// Estados típicos de un PLC:
        /// - "Activo": El dispositivo está funcionando correctamente
        /// - "Inactivo": El dispositivo no está disponible
        /// - "Error": Se ha detectado un error en el dispositivo
        /// </summary>
        /// <param name="idPLC">Identificador único del dispositivo PLC cuyo estado se va a actualizar.</param>
        /// <param name="Estado">
        /// Nuevo estado que se asignará al PLC. Ejemplos: "Activo", "Inactivo", "Error".
        /// Debe coincidir con los valores permitidos en la base de datos.
        /// </param>
        /// <exception cref="Exception">
        /// Lanzada si ocurre un error al actualizar el estado.
        /// La excepción incluye el mensaje original del error SQL dentro del contexto.
        /// </exception>
        /// <exception cref="SqlException">
        /// Lanzada por SQL Server si el procedimiento almacenado no existe
        /// o si hay un error durante la ejecución.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// PLCsRepository repo = new PLCsRepository();
        /// repo.ActualizarEstado(1, "Activo");
        /// // Actualiza el PLC con Id=1 a estado "Activo"
        /// </code>
        /// </example>
        public void ActualizarEstado(int idPLC, string Estado)
        {
            try
            {
                // Crear la conexión a la base de datos usando bloque using
                using (SqlConnection conn = _conexionDb.ConexionDa())
                // Crear el comando SQL usando el procedimiento almacenado "sp_ActualizarEstado"
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarEstado", conn))
                {
                    // Especificar que el comando es un procedimiento almacenado
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar los parámetros del procedimiento almacenado
                    cmd.Parameters.AddWithValue("@id", idPLC);           // ID del PLC a actualizar
                    cmd.Parameters.AddWithValue("@Estado", Estado);      // Nuevo estado del PLC

                    // Abrir la conexión a la base de datos
                    conn.Open();
                    
                    // Ejecutar el procedimiento almacenado sin esperar resultados (operación de actualización)
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                // Capturar cualquier excepción y re-lanzarla con contexto adicional
                throw new Exception($"error al actualizar el estado: {e.Message}");
            }
        }

        /// <summary>
        /// Obtiene el número de registros (direcciones de memoria) disponibles en un dispositivo PLC específico.
        /// 
        /// Este método:
        /// 1. Ejecuta una consulta SQL directa contra la tabla PLCs
        /// 2. Busca el campo "n_registros" para el PLC con el ID especificado
        /// 3. Retorna el valor como un número entero sin signo (ushort)
        /// 4. Si el PLC no existe o el valor es nulo, retorna 0
        /// 
        /// El número de registros representa la cantidad de direcciones de memoria
        /// o puntos de lectura disponibles en el dispositivo PLC.
        /// </summary>
        /// <param name="idPlc">
        /// Identificador único del dispositivo PLC del cual se obtendrá el número de registros.
        /// </param>
        /// <returns>
        /// El número de registros del PLC especificado como un valor ushort (0 a 65535).
        /// Si el PLC no existe o el valor es nulo, retorna 0.
        /// </returns>
        /// <exception cref="Exception">
        /// Lanzada si ocurre un error al obtener el número de registros.
        /// La excepción incluye el mensaje original del error SQL.
        /// </exception>
        /// <exception cref="SqlException">
        /// Lanzada por SQL Server si hay un error en la conexión o en la ejecución de la consulta.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// PLCsRepository repo = new PLCsRepository();
        /// ushort registros = repo.ObtenerNumeroRegistros(1);
        /// Console.WriteLine($"El PLC tiene {registros} registros disponibles");
        /// // Salida: El PLC tiene 2500 registros disponibles
        /// </code>
        /// </example>
        public ushort ObtenerNumeroRegistros(int idPlc)
        {
            // Variable para almacenar el número de registros encontrado
            int registros = 0;
            
            try
            {
                // Crear la conexión a la base de datos usando bloque using
                using (SqlConnection conn = _conexionDb.ConexionDa())
                // Crear el comando SQL con una consulta SELECT directa (no un procedimiento almacenado)
                using (SqlCommand cmd = new SqlCommand(@"SELECT n_registros FROM Plcs where id = @idPlc", conn))
                {
                    // Especificar que el comando es texto SQL directo (no un procedimiento almacenado)
                    cmd.CommandType = CommandType.Text;
                    
                    // Agregar el parámetro del ID del PLC
                    cmd.Parameters.AddWithValue("@idPlc", idPlc);
                    
                    // Abrir la conexión a la base de datos
                    conn.Open();
                    
                    // Ejecutar la consulta y obtener un único valor escalar (el número de registros)
                    object result = cmd.ExecuteScalar();
                    
                    // Verificar que el resultado no sea nulo ni DBNull (valor nulo de base de datos)
                    if (result != null && result != DBNull.Value)
                    {
                        // Convertir el resultado a entero y almacenarlo
                        registros = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception e)
            {
                // Capturar cualquier excepción y re-lanzarla con contexto adicional
                throw new Exception($"Error al obtener número de registros: {e.Message}");
            }
            
            // Convertir el resultado a ushort (entero sin signo) y retornarlo
            return (ushort)registros;
        }
    }
}
