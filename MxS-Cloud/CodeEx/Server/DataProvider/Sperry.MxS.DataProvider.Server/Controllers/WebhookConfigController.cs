using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Webhook;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    // Authorized by default, matching every other DataProvider controller. Only the endpoints reached by the
    // inbound webhook and the definitive-correction push are [AllowAnonymous]: those run machine-to-machine with
    // no signed-in user, so there is no access token to forward.
    [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class WebhookConfigController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSWebhookConfigService _service;

        public WebhookConfigController(ILoggerFactory loggerFactory, IMxSWebhookConfigService service)
        {
            _logger = loggerFactory.CreateLogger<WebhookConfigController>();
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.GetWebhookProviderByCode)]
        public IActionResult GetProviderByCode([FromQuery] string code)
        {
            var result = _service.GetProviderByCode(code);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.GetWebhookProviderById)]
        public IActionResult GetProviderById([FromQuery] Guid id)
        {
            var result = _service.GetProviderById(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetAllWebhookProviders)]
        public IActionResult GetAllProviders()
        {
            var result = _service.GetAllProviders();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWebhookProvider)]
        public IActionResult SaveProvider([FromBody] WebhookProvider provider)
        {
            var result = _service.SaveProvider(provider);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete]
        [Route(DataProviderRouteConstants.DeleteWebhookProvider)]
        public IActionResult DeleteProvider([FromQuery] Guid id)
        {
            var result = _service.DeleteProvider(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.GetWebhookWellMapping)]
        public IActionResult GetWellMapping([FromQuery] Guid providerId, [FromQuery] string externalWellId)
        {
            var result = _service.GetWellMapping(providerId, externalWellId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWebhookWellMappingsByProvider)]
        public IActionResult GetWellMappingsByProvider([FromQuery] Guid providerId)
        {
            var result = _service.GetWellMappingsByProvider(providerId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWebhookWellMapping)]
        public IActionResult SaveWellMapping([FromBody] WebhookWellMapping mapping)
        {
            var result = _service.SaveWellMapping(mapping);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // Anonymous like the other inbound-webhook endpoints. Write-once and limited to one column, so it
        // cannot repoint a mapping the way SaveWellMapping could.
        [HttpPost]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.SetWebhookWellMappingWellbore)]
        public IActionResult SetWellMappingWellbore([FromQuery] Guid mappingId, [FromQuery] string externalWellboreId)
        {
            var result = _service.SetWellMappingWellbore(mappingId, externalWellboreId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete]
        [Route(DataProviderRouteConstants.DeleteWebhookWellMapping)]
        public IActionResult DeleteWellMapping([FromQuery] Guid id)
        {
            var result = _service.DeleteWellMapping(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.GetWebhookEventByExternalId)]
        public IActionResult GetEventByExternalId([FromQuery] Guid providerId, [FromQuery] string externalEventId)
        {
            var result = _service.GetEventByExternalId(providerId, externalEventId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.SaveWebhookEvent)]
        public IActionResult SaveEvent([FromBody] WebhookEvent webhookEvent)
        {
            var result = _service.SaveEvent(webhookEvent);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.UpdateWebhookEventStatus)]
        public IActionResult UpdateEventStatus([FromQuery] Guid eventId, [FromQuery] WebhookEventStatus status, [FromQuery] string errorMessage = null)
        {
            var result = _service.UpdateEventStatus(eventId, status, errorMessage);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route(DataProviderRouteConstants.GetWebhookEventsByWell)]
        public IActionResult GetEventsByWell([FromQuery] Guid internalWellId)
        {
            var result = _service.GetEventsByWell(internalWellId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWebhookEventsByProvider)]
        public IActionResult GetEventsByProvider([FromQuery] Guid providerId, [FromQuery] WebhookEventStatus? status = null, [FromQuery] int take = 100)
        {
            var result = _service.GetEventsByProvider(providerId, status, take);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetWebhookEventBySurveyId)]
        public IActionResult GetEventBySurveyId([FromQuery] Guid internalSurveyId)
        {
            var result = _service.GetEventBySurveyId(internalSurveyId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
