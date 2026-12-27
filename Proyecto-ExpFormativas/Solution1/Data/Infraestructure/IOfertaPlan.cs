using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Infraestructure
{
    public interface IOfertaPlan
    {

        public OfertaPlan Detalle(int id);
        public List<OfertaPlan> ListarPorTipoPlan(int IdTipoPlan);

    }
}
