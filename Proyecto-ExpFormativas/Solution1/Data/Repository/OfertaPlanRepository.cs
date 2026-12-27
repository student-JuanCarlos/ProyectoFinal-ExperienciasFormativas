using Data.Context;
using Data.Infraestructure;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repository
{
    public class OfertaPlanRepository : IOfertaPlan
    {
        private readonly AppDbContext _dbContext;

        public OfertaPlanRepository(AppDbContext context)
        {
            _dbContext = context;
        }

        public OfertaPlan Detalle(int id)
        {
            return _dbContext.OfertaPlan.AsNoTracking().Include(o => o.tipoPlan).FirstOrDefault(o => o.IdOfertaPlan == id);
        }

        public List<OfertaPlan> ListarPorTipoPlan(int IdTipoPlan)
        {
            return _dbContext.OfertaPlan.AsNoTracking().Where(o => o.IdTipoPlan == IdTipoPlan).OrderBy(o => o.DuracionMeses).ToList();
        }
    }
}
