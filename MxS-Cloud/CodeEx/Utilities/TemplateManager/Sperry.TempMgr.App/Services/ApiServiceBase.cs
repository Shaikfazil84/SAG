using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Core.Common.Helpers;
using System.Reflection;
using MaxSurvey.Core.Common.Constants;
using System.Net.Http;
using Newtonsoft.Json;
using Sperry.TempMgr.App;
using Sperry.TempMgr.App.RestSharp.Serializers;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using MaxSurvey.Core.Infrastructure.Helpers;
using Sperry.TempMgr.App.Interfaces.Services;
using MaxSurvey.Core.Infrastructure;


namespace Sperry.TempMgr.App.Services
{
    public abstract class ApiServiceBase
    {
        protected ApiServerSettings _settings;
        protected ApiJsonSerializer _serializer;
        protected IAuthenticationResult _token;
        protected readonly IRestClient _client;
        private static Version _clientVersion;
        private static string _clientHostName = string.Empty;
        //private readonly Lazy<ITemplateLogger> _logger;

        private readonly Lazy<IMxLogger> _logger;

        private IRestClient _reportClient;

        private DateTime tokenUpdatedTime = DateTime.Now;

        public ApiServiceBase(IRestClient client, IApiSettingsService apiSettingsService, Lazy<IMxLogger> logger)
        {
            _reportClient = new RestClient(new Uri("http://localhost:52320"));
            _client = client;
            _logger = logger;
            _clientVersion = Assembly.GetExecutingAssembly().GetName().Version;
            _clientHostName = Dns.GetHostName().ToUpper();
            if (!string.IsNullOrEmpty(apiSettingsService.ProxyUrl))
            {
                _client.Proxy = new WebProxy(apiSettingsService.ProxyUrl);
                _client.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
            }
            _client.AddHandler("application/json", new ApiJsonSerializer());
            _reportClient.AddHandler("application/json", new ApiJsonSerializer());
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
        }
        protected RestRequest CreateRequest(Method requestMethod, string endPoint, int? timeOut = null, bool isBgsRequest = false)
        {

            var request = new RestRequest(requestMethod) { JsonSerializer = _serializer };
            if (timeOut.HasValue)
            {
                request.Timeout = 30000;
            }
            request.Timeout = 30000;
            SetClientDetails(request);
            request.UseDefaultCredentials = true;
            request.RequestFormat = DataFormat.Json;
            request.Resource = isBgsRequest ? GetBgsRequestResource(endPoint) : GetRequestResource(endPoint);
            //Console.WriteLine("CreateRequest()::contents of the request:"+ request);
            return request;
        }
        private void SetClientDetails(RestRequest request)
        {
            if (_clientVersion != null)
            {
                request.AddHeader("ClientVersion", _clientVersion.ToString());
            }
            request.AddHeader("ClientHostName", _clientHostName);
            request.AddHeader("SaveCaller", MaxSurveyConstants.SaveCaller);
        }

        
        /// helper to format the request resource with the base resource ie api
         private string GetRequestResource(string request)
        {
            return $"{_settings.BaseResource}{request}";
        }

       
        /// helper to format the request resource with the Bgs base resource api       
        private string GetBgsRequestResource(string request)
        {
            var baseResource = string.IsNullOrWhiteSpace(_settings.BgsBaseResource) ? _settings.BaseResource : _settings.BgsBaseResource; // This is needed if separate server not available, this provide support with common server
            return $"{baseResource}{request}";
        }

        /*protected T Execute<T>(RestRequest request, [CallerMemberName] string memberName = "", bool isReportRequest = false) where T : ResultObject, new()
        {
            //would add any parameters to the request like security tokens etc.
            //see https://stackoverflow.com/questions/30133937/how-to-use-oauth2-in-restsharp
            try
            {
                if (_token != null)
                {
                    request.AddCookie(AuthenticationResult.TokenName, _token.Session);
                    //TODO: Add if there is a logout.
                    if (request.Resource.Contains(TemplateEndPointConstants.Logout) && !string.IsNullOrEmpty(_token.Token))
                        request.AddCookie(AuthenticationResult.ProviderName, _token.Token);

                    if (tokenUpdatedTime.AddHours(3) <= DateTime.Now)
                    {
                        UpdateAccessToken();
                    }
                    request.AddHeader("Authorization", "Bearer " + _token.Token);
                }
                using (new ExecutionTimeCalculator("Server communication : " + memberName, logger: _logger))
                {
                    var logger = _logger?.Value;
                    var s = DateTime.Now;
                    IRestResponse<T> response;
                    if (isReportRequest)
                    {
                        response = _reportClient.Execute<T>(request);
                    }
                    else
                    {
                        response = _client.Execute<T>(request);
                    }

                    var e = (DateTime.Now - s).TotalMilliseconds;
                   

                    if (response.ErrorException != null)
                    {
                        T resultData = new T();
                        if (response.ResponseUri != null && response.ResponseUri.ToString().Contains(@"halliburton.com/oauth2"))
                        {
                            resultData.AddError("Failed to get response from server. Access Denied to the server");
                        }
                        else
                        {
                            resultData.AddError("Error retrieving response from server.");
                            resultData.AddException(response.ErrorException);
                        }
                        response.Data = resultData;
                    }
                    if (_token != null)
                    {
                        var authSession = response.Cookies?.FirstOrDefault(c => c.Name == AuthenticationResult.TokenName);
                        if (authSession != null && !string.IsNullOrEmpty(authSession.Value) & authSession.Value != _token.Session)
                        {
                            _token.UpdateSession(authSession.Value);
                        }
                    }
                    return response.Data;
                }

            }
            catch (Exception ex)
            {
                var result = (T)new ResultObject(false);
                result.AddException(ex);

                return result;


            }

        }*/

