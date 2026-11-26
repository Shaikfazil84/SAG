using Halliburton.Visualization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Deserializers;
using RestSharp.Serializers;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WellTransfer.App.Authentication;
using Sperry.MxS.WellTransfer.App.Interfaces;
using Sperry.MxS.WellTransfer.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Services
{
    public class CommunicationService : ICommunicationService
    {
        private IAuthenticationResult _token;
        protected readonly IRestClient _client;

        public CommunicationService()
        {
            _client = new RestClient();
            //_client.AddHandler("application/json", new ApiJsonSerializer());
        }

        public ResultObject<List<Well>> GetWells(ApiServerSettings settings, AuthenticationResult auth)
        {
            _token = auth;
            var request = CreateRequest(Method.POST, settings, "/wells");
            request.AddJsonBody(new WellSearchRequest ());
            var result = Execute<ResultObject<List<Well>>>(request);
            return result;
        }

        public ResultObject<byte[]> GetCompressedWell(ApiServerSettings settings, Guid wellId, AuthenticationResult auth)
        {
            _token = auth;
            var request = CreateRequest(Method.GET, settings, "/wells/compressed/{id}/");
            request.AddUrlSegment("id", wellId.ToString());
            var response = Execute<ResultObject<Byte[]>>(request);
            return response;
        }

        public ResultObject<bool> SaveWell(ApiServerSettings settings, SaveWellPayload payload, AuthenticationResult auth)
        {
            _token = auth;
            var request = CreateRequest(Method.POST, settings, "/wells/save/transfer");
            request.AddJsonBody(payload);
            var result = Execute<ResultObject<bool>>(request);
            return result;
        }

        public RestRequest CreateRequest(Method requestMethod, ApiServerSettings settings, string endPoint, int? timeOut = null, bool isBgsRequest = false)
        {
            var request = new RestRequest(requestMethod);
            //SetClientDetails(request);
            request.Timeout = (int)TimeSpan.FromMinutes(5).TotalMilliseconds;
            request.UseDefaultCredentials = true;
            request.RequestFormat = DataFormat.Json;
            request.Resource = GetRequestResource(endPoint, settings);
            return request;
        }

        public T Execute<T>(RestRequest request, [CallerMemberName] string memberName = "") where T : ResultObject, new()
        {
            //would add any parameters to the request like security tokens etc.
            //see https://stackoverflow.com/questions/30133937/how-to-use-oauth2-in-restsharp
            try
            {
                if (_token != null)
                {
                    request.AddCookie(AuthenticationResult.TokenName, _token.Session);
                    //TODO: Add if there is a logout.
                    if (request.Resource.Contains("Logout") && !string.IsNullOrEmpty(_token.Token))
                        request.AddCookie(AuthenticationResult.ProviderName, _token.Token);
                    request.AddHeader("Authorization", "Bearer " + _token.Token);
                }
                var response = _client.Execute<T>(request);
                if (response != null && response.Content != null && response.Content != string.Empty)
                {
                    response.Data = JsonConvert.DeserializeObject<T>(response.Content);
                }
                else if (response.ErrorMessage != null)
                {
                    T resultData = new T();
                    resultData.AddError("Error retrieving response from server.");
                    resultData.AddError(response.ErrorMessage);
                    response.Data = resultData;
                }

                //if (response.ErrorException != null)
                //{
                //    T resultData = new T();
                //    resultData.AddError("Error retrieving response from server.");
                //    resultData.AddException(response.ErrorException);

                //    response.Data = resultData;
                //}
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
            catch (Exception ex)
            {
                var result = (T)new ResultObject(false);
                result.AddException(ex);

                return result;
            }
        }

        private string GetRequestResource(string request, ApiServerSettings settings)
        {
            if (settings.HostUrl.Contains("localhost"))
            {
                return $"http://{settings.HostUrl}:{settings.Port}{settings.BaseResource}{request}";
            }
            else
            {
                return $"https://{settings.HostUrl}{settings.BaseResource}{request}";
            }
        }

        public ResultObject<T> GetServerResponse<T>(string url, string token)
        {
            ResultObject<T> result = new ResultObject<T>();
            try
            {
                HttpClient httpClient = GetHttpClient(url, token);
                HttpResponseMessage responseToolsSupported = httpClient.GetAsync("").Result;
                if (responseToolsSupported.IsSuccessStatusCode)
                {
                    var data = responseToolsSupported.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<ResultObject<T>>(data);
                }
                else
                {
                    ResultObject<T> data = null;
                    try
                    {
                        data = JsonConvert.DeserializeObject<ResultObject<T>>(responseToolsSupported.Content.ReadAsStringAsync().Result);
                    }
                    catch { }
                    if (data != null)
                    {
                        result.AddError(data.Message);
                    }
                    else
                    {
                        result.AddError(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason pharse is missing");
                    }
                }
            }
            catch (Exception ex)
            {
                result.AddError(ex.Message ?? "");
                //_logger.LogCritical(ex, $"Fatal: Failed to get the data from service {ex.Message}");
            }
            return result;
        }

        private ResultObject<T> PostToServer<T>(string url, object parameter, string token)
        {
            ResultObject<T> result = new ResultObject<T>();
            try
            {
                HttpClient httpClient = GetHttpClient(url, token);
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
                {
                    RequestUri = new Uri(url),
                    Method = HttpMethod.Post,
                    Content = new StringContent(JsonConvert.SerializeObject(parameter), Encoding.UTF8, "application/json")
                };

                HttpResponseMessage responseToolsSupported = httpClient.SendAsync(httpRequestMessage).Result;
                if (responseToolsSupported.IsSuccessStatusCode)
                {
                    var data = responseToolsSupported.Content.ReadAsStringAsync().Result;

                    if (data != null)
                    {
                        return JsonConvert.DeserializeObject<ResultObject<T>>(data);
                    }
                }
                else
                {
                    ResultObject<T> data = null;
                    try
                    {
                        data = JsonConvert.DeserializeObject<ResultObject<T>>(responseToolsSupported.Content.ReadAsStringAsync().Result);
                    }
                    catch { }
                    if (data != null)
                    {
                        result.AddError(data.Message);
                    }
                    else
                    {
                        result.AddError(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason pharse is missing");
                    }
                }
            }
            catch (Exception ex)
            {
                result.AddError(ex.Message ?? "");
                //_logger.LogCritical(ex, $"Fatal: Failed to PostToServer for service {ex.Message}");
            }
            return result;
        }

        private HttpClient GetHttpClient(string url, string token)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.Timeout = new TimeSpan(0, 5, 0);
            httpClient.BaseAddress = new Uri(url);
            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return httpClient;
        }
    }
}
