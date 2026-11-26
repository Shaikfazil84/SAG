using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Webhook;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSWebhookConfigService : IMxSWebhookConfigService
    {
        private readonly ILogger _logger;
        private readonly IMxSWebhookRepository _repository;

        public MxSWebhookConfigService(ILoggerFactory loggerFactory, IMxSWebhookRepository repository)
        {
            _logger = loggerFactory.CreateLogger<MxSWebhookConfigService>();
            _repository = repository;
        }

        public ResultObject<WebhookProvider> GetProviderByCode(string code) => _repository.GetProviderByCode(code);
        public ResultObject<WebhookProvider> GetProviderById(Guid id) => _repository.GetProviderById(id);
        public ResultObject<List<WebhookProvider>> GetAllProviders() => _repository.GetAllProviders();
        public ResultObject<WebhookProvider> SaveProvider(WebhookProvider provider) => _repository.SaveProvider(provider);
        public ResultObject<bool> DeleteProvider(Guid id) => _repository.DeleteProvider(id);

        public ResultObject<WebhookWellMapping> GetWellMapping(Guid providerId, string externalWellId) => _repository.GetWellMapping(providerId, externalWellId);
        public ResultObject<List<WebhookWellMapping>> GetWellMappingsByProvider(Guid providerId) => _repository.GetWellMappingsByProvider(providerId);
        public ResultObject<WebhookWellMapping> SaveWellMapping(WebhookWellMapping mapping) => _repository.SaveWellMapping(mapping);
        public ResultObject<bool> SetWellMappingWellbore(Guid mappingId, string externalWellboreId) => _repository.SetWellMappingWellbore(mappingId, externalWellboreId);
        public ResultObject<bool> DeleteWellMapping(Guid id) => _repository.DeleteWellMapping(id);

        public ResultObject<WebhookEvent> GetEventByExternalId(Guid providerId, string externalEventId) => _repository.GetEventByExternalId(providerId, externalEventId);
        public ResultObject<WebhookEvent> SaveEvent(WebhookEvent webhookEvent) => _repository.SaveEvent(webhookEvent);
        public ResultObject<WebhookEvent> UpdateEventStatus(Guid eventId, WebhookEventStatus status, string errorMessage = null) => _repository.UpdateEventStatus(eventId, status, errorMessage);
        public ResultObject<List<WebhookEvent>> GetEventsByWell(Guid internalWellId) => _repository.GetEventsByWell(internalWellId);
        public ResultObject<List<WebhookEvent>> GetEventsByProvider(Guid providerId, WebhookEventStatus? status = null, int take = 100) => _repository.GetEventsByProvider(providerId, status, take);
        public ResultObject<WebhookEvent> GetEventBySurveyId(Guid internalSurveyId) => _repository.GetEventBySurveyId(internalSurveyId);
    }
}
