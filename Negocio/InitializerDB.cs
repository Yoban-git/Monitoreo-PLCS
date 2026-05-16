using Datos.CreacionDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class InitializerDB
    {
        private readonly InicializarDB _inicializarDB;

        public InitializerDB()
        {
            _inicializarDB = new InicializarDB();
        }

        public void Inicializar()
        {
            _inicializarDB.EjecutarScript();
        }
    }
}
