using Datos.Repositories;
using Entidades;
using System.Collections.Generic;

namespace Negocio.Services.PLC
{
    /// <summary>
    /// Servicio de negocio encargado de gestionar la lógica relacionada con los dispositivos PLC.
    /// 
    /// Implementa el patrón Service Layer para centralizar la lógica de negocio relacionada
    /// con los dispositivos PLC (Controladores Lógicos Programables). Actúa como intermediario
    /// entre la capa de presentación y la capa de datos (repositorios), proporcionando métodos
    /// para obtener información de PLCs, actualizar estados y guardar lecturas de datos.
    /// 
    /// Utiliza dos repositorios:
    /// - PLCsRepository: Para operaciones de listado y actualización de PLCs
    /// - LecturaPLCRepository: Para almacenar datos leídos de los PLCs
    /// 
    /// Características principales:
    /// - Encapsulación de la lógica de acceso a datos
    /// - Manejo de valores nulos con listas por defecto
    /// - Delegación de operaciones complejas a los repositorios
    /// </summary>
    public class PLCsService
    {
        /// <summary>
        /// Instancia privada del repositorio de PLCs utilizada para obtener y actualizar
        /// información de los dispositivos PLC desde la base de datos.
        /// 
        /// Se inicializa en la declaración del campo y se reutiliza en todos los métodos
        /// del servicio para operaciones relacionadas con PLCs.
        /// </summary>
        private readonly PLCsRepository _plc = new PLCsRepository();

        /// <summary>
        /// Instancia privada del repositorio de lecturas de PLCs utilizada para guardar
        /// los datos leídos de los dispositivos PLC en la base de datos.
        /// 
        /// Se inicializa en la declaración del campo y se reutiliza para operaciones
        /// de almacenamiento de lecturas en lote.
        /// </summary>
        private readonly LecturaPLCRepository _lectura = new LecturaPLCRepository();

        /// <summary>
        /// Obtiene la lista completa de dispositivos PLC configurados en la aplicación.
        /// 
        /// Este método:
        /// 1. Llama al repositorio para obtener la lista de PLCs desde la base de datos
        /// 2. Valida que el resultado no sea nulo
        /// 3. Retorna la lista de PLCs o una lista vacía si no hay resultados
        /// 
        /// El manejo de valores nulos garantiza que nunca se retorna null,
        /// facilitando el trabajo con la lista en la capa de presentación sin necesidad
        /// de verificaciones de nulidad.
        /// 
        /// Cada PLC contiene:
        /// - Id: Identificador único del dispositivo
        /// - DireccionIP: Dirección IP del dispositivo PLC
        /// - Estado: Estado actual del dispositivo (Activo, Inactivo, Error)
        /// </summary>
        /// <returns>
        /// Una lista de objetos PLCs con todos los dispositivos configurados.
        /// Si no hay PLCs o el repositorio retorna null, retorna una lista vacía.
        /// </returns>
        /// <exception cref="System.Data.SqlClient.SqlException">
        /// Lanzada por el repositorio si ocurre un error al acceder a la base de datos.
        /// </exception>
        public List<PLCs> ObtenerPLC()
        {
            // Obtener la lista de PLCs desde el repositorio
            var lista = _plc.ListaPLCs();

            // Retornar la lista o una lista vacía si el resultado es nulo
            // Esto evita excepciones de referencia nula en el código que consume este método
            return lista ?? new List<PLCs>();
        }

        /// <summary>
        /// Actualiza el estado de un dispositivo PLC específico.
        /// 
        /// Este método:
        /// 1. Recibe el identificador del PLC y el nuevo estado
        /// 2. Delega la operación de actualización al repositorio
        /// 3. El repositorio ejecuta el procedimiento almacenado correspondiente
        /// 
        /// Estados válidos típicos:
        /// - "Activo": El dispositivo está funcionando correctamente
        /// - "Inactivo": El dispositivo no está disponible o desconectado
        /// - "Error": Se ha detectado un error en el dispositivo
        /// 
        /// Este método se utiliza típicamente cuando:
        /// - Se establece conexión exitosa con un PLC
        /// - Se pierde la conexión con un PLC
        /// - Se detecta un error en el funcionamiento del dispositivo
        /// </summary>
        /// <param name="idPlc">
        /// Identificador único del dispositivo PLC cuyo estado se va a actualizar.
        /// </param>
        /// <param name="estado">
        /// Nuevo estado que se asignará al PLC. Debe ser uno de los estados
        /// válidos configurados en la base de datos (Activo, Inactivo, Error, etc.)
        /// </param>
        /// <exception cref="System.Exception">
        /// Lanzada por el repositorio si ocurre un error durante la actualización.
        /// </exception>
        /// <exception cref="System.Data.SqlClient.SqlException">
        /// Lanzada por el repositorio si ocurre un error al acceder a la base de datos.
        /// </exception>
        public void ActualizarEstado(int idPlc, string estado)
        {
            // Delegar la actualización al repositorio que ejecutará el procedimiento almacenado
            _plc.ActualizarEstado(idPlc, estado);
        }

        /// <summary>
        /// Guarda un lote de lecturas de datos de los dispositivos PLC en la base de datos.
        /// 
        /// Este método:
        /// 1. Recibe una lista de lecturas de PLCs
        /// 2. Delega el guardado al repositorio de lecturas
        /// 3. El repositorio utiliza Table-Valued Parameters (TVP) para insertar múltiples registros eficientemente
        /// 
        /// Este método se utiliza típicamente en el proceso de monitoreo de PLCs:
        /// 1. El PLCConexionService lee datos de los dispositivos PLC en intervalos regulares
        /// 2. Las lecturas se agregan a una lista
        /// 3. Cuando se alcanza un intervalo de guardado, se llama a este método con todas las lecturas
        /// 4. Las lecturas se almacenan en la base de datos para análisis y auditoría
        /// 
        /// Cada lectura contiene:
        /// - PlcId: Identificador del dispositivo PLC
        /// - DireccionRegistro: Dirección del registro leído en el dispositivo
        /// - ValorEntero: Valor numérico leído del registro
        /// 
        /// Ventajas del guardado en lote:
        /// - Mejor rendimiento comparado con múltiples inserciones individuales
        /// - Reduce la latencia de red
        /// - Utiliza menos recursos de base de datos
        /// - Garantiza consistencia de datos
        /// </summary>
        /// <param name="lecturas">
        /// Lista de objetos LecturaPLC que contienen los datos leídos de los dispositivos.
        /// Cada lectura debe contener:
        /// - PlcId: ID válido del dispositivo PLC
        /// - DireccionRegistro: Dirección del registro leído
        /// - ValorEntero: Valor numérico del registro
        /// 
        /// La lista puede estar vacía, en cuyo caso no se realizará ninguna operación.
        /// </param>
        /// <exception cref="System.Exception">
        /// Lanzada por el repositorio si ocurre un error durante el guardado de lecturas.
        /// </exception>
        /// <exception cref="System.Data.SqlClient.SqlException">
        /// Lanzada por el repositorio si ocurre un error al acceder a la base de datos
        /// o si el tipo estructurado TVP no existe en la base de datos.
        /// </exception>
        public void GuardarLecturasPLC(List<LecturaPLC> lecturas)
        {
            // Delegar el guardado de lecturas al repositorio que utilizará TVP para eficiencia
            _lectura.GuardarLecturas(lecturas);
        }
    }
}
