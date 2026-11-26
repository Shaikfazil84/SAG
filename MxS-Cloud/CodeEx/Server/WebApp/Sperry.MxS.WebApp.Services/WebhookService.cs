using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Webhook;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

namespace Sperry.MxS.WebApp.Services
{
    public class WebhookService : IWebhookService
    {
        // ToolHub caps a trajectory-points request at 5,000.
        private const int MaxTrajectoryPoints = 5000;

        private readonly ILogger _logger;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSProcessorCommunicator _processorCommunicator;
        private readonly IMxSWellService _wellService;
        private readonly IMxSIfsService _ifsService;
        private readonly HttpClient _httpClient;

        public WebhookService(
            ILoggerFactory loggerFactory,
            IMxSDataProviderCommunicator dataProviderCommunicator,
            IMxSProcessorCommunicator processorCommunicator,
            IMxSWellService wellService,
            IMxSIfsService ifsService,
            HttpClient httpClient)
        {
            _logger = loggerFactory.CreateLogger<WebhookService>();
            _dataProviderCommunicator = dataProviderCommunicator;
            _processorCommunicator = processorCommunicator;
            _wellService = wellService;
            _ifsService = ifsService;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Standard Webhooks HMAC-SHA256 signature verification.
        /// </summary>
        public bool VerifySignature(
 string rawBody,
 string webhookId,
 string webhookTimestamp,
 string webhookSignature,
 string signingSecret)
        {
            _logger.LogWarning("========== WEBHOOK SIGNATURE VALIDATION START ==========");

            if (string.IsNullOrEmpty(rawBody))
            {
                _logger.LogWarning("Signature validation failed: rawBody is null or empty.");
                return false;
            }

            if (string.IsNullOrEmpty(webhookId))
            {
                _logger.LogWarning("Signature validation failed: webhookId is null or empty.");
                return false;
            }

            if (string.IsNullOrEmpty(webhookTimestamp))
            {
                _logger.LogWarning("Signature validation failed: webhookTimestamp is null or empty.");
                return false;
            }

            if (string.IsNullOrEmpty(webhookSignature))
            {
                _logger.LogWarning("Signature validation failed: webhookSignature is null or empty.");
                return false;
            }

            if (string.IsNullOrEmpty(signingSecret))
            {
                _logger.LogWarning("Signature validation failed: signingSecret is null or empty.");
                return false;
            }

            _logger.LogWarning("WebhookId: {WebhookId}", webhookId);
            _logger.LogWarning("WebhookTimestamp: {WebhookTimestamp}", webhookTimestamp);
            _logger.LogWarning("WebhookSignature Header: {WebhookSignature}", webhookSignature);

            if (!long.TryParse(webhookTimestamp, out long timestamp))
            {
                _logger.LogWarning(
                "Signature validation failed. Invalid timestamp format: {Timestamp}",
                webhookTimestamp);

                return false;
            }

            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long difference = Math.Abs(now - timestamp);

            _logger.LogWarning(
            "Timestamp details -> CurrentUnixTime={CurrentUnixTime}, WebhookUnixTime={WebhookUnixTime}, DifferenceSeconds={DifferenceSeconds}",
            now,
            timestamp,
            difference);

            if (difference > 300)
            {
                _logger.LogWarning(
                "Signature validation failed. Timestamp difference exceeds 5 minutes.");
                return false;
            }

            string secretBase64 = signingSecret.StartsWith("whsec_")
            ? signingSecret.Substring(6)
            : signingSecret;

            _logger.LogWarning(
            "SigningSecretStartsWithPrefix={HasPrefix}",
            signingSecret.StartsWith("whsec_"));

            _logger.LogWarning(
            "SecretBase64Length={Length}",
            secretBase64.Length);

            byte[] key;

            try
            {
                key = Convert.FromBase64String(secretBase64);

                _logger.LogWarning(
                "Decoded Secret Key Length={KeyLengthBytes}",
                key.Length);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                "Failed to decode signing secret.");

                return false;
            }

            _logger.LogWarning("RawBody Length={Length}", rawBody.Length);

            _logger.LogWarning("RawBody:");
            _logger.LogWarning(rawBody);

            var bodyHash = Convert.ToBase64String(
            SHA256.HashData(Encoding.UTF8.GetBytes(rawBody)));

            _logger.LogWarning("RawBody SHA256={BodyHash}", bodyHash);

            string signedContent =
            $"{webhookId}.{webhookTimestamp}.{rawBody}";

            _logger.LogWarning("SignedContent Length={Length}", signedContent.Length);

            _logger.LogWarning("SignedContent:");
            _logger.LogWarning(signedContent);

            var signedContentHash = Convert.ToBase64String(
            SHA256.HashData(Encoding.UTF8.GetBytes(signedContent)));

            _logger.LogWarning(
            "SignedContent SHA256={SignedContentHash}",
            signedContentHash);

            using var hmac = new HMACSHA256(key);

            byte[] hash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(signedContent));

            string expected = "v1," + Convert.ToBase64String(hash);

            _logger.LogWarning("Expected Signature={ExpectedSignature}", expected);

            string[] candidates = webhookSignature.Split(' ');

            _logger.LogWarning(
            "Received Signature Count={Count}",
            candidates.Length);

            foreach (var candidate in candidates)
            {
                string actual = candidate.Trim();

                _logger.LogWarning(
                "Comparing Signature -> Expected={Expected}, Actual={Actual}",
                expected,
                actual);

                byte[] a = Encoding.UTF8.GetBytes(expected);
                byte[] b = Encoding.UTF8.GetBytes(actual);

                _logger.LogWarning(
                "ExpectedLength={ExpectedLength}, ActualLength={ActualLength}",
                a.Length,
                b.Length);

                if (a.Length == b.Length &&
                CryptographicOperations.FixedTimeEquals(a, b))
                {
                    _logger.LogWarning(
                    "Signature validation SUCCESS.");

                    return true;
                }

                _logger.LogWarning(
                "Signature mismatch. Expected={ExpectedSignature}, Actual={ActualSignature}",
                expected,
                actual);
            }

            _logger.LogWarning(
            "Signature validation failed. No matching signature found.");

            _logger.LogWarning("========== WEBHOOK SIGNATURE VALIDATION END ==========");

            return false;
        }

        // Provider CRUD — the read-by-code/id routes stay tokenless because the inbound webhook and the
        // correction push have no signed-in user; the rest carry the admin's token.
        public ResultObject<WebhookProvider> GetProviderByCode(string code)
            => _dataProviderCommunicator.GetServerResponse<WebhookProvider>($"{DataProviderRouteConstants.GetWebhookProviderByCode}?code={Uri.EscapeDataString(code ?? string.Empty)}");

        public ResultObject<WebhookProvider> GetProviderById(Guid id)
            => _dataProviderCommunicator.GetServerResponse<WebhookProvider>($"{DataProviderRouteConstants.GetWebhookProviderById}?id={id}");

        public ResultObject<List<WebhookProvider>> GetAllProviders(string accessToken = "")
            => _dataProviderCommunicator.GetServerResponse<List<WebhookProvider>>(DataProviderRouteConstants.GetAllWebhookProviders, accessToken);

        public ResultObject<WebhookProvider> SaveProvider(WebhookProvider provider, string accessToken = "")
            => _dataProviderCommunicator.PostToServer<WebhookProvider>(DataProviderRouteConstants.SaveWebhookProvider, provider, accessToken);

