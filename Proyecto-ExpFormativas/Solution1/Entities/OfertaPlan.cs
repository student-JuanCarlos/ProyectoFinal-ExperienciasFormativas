using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class OfertaPlan
    {

        public int IdOfertaPlan { get; set; }
        public int DuracionMeses { get; set; }
        public decimal Precio { get; set; }
        public bool Estado { get; set; }
        public int IdTipoPlan { get; set; }
        public TipoPlan tipoPlan { get; set; }

    }
}
