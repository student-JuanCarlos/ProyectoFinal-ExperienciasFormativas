using App_Web.Models.Extension;
using Business_Logic.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class SuscripcionController : Controller
    {
        private readonly SuscripcionService _suscripcionService;

        private readonly TipoPlanService _planService;

        public SuscripcionController(SuscripcionService suscripcion, TipoPlanService plan)
        {
            _suscripcionService = suscripcion;
            _planService = plan;
        }

        private int IdRestaurante => int.Parse(User.FindFirst("IdRestaurante")?.Value ?? "0");

        public IActionResult Index()
        {
            var planes = _planService.ListarPlanesActivos().Select(p => p.ToViewModel()).ToList();

            return View(planes);
        }

        [HttpPost]
        public IActionResult Suscribirse(int IdOfertaPlan)
        {
            try
            {
                var urlPago = _suscripcionService.IniciarSuscripcion(IdRestaurante, IdOfertaPlan);

                return Redirect(urlPago);
            }
            catch(InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", "Planes");
            }
        }

        [HttpGet]
        public IActionResult Resultado()
        {
            return View();
        }
    }
}
