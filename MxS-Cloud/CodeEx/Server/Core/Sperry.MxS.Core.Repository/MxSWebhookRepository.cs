using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Webhook;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sperry.MxS.Core.Repository
{
    public class MxSWebhookRepository : IMxSWebhookRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _dbInfo;

        public MxSWebhookRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo dbInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSWebhookRepository>();
            _dbInfo = dbInfo;
        }

        public ResultObject<WebhookProvider> GetProviderByCode(string code)
        {
            var result = new ResultObject<WebhookProvider>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookProvider.FirstOrDefault(p => p.Code == code && p.IsActive);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting webhook provider by code {Code}", code);
            }
            return result;
        }

        public ResultObject<WebhookProvider> GetProviderById(Guid id)
        {
            var result = new ResultObject<WebhookProvider>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookProvider.FirstOrDefault(p => p.Id == id);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting webhook provider {Id}", id);
            }
            return result;
        }

        public ResultObject<List<WebhookProvider>> GetAllProviders()
        {
            var result = new ResultObject<List<WebhookProvider>>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                // Deletes are soft (IsActive=false), so exclude them from the provider list.
                result.Data = context.WebhookProvider.Where(p => p.IsActive).OrderBy(p => p.Name).ToList();
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting all webhook providers");
            }
            return result;
        }

        public ResultObject<WebhookProvider> SaveProvider(WebhookProvider provider)
        {
            var result = new ResultObject<WebhookProvider>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var existing = context.WebhookProvider.FirstOrDefault(p => p.Id == provider.Id);
                if (existing != null)
                {
                    provider.UpdatedAt = DateTime.UtcNow;
                    context.WebhookProvider.Update(provider);
                }
                else
                {
                    context.WebhookProvider.Add(provider);
                }
                context.SaveChanges();
                result.Data = provider;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error saving webhook provider {Id}", provider.Id);
            }
            return result;
        }

        public ResultObject<bool> DeleteProvider(Guid id)
        {
            var result = new ResultObject<bool>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var provider = context.WebhookProvider.FirstOrDefault(p => p.Id == id);
                if (provider != null)
                {
                    provider.IsActive = false;
                    provider.UpdatedAt = DateTime.UtcNow;
                    context.WebhookProvider.Update(provider);
                    context.SaveChanges();
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error deleting webhook provider {Id}", id);
            }
            return result;
        }

        public ResultObject<WebhookWellMapping> GetWellMapping(Guid providerId, string externalWellId)
        {
            var result = new ResultObject<WebhookWellMapping>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookWellMapping
                    .FirstOrDefault(m => m.ProviderId == providerId && m.ExternalWellId == externalWellId && m.IsActive);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting well mapping for provider {ProviderId}, well {ExternalWellId}", providerId, externalWellId);
            }
            return result;
        }

        public ResultObject<List<WebhookWellMapping>> GetWellMappingsByProvider(Guid providerId)
        {
            var result = new ResultObject<List<WebhookWellMapping>>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                // Deletes are soft (IsActive=false), so exclude them from the mapping grid.
                result.Data = context.WebhookWellMapping
                    .Where(m => m.ProviderId == providerId && m.IsActive)
                    .OrderBy(m => m.ExternalWellId)
                    .ToList();
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting well mappings for provider {ProviderId}", providerId);
            }
            return result;
        }

        /// <summary>
        /// Sets the wellbore id only when it is not already known. The inbound webhook has no signed-in
        /// user, so this is reachable anonymously; keeping it write-once and single-column means it cannot
        /// be used to repoint a mapping at another well.
        /// </summary>
        public ResultObject<bool> SetWellMappingWellbore(Guid mappingId, string externalWellboreId)
        {
            var result = new ResultObject<bool>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var mapping = context.WebhookWellMapping.FirstOrDefault(m => m.Id == mappingId);
                if (mapping == null)
                {
                    result.AddError($"Well mapping '{mappingId}' not found");
                    return result;
                }

                if (!string.IsNullOrWhiteSpace(mapping.ExternalWellboreId))
                {
                    result.Data = true;
                    return result;
                }

                mapping.ExternalWellboreId = externalWellboreId;
                context.WebhookWellMapping.Update(mapping);
                context.SaveChanges();
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error setting wellbore id on well mapping {Id}", mappingId);
            }
            return result;
        }

        public ResultObject<WebhookWellMapping> SaveWellMapping(WebhookWellMapping mapping)
        {
            var result = new ResultObject<WebhookWellMapping>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var existing = context.WebhookWellMapping.FirstOrDefault(m => m.Id == mapping.Id);

                // (ProviderId, ExternalWellId) is unique and deletes are soft, so re-adding a removed mapping
                // has to revive the existing row instead of inserting a duplicate key.
                existing ??= context.WebhookWellMapping
                    .FirstOrDefault(m => m.ProviderId == mapping.ProviderId && m.ExternalWellId == mapping.ExternalWellId);

                if (existing != null)
                {
                    existing.InternalWellId = mapping.InternalWellId;
                    existing.DepthUnit = mapping.DepthUnit;
                    // Captured from webhook payloads, not supplied by the admin UI, so never null it out here.
                    existing.ExternalWellboreId = mapping.ExternalWellboreId ?? existing.ExternalWellboreId;
                    existing.IsActive = mapping.IsActive;
                    context.WebhookWellMapping.Update(existing);
                    context.SaveChanges();
                    result.Data = existing;
                }
                else
                {
                    context.WebhookWellMapping.Add(mapping);
                    context.SaveChanges();
                    result.Data = mapping;
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error saving well mapping {Id}", mapping.Id);
            }
            return result;
        }

        public ResultObject<bool> DeleteWellMapping(Guid id)
        {
            var result = new ResultObject<bool>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var mapping = context.WebhookWellMapping.FirstOrDefault(m => m.Id == id);
                if (mapping != null)
                {
                    mapping.IsActive = false;
                    context.WebhookWellMapping.Update(mapping);
                    context.SaveChanges();
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error deleting well mapping {Id}", id);
            }
            return result;
        }

        public ResultObject<WebhookEvent> GetEventByExternalId(Guid providerId, string externalEventId)
        {
            var result = new ResultObject<WebhookEvent>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookEvent
                    .FirstOrDefault(e => e.ProviderId == providerId && e.ExternalEventId == externalEventId);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting event by external id {ExternalEventId}", externalEventId);
            }
            return result;
        }

        public ResultObject<WebhookEvent> SaveEvent(WebhookEvent webhookEvent)
        {
            var result = new ResultObject<WebhookEvent>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);

                // (ProviderId, ExternalEventId) is unique and providers reuse the id when they resend, so a
                // redelivery has to reopen the existing row rather than insert a duplicate key.
                var existing = context.WebhookEvent.FirstOrDefault(
                    e => e.ProviderId == webhookEvent.ProviderId && e.ExternalEventId == webhookEvent.ExternalEventId);

                if (existing != null)
                {
                    existing.EventType = webhookEvent.EventType;
                    existing.ExternalSurveyId = webhookEvent.ExternalSurveyId;
                    existing.ExternalWellId = webhookEvent.ExternalWellId;
                    existing.InternalWellId = webhookEvent.InternalWellId;
                    existing.RawPayload = webhookEvent.RawPayload;
                    existing.Status = webhookEvent.Status;
                    existing.ErrorMessage = webhookEvent.ErrorMessage;
                    existing.ReceivedAt = DateTime.UtcNow;
                    existing.ProcessedAt = null;
                    existing.CorrectionPushedAt = null;
                    context.WebhookEvent.Update(existing);
                    context.SaveChanges();
                    result.Data = existing;
                }
                else
                {
                    context.WebhookEvent.Add(webhookEvent);
                    context.SaveChanges();
                    result.Data = webhookEvent;
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error saving webhook event {Id}", webhookEvent.Id);
            }
            return result;
        }

        public ResultObject<WebhookEvent> UpdateEventStatus(Guid eventId, WebhookEventStatus status, string errorMessage = null)
        {
            var result = new ResultObject<WebhookEvent>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                var evt = context.WebhookEvent.FirstOrDefault(e => e.Id == eventId);
                if (evt != null)
                {
                    evt.Status = status;
                    // Provider response bodies get embedded in exception messages and can exceed the column width.
                    evt.ErrorMessage = errorMessage?.Length > 2000 ? errorMessage.Substring(0, 2000) : errorMessage;
                    if (status == WebhookEventStatus.Processed)
                        evt.ProcessedAt = DateTime.UtcNow;
                    else if (status == WebhookEventStatus.CorrectionPushed)
                        evt.CorrectionPushedAt = DateTime.UtcNow;
                    context.WebhookEvent.Update(evt);
                    context.SaveChanges();
                    result.Data = evt;
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error updating event status {EventId}", eventId);
            }
            return result;
        }

        public ResultObject<List<WebhookEvent>> GetEventsByWell(Guid internalWellId)
        {
            var result = new ResultObject<List<WebhookEvent>>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookEvent
                    .Where(e => e.InternalWellId == internalWellId)
                    .OrderByDescending(e => e.ReceivedAt)
                    .ToList();
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting events for well {WellId}", internalWellId);
            }
            return result;
        }

        /// <summary>
        /// Activity feed for the admin UI: the most recent events across every well under a provider.
        /// RawPayload is deliberately not selected - it is large and unused by the list view.
        /// </summary>
        public ResultObject<List<WebhookEvent>> GetEventsByProvider(Guid providerId, WebhookEventStatus? status = null, int take = 100)
        {
            var result = new ResultObject<List<WebhookEvent>>();
            try
            {
                if (take <= 0 || take > 500)
                    take = 100;

                using var context = new MxSDBContext(_dbInfo);
                var query = context.WebhookEvent.Where(e => e.ProviderId == providerId);
                if (status.HasValue)
                    query = query.Where(e => e.Status == status.Value);

                result.Data = query
                    .OrderByDescending(e => e.ReceivedAt)
                    .Take(take)
                    .Select(e => new WebhookEvent
                    {
                        Id = e.Id,
                        ProviderId = e.ProviderId,
                        ExternalEventId = e.ExternalEventId,
                        EventType = e.EventType,
                        ExternalSurveyId = e.ExternalSurveyId,
                        ExternalWellId = e.ExternalWellId,
                        InternalSurveyId = e.InternalSurveyId,
                        InternalWellId = e.InternalWellId,
                        Status = e.Status,
                        ReceivedAt = e.ReceivedAt,
                        ProcessedAt = e.ProcessedAt,
                        CorrectionPushedAt = e.CorrectionPushedAt,
                        ErrorMessage = e.ErrorMessage
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting events for provider {ProviderId}", providerId);
            }
            return result;
        }

        public ResultObject<WebhookEvent> GetEventBySurveyId(Guid internalSurveyId)
        {
            var result = new ResultObject<WebhookEvent>();
            try
            {
                using var context = new MxSDBContext(_dbInfo);
                result.Data = context.WebhookEvent
                    .FirstOrDefault(e => e.InternalSurveyId == internalSurveyId);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error getting event for survey {SurveyId}", internalSurveyId);
            }
            return result;
        }
    }
}
