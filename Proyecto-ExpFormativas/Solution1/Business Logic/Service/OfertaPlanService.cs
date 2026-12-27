using Data.Infraestructure;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business_Logic.Service
{
    public class OfertaPlanService : IOfertaPlan
    {
        private readonly IOfertaPlan ofertaDB;

        public OfertaPlanService(IOfertaPlan oferta)
        {
            ofertaDB = oferta;
        }

        public OfertaPlan Detalle(int id)
        {
            return ofertaDB.Detalle(id);
        }

        public List<OfertaPlan> ListarPorTipoPlan(int IdTipoPlan)
        {
            return ofertaDB.ListarPorTipoPlan(IdTipoPlan);
        }
    }
}
