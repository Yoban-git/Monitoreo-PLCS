using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class EntidadStartup
    {
        public string NombreApp { get; set; }
        public string RutaEjecutable { get; set; }
        public bool IniciarConWindows { get; set; }
    }
}
