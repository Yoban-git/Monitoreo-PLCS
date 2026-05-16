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
    /// Repositorio encargado de gestionar el acceso a datos de los usuarios de la aplicación.
    /// 
    /// Implementa el patrón Repository para centralizar la lógica de acceso a datos relacionada
    /// con la autenticación y gestión de usuarios. Proporciona métodos para validar
    /// credenciales de usuarios y recuperar información de usuario desde la base de datos.
    /// </summary>
    public class UsuarioRepository
    {
        /// <summary>
        /// Instancia de ConexionDatos utilizada para obtener conexiones a la base de datos.
        /// Se inicializa en la declaración del campo y se reutiliza en todos los métodos del repositorio.
        /// </summary>
        private ConexionDatos conexionDb = new ConexionDatos();

        /// <summary>
        /// Obtiene los datos de un usuario validando su entrada (usuario o email) contra la base de datos.
        /// 
        /// Este método:
        /// 1. Ejecuta el procedimiento almacenado "sp_ValidarUsuarioCierre"
        /// 2. Pasa la entrada del usuario (nombre de usuario o email) como parámetro
        /// 3. Lee el resultado y mapea los campos a un objeto Usuarios
        /// 4. Retorna el objeto usuario si existe, o null si no se encuentra
        /// 
        /// El procedimiento almacenado "sp_ValidarUsuarioCierre" es responsable de:
        /// - Buscar al usuario por nombre de usuario o email
        /// - Retornar información completa del usuario incluyendo su rol
        /// - Manejar la validación de existencia del usuario
        /// 
        /// Campos mapeados desde la base de datos:
        /// - id: Identificador único del usuario (long)
        /// - name: Nombre de usuario
        /// - email: Correo electrónico del usuario
        /// - password: Contraseña del usuario (almacenada, presumably hasheada)
        /// - NombreRol: Nombre del rol asignado al usuario (ej: "Admin", "Usuario", "Operador")
        /// 
        /// La conexión se abre automáticamente, se ejecuta la consulta y se cierra
        /// de forma segura mediante el uso de bloques using.
        /// </summary>
        /// <param name="userInput">
        /// Entrada del usuario que puede ser:
        /// - Nombre de usuario registrado en la aplicación
        /// - Correo electrónico registrado
        /// El procedimiento almacenado determina cómo buscar según la entrada proporcionada.
        /// </param>
        /// <returns>
        /// Un objeto Usuarios con la información del usuario si se encuentra en la base de datos.
        /// Contiene: Id, Name, Email, Password y Role.
        /// Retorna null si no existe un usuario con la entrada proporcionada.
        /// </returns>
        /// <exception cref="SqlException">
        /// Lanzada si ocurre un error al ejecutar el procedimiento almacenado,
        /// como problemas de conexión o errores en SQL Server.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Lanzada si la conexión a la base de datos no puede abrirse correctamente.
        /// </exception>
        /// <example>
        /// Ejemplo de uso para validar usuario por nombre:
        /// <code>
        /// UsuarioRepository repo = new UsuarioRepository();
        /// Usuarios usuario = repo.ObtenerUsuario("juanperez");
        /// if (usuario != null)
        /// {
        ///     Console.WriteLine($"Usuario encontrado: {usuario.Name}, Rol: {usuario.Role}");
        /// }
        /// else
        /// {
        ///     Console.WriteLine("Usuario no encontrado");
        /// }
        /// </code>
        /// 
        /// Ejemplo de uso para validar usuario por email:
        /// <code>
        /// Usuarios usuario = repo.ObtenerUsuario("juan@example.com");
        /// if (usuario != null)
        /// {
        ///     // Proceder con autenticación
        /// }
        /// </code>
        /// </example>
        public Usuarios ObtenerUsuario(string userInput)
        {
            // Variable para almacenar el usuario encontrado
            Usuarios usuario = null;

            // Crear la conexión a la base de datos usando bloque using para asegurar su cierre
            using (SqlConnection con = conexionDb.ConexionDa())
            // Crear el comando SQL usando bloque using para asegurar su liberación de recursos
            using (SqlCommand cmd = new SqlCommand())
            {
                // Asignar la conexión al comando
                cmd.Connection = con;
                
                // Especificar el nombre del procedimiento almacenado a ejecutar
                cmd.CommandText = "sp_ValidarUsuarioCierre";
                
                // Especificar que el comando es un procedimiento almacenado
                cmd.CommandType = CommandType.StoredProcedure;

                // Agregar el parámetro de entrada del usuario (nombre de usuario o email)
                cmd.Parameters.AddWithValue("@UserInput", userInput);

                // Abrir la conexión a la base de datos
                con.Open();

                // Ejecutar el procedimiento almacenado y obtener un lector de datos
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Intentar leer el primer registro del resultado
                    if (reader.Read())
                    {
                        // Si existe un registro, crear una nueva instancia de Usuarios con los datos recuperados
                        usuario = new Usuarios
                        {
                            // Leer el campo id y convertirlo a long
                            Id = Convert.ToInt64(reader["id"]),
                            // Leer el campo name como texto
                            Name = reader["name"].ToString(),
                            // Leer el campo email como texto
                            Email = reader["email"].ToString(),
                            // Leer el campo password como texto (generalmente hasheada)
                            Password = reader["password"].ToString(),
                            // Leer el campo NombreRol que contiene el nombre del rol del usuario
                            Role = reader["NombreRol"].ToString()
                        };
                    }
                }
            }
            
            // Retornar el usuario encontrado (o null si no existe)
            return usuario;
        }
    }
}
