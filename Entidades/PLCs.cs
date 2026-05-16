using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class PLCs
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string DireccionIP { get; set; }
        public string Descripcion { get; set; }
        public int N_Registros { get; set; }
        public string Estado { get; set; }
        public DateTime CreadoEn { get; set; }
        public DateTime ModificadoEn { get; set; }

    }
}
