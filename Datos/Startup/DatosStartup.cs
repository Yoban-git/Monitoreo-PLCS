using Entidades;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Startup
{
    /// <summary>
    /// Clase responsable de gestionar el registro de Windows para la inicialización automática de la aplicación.
    /// 
    /// Proporciona métodos para:
    /// - Agregar la aplicación al registro de Windows para que se inicie automáticamente con el sistema
    /// - Eliminar la aplicación del registro de inicio automático
    /// - Verificar si la aplicación está registrada para inicio automático
    /// 
    /// La clase accede a la rama del registro "SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
    /// que contiene aplicaciones que se ejecutan automáticamente al iniciar sesión en Windows.
    /// 
    /// NOTA: Esta funcionalidad requiere permisos de administrador en Windows para modificar el registro.
    /// </summary>
    public class DatosStartup
    {
        /// <summary>
        /// Constante que define la ruta del registro de Windows donde se almacenan las aplicaciones
        /// que deben ejecutarse automáticamente al iniciar la sesión del usuario.
        /// 
        /// Esta es la rama estándar de Windows (HKEY_CURRENT_USER) que contiene
        /// programas configurados para iniciarse automáticamente.
        /// </summary>
        private const string RUTA_REGISTRO =
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        /// <summary>
        /// Guarda una entrada en el registro de Windows para que la aplicación se inicie automáticamente
        /// cuando el usuario inicie sesión en la máquina.
        /// 
        /// Este método:
        /// 1. Abre la clave del registro en modo lectura-escritura (writable=true)
        /// 2. Establece el valor que contiene el nombre de la aplicación como clave y su ruta ejecutable como valor
        /// 3. Cierra la clave del registro
        /// 4. Retorna true si la operación fue exitosa, false si ocurre un error
        /// 
        /// La entrada creada en el registro será:
        /// HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run\[NombreApp] = [RutaEjecutable]
        /// 
        /// Por ejemplo:
        /// HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run\Globo = C:\Aplicaciones\Globo.exe
        /// 
        /// Precondiciones:
        /// - La aplicación debe tener permisos para escribir en el registro de Windows
        /// - La ruta ejecutable debe ser válida y existir en el disco
        /// </summary>
        /// <param name="entidad">
        /// Objeto EntidadStartup que contiene:
        /// - NombreApp: Nombre con el que aparecerá en el registro (clave)
        /// - RutaEjecutable: Ruta completa del archivo ejecutable (valor)
        /// </param>
        /// <returns>
        /// true si la entrada se guardó exitosamente en el registro;
        /// false si ocurre una excepción durante la operación (sin permisos, error de registro, etc.)
        /// </returns>
        /// <exception cref="UnauthorizedAccessException">
        /// Se captura internamente si no hay permisos para escribir en el registro.
        /// En este caso, el método retorna false.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// DatosStartup startup = new DatosStartup();
        /// var entidad = new EntidadStartup 
        /// { 
        ///     NombreApp = "Globo",
        ///     RutaEjecutable = "C:\\Aplicaciones\\Globo\\Globo.exe"
        /// };
        /// if (startup.Guardar(entidad))
        /// {
        ///     Console.WriteLine("Aplicación registrada para iniciar automáticamente");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("Error al registrar la aplicación");
        /// }
        /// </code>
        /// </example>
        public bool Guardar(EntidadStartup entidad)
        {
            try
            {
                // Abrir la clave del registro en modo lectura-escritura (true permite modificar)
                RegistryKey key = Registry.CurrentUser
                    .OpenSubKey(RUTA_REGISTRO, true);

                // Establecer el valor en el registro: nombre de la app como clave, ruta ejecutable como valor
                key.SetValue(entidad.NombreApp, entidad.RutaEjecutable);
                
                // Cerrar la clave del registro para liberar recursos
                key.Close();
                
                // Retornar true indicando éxito
                return true;
            }
            catch 
            { 
                // Si ocurre cualquier excepción (permisos, I/O, etc.), retornar false
                return false; 
            }
        }

        /// <summary>
        /// Elimina una entrada del registro de Windows que estaba configurada para iniciar automáticamente la aplicación.
        /// 
        /// Este método:
        /// 1. Abre la clave del registro en modo lectura-escritura
        /// 2. Busca y elimina la entrada con el nombre de aplicación especificado
        /// 3. Cierra la clave del registro
        /// 4. Retorna true si la operación fue exitosa, false si ocurre un error
        /// 
        /// Después de ejecutar este método, la aplicación ya no se iniciará automáticamente
        /// cuando el usuario inicie sesión en Windows.
        /// 
        /// Precondiciones:
        /// - La aplicación debe tener permisos para escribir en el registro de Windows
        /// - La entrada especificada debe existir en el registro (aunque el método es seguro si no existe)
        /// </summary>
        /// <param name="nombreApp">
        /// Nombre de la aplicación (clave) en el registro que se desea eliminar.
        /// Debe coincidir exactamente con el nombre usado al guardar la entrada.
        /// </param>
        /// <returns>
        /// true si la entrada se eliminó exitosamente o si no existía;
        /// false si ocurre una excepción durante la operación (sin permisos, error de registro, etc.)
        /// </returns>
        /// <exception cref="UnauthorizedAccessException">
        /// Se captura internamente si no hay permisos para escribir en el registro.
        /// En este caso, el método retorna false.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// DatosStartup startup = new DatosStartup();
        /// if (startup.Eliminar("Globo"))
        /// {
        ///     Console.WriteLine("Aplicación deregistrada del inicio automático");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("Error al deregistrar la aplicación");
        /// }
        /// </code>
        /// </example>
        public bool Eliminar(string nombreApp)
        {
            try
            {
                // Abrir la clave del registro en modo lectura-escritura (true permite modificar)
                RegistryKey key = Registry.CurrentUser
                    .OpenSubKey(RUTA_REGISTRO, true);

                // Eliminar el valor (entrada) especificado del registro
                // El segundo parámetro (false) indica que no lanzar excepción si la clave no existe
                key.DeleteValue(nombreApp, false);
                
                // Cerrar la clave del registro para liberar recursos
                key.Close();
                
                // Retornar true indicando éxito
                return true;
            }
            catch 
            { 
                // Si ocurre cualquier excepción (permisos, I/O, etc.), retornar false
                return false; 
            }
        }

        /// <summary>
        /// Verifica si una aplicación específica está registrada en Windows para iniciarse automáticamente.
        /// 
        /// Este método:
        /// 1. Abre la clave del registro en modo lectura (sin permitir escritura)
        /// 2. Busca si existe una entrada con el nombre de aplicación especificado
        /// 3. Cierra la clave del registro
        /// 4. Retorna true si la entrada existe, false si no existe o ocurre un error
        /// 
        /// Este método es útil para verificar el estado actual de la configuración de inicio automático
        /// antes de realizar acciones como guardar o eliminar.
        /// 
        /// Precondiciones:
        /// - La aplicación debe tener permisos de lectura en el registro de Windows (permisos estándar de usuario)
        /// </summary>
        /// <param name="nombreApp">
        /// Nombre de la aplicación (clave) a verificar en el registro.
        /// Debe coincidir exactamente con el nombre almacenado.
        /// </param>
        /// <returns>
        /// true si la aplicación está registrada para iniciarse automáticamente;
        /// false si no existe la entrada o si ocurre una excepción durante la operación.
        /// </returns>
        /// <exception cref="UnauthorizedAccessException">
        /// Se captura internamente si hay problemas de permisos.
        /// En este caso, el método retorna false.
        /// </exception>
        /// <example>
        /// Ejemplo de uso:
        /// <code>
        /// DatosStartup startup = new DatosStartup();
        /// if (startup.Existe("Globo"))
        /// {
        ///     Console.WriteLine("La aplicación está configurada para iniciar automáticamente");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("La aplicación no está configurada para iniciar automáticamente");
        /// }
        /// </code>
        /// </example>
        public bool Existe(string nombreApp)
        {
            try
            {
                // Abrir la clave del registro en modo lectura (false significa no permitir escritura)
                RegistryKey key = Registry.CurrentUser
                    .OpenSubKey(RUTA_REGISTRO, false);

                // Verificar si el valor (entrada) existe en el registro
                // GetValue retorna null si la clave no existe
                return key.GetValue(nombreApp) != null;
            }
            catch 
            { 
                // Si ocurre cualquier excepción, retornar false (no existe o hay error)
                return false; 
            }
        }
    }
}
