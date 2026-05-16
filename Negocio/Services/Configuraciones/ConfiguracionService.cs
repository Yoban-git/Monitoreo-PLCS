using Datos.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.Services.Configuraciones
{
    /// <summary>
    /// Servicio de negocio encargado de proporcionar acceso a las configuraciones de la aplicación.
    /// 
    /// Implementa el patrón Service Layer para centralizar la lógica de negocio relacionada
    /// con la obtención y validación de parámetros de configuración. Actúa como intermediario
    /// entre la capa de presentación y la capa de datos (repository), proporcionando métodos
    /// específicos para obtener configuraciones con validación de tipos y valores por defecto.
    /// 
    /// Las configuraciones se recuperan de la base de datos a través de ConfiguracionesRepository
    /// y se validan antes de retornar sus valores.
    /// 
    /// Características principales:
    /// - Validación de tipos de datos de configuraciones
    /// - Manejo de valores por defecto cuando la configuración no existe o es inválida
    /// - Encapsulación de la lógica de obtención de configuraciones específicas
    /// - Conversión de tipos de datos según sea necesario
    /// </summary>
    public class ConfiguracionService
    {
        /// <summary>
        /// Instancia privada del repositorio de configuraciones utilizada para acceder
        /// a los datos de configuración desde la base de datos.
        /// 
        /// Se inicializa en la declaración del campo y se reutiliza en todos los métodos
        /// del servicio para obtener la lista de configuraciones.
        /// </summary>
        private readonly ConfiguracionesRepository _repo = new ConfiguracionesRepository();

        /// <summary>
        /// Obtiene el puerto de conexión configurado para los dispositivos PLC.
        /// 
        /// Este método:
        /// 1. Recupera la lista completa de configuraciones desde la base de datos
        /// 2. Busca la configuración con clave "Puerto_Conexion_PLCs"
        /// 3. Valida que el tipo de valor sea "int"
        /// 4. Convierte el valor a entero si es válido
        /// 5. Retorna el puerto o el valor por defecto (502) si no se encuentra o es inválido
        /// 
        /// El puerto 502 es el puerto estándar para comunicación Modbus TCP.
        /// 
        /// Precondiciones:
        /// - La configuración debe existir en la base de datos
        /// - El campo TipoValor debe estar configurado como "int"
        /// - El valor debe ser un número válido entre 1 y 65535
        /// 
        /// Valor por defecto: 502 (puerto Modbus TCP estándar)
        /// </summary>
        /// <returns>
        /// El puerto de conexión configurado para los PLCs como un entero.
        /// Si la configuración no existe o es inválida, retorna 502 (puerto estándar Modbus).
        /// </returns>
        public int ObtenerPuertoConexion()
        {
            // Obtener la lista completa de configuraciones desde la base de datos
            var config = _repo.ListaConfiguraciones();
            
            // Buscar la configuración con clave "Puerto_Conexion_PLCs"
            var item = config.FirstOrDefault(p => p.Clave == "Puerto_Conexion_PLCs");
            
            // Validar que la configuración exista y que su tipo sea "int"
            if(item != null && item.TipoValor.ToLower() == "int")
            {
                // Convertir el valor a entero y retornarlo
                return Convert.ToInt32(item.Valor);
            }
            
            // Retornar el valor por defecto: 502 (puerto Modbus TCP estándar)
            return 502;
        }

        /// <summary>
        /// Obtiene el número de registros (puntos de lectura) configurado para los dispositivos PLC.
        /// 
        /// Este método:
        /// 1. Recupera la lista completa de configuraciones desde la base de datos
        /// 2. Busca la configuración con clave "Numero_Registros"
        /// 3. Valida que el tipo de valor sea "int"
        /// 4. Intenta convertir el valor a ushort (entero sin signo de 16 bits)
        /// 5. Retorna el número de registros o el valor por defecto (100) si no se encuentra o es inválido
        /// 
        /// El número de registros determina cuántos puntos de lectura se pueden consultar
        /// simultáneamente en un dispositivo PLC.
        /// 
        /// Rango válido: 0 a 65535 (límites de ushort)
        /// Valor por defecto: 100 registros
        /// </summary>
        /// <returns>
        /// El número de registros configurados como un ushort (entero sin signo de 16 bits).
        /// Si la configuración no existe o es inválida, retorna 100.
        /// </returns>
        public ushort ObtenerNumeroRegistros()
        {
            // Obtener la lista completa de configuraciones desde la base de datos
            var config = _repo.ListaConfiguraciones();
            
            // Buscar la configuración con clave "Numero_Registros"
            var item = config.FirstOrDefault(r => r.Clave == "Numero_Registros");
            
            // Validar que la configuración exista y que su tipo sea "int"
            if(item != null && item.TipoValor.ToLower() == "int")
            {
                // Intentar convertir el valor a ushort de forma segura (TryParse)
                // Si la conversión es exitosa, retornar el resultado; si no, retornar 100
                return ushort.TryParse(item.Valor, out ushort resultado) ? resultado : (ushort)100;
            }
            
            // Retornar el valor por defecto: 100 registros
            return 100;
        }

        /// <summary>
        /// Obtiene el tiempo de espera configurado para la conexión a los dispositivos PLC.
        /// 
        /// Este método:
        /// 1. Recupera la lista completa de configuraciones desde la base de datos
        /// 2. Busca la configuración con clave "Tiempo_de_Conexion"
        /// 3. Valida que el tipo de valor sea "int"
        /// 4. Intenta convertir el valor a entero de forma segura
        /// 5. Retorna el tiempo de espera o el valor por defecto (5) si no se encuentra o es inválido
        /// 
        /// El tiempo de espera se utiliza para determinar cuánto tiempo esperar
        /// antes de considerar fallida una conexión a un dispositivo PLC.
        /// 
        /// Valor típico: 5 segundos
        /// Valor por defecto: 5 segundos
        /// </summary>
        /// <returns>
        /// El tiempo de espera para conexión configurado en segundos como un entero.
        /// Si la configuración no existe o es inválida, retorna 5 segundos.
        /// </returns>
        public int ObtenerTiempoEsperaConexion()
        {
            // Obtener la lista completa de configuraciones desde la base de datos
            var config = _repo.ListaConfiguraciones();
            
            // Buscar la configuración con clave "Tiempo_de_Conexion"
            var item = config.FirstOrDefault(t => t.Clave == "Tiempo_de_Conexion");
            
            // Validar que la configuración exista y que su tipo sea "int"
            if(item != null && item.TipoValor.ToLower() == "int")
            {
                // Intentar convertir el valor a entero de forma segura (TryParse)
                // Si la conversión es exitosa, retornar el resultado; si no, retornar 5
                return int.TryParse(item.Valor, out int resultado) ? resultado : 5;
            }
            
            // Retornar el valor por defecto: 5 segundos
            return 5;
        }

        /// <summary>
        /// Obtiene el tiempo configurado para la lectura y guardado de datos desde los PLCs.
        /// 
        /// Este método:
        /// 1. Recupera la lista completa de configuraciones desde la base de datos
        /// 2. Busca la configuración con clave "Tiempo_de_Espera_y_Guardado"
        /// 3. Valida que el tipo de valor sea "int"
        /// 4. Intenta convertir el valor a entero de forma segura
        /// 5. Retorna el tiempo configurado o el valor por defecto (10) si no se encuentra o es inválido
        /// 
        /// Este parámetro determina el intervalo de tiempo entre:
        /// - Las lecturas consecutivas de datos de los PLCs
        /// - El almacenamiento de los datos leídos en la base de datos
        /// 
        /// Un intervalo más corto resulta en lecturas más frecuentes pero mayor carga del sistema.
        /// Un intervalo más largo reduce la carga pero puede perder cambios rápidos en los datos.
        /// 
        /// Valor típico: 10 segundos
        /// Valor por defecto: 10 segundos
        /// </summary>
        /// <returns>
        /// El tiempo de espera entre lecturas y guardado de datos en segundos como un entero.
        /// Si la configuración no existe o es inválida, retorna 10 segundos.
        /// </returns>
        public int ObtenerTiempoLecturaGuardadoDatos()
        {
            // Obtener la lista completa de configuraciones desde la base de datos
            var config = _repo.ListaConfiguraciones();
            
            // Buscar la configuración con clave "Tiempo_de_Espera_y_Guardado"
            var item = config.FirstOrDefault(lg => lg.Clave == "Tiempo_de_Espera_y_Guardado");
            
            // Validar que la configuración exista y que su tipo sea "int"
            if(item != null && item.TipoValor.ToLower() == "int")
            {
                // Intentar convertir el valor a entero de forma segura (TryParse)
                // Si la conversión es exitosa, retornar el resultado; si no, retornar 10
                return int.TryParse(item.Valor, out int resultado) ? resultado : 10;
            }

            // Retornar el valor por defecto: 10 segundos
            return 10;
        }
    }
}
