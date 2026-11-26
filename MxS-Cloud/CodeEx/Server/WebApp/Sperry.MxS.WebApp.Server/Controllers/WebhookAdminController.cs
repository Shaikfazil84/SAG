using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Webhook;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(WebhookAdminRouteConstants.BaseRoute)]
    public class WebhookAdminController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IWebhookService _webhookService;

        public WebhookAdminController(ILoggerFactory loggerFactory, IWebhookService webhookService)
        {
            _logger = loggerFactory.CreateLogger<WebhookAdminController>();
            _webhookService = webhookService;
        }

        [HttpGet(WebhookAdminRouteConstants.GetAllProviders)]
        public IActionResult GetAllProviders()
        {
            var result = _webhookService.GetAllProviders(GetAccessToken(Request));
            if (result.Data != null)
                result.Data.ForEach(RedactSecrets);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet(WebhookAdminRouteConstants.GetProvider)]
        public IActionResult GetProvider([FromQuery] Guid id)
        {
            var result = _webhookService.GetProviderById(id);
            RedactSecrets(result.Data);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost(WebhookAdminRouteConstants.SaveProvider)]
        public IActionResult SaveProvider([FromBody] WebhookProvider provider)
        {
            // Secrets are never sent to the browser, so a blank field means "unchanged" rather than "clear it".
            var existing = _webhookService.GetProviderById(provider.Id).Data;
            if (existing != null)
            {
                if (string.IsNullOrWhiteSpace(provider.ApiKey))
                    provider.ApiKey = existing.ApiKey;
                if (string.IsNullOrWhiteSpace(provider.SigningSecret))
                    provider.SigningSecret = existing.SigningSecret;
            }

            var result = _webhookService.SaveProvider(provider, GetAccessToken(Request));
            RedactSecrets(result.Data);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete(WebhookAdminRouteConstants.DeleteProvider)]
        public IActionResult DeleteProvider([FromQuery] Guid id)
        {
            var result = _webhookService.DeleteProvider(id, GetAccessToken(Request));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet(WebhookAdminRouteConstants.GetProviderWells)]
        public IActionResult GetProviderWells([FromQuery] Guid providerId)
        {
            var result = _webhookService.GetProviderWells(providerId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet(WebhookAdminRouteConstants.GetWellMappings)]
        public IActionResult GetWellMappings([FromQuery] Guid providerId)
        {
            var result = _webhookService.GetWellMappingsByProvider(providerId, GetAccessToken(Request));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost(WebhookAdminRouteConstants.SaveWellMapping)]
        public IActionResult SaveWellMapping([FromBody] WebhookWellMapping mapping)
        {
            var result = _webhookService.SaveWellMapping(mapping, GetAccessToken(Request));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete(WebhookAdminRouteConstants.DeleteWellMapping)]
        public IActionResult DeleteWellMapping([FromQuery] Guid id)
        {
            var result = _webhookService.DeleteWellMapping(id, GetAccessToken(Request));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet(WebhookAdminRouteConstants.GetEventsByWell)]
        public IActionResult GetEventsByWell([FromQuery] Guid wellId)
        {
            var result = _webhookService.GetEventsByWell(wellId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet(WebhookAdminRouteConstants.GetEventsByProvider)]
        public IActionResult GetEventsByProvider([FromQuery] Guid providerId, [FromQuery] WebhookEventStatus? status = null, [FromQuery] int take = 100)
        {
            var result = _webhookService.GetEventsByProvider(providerId, status, take, GetAccessToken(Request));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost(WebhookAdminRouteConstants.ReconcileProvider)]
        public IActionResult ReconcileProvider([FromBody] WebhookReconcileRequest request)
        {
            var result = _webhookService.ReconcileProvider(request.ProviderId, request.SinceUtc, GetAccessToken(Request), request.WellMappingId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // The API key and signing secret are write-only: they are never returned to the browser.
        private static void RedactSecrets(WebhookProvider provider)
        {
            if (provider == null)
                return;
            provider.HasApiKey = !string.IsNullOrWhiteSpace(provider.ApiKey);
            provider.HasSigningSecret = !string.IsNullOrWhiteSpace(provider.SigningSecret);
            provider.ApiKey = null;
            provider.SigningSecret = null;
        }
    }
}
