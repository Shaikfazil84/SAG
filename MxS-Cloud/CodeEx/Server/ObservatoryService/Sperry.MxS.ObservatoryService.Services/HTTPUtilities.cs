using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class HTTPUtilities
    {
        private static Dictionary<string, HttpClient> _httpClientList = new Dictionary<string, HttpClient>();
        private static int CONNECTION_MAX_COUNT = 50;
        private HttpClient _clientForObject = null;

        public HTTPUtilities(ExternalWebRequest webRequest)
        {
            _clientForObject = GetHttpClient(webRequest);
        }

        private HttpClient GetHttpClient(ExternalWebRequest parameters)
        {
            lock (_httpClientList)
            {
                if (!_httpClientList.ContainsKey(parameters.Url))
                {
                    var handler = new HttpClientHandler();
                    handler.UseProxy = true;
                    handler.Credentials = new NetworkCredential(parameters.UserName, parameters.Password);
                    if (!string.IsNullOrEmpty(parameters.ProxyUrl))
                    {
                        var proxy = new WebProxy(parameters.ProxyUrl, true);
                        proxy.Credentials = new NetworkCredential(parameters.ProxyUserName, parameters.ProxyPassword, parameters.ProxyDomain);
                        handler.Proxy = proxy;
                    }
                    else
                    {
                        handler.Proxy = WebRequest.DefaultWebProxy;
                    }
                    _httpClientList.Add(parameters.Url, new HttpClient(handler));
                }
                return _httpClientList[parameters.Url];
            }
        }

        public static void ReleaseConnections()
        {
            lock (_httpClientList)
            {
                if (_httpClientList.Count > CONNECTION_MAX_COUNT)
                {
                    foreach (string key in _httpClientList.Keys)
                    {
                        _httpClientList[key].Dispose();
                    }
                    _httpClientList.Clear();
                }
            }
        }

        public async Task<string> GetWebpageSourceAsync(ExternalWebRequest parameters)
        {
            try
            {
                if (parameters.Timeout != TimeSpan.Zero)
                {
                    _clientForObject.Timeout = parameters.Timeout;
                }
                _clientForObject.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = false };
                _clientForObject.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                    Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", parameters.UserName, parameters.Password))));
                HttpResponseMessage response = await _clientForObject.GetAsync(parameters.Url, HttpCompletionOption.ResponseHeadersRead); // Lijun - should async invoke here
                response.EnsureSuccessStatusCode(); // Throws exception for failure, we want that to happen  -Hank 20160429
                return response.Content.ReadAsStringAsync().Result;
            }
            catch
            { }
            return string.Empty;
        }
        public async Task<string> GetWebpageSourceAsyncEx(ExternalWebRequest parameters, ILogger maxSurveyLogger)
        {
            try
            {
                if (parameters.Timeout != TimeSpan.Zero)
                {
                    _clientForObject.Timeout = parameters.Timeout;
                }
                _clientForObject.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = false };
                _clientForObject.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                    Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", parameters.UserName, parameters.Password))));
                try
                {
                    HttpResponseMessage response = await WithTimeout<HttpResponseMessage>(_clientForObject.GetAsync(parameters.Url, HttpCompletionOption.ResponseHeadersRead), new TimeSpan(0, 3, 0));
                    try
                    {
                        response.EnsureSuccessStatusCode();
                        return WithTimeout<string>(response.Content.ReadAsStringAsync(), new TimeSpan(0, 3, 0)).Result;
                        //return response.Content.ReadAsStringAsync().WithTimeout().with.Result;
                    }
                    catch (Exception ex)
                    {
                        maxSurveyLogger.LogCritical($"Time out exception while getting station data - {ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    maxSurveyLogger.LogCritical($"Time out exception while sending request for  station data - {ex.Message}");
                }
            }
            catch
            { }
            return string.Empty;
        }
        public static async Task<TResult> WithTimeout<TResult>(Task<TResult> task, TimeSpan timeout)
        {
            if (task == await Task.WhenAny(task, Task.Delay(timeout)))
            {
                return await task;
            }
            throw new TimeoutException();
        }
    }
}
