using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Resultado
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; }
        public Usuarios Usuario { get; set; }
    }
}
