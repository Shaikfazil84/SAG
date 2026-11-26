using Sperry.MxS.Core.Common.Models.Webhook;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSWebhookRepository
    {
        ResultObject<WebhookProvider> GetProviderByCode(string code);
        ResultObject<WebhookProvider> GetProviderById(Guid id);
        ResultObject<List<WebhookProvider>> GetAllProviders();
        ResultObject<WebhookProvider> SaveProvider(WebhookProvider provider);
        ResultObject<bool> DeleteProvider(Guid id);

        ResultObject<WebhookWellMapping> GetWellMapping(Guid providerId, string externalWellId);
        ResultObject<List<WebhookWellMapping>> GetWellMappingsByProvider(Guid providerId);
        ResultObject<WebhookWellMapping> SaveWellMapping(WebhookWellMapping mapping);

        /// <summary>
        /// Write-once update of just the provider's wellbore id, for the unauthenticated webhook path.
        /// </summary>
        ResultObject<bool> SetWellMappingWellbore(Guid mappingId, string externalWellboreId);
        ResultObject<bool> DeleteWellMapping(Guid id);

        ResultObject<WebhookEvent> GetEventByExternalId(Guid providerId, string externalEventId);
        ResultObject<WebhookEvent> SaveEvent(WebhookEvent webhookEvent);
        ResultObject<WebhookEvent> UpdateEventStatus(Guid eventId, WebhookEventStatus status, string errorMessage = null);
        ResultObject<List<WebhookEvent>> GetEventsByWell(Guid internalWellId);
        ResultObject<List<WebhookEvent>> GetEventsByProvider(Guid providerId, WebhookEventStatus? status = null, int take = 100);
        ResultObject<WebhookEvent> GetEventBySurveyId(Guid internalSurveyId);
    }
}
