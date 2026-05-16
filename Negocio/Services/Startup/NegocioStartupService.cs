using Datos.Startup;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Negocio.Services.Startup
{
    public class NegocioStartupService
    {
        private DatosStartup _datos = new DatosStartup();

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

            return _datos.Guardar(entidad);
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
