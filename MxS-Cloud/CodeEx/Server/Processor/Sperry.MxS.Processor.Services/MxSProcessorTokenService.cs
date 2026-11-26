using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Processor.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Sperry.MxS.Processor.Services
{
    public class MxSProcessorTokenService : IMxSProcessorTokenService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClientCredentials _clientCredentials;
        private readonly ILogger _logger;
        private readonly object _tokenLock = new object();

        private string _accessToken = string.Empty;
        private DateTime _expiresAtUtc = DateTime.MinValue;

        public MxSProcessorTokenService(IHttpContextAccessor httpContextAccessor,
                                        ClientCredentials clientCredentials,
                                        ILoggerFactory loggerFactory)
        {
            _httpContextAccessor = httpContextAccessor;
            _clientCredentials = clientCredentials;
            _logger = loggerFactory.CreateLogger<MxSProcessorTokenService>();
        }

        public string GetAccessToken()
        {
            string requestToken = RequestInfoHelper.GetOktaToken(_httpContextAccessor);
            if (!string.IsNullOrEmpty(requestToken))
            {
                return requestToken;
            }

            return GetServiceToken();
        }

        private string GetServiceToken()
        {
            lock (_tokenLock)
            {
                if (string.IsNullOrEmpty(_accessToken) || DateTime.UtcNow >= _expiresAtUtc)
                {
                    RefreshServiceToken();
                }
                return _accessToken;
            }
        }

        private void RefreshServiceToken()
        {
            if (_clientCredentials == null ||
                string.IsNullOrEmpty(_clientCredentials.IssueR) ||
                string.IsNullOrEmpty(_clientCredentials.ClientId) ||
                string.IsNullOrEmpty(_clientCredentials.ClientSecret))
            {
                _logger.LogWarning("ClientCredentials are not configured; Processor cannot obtain a service token for WebApp calls.");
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
                    request.Content = new FormUrlEncodedContent(formData);

                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();

                    string responseBody = response.Content.ReadAsStringAsync().Result;
                    TokenResult tokenResult = JsonConvert.DeserializeObject<TokenResult>(responseBody);

                    if (tokenResult != null && !string.IsNullOrEmpty(tokenResult.access_token))
                    {
                        _accessToken = tokenResult.access_token;
                        // Renew a minute early so an in-flight call never uses an expired token.
                        int lifetimeSeconds = tokenResult.expires_in > 60 ? tokenResult.expires_in - 60 : 60;
                        _expiresAtUtc = DateTime.UtcNow.AddSeconds(lifetimeSeconds);
                        _logger.LogInformation("Processor refreshed its client-credentials access token.");
                    }
                    else
                    {
                        _logger.LogError("Token endpoint returned no access_token for the Processor client-credentials request.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to obtain a client-credentials access token for the Processor.");
            }
        }
    }
}
