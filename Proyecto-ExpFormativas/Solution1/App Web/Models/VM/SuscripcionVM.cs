using Entities;

namespace App_Web.Models.VM
{
    public class SuscripcionVM
    {

        public int IdSuscripcion { get; set; }

        public string Estado { get; set; } //'Activa´ 'Vencida' 'Cancelada' 'Pendiente'

        public DateOnly FechaInicio { get; set; }

        public DateOnly FechaVencimiento { get; set; }

        public bool RenovacionAutomatica { get; set; }

        public int IdRestaurante { get; set; }

        public RestauranteVM restraunte { get; set; }

        public int IdTipoPlan { get; set; }

        public TipoPlanVM tipoPlan { get; set; }

    }
}
