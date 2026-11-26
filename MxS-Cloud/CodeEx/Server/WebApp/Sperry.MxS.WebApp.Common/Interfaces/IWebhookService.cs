using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Webhook;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IWebhookService
    {
        bool VerifySignature(string rawBody, string webhookId, string webhookTimestamp, string webhookSignature, string signingSecret);

        ResultObject<WebhookProvider> GetProviderByCode(string code);
        ResultObject<WebhookProvider> GetProviderById(Guid id);

        // The DataProvider endpoints behind the methods taking an accessToken are [Authorize]d, so the admin's
        // token has to be forwarded. The tokenless ones are reached by the inbound webhook / correction push.
        ResultObject<List<WebhookProvider>> GetAllProviders(string accessToken = "");
        ResultObject<WebhookProvider> SaveProvider(WebhookProvider provider, string accessToken = "");
        ResultObject<bool> DeleteProvider(Guid id, string accessToken = "");

        ResultObject<WebhookWellMapping> GetWellMapping(Guid providerId, string externalWellId);
        ResultObject<List<WebhookWellMapping>> GetWellMappingsByProvider(Guid providerId, string accessToken = "");
        ResultObject<WebhookWellMapping> SaveWellMapping(WebhookWellMapping mapping, string accessToken = "");

        /// <summary>
        /// Records the provider's wellbore id on an existing mapping. Reachable without a token because the
        /// inbound webhook has no signed-in user; it only ever fills the field in when it is still empty.
        /// </summary>
        ResultObject<bool> SetWellMappingWellbore(Guid mappingId, string externalWellboreId);
        ResultObject<bool> DeleteWellMapping(Guid id, string accessToken = "");

        ResultObject<WebhookEvent> GetEventByExternalId(Guid providerId, string externalEventId);
        ResultObject<WebhookEvent> SaveEvent(WebhookEvent webhookEvent);
        ResultObject<WebhookEvent> UpdateEventStatus(Guid eventId, WebhookEventStatus status, string errorMessage = null);
        ResultObject<List<WebhookEvent>> GetEventsByWell(Guid internalWellId);

        /// <summary>
        /// Recent webhook activity across every well mapped to the provider, newest first. Used by the
        /// admin activity/health view. <paramref name="status"/> optionally narrows to Failed/Skipped only.
        /// </summary>
        ResultObject<List<WebhookEvent>> GetEventsByProvider(Guid providerId, WebhookEventStatus? status = null, int take = 100, string accessToken = "");

        ResultObject<WebhookEvent> GetEventBySurveyId(Guid internalSurveyId, string accessToken = "");

        ResultObject<bool> PushCorrectionToProvider(Guid providerId, string externalWellId, string externalSurveyId, object correctionPayload);

        /// <summary>
        /// Uploads the well's IFS-computed stations to the provider as trajectory points. Stations the
        /// provider originally delivered are excluded; those belong on the corrections path.
        /// </summary>
        ResultObject<bool> PushTrajectoryPoints(WebhookProvider provider, WebhookWellMapping mapping);

        /// <summary>
        /// Resolves the provider/mapping for a MaxSurvey well and pushes its approved IFS stations.
        /// No-ops when the well is not mapped to any provider.
        /// </summary>
        ResultObject<bool> PushTrajectoryPointsForWell(Guid internalWellId, string accessToken = "");

        ResultObject<Well> GetCompressedWell(Guid wellId);

        /// <summary>
        /// Calls the provider's Customer API (GET /wells) using its stored ApiKey/BaseApiUrl so the admin UI
        /// can list wells to map, instead of the SME having to look up external well ids manually.
        /// </summary>
        ResultObject<List<ProviderWellInfo>> GetProviderWells(Guid providerId);

        /// <summary>
        /// Handles a signed survey.accepted payload: persists the event, maps the survey to the grid, and
        /// forwards it to the Processor for processing.
        /// </summary>
        ResultObject ProcessSurveyAccepted(WebhookProvider provider, JObject payload, string eventId, string rawBody);

        /// <summary>
        /// Handles a signed continuous_measurement.recorded payload: pairs inclination/azimuth readings
        /// sharing the same measured_at/measured_depth and submits each as a realtime IFS row.
        /// </summary>
        ResultObject ProcessContinuousMeasurement(WebhookProvider provider, JObject payload, string eventId, string rawBody);

        /// <summary>
        /// Called after a well is persisted. Pushes corrections back for every Definitive survey whose
        /// originating webhook event has not been pushed yet.
        /// </summary>
        void PushDefinitiveCorrections(Well well);

        /// <summary>
        /// Pulls surveys + continuous measurements directly from the provider's Customer API (GET, not webhooks)
        /// since the given UTC time, and processes each one through the same pipeline as the live webhook. Used to
        /// backfill data that was never delivered/received (e.g. integration was suspended, or continuous
        /// measurements have no manual "resend" in the provider's UI).
        /// Pass <paramref name="wellMappingId"/> to reconcile a single well; null sweeps every active mapping.
        /// </summary>
        ResultObject<WebhookReconcileResult> ReconcileProvider(Guid providerId, DateTime sinceUtc, string accessToken = "", Guid? wellMappingId = null);

    }
}