        public ResultObject<bool> DeleteProvider(Guid id, string accessToken = "")
            => _dataProviderCommunicator.DeleteFromServer<bool>($"{DataProviderRouteConstants.DeleteWebhookProvider}?id={id}", accessToken);

        // Well mapping CRUD
        public ResultObject<WebhookWellMapping> GetWellMapping(Guid providerId, string externalWellId)
            => _dataProviderCommunicator.GetServerResponse<WebhookWellMapping>(
                $"{DataProviderRouteConstants.GetWebhookWellMapping}?providerId={providerId}&externalWellId={Uri.EscapeDataString(externalWellId ?? string.Empty)}");

        public ResultObject<List<WebhookWellMapping>> GetWellMappingsByProvider(Guid providerId, string accessToken = "")
            => _dataProviderCommunicator.GetServerResponse<List<WebhookWellMapping>>(
                $"{DataProviderRouteConstants.GetWebhookWellMappingsByProvider}?providerId={providerId}", accessToken);

        public ResultObject<WebhookWellMapping> SaveWellMapping(WebhookWellMapping mapping, string accessToken = "")
            => _dataProviderCommunicator.PostToServer<WebhookWellMapping>(DataProviderRouteConstants.SaveWebhookWellMapping, mapping, accessToken);

        // Tokenless by design: the inbound webhook has no signed-in user. Write-once, single column.
        public ResultObject<bool> SetWellMappingWellbore(Guid mappingId, string externalWellboreId)
            => _dataProviderCommunicator.PostToServer<bool>(
                $"{DataProviderRouteConstants.SetWebhookWellMappingWellbore}?mappingId={mappingId}&externalWellboreId={Uri.EscapeDataString(externalWellboreId ?? string.Empty)}", new { });

        public ResultObject<bool> DeleteWellMapping(Guid id, string accessToken = "")
            => _dataProviderCommunicator.DeleteFromServer<bool>($"{DataProviderRouteConstants.DeleteWebhookWellMapping}?id={id}", accessToken);

        // Event operations
        public ResultObject<WebhookEvent> GetEventByExternalId(Guid providerId, string externalEventId)
            => _dataProviderCommunicator.GetServerResponse<WebhookEvent>(
                $"{DataProviderRouteConstants.GetWebhookEventByExternalId}?providerId={providerId}&externalEventId={Uri.EscapeDataString(externalEventId ?? string.Empty)}");

        public ResultObject<WebhookEvent> SaveEvent(WebhookEvent webhookEvent)
            => _dataProviderCommunicator.PostToServer<WebhookEvent>(DataProviderRouteConstants.SaveWebhookEvent, webhookEvent);

        public ResultObject<WebhookEvent> UpdateEventStatus(Guid eventId, WebhookEventStatus status, string errorMessage = null)
            => _dataProviderCommunicator.PostToServer<WebhookEvent>(
                $"{DataProviderRouteConstants.UpdateWebhookEventStatus}?eventId={eventId}&status={status}&errorMessage={Uri.EscapeDataString(errorMessage ?? string.Empty)}", new { });

        public ResultObject<List<WebhookEvent>> GetEventsByWell(Guid internalWellId)
            => _dataProviderCommunicator.GetServerResponse<List<WebhookEvent>>(
                $"{DataProviderRouteConstants.GetWebhookEventsByWell}?internalWellId={internalWellId}");

        public ResultObject<List<WebhookEvent>> GetEventsByProvider(Guid providerId, WebhookEventStatus? status = null, int take = 100, string accessToken = "")
            => _dataProviderCommunicator.GetServerResponse<List<WebhookEvent>>(
                $"{DataProviderRouteConstants.GetWebhookEventsByProvider}?providerId={providerId}&take={take}"
                + (status.HasValue ? $"&status={status.Value}" : string.Empty), accessToken);

        public ResultObject<WebhookEvent> GetEventBySurveyId(Guid internalSurveyId, string accessToken = "")
            => _dataProviderCommunicator.GetServerResponse<WebhookEvent>(
                $"{DataProviderRouteConstants.GetWebhookEventBySurveyId}?internalSurveyId={internalSurveyId}", accessToken);

