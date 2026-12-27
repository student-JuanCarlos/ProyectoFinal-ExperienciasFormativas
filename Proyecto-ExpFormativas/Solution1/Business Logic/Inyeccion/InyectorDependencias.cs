using Business_Logic.Service;
using Business_Logic.Utilidades.EMAIL.Cliente.Generate;
using Business_Logic.Utilidades.EMAIL.Cliente.Interface;
using Business_Logic.Utilidades.EMAIL.Usuario.Generate;
using Business_Logic.Utilidades.EMAIL.Usuario.Interface;
using Business_Logic.Utilidades.JWT.Generate;
using Business_Logic.Utilidades.JWT.Interface;
using Business_Logic.Utilidades.PDF.Generate;
using Business_Logic.Utilidades.PDF.Interface;
using Data.Infraestructure;
using Data.Repository;
using Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business_Logic.Inyeccion
{
    public static class InyectorDependencias
    {

        public static void Inyeccion(this IServiceCollection services)
        {
            services.AddScoped<ICargo, CargoRepository>();
            services.AddScoped<CargoService>();

            services.AddScoped<ICategoria, CategoriaRepository>();
            services.AddScoped<CategoriaService>();

            services.AddScoped<ICliente, ClienteRepository>();
            services.AddScoped<ClienteService>();

            services.AddScoped<IDescuento, DescuentoRepository>();
            services.AddScoped<DescuentoService>();

            services.AddScoped<IMesa, MesaRepository>();
            services.AddScoped<MesaService>();

            services.AddScoped<IConfigurationReserva, PrecioReservaRepository>();
            services.AddScoped<ConfiReservaService>();

            services.AddScoped<IPlatillo, PlatilloRepository>();
            services.AddScoped<PlatilloService>();

            services.AddScoped<IReserva, ReservaRepository>();
            services.AddScoped<ReservaService>();

            services.AddScoped<IRol, RolRepository>();
            services.AddScoped<RolService>();

            services.AddScoped<IUsuario, UsuarioRepository>();
            services.AddScoped<UsuarioService>();

            services.AddScoped<IVenta, VentaRepository>();
            services.AddScoped<VentaService>();

            services.AddScoped<IVentaPDF, VentaPDFService>();
            services.AddScoped<VentaPDFService>();

            services.AddScoped<IJWT, GenerarJWTService>();
            services.AddScoped<GenerarJWTService>();

            services.AddScoped<IClaims, ObtenerClaimsService>();
            services.AddScoped<ObtenerClaimsService>();

            services.AddScoped<IEmailUsuarioEstructure, EmailEstructureUsuarioService>();
            services.AddScoped<EmailEstructureUsuarioService>();

            services.AddScoped<IEmailUsuario, EmailUsuarioService>();
            services.AddScoped<EmailUsuarioService>();

            services.AddScoped<IEmailClienteEstructure, EmailEstructureClienteService>();
            services.AddScoped<EmailEstructureClienteService>();

            services.AddScoped<ITipoPlan, TipoPlanRepository>();
            services.AddScoped<TipoPlanService>();

            services.AddScoped<ISuscripcion, SuscripcionRepository>();
            services.AddScoped<SuscripcionService>();

            services.AddScoped<IOrdenPago, OrdenPagoRepository>();
            services.AddScoped<OrdenPagoService>();

            services.AddScoped<ITransaccion, TransaccionWebhookRepository>();
            services.AddScoped<TransaccionWebhookService>();

            services.AddScoped<IUnidadTrabajo, UnidadTrabajo>();

            services.AddScoped<IPasarelaPago, PasarelaService>();

            services.AddScoped<PagoService>();

            services.AddScoped<IOfertaPlan, OfertaPlanRepository>();
            services.AddScoped<OfertaPlanService>();
            

        }

    }
}
