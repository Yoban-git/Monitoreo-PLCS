using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Configuraciones
    {
        public int Id { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public string Descripcion { get; set; }
        public string TipoValor { get; set; }
        public DateTime CreadoEn { get; set; }
        public DateTime ModificadoEn { get; set; }
    }
}
