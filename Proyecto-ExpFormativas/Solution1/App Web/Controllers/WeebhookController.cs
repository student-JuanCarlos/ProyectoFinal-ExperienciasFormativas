using Business_Logic.Service;
using Data.DTOs.WebhookDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace App_Web.Controllers
{
    [ApiController]
    [Route("Webhooks/Pago")]
    [AllowAnonymous]
    [DisableRateLimiting]

    public class WeebhookController : ControllerBase
    {
        private readonly PagoService _pagoService;

        private readonly ILogger<WeebhookController> _logger;

        public WeebhookController(PagoService pago, ILogger<WeebhookController> logger)
        {
            _pagoService = pago;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult RecibirPago([FromBody] WebhookPagoDTO webhook)
        {
            try
            {
                _pagoService.ProcesarWebhook(webhook);
                return Ok();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Fallo al procesar el Webhook [IdEvento]", webhook.IdEvento);
                return StatusCode(500);
            }
        }
    }
}