        protected T Execute<T>(RestRequest request, [CallerMemberName] string memberName = "", bool isReportRequest = false)
    where T : ResultObject, new()
        {
            try
            {
                // Add auth tokens if available
                _token = TokenManager.GetToken();
                if (_token != null)
                {
                    request.AddCookie(AuthenticationResult.TokenName, _token.Session);

                    if (request.Resource.Contains(MaxSurveyApiEndPointConstants.Logout) && !string.IsNullOrEmpty(_token.Token))
                    {
                        request.AddCookie(AuthenticationResult.ProviderName, _token.Token);
                    }

                    if (tokenUpdatedTime.AddHours(3) <= DateTime.Now)
                    {
                        UpdateAccessToken();
                    }

                    request.AddHeader("Authorization", "Bearer " + _token.Token);
                }

                using (new ExecutionTimeCalculator($"Server communication : {memberName}", logger: _logger))
                {
                    var logger = _logger?.Value;

                    // Execute request
                    IRestResponse<T> response = isReportRequest
                        ? _reportClient.Execute<T>(request)
                        : _client.Execute<T>(request);

                    // 🧾 Log raw response
                    logger?.Debug($"[RAW RESPONSE] {memberName}: {response.Content}");

                    // 🧾 Log deserialized object if available
                    if (response.Data != null)
                    {
                        logger?.Debug($"[DESERIALIZED] {memberName}: {JsonConvert.SerializeObject(response.Data, Formatting.Indented)}");
                    }

                    // 🔥 Handle response error
                    if (response.ErrorException != null)
                    {
                        T errorResult = new T();
                        if (response.ResponseUri?.ToString().Contains("halliburton.com/oauth2") == true)
                        {
                            errorResult.AddError("Failed to get response from server. Access Denied to the server.");
                        }
                        else
                        {
                            errorResult.AddError("Error retrieving response from server.");
                            errorResult.AddException(response.ErrorException);
                        }

                        response.Data = errorResult;
                    }

                    // 🔄 Update session cookie if needed
                    if (_token != null)
                    {
                        var authSession = response.Cookies?.FirstOrDefault(c => c.Name == AuthenticationResult.TokenName);
                        if (!string.IsNullOrEmpty(authSession?.Value) && authSession.Value != _token.Session)
                        {
                            _token.UpdateSession(authSession.Value);
                        }
                    }

                    // 🛠️ Manual fallback if Data is null but response is not empty
                    if (response.Data == null && !string.IsNullOrWhiteSpace(response.Content))
                    {
                        try
                        {
                            logger?.Debug($"[FALLBACK] Manual JSON deserialization triggered in {memberName}.");
                            T manualDeserialized = JsonConvert.DeserializeObject<T>(response.Content);
                            logger?.Debug($"[FALLBACK SUCCESS] {memberName}: {JsonConvert.SerializeObject(manualDeserialized, Formatting.Indented)}");
                            return manualDeserialized;
                        }
                        catch (Exception jsonEx)
                        {
                            logger?.Error(jsonEx, $"[FALLBACK ERROR] Deserialization failed in {memberName}.");
                            T fallbackError = new T();
                            fallbackError.AddError("Manual JSON deserialization failed.");
                            fallbackError.AddException(jsonEx);
                            return fallbackError;
                        }
                    }

                    return response.Data;
                }
            }
            catch (Exception ex)
            {
                var logger = _logger?.Value;
                logger?.Error(ex, $"[UNHANDLED EXCEPTION] in {memberName}");

                var result = (T)new ResultObject(false);
                result.AddException(ex);
                return result;
            }
        }





        public void UpdateAccessToken()
        {
            for (int i = 0; i < 3; i++)
            {
                OktaTokenResponse oktaTokenResponse = null;
                try
                {
                    var client = new HttpClient();
                    var request = new HttpRequestMessage(HttpMethod.Post, "https://myappstest.halliburton.com/oauth2/default/v1/token");
                    var collection = new List<KeyValuePair<string, string>>();
                    collection.Add(new KeyValuePair<string, string>("client_id", "0oa108v7txdjSRYHB0h8"));
                    collection.Add(new KeyValuePair<string, string>("client_secret", "7TJFld71DWDycYCRUr-RTY3H_l4Kc0kGTT6558Q_"));
                    collection.Add(new KeyValuePair<string, string>("grant_type", "refresh_token"));
                    collection.Add(new KeyValuePair<string, string>("scope", "openid profile email groups offline_access"));
                    collection.Add(new KeyValuePair<string, string>("refresh_token", _token.RefreshToken));
                    var content = new FormUrlEncodedContent(collection);
                    request.Content = content;
                    var response = client.SendAsync(request).Result;
                    response.EnsureSuccessStatusCode();
                    var data = response.Content.ReadAsStringAsync().Result;
                    oktaTokenResponse = JsonConvert.DeserializeObject<OktaTokenResponse>(data);
                    if (oktaTokenResponse != null)
                    {
                        _token.UpdateRefreshToken(oktaTokenResponse.refresh_token);
                        _token.UpdateSession(_token.Session, oktaTokenResponse.access_token);
                        tokenUpdatedTime = DateTime.Now;
                        return;
                    }
                }
                catch
                {

                }
            }
            tokenUpdatedTime = DateTime.Now;
        }
    }

    internal class OktaTokenResponse
    {
        public string access_token { get; set; }
        public string refresh_token { get; set; }
    }
}
