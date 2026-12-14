using App_Web.Models.VM;
using Entities;
using System.Runtime.CompilerServices;

namespace App_Web.Models.Extension
{
    public static class RestauranteExtension
    {

        public static RestauranteVM ToViewModel(this Restaurante restaurante)
        {
            return new RestauranteVM()
            {
                IdRestaurante = restaurante.IdRestaurante,
                NombreRestaurante = restaurante.NombreRestaurante,
                Email = restaurante.Email,
                FechaRegistro = restaurante.FechaRegistro
            };
        }

        public static Restaurante ToEntity(this RestauranteVM model)
        {
            return new Restaurante()
            {
                IdRestaurante = model.IdRestaurante,
                NombreRestaurante = model.NombreRestaurante,
                Email = model.Email,
                FechaRegistro = model.FechaRegistro
            };
        }

    }
}
