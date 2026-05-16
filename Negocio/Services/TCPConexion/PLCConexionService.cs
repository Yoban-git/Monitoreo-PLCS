using Datos.Repositories;
using Entidades;
using Modbus.Device;
using Negocio.Services.Configuraciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Negocio.Services.TCPConexion
{
    /// <summary>
    /// Servicio encargado de gestionar la conexión TCP y lectura de datos desde un dispositivo PLC mediante protocolo Modbus.
    /// 
    /// Este servicio implementa un sistema de conexión automática con reintentos, lectura periódica de datos
    /// y almacenamiento en lote de las lecturas leídas del dispositivo PLC.
    /// 
    /// Funcionamiento general:
    /// 1. Mantiene una conexión TCP permanente con el dispositivo PLC
    /// 2. Si la conexión se pierde, intenta reconectar automáticamente
    /// 3. En intervalos regulares, lee registros del dispositivo
    /// 4. Almacena todas las lecturas leídas en la base de datos
    /// 5. Notifica cambios de estado y errores mediante eventos
    /// 
    /// Utiliza dos hilos (threads) independientes:
    /// - Hilo de Conexión: Mantiene y recupera la conexión TCP
    /// - Hilo de Lectura: Lee datos del PLC en intervalos regulares
    /// 
    /// Características de seguridad:
    /// - Uso de volatile para garantizar visibilidad de cambios entre hilos
    /// - Manejo de excepciones de socket para desconexiones inesperadas
    /// - Timeouts configurables para evitar bloqueos indefinidos
    /// - Cierre limpio de recursos mediante Finally
    /// </summary>
    public class PLCConexionService
    {
        /// <summary>
        /// Repositorio para guardar las lecturas de datos del PLC en la base de datos.
        /// Utiliza Table-Valued Parameters para inserciones en lote eficientes.
        /// </summary>
        private readonly LecturaPLCRepository _lecturaDatos = new LecturaPLCRepository();

        /// <summary>
        /// Repositorio para actualizar el estado del PLC en la base de datos
        /// y obtener configuraciones específicas del dispositivo.
        /// </summary>
        private readonly PLCsRepository _plcRepo = new PLCsRepository();

        /// <summary>
        /// Servicio de configuración que proporciona parámetros como:
        /// - Puerto de conexión del PLC
        /// - Tiempo de espera de conexión
        /// - Intervalo de lectura y guardado de datos
        /// </summary>
        private readonly ConfiguracionService _config = new ConfiguracionService();

        /// <summary>
        /// Cliente TCP que mantiene la conexión con el dispositivo PLC.
        /// Se crea cuando se establece conexión y se cierra cuando se desconecta.
        /// </summary>
        private TcpClient _client;

        /// <summary>
        /// Hilo que gestiona la conexión TCP con el PLC.
        /// Intenta conectar continuamente si no hay conexión activa.
        /// Se ejecuta en segundo plano (IsBackground = true).
        /// </summary>
        private Thread _hilo;

        /// <summary>
        /// Bandera que indica si el servicio está leyendo datos activamente del PLC.
        /// Usada para controlar el ciclo del hilo de lectura.
        /// Marcada como volatile para garantizar visibilidad entre hilos.
        /// </summary>
        private volatile bool _activo = false;

        /// <summary>
        /// Bandera que indica si se ha solicitado cancelación del servicio.
        /// Cuando es true, el hilo de conexión se detiene limpiamente.
        /// Marcada como volatile para garantizar visibilidad entre hilos.
        /// </summary>
        private volatile bool _cancelado = false;

        /// <summary>
        /// Objeto con información del dispositivo PLC:
        /// - Id: Identificador único
        /// - DireccionIP: Dirección IP del dispositivo
        /// - Estado: Estado actual de la conexión
        /// </summary>
        private readonly PLCs _plc;

        /// <summary>
        /// Propiedad que indica si existe una conexión TCP activa con el PLC.
        /// true: hay conexión establecida y se está leyendo data
        /// false: no hay conexión o se está intentando conectar
        /// </summary>
        public bool EstaConectado { get; private set; } = false;

        /// <summary>
        /// Evento que se dispara cuando hay nuevas lecturas disponibles.
        /// Recibe una lista de mensajes de texto describiéndolas lecturas (ej: "Address 400001: Valor 2500").
        /// Se dispara después de cada ciclo de lectura completado.
        /// </summary>
        public Action<List<string>> OnMensajes;

        /// <summary>
        /// Evento que se dispara cuando ocurre un error de conexión o comunicación.
        /// Recibe un mensaje de texto describiendo el error.
        /// Ejemplos: "Timeout al conectar", "Error de conexión", "Conexión perdida"
        /// </summary>
        public Action<string> OnError;

        /// <summary>
        /// Evento que se dispara cuando se establece exitosamente la conexión con el PLC.
        /// Indica que ya se puede comenzar a leer datos.
        /// </summary>
        public Action OnConectado;

        /// <summary>
        /// Evento que se dispara cuando se pierde la conexión con el PLC.
        /// El servicio intentará reconectar automáticamente.
        /// </summary>
        public Action OnDesconectado;

        /// <summary>
        /// Constructor que inicializa el servicio con la información del dispositivo PLC.
        /// 
        /// Almacena la referencia al PLC para usar sus datos (IP, ID) durante
        /// toda la conexión y lectura de datos.
        /// 
        /// No realiza ninguna conexión en este punto.
        /// Se debe llamar a Conectar() para iniciar la conexión.
        /// </summary>
        /// <param name="plc">Objeto PLCs con información del dispositivo a conectar.</param>
        public PLCConexionService(PLCs plc)
        {
            _plc = plc;
        }

        /// <summary>
        /// Asigna los eventos que serán disparados durante la operación del servicio.
        /// 
        /// Permite configurar los callbacks para notificaciones de:
        /// - Nuevas lecturas disponibles
        /// - Errores de conexión
        /// - Conexión establecida
        /// - Desconexión
        /// 
        /// Este método es alternativo al acceso directo a las propiedades de eventos.
        /// </summary>
        /// <param name="onMensajes">Delegado que recibe lista de mensajes de lecturas.</param>
        /// <param name="onError">Delegado que recibe mensajes de error.</param>
        /// <param name="onConectado">Delegado sin parámetros llamado cuando hay conexión.</param>
        /// <param name="onDesconectado">Delegado sin parámetros llamado cuando se pierde conexión.</param>
        public void AsignarEventos(Action<List<string>> onMensajes, Action<string> onError, Action onConectado, Action onDesconectado)
        {
            OnMensajes = onMensajes;
            OnError = onError;
            OnConectado = onConectado;
            OnDesconectado = onDesconectado;
        }

        /// <summary>
        /// Inicia el proceso de conexión con el dispositivo PLC.
        /// 
        /// Funcionamiento:
        /// 1. Lee parámetros de configuración (puerto, timeout, IP)
        /// 2. Crea un nuevo hilo que gestiona la conexión
        /// 3. Este hilo ejecuta continuamente mientras _cancelado sea false
        /// 4. Intenta conectar si no hay conexión activa
        /// 5. Si la conexión es exitosa, inicia el hilo de lectura
        /// 6. Si falla, reintenra cada X segundos (configurado)
        /// 7. Dispara eventos según el resultado
        /// 
        /// El hilo se ejecuta en segundo plano, permitiendo que el programa continúe.
        /// </summary>
        public void Conectar()
        {
            // Obtener parámetros de configuración de la base de datos
            int tiempoEsperaConexion = _config.ObtenerTiempoEsperaConexion();
            int puertoConexion = _config.ObtenerPuertoConexion();
            string direcionip = _plc.DireccionIP;

            // Crear y configurar el hilo de conexión
            _hilo = new Thread(() =>
            {
                // Bucle que se ejecuta mientras no se haya solicitado cancelación
                while (!_cancelado)
                {
                    // Si no hay conexión activa, intentar conectar
                    if (!EstaConectado)
                    {
                        try
                        {
                            // Cerrar cliente anterior si existe
                            _client?.Close();
                            _client = new TcpClient();

                            // Intentar conectar con timeout
                            var result = _client.BeginConnect(direcionip, puertoConexion, null, null);
                            bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(tiempoEsperaConexion));

                            if (!success)
                            {
                                // Timeout: no hubo respuesta del dispositivo
                                EstaConectado = false;
                                Conexion_OnDesconectado();
                                OnDesconectado?.Invoke();
                                OnError?.Invoke($"[{direcionip}] Timeout al conectar.");
                            }
                            else
                            {
                                // Conexión exitosa
                                _client.EndConnect(result);
                                _client.ReceiveTimeout = tiempoEsperaConexion * 1000;
                                _activo = true;
                                EstaConectado = true;

                                // Notificar conexión establecida
                                Conexion_OnConectado();
                                OnConectado?.Invoke();

                                // Crear e iniciar hilo de lectura
                                var hiloLectura = new Thread(IniciarLectura)
                                {
                                    IsBackground = true,
                                    Name = $"Lectura-PLC-{direcionip}"
                                };
                                hiloLectura.Start();
                            }
                        }
                        catch (SocketException)
                        {
                            // Error de socket durante la conexión
                            EstaConectado = false;
                            Conexion_OnDesconectado();
                            OnDesconectado?.Invoke();
                            OnError?.Invoke($"[{direcionip}] Error de conexión.");
                        }
                    }

                    // Esperar antes de reintentar conexión
                    Thread.Sleep(tiempoEsperaConexion * 1000);
                }
            })
            {
                IsBackground = true,
                Name = $"Conexion-PLC-{direcionip}"
            };

            // Iniciar el hilo de conexión
            _hilo.Start();
        }

        /// <summary>
        /// Lee datos periódicamente del dispositivo PLC usando protocolo Modbus TCP.
        /// 
        /// Funcionamiento:
        /// 1. Obtiene configuración de lectura (intervalo, número de registros)
        /// 2. Crea un cliente Modbus sobre la conexión TCP
        /// 3. Lee registros del dispositivo en intervalos regulares
        /// 4. Acumula todas las lecturas de un ciclo
        /// 5. Convierte cada lectura a mensaje de texto
        /// 6. Notifica todas las lecturas mediante evento
        /// 7. Guarda todas las lecturas en la base de datos en un solo llamado
        /// 8. Espera el intervalo configurado antes de la siguiente lectura
        /// 9. Si hay error, detiene la lectura y notifica desconexión
        /// 
        /// Se ejecuta en un hilo separado iniciado por Conectar().
        /// Continúa leyendo mientras _activo sea true.
        /// </summary>
        private void IniciarLectura()
        {
            // Obtener parámetros de configuración
            int tiempoLectura = _config.ObtenerTiempoLecturaGuardadoDatos();
            ushort numeroRegistros = _plcRepo.ObtenerNumeroRegistros(_plc.Id);
            
            // Valor por defecto si no hay registros configurados
            if (numeroRegistros == 0)
                numeroRegistros = 5;

            try
            {
                // Crear cliente Modbus TCP sobre la conexión existente
                var master = ModbusIpMaster.CreateIp(_client);
                ushort startAddress = 0;
                ushort numRegisters = numeroRegistros;

                // Bucle de lectura que continúa mientras el servicio esté activo
                while (_activo)
                {
                    try
                    {
                        // Leer los registros del dispositivo PLC
                        ushort[] registers = master.ReadHoldingRegisters(1, startAddress, numRegisters);

                        // Crear lista para acumular mensajes y lecturas del ciclo actual
                        var mensajesCiclo = new List<string>();
                        var lecturasCiclo = new List<LecturaPLC>();

                        // Procesar cada registro leído
                        for (int i = 0; i < registers.Length; i++)
                        {
                            // Calcular dirección Modbus (400001 es la base de registros holding)
                            int modbusAddress = 400001 + startAddress + i;

                            // Crear mensaje descriptivo de la lectura
                            mensajesCiclo.Add($"[{_plc.DireccionIP}] Address {modbusAddress}: Valor {registers[i]}");

                            // Crear objeto de lectura para guardar en base de datos
                            lecturasCiclo.Add(new LecturaPLC
                            {
                                PlcId = _plc.Id,
                                DireccionRegistro = modbusAddress,
                                ValorEntero = registers[i],
                                CreadoEn = DateTime.Now
                            });
                        }

                        // Notificar todas las lecturas del ciclo de una sola vez
                        OnMensajes?.Invoke(mensajesCiclo);

                        // Guardar todas las lecturas del ciclo en la base de datos en lote
                        _lecturaDatos.GuardarLecturas(lecturasCiclo);
                    }
                    catch (SocketException)
                    {
                        // Excepción de socket: la conexión se perdió
                        _activo = false;
                        EstaConectado = false;
                        Conexion_OnDesconectado();
                        OnDesconectado?.Invoke();
                        OnError?.Invoke($"[{_plc.DireccionIP}] Conexión perdida.");
                        break;
                    }

                    // Esperar el intervalo configurado antes de la siguiente lectura
                    Thread.Sleep(tiempoLectura * 1000);
                }
            }
            catch (Exception ex)
            {
                // Excepción no esperada
                _activo = false;
                EstaConectado = false;
                Conexion_OnDesconectado();
                OnDesconectado?.Invoke();
                OnError?.Invoke($"[{_plc.DireccionIP}] Error inesperado: {ex.Message}");
            }
            finally
            {
                // Asegurar que se cierra la conexión
                _client?.Close();
            }
        }

        /// <summary>
        /// Se ejecuta cuando se establece exitosamente la conexión con el PLC.
        /// 
        /// Realiza:
        /// 1. Actualiza el estado del PLC en la base de datos a "Conectado"
        /// 2. Actualiza el estado en el objeto PLC en memoria
        /// 3. Notifica mediante evento con mensaje de conexión
        /// </summary>
        private void Conexion_OnConectado()
        {
            // Actualizar estado en la base de datos
            _plcRepo.ActualizarEstado(_plc.Id, "Conectado");
            // Actualizar estado en memoria
            _plc.Estado = "Conectado";
            // Notificar con mensaje
            OnMensajes?.Invoke(new List<string> { $"[{_plc.DireccionIP}] Conectado" });
        }

        /// <summary>
        /// Se ejecuta cuando se pierde la conexión con el PLC.
        /// 
        /// Realiza:
        /// 1. Actualiza el estado del PLC en la base de datos a "Sin conexión"
        /// 2. Actualiza el estado en el objeto PLC en memoria
        /// 3. Notifica mediante evento con mensaje de desconexión
        /// 
        /// El servicio intentará reconectar automáticamente.
        /// </summary>
        private void Conexion_OnDesconectado()
        {
            // Actualizar estado en la base de datos
            _plcRepo.ActualizarEstado(_plc.Id, "Sin conexión");
            // Actualizar estado en memoria
            _plc.Estado = "Sin conexión";
            // Notificar con mensaje
            OnMensajes?.Invoke(new List<string> { $"[{_plc.DireccionIP}] Sin conexión" });
        }

        /// <summary>
        /// Detiene la conexión y la lectura de datos del PLC.
        /// 
        /// Funcionamiento:
        /// 1. Establece bandera de cancelación para detener el hilo de conexión
        /// 2. Detiene la lectura activa
        /// 3. Marca como desconectado
        /// 4. Cierra la conexión TCP
        /// 5. Espera a que el hilo de conexión termine (máximo 3 segundos)
        /// 
        /// Este método debe llamarse antes de finalizar la aplicación para
        /// liberar recursos de forma limpia.
        /// </summary>
        public void Desconectar()
        {
            // Establecer bandera de cancelación
            _cancelado = true;
            // Detener lectura activa
            _activo = false;
            // Marcar como desconectado
            EstaConectado = false;
            // Cerrar conexión TCP
            _client?.Close();

            // Esperar a que el hilo se detenga (máximo 3 segundos)
            if (_hilo != null && _hilo.IsAlive)
                _hilo.Join(TimeSpan.FromSeconds(3));
        }
    }
}