        /// <summary>
        /// Pushes corrected survey values back to the external provider's API.
        /// </summary>
        public ResultObject<bool> PushCorrectionToProvider(Guid providerId, string externalWellId, string externalSurveyId, object correctionPayload)
        {
            var result = new ResultObject<bool>();
            try
            {
                var providerResult = GetProviderById(providerId);
                if (providerResult.Data == null)
                {
                    result.AddError("Provider not found");
                    _logger.LogWarning("[WebhookPush] STEP 9 ABORT: provider {ProviderId} not found", providerId);
                    return result;
                }

                var provider = providerResult.Data;
                _logger.LogWarning("[WebhookPush] STEP 9 OK: provider={Provider} code={Code} baseUrl={BaseUrl} pattern={Pattern} apiKeySet={HasKey}",
                    provider.Name, provider.Code, provider.BaseApiUrl, provider.CorrectionEndpointPattern, !string.IsNullOrEmpty(provider.ApiKey));

                string path = provider.CorrectionEndpointPattern
                    .Replace("{wellId}", externalWellId)
                    .Replace("{surveyId}", externalSurveyId)
                    .TrimStart('/');

                // The pattern may or may not repeat the /api/v1 segment that GetApiBase guarantees.
                if (path.StartsWith("api/v1/", StringComparison.OrdinalIgnoreCase))
                    path = path.Substring("api/v1/".Length);

                string fullUrl = GetApiBase(provider) + "/" + path;
                _logger.LogWarning("[WebhookPush] STEP 10: resolved URL {Url} (externalWellId={WellId}, externalSurveyId={SurveyId})",
                    fullUrl, externalWellId, externalSurveyId);

                var request = new HttpRequestMessage(HttpMethod.Post, fullUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", provider.ApiKey);
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(correctionPayload);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogWarning("[WebhookPush] STEP 11: POST body={Body}", json);

                var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();

                if (response.IsSuccessStatusCode)
                {
                    result.Data = true;
                    _logger.LogWarning("[WebhookPush] STEP 12 SUCCESS: {Status} from {Provider} for survey {SurveyId}",
                        (int)response.StatusCode, provider.Name, externalSurveyId);
                }
                else
                {
                    string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    result.AddError($"Provider returned {(int)response.StatusCode}: {responseBody}");
                    _logger.LogWarning("[WebhookPush] STEP 12 REJECTED: {Status} from {Provider} for survey {SurveyId}. Response: {Body}",
                        (int)response.StatusCode, provider.Name, externalSurveyId, responseBody);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "[WebhookPush] STEP 12 EXCEPTION while pushing to provider {ProviderId} for survey {SurveyId}", providerId, externalSurveyId);
            }
            return result;
        }

        public ResultObject<Well> GetCompressedWell(Guid wellId)
        {
            var result = new ResultObject<Well>();
            try
            {
                // Uses the cache-first path; falls back to DataProvider when not cached
                var zipped = _wellService.GetWell(string.Empty, wellId);
                if (zipped?.Data != null)
                    result.Data = GZipCompression.DecompressAndDeserialize<Well>(zipped.Data);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error loading well {WellId}", wellId);
            }
            return result;
        }

        public ResultObject<List<ProviderWellInfo>> GetProviderWells(Guid providerId)
        {
            var result = new ResultObject<List<ProviderWellInfo>>();
            try
            {
                var providerResult = GetProviderById(providerId);
                if (providerResult.Data == null)
                {
                    result.AddError("Provider not found");
                    return result;
                }

                var provider = providerResult.Data;
                var wells = new List<ProviderWellInfo>();
                const int pageSize = 100;
                int offset = 0;

                string apiBase = GetApiBase(provider);

                // ToolHub paginates by offset/limit/total (under data.wells), capped to guard against a runaway loop.
                for (int page = 0; page < 50; page++)
                {
                    string url = apiBase + $"/wells?limit={pageSize}&offset={offset}";
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", provider.ApiKey);

                    var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                    string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (!response.IsSuccessStatusCode)
                    {
                        result.AddError($"Provider returned {(int)response.StatusCode}: {body}");
                        return result;
                    }

                    var json = JToken.Parse(body);
                    var dataNode = json["data"];
                    // Different provider APIs wrap the array under different keys; try the common ones before giving up.
                    var items = (dataNode?["wells"] as JArray) ?? (dataNode as JArray) ?? (json["wells"] as JArray)
                        ?? (json["items"] as JArray) ?? (json["results"] as JArray) ?? (json as JArray) ?? new JArray();
                    foreach (var item in items)
                    {
                        wells.Add(new ProviderWellInfo
                        {
                            ExternalId = item.Value<string>("id") ?? item.Value<string>("external_id"),
                            Name = item.Value<string>("name")
                        });
                    }

                    int? total = dataNode?.Value<int?>("total") ?? json.Value<int?>("total");
                    offset += items.Count;
                    if (items.Count < pageSize || !total.HasValue || offset >= total.Value)
                        break;
                }

                result.Data = wells;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error fetching wells from provider {ProviderId}", providerId);
            }
            return result;
        }

        public ResultObject ProcessSurveyAccepted(WebhookProvider provider, JObject payload, string eventId, string rawBody)
        {
            var result = new ResultObject();

            // Dedup check
            var existingEvent = GetEventByExternalId(provider.Id, eventId);
            if (existingEvent.Data != null && existingEvent.Data.Status == WebhookEventStatus.Processed)
            {
                _logger.LogInformation("[Webhook] Duplicate event, already processed. EventId={EventId}", eventId);
                return result;
            }

            string externalWellId = payload.SelectToken("well.id")?.Value<string>();
            string externalSurveyId = payload.SelectToken("survey.id")?.Value<string>();

            var mappingResult = GetWellMapping(provider.Id, externalWellId);
            var mapping = mappingResult.Data;

            var webhookEvent = new WebhookEvent
            {
                ProviderId = provider.Id,
                ExternalEventId = eventId,
                EventType = "survey.accepted",
                ExternalSurveyId = externalSurveyId,
                ExternalWellId = externalWellId,
                InternalWellId = mapping?.InternalWellId,
                RawPayload = rawBody,
                Status = mapping != null ? WebhookEventStatus.Received : WebhookEventStatus.Skipped,
                ErrorMessage = mapping == null ? "No well mapping configured" : null
            };

            // A resend reuses the provider's event id, so SaveEvent updates the existing row and returns it.
            var savedEvent = SaveEvent(webhookEvent);
            if (savedEvent?.Data == null)
            {
                _logger.LogWarning("[Webhook] Could not persist survey.accepted event {EventId}: {Error}. No correction can be pushed for this survey.",
                    eventId, savedEvent?.Message);
                result.AddError(savedEvent?.Message ?? "Failed to save webhook event");
                return result;
            }
            webhookEvent = savedEvent.Data;

            if (mapping == null)
            {
                _logger.LogWarning("[Webhook] No well mapping for external well {ExternalWellId}, skipping processing.", externalWellId);
                return result;
            }

            CaptureWellboreId(mapping, payload.SelectToken("survey")?.Value<string>("wellbore_id"));

            try
            {
                var importResult = BuildImportSurveyResult(payload);

                string route = MxSProcessorEndPointConstants.ThirdPartySubmitSurveys
                    .Replace("{wellId}", mapping.InternalWellId.ToString());

                var submitResult = _processorCommunicator.PostToServer<bool>(route, importResult);

                if (submitResult != null && submitResult.Success)
                {
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Processed);
                }
                else
                {
                    string err = submitResult?.Message ?? "No response from processor";
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Failed, err);
                    result.AddError(err);
                }
            }
            catch (Exception ex)
            {
                UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Failed, ex.Message);
                _logger.LogError(ex, "[Webhook] Error processing survey.accepted event {EventId}", eventId);
                result.AddException(ex);
            }

            return result;
        }

        /// <summary>
        /// Handles continuous_measurement.recorded: pairs continuous_inclination/continuous_azimuth
        /// readings sharing the same measured_at/measured_depth and submits each pair as a realtime IFS row,
        /// using the well's currently active IFS session (most recently processed/created) for RunNumber and LimitConfig.
        /// </summary>
        public ResultObject ProcessContinuousMeasurement(WebhookProvider provider, JObject payload, string eventId, string rawBody)
        {
            var result = new ResultObject();

            var existingEvent = GetEventByExternalId(provider.Id, eventId);
            if (existingEvent.Data != null && existingEvent.Data.Status == WebhookEventStatus.Processed)
            {
                _logger.LogInformation("[Webhook] Duplicate continuous_measurement event, already processed. EventId={EventId}", eventId);
                return result;
            }

            string externalWellId = payload.SelectToken("well.id")?.Value<string>();

            var mappingResult = GetWellMapping(provider.Id, externalWellId);
            var mapping = mappingResult.Data;

            var webhookEvent = new WebhookEvent
            {
                ProviderId = provider.Id,
                ExternalEventId = eventId,
                EventType = payload.Value<string>("type") ?? "continuous_measurement.recorded",
                ExternalWellId = externalWellId,
                InternalWellId = mapping?.InternalWellId,
                RawPayload = rawBody,
                Status = mapping != null ? WebhookEventStatus.Received : WebhookEventStatus.Skipped,
                ErrorMessage = mapping == null ? "No well mapping configured" : null
            };

            var savedEvent = SaveEvent(webhookEvent);
            if (savedEvent?.Data == null)
            {
                _logger.LogWarning("[Webhook] Could not persist continuous_measurement event {EventId}: {Error}", eventId, savedEvent?.Message);
                result.AddError(savedEvent?.Message ?? "Failed to save webhook event");
                return result;
            }
            webhookEvent = savedEvent.Data;

            if (mapping == null)
            {
                _logger.LogWarning("[Webhook] No well mapping for external well {ExternalWellId}, skipping continuous measurement.", externalWellId);
                return result;
            }

            // Continuous payloads carry the wellbore too, so wells that never send surveys still get one.
            CaptureWellboreId(mapping, payload.SelectToken("wellbore")?.Value<string>("id")
                ?? payload.SelectToken("measurements[0]")?.Value<string>("wellbore_id"));

            try
            {
                var measurements = payload.SelectToken("measurements") as JArray;
                if (measurements == null || measurements.Count == 0)
                {
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Skipped, "No measurements in payload");
                    return result;
                }

                // Prefer the well's active IFS session (same run normal surveys land on). When there is none,
                // DataProvider.StoreIfsRealtimeRow creates one from the RunNumber + LimitConfig sent below.
                var sessionsResult = _ifsService.GetIfsSessionsByWell(string.Empty, mapping.InternalWellId, null);
                var session = sessionsResult.Data?
                    .OrderByDescending(s => s.LastProcessedDate ?? s.CreatedDate)
                    .FirstOrDefault();

                string runNumber = session?.Run?.RunNumber
                    ?? payload.SelectToken("measurements[0].run_number")?.Value<string>()
                    ?? payload.SelectToken("run_number")?.Value<string>()
                    ?? GetLatestRunNumber(mapping.InternalWellId);

                if (string.IsNullOrWhiteSpace(runNumber))
                {
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Failed, "No run found for well; cannot create an IFS session");
                    _logger.LogWarning("[WebhookPush] No run resolved for well {WellId}, cannot process continuous measurement.", mapping.InternalWellId);
                    return result;
                }

                var limitConfig = session != null
                    ? new IfsLimitConfig
                    {
                        IncDiffLimit = session.IncDiffLimit,
                        DepthIncrement = session.DepthIncrement,
                        MinNMeas = session.MinNMeas,
                        StartDepth = session.StartDepth,
                        TieMWD = session.TieMWD,
                        UseAngDiffFilter = session.UseAngDiffFilter
                    }
                    : DefaultIfsLimitConfig();

                _logger.LogWarning("[WebhookPush] Continuous measurement for well {WellId}: run={RunNumber}, existingSession={HasSession}",
                    mapping.InternalWellId, runNumber, session != null);

                // Pair inclination/azimuth readings sharing the same measured_at + measured_depth
                var groupedMeasurements = measurements
                    .Select(m => new
                    {
                        Type = m.Value<string>("measurement_type"),
                        MeasuredAt = m.Value<DateTime?>("measured_at"),
                        MeasuredDepth = m.Value<double?>("measured_depth"),
                        Value = m.Value<double?>("value"),
                        Unit = m.Value<string>("unit"),
                        DepthUnit = m.Value<string>("measured_depth_unit")
                    })
                    .Where(m => m.MeasuredAt.HasValue && m.MeasuredDepth.HasValue)
                    .GroupBy(m => new { m.MeasuredAt, m.MeasuredDepth });

                // The provider tags both units and tells integrators to read them rather than assume.
                // IFS works in degrees and feet, so anything else has to be rejected, not silently ingested.
                var badUnits = measurements
                    .Select(m => new { Unit = m.Value<string>("unit"), DepthUnit = m.Value<string>("measured_depth_unit") })
                    .Where(u => (!string.IsNullOrEmpty(u.Unit) && !string.Equals(u.Unit, "deg", StringComparison.OrdinalIgnoreCase))
                             || (!string.IsNullOrEmpty(u.DepthUnit) && !string.Equals(u.DepthUnit, "ft", StringComparison.OrdinalIgnoreCase)))
                    .Select(u => $"unit={u.Unit ?? "<null>"}/depthUnit={u.DepthUnit ?? "<null>"}")
                    .Distinct()
                    .ToList();
                if (badUnits.Count > 0)
                {
                    string err = $"Unsupported measurement units: {string.Join(", ", badUnits)}. Expected deg and ft.";
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Failed, err);
                    _logger.LogWarning("[Webhook] {Error} Well={WellId}", err, mapping.InternalWellId);
                    result.AddError(err);
                    return result;
                }

                bool anyFailed = false;
                foreach (var group in groupedMeasurements)
                {
                    double? inc = group.FirstOrDefault(m => m.Type == "continuous_inclination")?.Value;
                    double? az = group.FirstOrDefault(m => m.Type == "continuous_azimuth")?.Value;
                    if (!inc.HasValue)
                    {
                        continue; // IFS rows require Inc; skip a lone azimuth reading with no matching inclination
                    }

                    var rowRequest = new IfsRealtimeRowRequest
                    {
                        WellInfo = new IfsWellInfo
                        {
                            WellId = mapping.InternalWellId,
                            RunNumber = runNumber
                        },
                        LimitConfig = limitConfig,
                        Depth = group.Key.MeasuredDepth.Value,
                        Inc = inc.Value,
                        Az = az,
                        DateTime = group.Key.MeasuredAt.Value,
                        StoreInputData = true
                    };

                    // Third-party wells have no ADI InsiteWellId, so resolve by the mapped well's GUID.
                    var rowResult = _ifsService.ProcessRealtimeIfsRow(string.Empty, rowRequest, resolveByWellId: true);
                    if (rowResult == null || !rowResult.Success)
                    {
                        anyFailed = true;
                        _logger.LogWarning("[Webhook] Failed to process continuous measurement row for well {WellId} at depth {Depth}: {Error}",
                            mapping.InternalWellId, group.Key.MeasuredDepth, rowResult?.Message);
                    }
                }

                UpdateEventStatus(webhookEvent.Id,
                    anyFailed ? WebhookEventStatus.Failed : WebhookEventStatus.Processed,
                    anyFailed ? "One or more measurement rows failed to process" : null);

                // The IFS stations computed from these readings are ours, not surveys ToolHub delivered,
                // so they go back as trajectory points rather than corrections.
                PushTrajectoryPoints(provider, mapping);
            }
            catch (Exception ex)
            {
                UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.Failed, ex.Message);
                _logger.LogError(ex, "[Webhook] Error processing continuous_measurement event {EventId}", eventId);
                result.AddException(ex);
            }

            return result;
        }

        /// <summary>
        /// Uploads the IFS-computed stations for a well as trajectory points. Only stations MaxSurvey
        /// derived are eligible: a station ToolHub delivered as a survey must go back as a correction,
        /// otherwise ToolHub would hold two surveys at the same depth.
        /// </summary>
        public ResultObject<bool> PushTrajectoryPoints(WebhookProvider provider, WebhookWellMapping mapping)
        {
            var result = new ResultObject<bool>();
            try
            {
                if (provider == null || mapping == null)
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T0 ABORT: hasProvider={HasProvider} hasMapping={HasMapping}",
                        provider != null, mapping != null);
                    result.AddError("Provider or well mapping missing");
                    return result;
                }

                _logger.LogWarning("[TrajectoryPush] STEP T1 ENTRY. Provider={Provider} WellId={WellId} ExternalWellId={ExternalWellId} WellboreId={WellboreId} DepthUnit={DepthUnit}",
                    provider.Name, mapping.InternalWellId, mapping.ExternalWellId, mapping.ExternalWellboreId, mapping.DepthUnit ?? "<unset>");

                if (string.IsNullOrWhiteSpace(mapping.ExternalWellboreId))
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T1 ABORT: no wellbore id captured for mapping {MappingId} (well {WellId}). It is read from a survey payload, so none have arrived yet.",
                        mapping.Id, mapping.InternalWellId);
                    result.AddError("No external wellbore id captured for this well mapping");
                    return result;
                }

                var sessionsResult = _ifsService.GetIfsSessionsByWell(string.Empty, mapping.InternalWellId, null);
                var sessions = sessionsResult?.Data ?? new List<IfsSession>();

                // Pick the approved session, not simply the newest: an arriving measurement creates an empty
                // Accumulating session whose CreatedDate outranks the approved session's LastProcessedDate.
                var session = sessions
                    .Where(s => s.IsApproved && !s.IsStale)
                    .OrderByDescending(s => s.LastProcessedDate ?? s.CreatedDate)
                    .FirstOrDefault();

                if (session == null)
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T2 ABORT: well {WellId} has no approved IFS session. {Count} session(s): {Sessions}",
                        mapping.InternalWellId, sessions.Count,
                        string.Join(" | ", sessions.Select(s => $"{s.Id}/Run={s.Run?.RunNumber}/Status={s.Status}/Approved={s.IsApproved}/Stale={s.IsStale}")));
                    result.AddError("No approved IFS session for this well");
                    return result;
                }
                _logger.LogWarning("[TrajectoryPush] STEP T2 OK: session {SessionId} Run={Run} Status={Status} IsApproved={IsApproved} IsStale={IsStale} LastProcessed={LastProcessed:O}",
                    session.Id, session.Run?.RunNumber, session.Status, session.IsApproved, session.IsStale, session.LastProcessedDate);

                var resultsResponse = _ifsService.GetIfsResults(string.Empty, session.Id);
                var finalSurvey = resultsResponse?.Data?.Results?.FinalSurvey;
                if (finalSurvey == null || finalSurvey.Count == 0)
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T3 ABORT: IFS session {SessionId} has no Final Survey rows. Error: {Error}",
                        session.Id, resultsResponse?.Message);
                    result.AddError("IFS session has no results");
                    return result;
                }
                _logger.LogWarning("[TrajectoryPush] STEP T3 OK: {Total} Final Survey row(s), {Mwd} flagged IsMwdStation. Depth range {MinDepth}..{MaxDepth}",
                    finalSurvey.Count, finalSurvey.Count(s => s.IsMwdStation),
                    finalSurvey.Min(s => s.Depth), finalSurvey.Max(s => s.Depth));

                var points = BuildTrajectoryPoints(finalSurvey, out var skips);
                _logger.LogWarning("[TrajectoryPush] STEP T4: {Eligible} eligible point(s). Skipped -> mwdStation={Mwd} nullAzimuth={NullAz} badInclination={BadInc} duplicateDepth={DupDepth}",
                    points.Count, skips.MwdStation, skips.NullAzimuth, skips.BadInclination, skips.DuplicateDepth);

                // An empty list is ToolHub's "withdraw everything" signal, so never send one by accident.
                if (points.Count == 0)
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T4 ABORT: no eligible stations for well {WellId}. Not sending an empty list, which would withdraw existing points.",
                        mapping.InternalWellId);
                    result.AddError("No eligible trajectory points to upload");
                    return result;
                }

                if (points.Count > MaxTrajectoryPoints)
                {
                    // Truncating would drop depths from the list, and ToolHub deletes anything missing.
                    _logger.LogWarning("[TrajectoryPush] STEP T4 ABORT: {Count} points exceeds the {Max} per-request limit for well {WellId}",
                        points.Count, MaxTrajectoryPoints, mapping.InternalWellId);
                    result.AddError($"Trajectory point count {points.Count} exceeds the {MaxTrajectoryPoints} limit");
                    return result;
                }

                string url = $"{GetApiBase(provider)}/wells/{mapping.ExternalWellId}/wellbores/{mapping.ExternalWellboreId}/trajectory-points";
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(new Dictionary<string, object> { ["points"] = points });

                _logger.LogWarning("[TrajectoryPush] STEP T5: PUT {Url}", url);
                _logger.LogWarning("[TrajectoryPush] STEP T5 body={Body}", json);

                var request = new HttpRequestMessage(HttpMethod.Put, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", provider.ApiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if (response.IsSuccessStatusCode)
                {
                    result.Data = true;
                    _logger.LogWarning("[TrajectoryPush] STEP T6 SUCCESS: {Status} for well {WellId}. Response: {Body}",
                        (int)response.StatusCode, mapping.InternalWellId, responseBody);
                    RecordTrajectoryPush(provider, mapping, json, true, $"{(int)response.StatusCode}: {responseBody}");
                }
                else
                {
                    result.AddError($"Provider returned {(int)response.StatusCode}: {responseBody}");
                    _logger.LogWarning("[TrajectoryPush] STEP T6 REJECTED: {Status} for well {WellId}. Response: {Body}",
                        (int)response.StatusCode, mapping.InternalWellId, responseBody);
                    RecordTrajectoryPush(provider, mapping, json, false, $"{(int)response.StatusCode}: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "[TrajectoryPush] EXCEPTION pushing trajectory points for well {WellId}", mapping?.InternalWellId);
            }
            return result;
        }

        /// <summary>
        /// Mirrors a trajectory upload into the event log so the Activity view shows it alongside the
        /// correction pushes. One row per well mapping, refreshed in place: an approved well pushes on
        /// every continuous-measurement arrival, so a row per push would swamp the table.
        /// Recorded only for attempts that actually reached the provider; aborts stay in the logs.
        /// </summary>
        private void RecordTrajectoryPush(WebhookProvider provider, WebhookWellMapping mapping, string sentBody, bool success, string response)
        {
            try
            {
                // Status is CorrectionPushed or Failed, both of which PushDefinitiveCorrections skips,
                // so this row can never be mistaken for a survey awaiting a correction.
                var pushEvent = new WebhookEvent
                {
                    ProviderId = provider.Id,
                    ExternalEventId = $"trajectory-push-{mapping.Id}",
                    EventType = "trajectory.points.pushed",
                    ExternalWellId = mapping.ExternalWellId,
                    InternalWellId = mapping.InternalWellId,
                    RawPayload = sentBody,
                    Status = success ? WebhookEventStatus.CorrectionPushed : WebhookEventStatus.Failed,
                    ErrorMessage = success ? null : response
                };

                var saved = SaveEvent(pushEvent);
                if (saved?.Data == null)
                    _logger.LogWarning("[TrajectoryPush] Could not record the push in the event log for well {WellId}: {Error}",
                        mapping.InternalWellId, saved?.Message);
            }
            catch (Exception ex)
            {
                // Visibility must never break a push that already succeeded.
                _logger.LogError(ex, "[TrajectoryPush] Error recording the push in the event log for well {WellId}", mapping.InternalWellId);
            }
        }

        /// <summary>
        /// Finds the provider/mapping a MaxSurvey well is wired to and pushes its approved IFS stations.
        /// Used by the IFS approval hook, which only knows the internal well id.
        /// </summary>
        public ResultObject<bool> PushTrajectoryPointsForWell(Guid internalWellId, string accessToken = "")
        {
            var result = new ResultObject<bool>();
            try
            {
                var providers = GetAllProviders(accessToken)?.Data;
                if (providers == null || providers.Count == 0)
                {
                    // Expected whenever the integration is simply not in use, so it stays out of telemetry.
                    _logger.LogDebug("[TrajectoryPush] No webhook providers configured; nothing to push for well {WellId}", internalWellId);
                    result.AddError("No webhook providers configured");
                    return result;
                }

                foreach (var provider in providers.Where(p => p.IsActive))
                {
                    var mapping = GetWellMappingsByProvider(provider.Id, accessToken)?.Data?
                        .FirstOrDefault(m => m.InternalWellId == internalWellId && m.IsActive);
                    if (mapping == null)
                        continue;

                    return PushTrajectoryPoints(provider, mapping);
                }

                // Not an error: most wells are not wired to a provider at all.
                _logger.LogDebug("[TrajectoryPush] Well {WellId} has no active mapping on any provider", internalWellId);
                result.AddError("No active webhook well mapping for this well");
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "[TrajectoryPush] EXCEPTION resolving the provider mapping for well {WellId}", internalWellId);
            }
            return result;
        }

        /// <summary>
        /// Maps eligible IFS stations onto ToolHub's trajectory point schema. md/inclination/azimuth are
        /// required and unknown fields are rejected, so a station without an azimuth cannot be sent at all.
        /// Lengths are passed through unconverted: IFS stores feet and ToolHub stores what it receives.
        /// </summary>
        private static List<Dictionary<string, object>> BuildTrajectoryPoints(List<IfsFinalSurvey> finalSurvey, out TrajectorySkipCounts skips)
        {
            skips = new TrajectorySkipCounts();
            var points = new List<Dictionary<string, object>>();
            var seenDepths = new HashSet<double>();

            foreach (var station in finalSurvey.OrderBy(s => s.Depth))
            {
                // A station ToolHub delivered belongs on the corrections path, not here.
                if (station.IsMwdStation)
                {
                    skips.MwdStation++;
                    continue;
                }

                if (!station.AzFinal.HasValue)
                {
                    skips.NullAzimuth++;
                    continue;
                }

                if (station.IncFinal < 0 || station.IncFinal > 180)
                {
                    skips.BadInclination++;
                    continue;
                }

                // ToolHub identifies a point by md rounded to 0.01 and rejects two points at the same depth.
                double md = Math.Round(station.Depth, 2);
                if (!seenDepths.Add(md))
                {
                    skips.DuplicateDepth++;
                    continue;
                }

                var point = new Dictionary<string, object>
                {
                    ["md"] = md,
                    ["inclination"] = station.IncFinal,
                    ["azimuth"] = NormalizeAzimuth(station.AzFinal.Value)
                };
                AddIfNotNull(point, "tvd", station.TVD);
                AddIfNotNull(point, "northing", station.North);
                AddIfNotNull(point, "easting", station.East);
                points.Add(point);
            }

            return points;
        }

        /// <summary>
        /// Why stations were left out of a trajectory upload, so an empty or short list can be explained
        /// from the logs alone.
        /// </summary>
        private class TrajectorySkipCounts
        {
            public int MwdStation { get; set; }
            public int NullAzimuth { get; set; }
            public int BadInclination { get; set; }
            public int DuplicateDepth { get; set; }
        }

        // ToolHub requires 0 <= azimuth < 360.
        private static double NormalizeAzimuth(double azimuth) => ((azimuth % 360) + 360) % 360;

        /// <summary>
        /// Records the provider's wellbore id on the mapping the first time a payload carries one, so
        /// trajectory points have somewhere to go. Failing to store it must not fail the event.
        /// </summary>
        private void CaptureWellboreId(WebhookWellMapping mapping, string externalWellboreId)
        {
            if (mapping == null || string.IsNullOrWhiteSpace(externalWellboreId)
                || !string.IsNullOrWhiteSpace(mapping.ExternalWellboreId))
                return;

            try
            {
                var saved = SetWellMappingWellbore(mapping.Id, externalWellboreId);
                if (saved == null || !saved.Success)
                {
                    _logger.LogWarning("[Webhook] Could not store wellbore id {WellboreId} on mapping {MappingId}: {Error}",
                        externalWellboreId, mapping.Id, saved?.Message);
                    return;
                }

                mapping.ExternalWellboreId = externalWellboreId;
                _logger.LogWarning("[Webhook] Captured wellbore id {WellboreId} for mapping {MappingId}", externalWellboreId, mapping.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Webhook] Error storing wellbore id for mapping {MappingId}", mapping.Id);
            }
        }

        public void PushDefinitiveCorrections(Well well)
        {
            if (well?.AllCorrectedSurveys == null)
                return;

            // Both gates run on every well save, cheapest first: an in-memory count, then one query.
            // With no provider configured there are no events, so this returns without logging or
            // building any strings.
            var definitiveSurveys = well.AllCorrectedSurveys
                .Where(cs => cs.SurveyType == MxSSurveyType.Definitive)
                .ToList();
            if (definitiveSurveys.Count == 0)
                return;

            var eventsResult = GetEventsByWell(well.Id);
            var pendingEvents = eventsResult?.Data?
                .Where(e => e.Status != WebhookEventStatus.CorrectionPushed && e.Status != WebhookEventStatus.Failed)
                .ToList();
            if (pendingEvents == null || pendingEvents.Count == 0)
                return;

            // Past here the well is wired to a provider and has work, so the detail is worth logging.
            // Every branch logs at Warning so the whole path survives the App Insights minimum-level filter.
            _logger.LogWarning("[WebhookPush] STEP 1 ENTRY. WellId={WellId} WellName={WellName} TotalCorrectedSurveys={Total} PendingEvents={Pending}",
                well.Id, well.Name, well.AllCorrectedSurveys.Count, pendingEvents.Count);

            _logger.LogWarning("[WebhookPush] STEP 2 OK: {Count} Definitive survey(s): {Surveys}", definitiveSurveys.Count,
                string.Join(" | ", definitiveSurveys.Select(cs => $"Depth={cs.Depth}, DateTime={cs.DateTime:O}")));

            _logger.LogWarning("[WebhookPush] STEP 3: GetEventsByWell returned {Total} event(s): {Events}",
                eventsResult.Data?.Count ?? 0,
                eventsResult.Data == null ? "<null>" : string.Join(" | ", eventsResult.Data.Select(e => $"{e.EventType}/{e.Status}/surveyId={e.ExternalSurveyId}")));

            _logger.LogWarning("[WebhookPush] STEP 4 OK: {Pending} pending event(s) to evaluate", pendingEvents.Count);

            foreach (var webhookEvent in pendingEvents)
            {
                _logger.LogWarning("[WebhookPush] STEP 5: evaluating event {EventId} type={EventType} status={Status} externalSurveyId={SurveyId}",
                    webhookEvent.Id, webhookEvent.EventType, webhookEvent.Status, webhookEvent.ExternalSurveyId);

                JObject payload;
                try
                {
                    payload = JObject.Parse(webhookEvent.RawPayload);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[WebhookPush] STEP 5 SKIP: stored payload is not valid JSON for event {EventId}", webhookEvent.Id);
                    continue;
                }

                double? depth = payload.SelectToken("survey")?.Value<double?>("md");
                DateTime? timestamp = payload.SelectToken("survey")?.Value<DateTime?>("timestamp");
                if (!depth.HasValue || !timestamp.HasValue)
                {
                    _logger.LogWarning("[WebhookPush] STEP 6 SKIP: event {EventId} ({EventType}) has no survey.md/survey.timestamp, so it is not a survey.accepted payload. Raw: {RawPayload}",
                        webhookEvent.Id, webhookEvent.EventType, webhookEvent.RawPayload);
                    continue;
                }
                _logger.LogWarning("[WebhookPush] STEP 6 OK: event depth={Depth} timestamp={Timestamp:O}", depth.Value, timestamp.Value);

                var matchedSurvey = definitiveSurveys.FirstOrDefault(cs =>
                    Math.Abs(cs.Depth - depth.Value) < 0.01 && Math.Abs((cs.DateTime - timestamp.Value).TotalSeconds) < 1);
                if (matchedSurvey == null)
                {
                    _logger.LogWarning("[WebhookPush] STEP 7 SKIP: no Definitive survey within 0.01 depth and 1 second of event {EventId} (depth={Depth}, timestamp={Timestamp:O}). Available: {Surveys}",
                        webhookEvent.Id, depth.Value, timestamp.Value,
                        string.Join(" | ", definitiveSurveys.Select(cs => $"Depth={cs.Depth}, DateTime={cs.DateTime:O}")));
                    continue;
                }
                _logger.LogWarning("[WebhookPush] STEP 7 OK: matched survey at depth {Depth}. AzimuthType={AzimuthType} SolInc={SolInc} SolAzm={SolAzm} SolAzmSc={SolAzmSc} SolAzmLc={SolAzmLc} TVD={TVD} N/S={NorthSouth} E/W={EastWest} MagneticModel={MagneticModel}",
                    matchedSurvey.Depth, matchedSurvey.AzimuthType,
                    matchedSurvey.SolInc, matchedSurvey.SolAzm, matchedSurvey.SolAzmSc, matchedSurvey.SolAzmLc,
                    matchedSurvey.TVD, matchedSurvey.NorthSouth, matchedSurvey.EastWest, well.MagneticModel);

                // ToolHub rejects unknown fields, so only documented keys go in; nulls are omitted rather than sent.
                // corrected_dls is omitted: ToolHub leaves the course-length basis untagged, so it needs operator confirmation.
                var correctionPayload = new Dictionary<string, object>
                {
                    ["corrected_inclination"] = matchedSurvey.SolInc,
                    ["corrected_azimuth"] = matchedSurvey.SolAzm,
                    ["correction_model"] = string.IsNullOrWhiteSpace(well.MagneticModel) ? "MSA" : well.MagneticModel,
                    ["reason"] = "MaxSurvey automated correction"
                };
                AddIfNotNull(correctionPayload, "corrected_tvd", matchedSurvey.TVD);
                // ToolHub's northing/easting are offsets from the wellhead, which is NorthSouth/EastWest here
                // and already in feet. CorrectedSurvey.Northing/Easting are map grid coordinates in metres.
                AddIfNotNull(correctionPayload, "corrected_northing", matchedSurvey.NorthSouth);
                AddIfNotNull(correctionPayload, "corrected_easting", matchedSurvey.EastWest);

                _logger.LogWarning("[WebhookPush] STEP 8: payload built with keys [{Keys}] for event {EventId}",
                    string.Join(",", correctionPayload.Keys), webhookEvent.Id);

                var pushResult = PushCorrectionToProvider(
                    webhookEvent.ProviderId, webhookEvent.ExternalWellId, webhookEvent.ExternalSurveyId, correctionPayload);

                if (pushResult.Data)
                {
                    UpdateEventStatus(webhookEvent.Id, WebhookEventStatus.CorrectionPushed);
                    _logger.LogWarning("[WebhookPush] STEP 13 DONE: event {EventId} marked CorrectionPushed", webhookEvent.Id);
                }
                else
                {
                    _logger.LogWarning("[WebhookPush] STEP 13 FAILED: event {EventId} stays pending and will be retried on the next save. Error: {Error}",
                        webhookEvent.Id, pushResult.Message);
                }
            }
        }

        /// <summary>
        /// Pulls surveys + continuous measurements directly from the provider's Customer API (GET) for every
        /// active well mapping, since the given UTC time, and feeds each one through the normal processing
        /// pipeline (ProcessSurveyAccepted/ProcessContinuousMeasurement) with a synthetic event id. Used to
        /// backfill data that was never delivered (suspended integration, or continuous rows which have no
        /// manual "resend" in the provider's own UI).
        /// </summary>
        public ResultObject<WebhookReconcileResult> ReconcileProvider(Guid providerId, DateTime sinceUtc, string accessToken = "", Guid? wellMappingId = null)
        {
            var result = new ResultObject<WebhookReconcileResult>();
            var summary = new WebhookReconcileResult();
            try
            {
                var providerResult = GetProviderById(providerId);
                if (providerResult.Data == null)
                {
                    result.AddError("Provider not found");
                    return result;
                }
                var provider = providerResult.Data;

                var mappingsResult = GetWellMappingsByProvider(providerId, accessToken);
                var mappings = mappingsResult.Data ?? new List<WebhookWellMapping>();
                if (wellMappingId.HasValue)
                    mappings = mappings.Where(m => m.Id == wellMappingId.Value).ToList();
                if (mappings.Count == 0)
                {
                    result.AddError(wellMappingId.HasValue
                        ? "That well mapping was not found or is no longer active"
                        : "No active well mappings configured for this provider");
                    return result;
                }

                string apiBase = GetApiBase(provider);
                string sinceIso = sinceUtc.ToString("o");

                foreach (var mapping in mappings)
                {
                    summary.WellsProcessed++;
                    try
                    {
                        summary.SurveysReconciled += ReconcileSurveysForWell(provider, apiBase, mapping, sinceIso);
                        summary.MeasurementsReconciled += ReconcileContinuousMeasurementsForWell(provider, apiBase, mapping, sinceIso);
                    }
                    catch (Exception ex)
                    {
                        summary.Errors.Add($"Well mapping {mapping.ExternalWellId}: {ex.Message}");
                        _logger.LogError(ex, "[Webhook] Reconcile failed for well mapping {MappingId}", mapping.Id);
                    }
                }

                result.Data = summary;
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogError(ex, "Error reconciling provider {ProviderId}", providerId);
            }
            return result;
        }

        private int ReconcileSurveysForWell(WebhookProvider provider, string apiBase, WebhookWellMapping mapping, string sinceIso)
        {
            int count = 0;
            string cursor = null;

            // Keyset pagination via cursor/next_cursor (per ToolHub docs), capped to guard against a runaway loop.
            for (int page = 0; page < 100; page++)
            {
                string url = $"{apiBase}/wells/{mapping.ExternalWellId}/surveys?limit=100&sort_by=updated_at&updated_since={Uri.EscapeDataString(sinceIso)}&include_raw=true";
                if (!string.IsNullOrEmpty(cursor))
                    url += $"&cursor={Uri.EscapeDataString(cursor)}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", provider.ApiKey);
                var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"GET surveys returned {(int)response.StatusCode}: {body}");

                var json = JToken.Parse(body);
                var dataNode = json["data"];
                var items = (dataNode?["surveys"] as JArray) ?? (dataNode as JArray) ?? (json["surveys"] as JArray) ?? new JArray();

                foreach (var item in items)
                {
                    // The list holds every survey on the well, including the trajectory points we upload
                    // (status "trajectory"), check shots and rejected surveys. Only accepted surveys are what
                    // survey.accepted delivers, so anything else would land in the survey tab as a fake survey.
                    string status = item.Value<string>("status");
                    if (!string.Equals(status, "accepted", StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogWarning("[Webhook] Reconcile skipped survey {SurveyId} at md {Md} on well {ExternalWellId}: status {Status} is not accepted",
                            item.Value<string>("id"), item.Value<double?>("md"), mapping.ExternalWellId, status ?? "<null>");
                        continue;
                    }

                    var syntheticPayload = new JObject
                    {
                        ["well"] = new JObject { ["id"] = mapping.ExternalWellId },
                        ["survey"] = NormalizeSurveyToken(item)
                    };
                    string syntheticEventId = $"reconcile-survey-{item.Value<string>("id")}";
                    ProcessSurveyAccepted(provider, syntheticPayload, syntheticEventId, syntheticPayload.ToString());
                    count++;
                }

                cursor = dataNode?.Value<string>("next_cursor") ?? json.Value<string>("next_cursor");
                if (items.Count == 0 || string.IsNullOrEmpty(cursor))
                    break;
            }
            return count;
        }

        private int ReconcileContinuousMeasurementsForWell(WebhookProvider provider, string apiBase, WebhookWellMapping mapping, string sinceIso)
        {
            var allMeasurements = new JArray();
            string cursor = null;

            for (int page = 0; page < 100; page++)
            {
                string url = $"{apiBase}/wells/{mapping.ExternalWellId}/continuous-measurements?limit=500&updated_since={Uri.EscapeDataString(sinceIso)}";
                if (!string.IsNullOrEmpty(cursor))
                    url += $"&cursor={Uri.EscapeDataString(cursor)}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", provider.ApiKey);
                var response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                string body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"GET continuous-measurements returned {(int)response.StatusCode}: {body}");

                var json = JToken.Parse(body);
                var dataNode = json["data"];
                var items = (dataNode?["measurements"] as JArray) ?? (dataNode as JArray) ?? (json["measurements"] as JArray) ?? new JArray();
                // Excluded measurements are returned flagged rather than filtered out; they are not IFS input.
                foreach (var item in items)
                {
                    if (item.Value<bool?>("excluded") == true)
                        continue;
                    allMeasurements.Add(item);
                }

                cursor = dataNode?.Value<string>("next_cursor") ?? json.Value<string>("next_cursor");
                if (items.Count == 0 || string.IsNullOrEmpty(cursor))
                    break;
            }

            if (allMeasurements.Count == 0)
                return 0;

            // ProcessContinuousMeasurement groups measurements by measured_at+measured_depth internally,
            // so the whole reconciliation window can be submitted as a single synthetic event.
            var syntheticContinuousPayload = new JObject
            {
                ["well"] = new JObject { ["id"] = mapping.ExternalWellId },
                ["measurements"] = allMeasurements
            };
            string continuousEventId = $"reconcile-continuous-{mapping.Id}-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
            ProcessContinuousMeasurement(provider, syntheticContinuousPayload, continuousEventId, syntheticContinuousPayload.ToString());
            return allMeasurements.Count;
        }

        // Matches the defaults the IFS screen seeds a new session with (ifs.component.ts processConfig).
        private static IfsLimitConfig DefaultIfsLimitConfig() => new IfsLimitConfig
        {
            IncDiffLimit = 5,
            DepthIncrement = 30,
            MinNMeas = 5,
            StartDepth = 0,
            TieMWD = false,
            UseAngDiffFilter = false
        };

        private string GetLatestRunNumber(Guid internalWellId)
        {
            var well = GetCompressedWell(internalWellId).Data;
            return well?.Runs?
                .OrderByDescending(r => r.CreatedTime)
                .Select(r => r.RunNumber)
                .FirstOrDefault();
        }

        /// <summary>
        /// The Customer API's survey detail/list GET nests raw sensor fields under survey.raw, but the webhook
        /// payload (and BuildImportSurveyResult) expect them directly on survey — flatten so both paths share code.
        /// </summary>
        private static JObject NormalizeSurveyToken(JToken surveyToken)
        {
            var flattened = (JObject)(surveyToken as JObject ?? new JObject()).DeepClone();
            if (flattened["raw"] is JObject raw)
            {
                foreach (var prop in raw.Properties())
                    flattened[prop.Name] = prop.Value;
                flattened.Remove("raw");
            }
            return flattened;
        }

        // BaseApiUrl is stored without the /api/v1 segment (CorrectionEndpointPattern supplies it for pushes), so add it here.
        private static string GetApiBase(WebhookProvider provider)
        {
            string apiBase = provider.BaseApiUrl.TrimEnd('/');
            if (!apiBase.EndsWith("/api/v1", StringComparison.OrdinalIgnoreCase))
                apiBase += "/api/v1";
            return apiBase;
        }

        private ImportSurveyResult BuildImportSurveyResult(JObject payload)
        {
            var survey = payload.SelectToken("survey");
            if (survey == null)
                throw new InvalidOperationException("Payload missing 'survey' object");

            string runNumber = survey.Value<int?>("run_number")?.ToString() ?? "1";
            string timestamp = survey.Value<string>("timestamp") ?? DateTime.UtcNow.ToString("o");

            var columns = new List<string>();
            var values = new List<ResultSurveyValue>();

            columns.Add(MxSTemplateConstant.Run); values.Add(Cell(runNumber));
            columns.Add(MxSTemplateConstant.DateTimeVariableName); values.Add(Cell(timestamp));
            columns.Add(MxSTemplateConstant.Enabled); values.Add(Cell(true));

            AddIfNotNull(columns, values, MxSTemplateConstant.Depth, survey.Value<double?>("md"));
            AddIfNotNull(columns, values, MxSTemplateConstant.MWDInc, survey.Value<double?>("inclination"));
            AddIfNotNull(columns, values, MxSTemplateConstant.MWDLC, survey.Value<double?>("azimuth"));
            AddIfNotNull(columns, values, MxSTemplateConstant.GxRaw, survey.Value<double?>("gx"));
            AddIfNotNull(columns, values, MxSTemplateConstant.GyRaw, survey.Value<double?>("gy"));
            AddIfNotNull(columns, values, MxSTemplateConstant.GzRaw, survey.Value<double?>("gz"));
            AddIfNotNull(columns, values, MxSTemplateConstant.BxRaw, ReversePolarity(GaussToNanoTesla(survey.Value<double?>("mx"))));
            AddIfNotNull(columns, values, MxSTemplateConstant.ByRaw, ReversePolarity(GaussToNanoTesla(survey.Value<double?>("my"))));
            AddIfNotNull(columns, values, MxSTemplateConstant.BzRaw, GaussToNanoTesla(survey.Value<double?>("mz")));
            AddIfNotNull(columns, values, MxSTemplateConstant.Temperature, survey.Value<double?>("temperature"));

            return new ImportSurveyResult
            {
                ImportId = Guid.NewGuid(),
                ShowPreview = false,
                ImportGridData = new SurveyGrid<ResultSurveyValue>
                {
                    Columns = columns,
                    Rows = new List<SurveyRow<ResultSurveyValue>>
                    {
                        new SurveyRow<ResultSurveyValue> { Values = values }
                    }
                }
            };
        }

        private static void AddIfNotNull(List<string> columns, List<ResultSurveyValue> values, string columnName, double? value)
        {
            if (value.HasValue)
            {
                columns.Add(columnName);
                values.Add(Cell(value.Value));
            }
        }

        private static void AddIfNotNull(Dictionary<string, object> payload, string key, double? value)
        {
            if (value.HasValue)
                payload[key] = value.Value;
        }

        private static double? GaussToNanoTesla(double? gauss) => gauss.HasValue ? gauss.Value * 100000.0 : null;

        // ToolHub reports the magnetometers in the opposite sign convention to MaxSurvey (confirmed by
        // Leslie Johnson: mags only). Webhook wells have no import template, so the flip lives here rather
        // than in a "-1*Bx Raw" Reverse Polarity expression. Accelerometers and Bz are passed through.
        private static double? ReversePolarity(double? value) => value.HasValue ? -value.Value : null;

        private static ResultSurveyValue Cell(object value) => new ResultSurveyValue
        {
            Value = value,
            ToolTip = string.Empty,
            State = MxSImportState.None
        };
    }
}
