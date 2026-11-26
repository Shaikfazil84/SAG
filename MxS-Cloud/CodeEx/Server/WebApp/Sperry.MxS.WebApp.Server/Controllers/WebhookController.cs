using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [AllowAnonymous]
    [Route(WebhookRouteConstants.BaseRoute)]
    public class WebhookController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IWebhookService _webhookService;

        public WebhookController(ILoggerFactory loggerFactory, IWebhookService webhookService)
        {
            _logger = loggerFactory.CreateLogger<WebhookController>();
            _webhookService = webhookService;
        }

        [HttpPost]
        [Route(WebhookRouteConstants.ReceiveEvent)]
        public async Task<IActionResult> ReceiveEvent(string providerCode)
        {
            string rawBody;
            using (var reader = new StreamReader(Request.Body))
            {
                rawBody = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrEmpty(rawBody))
                return BadRequest("Empty request body");

            // Look up provider config
            var providerResult = _webhookService.GetProviderByCode(providerCode);
            if (providerResult.Data == null)
            {
                _logger.LogWarning("Webhook received for unknown provider: {ProviderCode}", providerCode);
                return NotFound("Unknown provider");
            }

            var provider = providerResult.Data;

            // Verify signature
            string webhookId = Request.Headers["webhook-id"].FirstOrDefault();
            string webhookTimestamp = Request.Headers["webhook-timestamp"].FirstOrDefault();
            string webhookSignature = Request.Headers["webhook-signature"].FirstOrDefault();

            if (!_webhookService.VerifySignature(rawBody, webhookId, webhookTimestamp, webhookSignature, provider.SigningSecret))
            {
                _logger.LogWarning("Webhook signature verification failed for provider {ProviderCode}", providerCode);
                return Unauthorized("Invalid signature");
            }

            // Parse payload
            JObject payload;
            try
            {
                payload = JObject.Parse(rawBody);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Invalid JSON body from provider {ProviderCode}: {RawBody}", providerCode, rawBody);
                return BadRequest("Invalid JSON");
            }

            string eventType = payload.Value<string>("type");
            string eventId = payload.Value<string>("id");

            // Handle endpoint verification
            if (eventType == "endpoint.verification")
            {
                string token = payload.Value<string>("verification_token");
                _logger.LogInformation("Endpoint verification for provider {ProviderCode}", providerCode);
                return Ok(new { verification_token = token });
            }

            // Handle survey.accepted
            if (eventType == "survey.accepted")
            {
                _webhookService.ProcessSurveyAccepted(provider, payload, eventId, rawBody);
                return Ok();
            }

            // Handle continuous_measurement.recorded (IFS: cinc/cazi/depth readings between formal surveys)
            if (eventType == "continuous_measurement.recorded")
            {
                _webhookService.ProcessContinuousMeasurement(provider, payload, eventId, rawBody);
                return Ok();
            }

            // A revision carries the measurement's new state in the same shape, so it re-enters the same
            // pipeline. A changed depth lands as an additional IFS input; the superseded one is not removed.
            if (eventType == "continuous_measurement.revised")
            {
                _logger.LogWarning("[Webhook] continuous_measurement.revised received for {ProviderCode}; applying new values. A changed measured_depth leaves the previous IFS input in place.", providerCode);
                _webhookService.ProcessContinuousMeasurement(provider, payload, eventId, rawBody);
                return Ok();
            }

            _logger.LogInformation("Unhandled webhook event type: {EventType} from {ProviderCode}", eventType, providerCode);
            return Ok();
        }
    }
}
