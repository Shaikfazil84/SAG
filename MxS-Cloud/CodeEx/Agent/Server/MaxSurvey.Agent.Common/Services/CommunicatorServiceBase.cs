using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.ObsoleteResponses;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Deserializers;
using RestSharp.Serializers;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace MaxSurvey.Agent.Common.Services
{
    public abstract class CommunicatorServiceBase
    {
        public abstract string URL { get; set; }
        public abstract string ServerName { get; set; }

        protected ApiJsonSerializer _serializer;
        private HttpClient _httpClient;
        protected readonly IRestClient _client;
        private readonly ILogger _logger;
        private object _locker = new object();
        private readonly List<ServerDetails> _serverDetails;
        public CommunicatorServiceBase(ILoggerFactory loggerFactory, IRestClient client, List<ServerDetails> serverDetails)
        {
            _logger = loggerFactory.CreateLogger<CommunicatorServiceBase>();
            _client = client;
            _serializer = new ApiJsonSerializer();
            _client.AddHandler("application/json", new ApiJsonSerializer());
            _serverDetails = serverDetails;
        }

        public RestRequest CreateRequest(Method requestMethod, string endPoint, int? timeOut = null)
        {

            var request = new RestRequest(requestMethod) { JsonSerializer = _serializer };
            if (timeOut.HasValue)
            {
                request.Timeout = 300000;
            }
            request.Timeout = 300000;
            request.UseDefaultCredentials = true;
            request.RequestFormat = DataFormat.Json;
            request.Resource = $"{URL}{endPoint}";

            return request;
        }

        public T Execute<T>(RestRequest request, string token) where T : ResultObject, new()
        {
            try
            {
                IRestResponse<T> response;
                if (!String.IsNullOrEmpty(token))
                {
                    request.AddHeader("Authorization", "Bearer " + token);
                }

                _client.BaseUrl = GetBaseUri();

                response = _client.Execute<T>(request);

                if (response.IsSuccessful)
                {
                    return response.Data;
                }

                if (response.ErrorException != null)
                {
                    T resultData = new T();
                    resultData.AddError("Error retrieving response from server.");
                    resultData.AddException(response.ErrorException);
                    response.Data = resultData;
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
        private UriBuilder _uriBuilder = new UriBuilder();
        public Uri GetBaseUri()
        {
            var server = _serverDetails.Where(name => name.Name == ServerName).FirstOrDefault();
            _uriBuilder.Port = 443;
            if (ServerName == "AzureCloud" && server !=null)
            {
                _uriBuilder.Host = server.HostAddress;
            }
            else if (ServerName == "AzureStage" && server != null)
            {
                _uriBuilder.Host = server.HostAddress;
            }
            else if (ServerName == "AzureProduction" && server != null)
            {
                _uriBuilder.Host = server.HostAddress;
            }
            _uriBuilder.Scheme = 443 == 443 ? Uri.UriSchemeHttps : Uri.UriSchemeHttp;
            return _uriBuilder.Uri;
        }

        public ResultObject<T> GetServerResponse<T>(string url, string token = "")
        {
            return null;
        }
        //public ResultObject<T> GetServerResponse<T>(string url, string token = "")
        //{
        //    ResultObject<T> result = new ResultObject<T>();
        //    try
        //    {
        //        HttpClient httpClient = GetHttpClient(token);
        //        HttpResponseMessage responseToolsSupported = httpClient.GetAsync(url).Result;
        //        if (responseToolsSupported.IsSuccessStatusCode)
        //        {
        //            string data = responseToolsSupported.Content.ReadAsStringAsync().Result;

        //            if (data != null)
        //            {
        //                var a = JsonConvert.DeserializeObject<ResultObject<T>>(data);
        //                return a;
        //            }
        //        }
        //        else
        //        {
        //            ResultObject<T> data = null;
        //            try
        //            {
        //                _logger.LogCritical($"Delete Enter DataProvider {url}");
        //                Log.Information($"Delete Enter DataProvider {url}");
        //                data = JsonConvert.DeserializeObject<ResultObject<T>>(responseToolsSupported.Content.ReadAsStringAsync().Result);
        //            }
        //            catch { }
        //            if (data != null)
        //            {
        //                result.AddError(data.Message);
        //                _logger.LogCritical($"Delete {data.Message} {url}");
        //                Log.Information($"Delete {data.Message} {url}");
        //            }
        //            else
        //            {
        //                _logger.LogCritical($"Delete Enter Fail {url}");
        //                Log.Error($"Delete Enter Fail {url}");
        //                result.AddError(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason pharse is missing");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.AddError(ex.Message ?? "");
        //        _logger.LogCritical($"Fatal: Failed to get the data from service {ex.Message}");
        //        Log.Error(ex, $"Fatal: Failed to get the data from service {ex.Message}");
        //    }
        //    return result;
        //}

        //public async Task<ResultObject<T>> GetServerResponseAsync<T>(string url, string token = "")
        //{
        //    ResultObject<T> result = new ResultObject<T>();

        //    try
        //    {
        //        using (HttpClient httpClient = GetHttpClient(token))
        //        {
        //            HttpResponseMessage responseToolsSupported = await httpClient.GetAsync(url);

        //            if (responseToolsSupported.IsSuccessStatusCode)
        //            {
        //                string data = await responseToolsSupported.Content.ReadAsStringAsync();

        //                if (data != null)
        //                {
        //                    var deserializedData = JsonConvert.DeserializeObject<ResultObject<T>>(data);
        //                    return deserializedData;
        //                }
        //            }
        //            else
        //            {
        //                ResultObject<T> data = null;
        //                try
        //                {
        //                    _logger.LogCritical($"Delete Enter DataProvider {url}");
        //                    Log.Information($"Delete Enter DataProvider {url}");
        //                    data = JsonConvert.DeserializeObject<ResultObject<T>>(await responseToolsSupported.Content.ReadAsStringAsync());
        //                }
        //                catch { }
        //                if (data != null)
        //                {
        //                    result.AddError(data.Message);
        //                    _logger.LogCritical($"Delete {data.Message} {url}");
        //                    Log.Information($"Delete {data.Message} {url}");
        //                }
        //                else
        //                {
        //                    _logger.LogCritical($"Delete Enter Fail {url}");
        //                    result.AddError(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason phrase is missing");
        //                    Log.Information($"{responseToolsSupported.ReasonPhrase}");
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.AddError(ex.Message ?? "");
        //        Log.Error(ex, $"Fatal: Failed to get the data from service {ex.Message}");
        //        _logger.LogCritical($"Fatal: Failed to get the data from service {ex.Message}");
        //    }

        //    return result;
        //}

        //public async Task<ResultObject<T>> PostServerAsync<T>(string url, object parameter, string token = "")
        //{
        //    ResultObject<T> result = new ResultObject<T>();
        //    try
        //    {
        //        using (HttpClient httpClient = GetHttpClient(token))
        //        {
        //            HttpResponseMessage response;
        //            if (parameter is MultipartFormDataContent)
        //            {
        //                response = await httpClient.PostAsync(url, (MultipartFormDataContent)parameter);
        //            }
        //            else
        //            {
        //                string jsonContent = JsonConvert.SerializeObject(parameter);
        //                StringContent stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        //                response = await httpClient.PostAsync(url, stringContent);
        //            }

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var data = await response.Content.ReadAsStringAsync();
        //                return JsonConvert.DeserializeObject<ResultObject<T>>(data);
        //            }
        //            else
        //            {
        //                var errorData = await response.Content.ReadAsStringAsync();
        //                ResultObject<T> errorResult = JsonConvert.DeserializeObject<ResultObject<T>>(errorData);
        //                result.AddError(errorResult?.Message ?? response.ReasonPhrase ?? "Failed to talk to service and reason phrase is missing");
        //                Log.Information(errorResult?.Message ?? response.ReasonPhrase ?? "Failed to talk to service and reason phrase is missing");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.AddError(ex.Message ?? "");
        //        Log.Error(ex, $"Fatal: Failed to PostToServer for service {ex.InnerException?.Message}");
        //        _logger.LogCritical($"Fatal: Failed to PostToServer for service {ex.InnerException?.Message}");
        //    }
        //    return result;
        //}

        //public async Task<ResultObject<T>> PostToServerAsync<T>(string url, object parameter, string token = "")
        //{
        //    ResultObject<T> result = new ResultObject<T>();
        //    try
        //    {
        //        HttpClient httpClient = GetHttpClient(token);
        //        HttpRequestMessage httpRequestMessage = null;
        //        if (parameter is MultipartFormDataContent)
        //        {
        //            httpRequestMessage = new HttpRequestMessage()
        //            {
        //                RequestUri = new Uri(httpClient.BaseAddress, url),
        //                Method = HttpMethod.Post,
        //                Content = (MultipartFormDataContent)parameter
        //            };
        //        }
        //        else
        //        {
        //            httpRequestMessage = new HttpRequestMessage()
        //            {
        //                RequestUri = new Uri(httpClient.BaseAddress, url),
        //                Method = HttpMethod.Post,
        //                Content = new StringContent(JsonConvert.SerializeObject(parameter), Encoding.UTF8, "application/json")
        //            };
        //        }

        //        HttpResponseMessage responseToolsSupported = httpClient.SendAsync(httpRequestMessage).Result;

        //        if (responseToolsSupported.IsSuccessStatusCode)
        //        {
        //            var data = responseToolsSupported.Content.ReadAsStringAsync().Result;

        //            if (data != null)
        //            {
        //                return JsonConvert.DeserializeObject<ResultObject<T>>(data);
        //            }
        //        }
        //        else
        //        {
        //            ResultObject<T> data = null;
        //            try
        //            {
        //                data = JsonConvert.DeserializeObject<ResultObject<T>>(responseToolsSupported.Content.ReadAsStringAsync().Result);
        //            }
        //            catch { }
        //            if (data != null)
        //            {
        //                result.AddError(data.Message);
        //                Log.Information(data.Message);
        //            }
        //            else
        //            {
        //                result.AddError(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason pharse is missing");
        //                Log.Information(responseToolsSupported.ReasonPhrase ?? "Failed to talk to service and reason pharse is missing");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.AddError(ex.Message ?? "");
        //        Log.Error(ex, $"Fatal: Failed to PostToServer for service {ex.Message}");
        //        _logger.LogCritical($"Fatal: Failed to PostToServer for service {ex.Message}");
        //    }
        //    return result;
        //}

        //private HttpClient GetHttpClient(string token)
        //{
        //    lock (_locker)
        //    {
        //        HttpClientHandler handler = new HttpClientHandler();
        //        handler.UseDefaultCredentials = true;
        //        handler.Proxy = WebRequest.DefaultWebProxy;
        //        _httpClient = new HttpClient(handler);
        //        _httpClient.Timeout = new TimeSpan(0, 5, 0);
        //        _httpClient.BaseAddress = new Uri(URL);
        //        if (!string.IsNullOrEmpty(token) && !_httpClient.DefaultRequestHeaders.Contains("Authorization"))
        //        {
        //            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //        }
        //        return _httpClient;
        //    }
        //}
    }

    public class ApiJsonSerializer : ISerializer, IDeserializer
    {
        private readonly Newtonsoft.Json.JsonSerializer _serializer;

        /// <summary>
        /// Default serializer
        /// </summary>
        public ApiJsonSerializer()
        {
            ContentType = "application/json";
            _serializer = new Newtonsoft.Json.JsonSerializer
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Include,
                DefaultValueHandling = DefaultValueHandling.Include
            };
        }

        /// <summary>
        /// Default serializer with overload for allowing custom Json.NET settings
        /// </summary>
        public ApiJsonSerializer(Newtonsoft.Json.JsonSerializer serializer)
        {
            ContentType = "application/json";
            _serializer = serializer;
        }

        /// <summary>
        /// Serialize the object as JSON
        /// </summary>
        /// <param name="obj">Object to serialize</param>
        /// <returns>JSON as String</returns>
        public string Serialize(object obj)
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonTextWriter = new JsonTextWriter(stringWriter))
                {
                    jsonTextWriter.Formatting = Formatting.Indented;
                    jsonTextWriter.QuoteChar = '"';
                    _serializer.Serialize(jsonTextWriter, obj);
                    jsonTextWriter.Flush();
                    jsonTextWriter.Close();
                    var result = stringWriter.ToString();
                    stringWriter.FlushAsync();
                    stringWriter.Close();
                    return result;
                }
            }
        }

        public StringBuilder SerializeToStringBuilder(object obj)
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonTextWriter = new JsonTextWriter(stringWriter))
                {
                    jsonTextWriter.Formatting = Formatting.Indented;
                    jsonTextWriter.QuoteChar = '"';

                    _serializer.Serialize(jsonTextWriter, obj);
                    jsonTextWriter.Flush();
                    jsonTextWriter.Close();
                    var result = stringWriter.GetStringBuilder();
                    stringWriter.FlushAsync();
                    stringWriter.Close();
                    return result;
                }
            }
        }

        public T Deserialize<T>(IRestResponse response)
        {
            var content = response.Content;
            return StringToObject<T>(content);
        }

        public T Deserialize<T>(string response)
        {
            return StringToObject<T>(response);
        }

        private T StringToObject<T>(string content)
        {
            using (var stringReader = new StringReader(content))
            {
                using (var jsonTextReader = new JsonTextReader(stringReader))
                {
                    return _serializer.Deserialize<T>(jsonTextReader);
                }
            }
        }


        public T Deserialize<T>(TextReader textReader)
        {
            using (var jsonTextReader = new JsonTextReader(textReader))
            {
                return _serializer.Deserialize<T>(jsonTextReader);
            }
        }

        /// <summary>
        /// Unused for JSON Serialization
        /// </summary>
        public string DateFormat { get; set; }

        /// <summary>
        /// Unused for JSON Serialization
        /// </summary>
        public string RootElement { get; set; }

        /// <summary>
        /// Unused for JSON Serialization
        /// </summary>
        public string Namespace { get; set; }

        /// <summary>
        /// Content type for serialized content
        /// </summary>
        public string ContentType { get; set; }
    }

}



