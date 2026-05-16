// Negocio/NegocioTareaProgramada.cs
using Datos;
using Datos.Startup;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.Services.Startup
{
    public class NegocioTareaProgramada
    {
        private DatosTareaProgramada _datos = new DatosTareaProgramada();

        public bool ActivarInicioAutomatico(string rutaEjecutable)
        {
            if (string.IsNullOrEmpty(rutaEjecutable))
                return false;

            EntidadStartup entidad = new EntidadStartup()
            {
                NombreApp = "Globo",
                RutaEjecutable = rutaEjecutable,
                IniciarConWindows = true
            };

            return _datos.Crear(entidad);
        }

        public bool DesactivarInicioAutomatico()
        {
            return _datos.Eliminar("Globo");
        }

        public bool VerificarInicioAutomatico()
        {
            return _datos.Existe("Globo");
        }
    }
}