using App_Web.Models.VM;
using Entities;

namespace App_Web.Models.Extension
{
    public static class SuscripcionExtension
    {

        public static SuscripcionVM ToViewModel(this Suscripcion sus)
        {
            return new SuscripcionVM()
            {
                IdSuscripcion = sus.IdSuscripcion,
                Estado = sus.Estado,
                FechaInicio = sus.FechaInicio,
                FechaVencimiento = sus.FechaVencimiento,
                RenovacionAutomatica = sus.RenovacionAutomatica,
                IdRestaurante = sus.IdRestaurante,
                restraunte = sus.restaurante != null ? new RestauranteVM()
                {
                    NombreRestaurante = sus.restaurante.NombreRestaurante,
                    Email = sus.restaurante.Email
                } : null,
                IdTipoPlan = sus.IdTipoPlan,
                tipoPlan = sus.tipoPlan != null ? new TipoPlanVM()
                {
                    NombrePlan = sus.tipoPlan.NombrePlan,
                    PrecioMensual = sus.tipoPlan.PrecioMensual,
                    Estado = sus.tipoPlan.Estado
                } : null
            };
        }

        public static Suscripcion ToEntity(this SuscripcionVM model)
        {
            return new Suscripcion()
            {
                IdSuscripcion = model.IdSuscripcion,
                Estado = model.Estado,
                FechaInicio = model.FechaInicio,
                FechaVencimiento = model.FechaVencimiento,
                RenovacionAutomatica = model.RenovacionAutomatica,
                IdRestaurante = model.IdRestaurante,
                IdTipoPlan = model.IdTipoPlan
            };
        }

    }
}
