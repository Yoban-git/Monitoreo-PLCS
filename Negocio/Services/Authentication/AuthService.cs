using Datos.Repositories;
using Entidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Negocio.Services.Authentication
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepo = new UsuarioRepository();
        private const string ROL_REQUERIDO = "admin";

        public Resultado VerificarCierre(string userName, string password)
        {
            // Validación básica antes de consultar la BD
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return new Resultado
                {
                    Exitoso = false,
                    Mensaje = "El usuario y la contraseña son obligatorios."
                };

            // 1. Busca el usuario por nombre
            Usuarios usuario = _usuarioRepo.ObtenerUsuario(userName);

            // 2. Si no existe el usuario, retorna null
            if (usuario == null)
            {
                return new Resultado
                {
                    Exitoso = false,
                    Mensaje = "Usuario inexistente."
                };
            }
            if (usuario.Role != ROL_REQUERIDO)
            {
                return new Resultado
                {
                    Exitoso = false,
                    Mensaje = "Tu usuario no es administrador."
                };
            }

            // 3. Verifica la contraseña ingresada contra el hash guardado en BD
            bool passwordValido = BCrypt.Net.BCrypt.Verify(password, usuario.Password);
            if (!passwordValido)
                return new Resultado
                {
                    Exitoso = false,
                    Mensaje = "contraseña incorrectos."
                };

            // 4. Si el password no coincide, retorna null igual
            // (no revelamos si falló el user o el password — seguridad)
            return new Resultado
            {
                Exitoso = true,
                Mensaje = "Acceso correcto.",
                Usuario = usuario
            };
        }


    }

}
