using System;

namespace Entidades
{
    public class LecturaPLC
    {
        public long Id { get; set; }
        public int PlcId { get; set; }
        public int DireccionRegistro { get; set; }
        public int ValorEntero { get; set; }
        public DateTime CreadoEn { get; set; }
    }
}
