using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Requests;
using Microsoft.Extensions.Logging;

namespace Sperry.MxS.Core.Common.Utilities
{
    public class HTTPUtilities
    {
        // One client per proxy configuration. Credentials are deliberately NOT bound to the handler:
        // a handler is shared between callers, so a bound credential would authenticate everyone's
        // requests as whoever happened to call first after start-up.
        private static readonly ConcurrentDictionary<string, HttpClient> _httpClients = new ConcurrentDictionary<string, HttpClient>();

        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(3);

        private static HttpClient GetHttpClient(ExternalWebRequest parameters)
        {
            string key = string.Join("|", parameters.ProxyUrl, parameters.ProxyUserName, parameters.ProxyDomain);

            return _httpClients.GetOrAdd(key, _ =>
            {
                HttpClientHandler httpClientHandler = new HttpClientHandler();
                httpClientHandler.UseProxy = true;
                if (!string.IsNullOrEmpty(parameters.ProxyUrl))
                {
                    WebProxy webProxy = new WebProxy(parameters.ProxyUrl, BypassOnLocal: true);
                    if (!string.IsNullOrEmpty(parameters.ProxyUserName))
                    {
                        webProxy.Credentials = new NetworkCredential(parameters.ProxyUserName, parameters.ProxyPassword, parameters.ProxyDomain);
                    }
                    else
                    {
                        webProxy.UseDefaultCredentials = true;
                    }

                    httpClientHandler.Proxy = webProxy;
                }
                else
                {
                    httpClientHandler.Proxy = WebRequest.DefaultWebProxy;
                }

                // Timeouts are applied per request, so the shared client must not impose one of its own.
                return new HttpClient(httpClientHandler) { Timeout = Timeout.InfiniteTimeSpan };
            });
        }

        private static HttpRequestMessage CreateRequest(ExternalWebRequest parameters, string contentType = "")
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, parameters.Url);
            request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = false };

            if (!string.IsNullOrEmpty(parameters.UserName))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                    Convert.ToBase64String(Encoding.ASCII.GetBytes($"{parameters.UserName}:{parameters.Password}")));
            }

            if (!string.IsNullOrWhiteSpace(contentType))
            {
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
            }

            return request;
        }

        private static TimeSpan ResolveTimeout(ExternalWebRequest parameters)
        {
            return parameters.Timeout != TimeSpan.Zero ? parameters.Timeout : DefaultTimeout;
        }

        public static async Task<string> GetWebpageResponseAsync(ExternalWebRequest parameters, string contentType = "")
        {
            HttpClient client = GetHttpClient(parameters);
            using (HttpRequestMessage request = CreateRequest(parameters, contentType))
            using (CancellationTokenSource cts = new CancellationTokenSource(ResolveTimeout(parameters)))
            {
                HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                return await response.Content.ReadAsStringAsync();
            }
        }

        public static async Task<string> GetWebpageSourceAsync(ExternalWebRequest parameters)
        {
            try
            {
                return await GetWebpageSource(parameters);
            }
            catch
            {
            }

            return string.Empty;
        }

        public static async Task<string> GetWebpageSource(ExternalWebRequest parameters)
        {
            HttpClient client = GetHttpClient(parameters);
            using (HttpRequestMessage request = CreateRequest(parameters))
            using (CancellationTokenSource cts = new CancellationTokenSource(ResolveTimeout(parameters)))
            {
                HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                try
                {
                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
                catch (Exception)
                { }
            }
            return string.Empty;
        }

        public static async Task<string> GetWebpageSourceAsyncEx(ExternalWebRequest parameters)
        {
            try
            {
                return await GetWebpageSourceEx(parameters);
            }
            catch
            { }
            return string.Empty;
        }

        public static async Task<string> GetWebpageSourceEx(ExternalWebRequest parameters, ILogger maxSurveyLogger = null)
        {
            HttpClient client = GetHttpClient(parameters);
            try
            {
                using (HttpRequestMessage request = CreateRequest(parameters))
                using (CancellationTokenSource cts = new CancellationTokenSource(ResolveTimeout(parameters)))
                {
                    HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                    try
                    {
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        maxSurveyLogger?.LogCritical($"Error while reading directory listing from {parameters.Url} - {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                maxSurveyLogger?.LogCritical($"Error while sending request to {parameters.Url} - {ex.Message}");
            }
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
