using Data.Infraestructure;
using Entities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Business_Logic.Service
{
    public class SuscripcionService : ISuscripcion
    {
        private readonly ISuscripcion suscripcionDB;
        private readonly IOrdenPago ordenDB;
        private readonly ITipoPlan planDB;
        private readonly IPasarelaPago pasarela;

        private readonly IOfertaPlan ofertaDB;

        public SuscripcionService(ISuscripcion service, IOrdenPago orden, ITipoPlan plan, IPasarelaPago pasarelaservice, IOfertaPlan oferta)
        {
            suscripcionDB = service;
            ordenDB = orden;
            planDB = plan;
            pasarela = pasarelaservice;
            ofertaDB = oferta;
        }

        public int Actualizar(Suscripcion s)
        {
            return suscripcionDB.Actualizar(s);
        }

        public int Agregar(Suscripcion s)
        {
            return suscripcionDB.Agregar(s);
        }

        public Suscripcion Detalle(int id)
        {
            return suscripcionDB.Detalle(id);
        }

        public Suscripcion ObtenerActivaPorRestaurante(int idRestaurante)
        {
            return suscripcionDB.ObtenerActivaPorRestaurante(idRestaurante);
        }

        public string IniciarSuscripcion(int IdRestaurante, int IdOfertaPlan)
        {
            var oferta = ofertaDB.Detalle(IdOfertaPlan);

            if (oferta == null || !oferta.Estado)
            {
                throw new InvalidOperationException("El plan no esta disponible");
            }

            var orden = ordenDB.ObtenerPendienteReciente(IdRestaurante, oferta.IdTipoPlan);

            if (orden == null)
            {
                var suscripcion = suscripcionDB.ObtenerActivaPorRestaurante(IdRestaurante);

                if (suscripcion != null && suscripcion.IdTipoPlan != oferta.IdTipoPlan)
                {
                    throw new InvalidOperationException("Para cambiar el plan contacta a soporte"); //por cambiar
                }

                var sub_Actual = suscripcion ?? suscripcionDB.ObtenerPendiente(IdRestaurante, oferta.IdTipoPlan); //usa o su sub actual activa o la que se genera
                                                                                                           //cuando se entra, no se clona sin ser necesario

                if (sub_Actual == null) //cliente nuevo o suscripcion nueva
                {
                    var hoy = DateOnly.FromDateTime(DateTime.Today);

                    sub_Actual = new Suscripcion()
                    {
                        Estado = "Pendiente",
                        FechaInicio = hoy,
                        FechaVencimiento = hoy.AddMonths(1),
                        RenovacionAutomatica = false,
                        IdRestaurante = IdRestaurante,
                        IdTipoPlan = oferta.IdTipoPlan,
                    };

                    suscripcionDB.Agregar(sub_Actual);
                }

                orden = new OrdenPago()
                {
                    Monto = oferta.Precio,
                    Moneda = "PEN",
                    Estado = "Pendiente",
                    FechaCreacion = DateTime.Now,
                    ReferenciaExterna = Guid.NewGuid().ToString(),
                    IdSuscripcion = sub_Actual.IdSuscripcion,
                    IdOfertaPlan = oferta.IdOfertaPlan,
                };

                ordenDB.Agregar(orden);
            }

            try
            {
                return pasarela.CrearCheckOut(orden, oferta);
            }
            catch
            {
                orden.Estado = "Fallido";
                orden.FechaResolucion = DateTime.Now;
                ordenDB.Actualizar(orden);
                throw;
            }
        }

        public Suscripcion ObtenerPendiente(int idRestaurante, int idTipoPlan)
        {
            return suscripcionDB.ObtenerPendiente(idRestaurante, idTipoPlan);
        }

        #region
        public List<Suscripcion> Listado(string Busqueda)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
