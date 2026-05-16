
using Datos.ConexionDB;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos.Repositories
{
    /// <summary>
    /// Repositorio encargado de gestionar el almacenamiento de lecturas de PLCs en la base de datos.
    /// 
    /// Implementa el patrón Repository para centralizar la lógica de acceso a datos relacionada
    /// con las lecturas de valores de dispositivos PLC (Controladores Lógicos Programables).
    /// 
    /// Utiliza Table-Valued Parameters (TVP) para guardar múltiples lecturas en lote de forma eficiente,
    /// evitando múltiples viajes a la base de datos y mejorando el rendimiento.
    /// </summary>
    public class LecturaPLCRepository
    {
        /// <summary>
        /// Instancia privada de ConexionDatos utilizada para obtener conexiones a la base de datos.
        /// Se inicializa una única vez y se reutiliza en todos los métodos del repositorio.
        /// </summary>
        private readonly ConexionDatos _conexionDb = new ConexionDatos();

        /// <summary>
        /// Guarda un lote de lecturas de PLCs en la base de datos de forma eficiente.
        /// 
        /// Este método:
        /// 1. Valida que la lista de lecturas no sea nula ni vacía
        /// 2. Crea un DataTable que representa el Table-Valued Parameter (TVP)
        /// 3. Agrega las columnas necesarias: PlcId, DireccionRegistro, ValorEntero
        /// 4. Popula el DataTable con los datos de todas las lecturas
        /// 5. Ejecuta el procedimiento almacenado "sp_GuardarLecturas" pasando el DataTable como parámetro estructurado
        /// 6. Maneja cualquier excepción y la re-lanza con más contexto
        /// 
        /// Ventajas de usar Table-Valued Parameters:
        /// - Permite insertar múltiples registros en una sola llamada a la base de datos
        /// - Mejor rendimiento que ejecutar múltiples comandos INSERT individuales
        /// - Reduce la latencia de red
        /// - Es más eficiente en memoria
        /// 
        /// Precondiciones:
        /// - El procedimiento almacenado "sp_GuardarLecturas" debe existir en la base de datos
        /// - El tipo estructurado "dbo.TipoLecturasPLC" debe estar definido en SQL Server
        /// - La lista de lecturas no debe ser nula (aunque puede estar vacía, en cuyo caso se retorna sin hacer nada)
        /// - Las propiedades PlcId, DireccionRegistro y ValorEntero de cada lectura deben contener valores válidos
        /// </summary>
        /// <param name="lecturas">
        /// Lista de objetos LecturaPLC que contienen los datos a guardar.
        /// Cada lectura incluye:
        /// - PlcId: Identificador del dispositivo PLC
        /// - DireccionRegistro: Dirección del registro en el PLC
        /// - ValorEntero: Valor numérico leído del dispositivo PLC
        /// </param>
        /// <exception cref="Exception">
        /// Lanzada si ocurre un error al guardar las lecturas.
        /// La excepción incluye el mensaje original del error SQL dentro del contexto "Error al guardar lecturas en lote: "
        /// </exception>
        /// <exception cref="SqlException">
        /// Lanzada por SQL Server si el procedimiento almacenado o la estructura de datos no existen
        /// o si hay un error durante la ejecución del procedimiento.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// var repo = new LecturaPLCRepository();
        /// var lecturas = new List&lt;LecturaPLC&gt;
        /// {
        ///     new LecturaPLC { PlcId = 1, DireccionRegistro = 100, ValorEntero = 2500 },
        ///     new LecturaPLC { PlcId = 1, DireccionRegistro = 101, ValorEntero = 3000 },
        ///     new LecturaPLC { PlcId = 2, DireccionRegistro = 50, ValorEntero = 1500 }
        /// };
        /// repo.GuardarLecturas(lecturas);
        /// </code>
        /// </example>
        public void GuardarLecturas(List<LecturaPLC> lecturas)
        {
            // Validar que la lista no sea nula ni vacía. Si lo es, salir sin hacer nada
            if (lecturas == null || lecturas.Count == 0) return;

            try
            {
                // Crear un DataTable que representa la estructura del Table-Valued Parameter (TVP)
                // Este TVP se envía al procedimiento almacenado como parámetro estructurado
                var tabla = new DataTable();
                
                // Agregar las columnas al DataTable con sus tipos de datos correspondientes
                tabla.Columns.Add("PlcId", typeof(int));                    // ID del dispositivo PLC
                tabla.Columns.Add("DireccionRegistro", typeof(int));        // Dirección del registro en el PLC
                tabla.Columns.Add("ValorEntero", typeof(int));              // Valor leído del registro

                // Iterar sobre cada lectura y agregar una fila al DataTable
                foreach (var lectura in lecturas)
                    tabla.Rows.Add(lectura.PlcId, lectura.DireccionRegistro, lectura.ValorEntero);

                // Usar bloque using para asegurar el cierre de la conexión
                using (SqlConnection conn = _conexionDb.ConexionDa())
                // Usar bloque using para asegurar la liberación del comando
                using (SqlCommand cmd = new SqlCommand("sp_GuardarLecturas", conn))
                {
                    // Especificar que el comando es un procedimiento almacenado
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregar el parámetro del DataTable al comando
                    var param = cmd.Parameters.AddWithValue("@Lecturas", tabla);
                    
                    // Especificar que el tipo SQL del parámetro es Structured (para TVP)
                    param.SqlDbType = SqlDbType.Structured;
                    
                    // Especificar el nombre exacto del tipo estructurado definido en la base de datos
                    // Debe coincidir exactamente con el nombre del TVP creado en SQL Server
                    param.TypeName = "dbo.TipoLecturasPLC";

                    // Abrir la conexión a la base de datos
                    conn.Open();
                    
                    // Ejecutar el procedimiento almacenado sin esperar resultados (operación de inserción)
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                // Capturar cualquier excepción y re-lanzarla con contexto adicional
                throw new Exception($"Error al guardar lecturas en lote: {e.Message}");
            }
        }
    }
}
