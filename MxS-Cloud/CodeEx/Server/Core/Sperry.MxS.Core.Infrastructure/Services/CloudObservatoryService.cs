using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Okta;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Sperry.MxS.Core.Infrastructure.Services
{
    /// <summary>
    /// Service to fetch observatory readings from cloud WebApp API.
    /// Used only in RigSite environment where local database doesn't have observatory data.
    /// Caller should check EnvironmentHelper.IsRigSite() before calling this service.
    /// </summary>
    public class CloudObservatoryService : CommunicatorServiceBase, ICloudObservatoryService
    {
        private readonly ILogger _logger;
        private readonly ClientCredentials _clientCredentials;
        private string _accessToken;
        private DateTime _lastUpdatedTime;

        public CloudObservatoryService(
            ILoggerFactory loggerFactory,
            MxSCloudWebAppCommunicationInfo cloudWebAppCommunicationInfo,
            ClientCredentials clientCredentials)
            : base(loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<CloudObservatoryService>();
            _clientCredentials = clientCredentials;
            URL = cloudWebAppCommunicationInfo?.Address ?? string.Empty;
            _lastUpdatedTime = DateTime.MinValue;
        }

        public override string URL { get; protected set; }

        /// <summary>
        /// Gets observatory readings from cloud WebApp API.
        /// Caller should check EnvironmentHelper.IsRigSite() before calling this method.
        /// </summary>
        public List<ObservatoryReading> GetObservatoryReadingsFromCloud(ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            if (string.IsNullOrEmpty(URL))
            {
                _logger.LogWarning("CloudWebApp URL is not configured. Cannot fetch observatory readings from cloud.");
                return new List<ObservatoryReading>();
            }

            try
            {
                var accessToken = GetValidAccessToken();
                if (string.IsNullOrEmpty(accessToken))
                {
                    return new List<ObservatoryReading>();
                }

                var result = PostToServer<List<ObservatoryReading>>(ObservatoryRouteConstants.GetObservatoryReadings, observatoryReadingsRequest, accessToken);
                if (result != null && result.Data != null)
                {
                    return result.Data;
                }
                else if (result != null && !string.IsNullOrEmpty(result.Message))
                {
                    _logger.LogWarning("Failed to fetch observatory readings from cloud: {Message}", result.Message);
                }

                return new List<ObservatoryReading>();
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Error fetching observatory readings from cloud for station {StationId}", observatoryReadingsRequest.StationId);
                return new List<ObservatoryReading>();
            }
        }

        private string GetValidAccessToken()
        {
            TimeSpan timeDifference = DateTime.Now - _lastUpdatedTime;
            
            if (string.IsNullOrEmpty(_accessToken))
            {
                RefreshAccessToken();
            }
            else if (timeDifference.TotalHours >= 12)
            {
                RefreshAccessToken();
            }

            return _accessToken;
        }

        private void RefreshAccessToken()
        {
            if (_clientCredentials == null || 
                string.IsNullOrEmpty(_clientCredentials.IssueR) ||
                string.IsNullOrEmpty(_clientCredentials.ClientId) ||
                string.IsNullOrEmpty(_clientCredentials.ClientSecret))
            {
                _logger.LogWarning("Client credentials not configured for cloud observatory service.");
                return;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, _clientCredentials.IssueR);
                    var formData = new List<KeyValuePair<string, string>>
                    {
                        new("grant_type", "client_credentials"),
                        new("client_id", _clientCredentials.ClientId),
                        new("client_secret", _clientCredentials.ClientSecret),
                        new("scope", "default"),
                    };
                    var content = new FormUrlEncodedContent(formData);
                    request.Content = content;
                    
                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();
                    
                    string responseBody = response.Content.ReadAsStringAsync().Result;
                    TokenResult tokenResult = JsonConvert.DeserializeObject<TokenResult>(responseBody);
                    
                    if (tokenResult != null && !string.IsNullOrEmpty(tokenResult.access_token))
                    {
                        _accessToken = tokenResult.access_token;
                        _lastUpdatedTime = DateTime.Now;
                        _logger.LogInformation("Successfully refreshed access token for cloud observatory service.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to refresh access token for cloud observatory service.");
            }
        }
    }
}
