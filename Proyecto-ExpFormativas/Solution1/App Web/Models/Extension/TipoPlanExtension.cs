using App_Web.Models.VM;
using Entities;
using System.Numerics;

namespace App_Web.Models.Extension
{
    public static class TipoPlanExtension
    {

        public static TipoPlanVM ToViewModel(this TipoPlan plan)
        {
            return new TipoPlanVM()
            {
                IdTipoPlan = plan.IdTipoPlan,
                NombrePlan = plan.NombrePlan,
                PrecioMensual = plan.PrecioMensual,
                Estado = plan.Estado,
            };
        }

        public static TipoPlan ToEntity(this TipoPlanVM model)
        {
            return new TipoPlan()
            {
                IdTipoPlan = model.IdTipoPlan,
                NombrePlan = model.NombrePlan,
                PrecioMensual = model.PrecioMensual,
                Estado = model.Estado,
            };
        }

    }
}
