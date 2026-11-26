using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class AppInsightsService
    {
        private readonly ILogger<AppInsightsService> _logger;

        private readonly string _appInsightsURL;

        private readonly string _APIKey;
        public AppInsightsService(string appInsightsURL, string APIKey)
        {
            _appInsightsURL = appInsightsURL;
            _APIKey = APIKey;
        }


        public string GetLogs(string encryptedQuery)
        {
            if (_appInsightsURL == null || _APIKey == null)
                throw new Exception("AppInsights Configuration not set");

            try
            {
                string decryptedQuery = Encoding.UTF8.GetString(Convert.FromBase64String(encryptedQuery));
                string payload = $@"{{""query"": ""{decryptedQuery}""}}";
                var StatuscodeAndContent = HttpGet(payload);
                return StatuscodeAndContent.Item2;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        private (int, string) HttpGet(string payload)
        {
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("x-api-key", _APIKey);
            try
            {
                var json = JsonConvert.SerializeObject(payload);
                var stringContent = new StringContent(payload, UnicodeEncoding.UTF8, "application/json");
                HttpResponseMessage response = httpClient.PostAsync(_appInsightsURL, stringContent).Result;

                string data = response.Content.ReadAsStringAsync().Result;
                return (Convert.ToInt32(response.StatusCode), data);
            }
            catch (HttpRequestException ex) when (ex.InnerException is System.Net.Sockets.SocketException socketException && socketException.SocketErrorCode == System.Net.Sockets.SocketError.ConnectionRefused)
            {
                return (500, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                return (500, "An error occurred while processing your request");
            }
        }
    }
}
