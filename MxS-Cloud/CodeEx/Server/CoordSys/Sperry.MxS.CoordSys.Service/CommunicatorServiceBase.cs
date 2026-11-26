using Sperry.MxS.CoordSys.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.CoordSys.Common.Interfaces.IServiceManager;
using Microsoft.Build.Framework;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Sperry.MxS.CoordSys.Service
{
    public abstract class CommunicatorServiceBase
    {
        private readonly ILogger<CommunicatorServiceBase> _logger;
        public abstract string URL { get; protected set; }

        private HttpClient _httpClient;

        public CommunicatorServiceBase(ILogger<CommunicatorServiceBase> logger)
        {
            _logger = logger;
        }

        public ResultObject<T> GetServerResponse<T>(string url, string token = "")
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] GetServerResponse START - URL: {url}, Type: {typeof(T).Name}, Memory: {memStart / 1024 / 1024} MB, Thread: {System.Threading.Thread.CurrentThread.ManagedThreadId}");
            
            ResultObject<T> result = new ResultObject<T>();
            HttpResponseMessage responseToolsSupported = null;
            
            try
            {
                long memBeforeHttpClient = GC.GetTotalMemory(false);
                HttpClient httpClient = GetHttpClient(token);
                long memAfterHttpClient = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] GetServerResponse - HttpClient created, Memory Delta: {(memAfterHttpClient - memBeforeHttpClient) / 1024} KB");
                
                long memBeforeGetAsync = GC.GetTotalMemory(false);
                responseToolsSupported = httpClient.GetAsync(url).Result;
                long memAfterGetAsync = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] GetServerResponse - GetAsync completed, StatusCode: {responseToolsSupported.StatusCode}, Memory Delta: {(memAfterGetAsync - memBeforeGetAsync) / 1024} KB");
                
                if (responseToolsSupported.IsSuccessStatusCode)
                {
                    long memBeforeRead = GC.GetTotalMemory(false);
                    string data = responseToolsSupported.Content.ReadAsStringAsync().Result;
                    long memAfterRead = GC.GetTotalMemory(false);
                    int dataLength = data?.Length ?? 0;
                    _logger.LogCritical($"[MEMORY] GetServerResponse - Content read, Length: {dataLength} chars ({dataLength / 1024} KB), Memory Delta: {(memAfterRead - memBeforeRead) / 1024} KB");

                    if (data != null)
                    {
                        long memBeforeDeserialize = GC.GetTotalMemory(false);
                        result = JsonConvert.DeserializeObject<ResultObject<T>>(data);
                        long memAfterDeserialize = GC.GetTotalMemory(false);
                        _logger.LogCritical($"[MEMORY] GetServerResponse - Deserialized, Memory Delta: {(memAfterDeserialize - memBeforeDeserialize) / 1024} KB");
                        
                        // Clear the string to help GC
                        data = null;
                        
                        return result;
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
                long memError = GC.GetTotalMemory(false);
                result.AddError(ex.Message ?? "");
                _logger.LogCritical(ex, $"[MEMORY] GetServerResponse EXCEPTION - Type: {ex.GetType().Name}, Message: {ex.Message}, Memory: {memError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
            }
            finally
            {
                if (responseToolsSupported != null)
                {
                    responseToolsSupported.Dispose();
                    _logger.LogCritical($"[MEMORY] GetServerResponse - Response disposed");
                }
                
                long memEnd = GC.GetTotalMemory(false);
                sw.Stop();
                _logger.LogCritical($"[MEMORY] GetServerResponse END - Duration: {sw.ElapsedMilliseconds}ms, Memory Start: {memStart / 1024 / 1024} MB, Memory End: {memEnd / 1024 / 1024} MB, Total Delta: {(memEnd - memStart) / 1024} KB");
            }
            
            return result;
        }

        public ResultObject<byte[]> GetServerResponseWell<T>(string url, string token = "")
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] GetServerResponseWell START - URL: {url}, Memory: {memStart / 1024 / 1024} MB");
            
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            HttpResponseMessage responseToolsSupported = null;
            
            try
            {
                HttpClient httpClient = GetHttpClient(token);
                
                long memBeforeGetAsync = GC.GetTotalMemory(false);
                responseToolsSupported = httpClient.GetAsync(url).Result;
                long memAfterGetAsync = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] GetServerResponseWell - GetAsync completed, Memory Delta: {(memAfterGetAsync - memBeforeGetAsync) / 1024} KB");
                
                if (responseToolsSupported.IsSuccessStatusCode)
                {
                    long memBeforeRead = GC.GetTotalMemory(false);
                    var result2 = responseToolsSupported.Content.ReadAsStringAsync().Result.Replace("\"", string.Empty);
                    long memAfterRead = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] GetServerResponseWell - String read, Length: {result2.Length} chars, Memory Delta: {(memAfterRead - memBeforeRead) / 1024} KB");
                    
                    long memBeforeBase64 = GC.GetTotalMemory(false);
                    var data = Convert.FromBase64String(result2);
                    long memAfterBase64 = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] GetServerResponseWell - Base64 decoded, Bytes: {data.Length} ({data.Length / 1024} KB), Memory Delta: {(memAfterBase64 - memBeforeBase64) / 1024} KB");
                    
                    // Clear string to help GC
                    result2 = null;

                    if (data != null)
                    {
                        result.Data = data;
                        return result;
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
                long memError = GC.GetTotalMemory(false);
                result.AddError(ex.Message ?? "");
                _logger.LogCritical(ex, $"[MEMORY] GetServerResponseWell EXCEPTION - Type: {ex.GetType().Name}, Memory: {memError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
            }
            finally
            {
                if (responseToolsSupported != null)
                {
                    responseToolsSupported.Dispose();
                }
                
                long memEnd = GC.GetTotalMemory(false);
                sw.Stop();
                _logger.LogCritical($"[MEMORY] GetServerResponseWell END - Duration: {sw.ElapsedMilliseconds}ms, Total Delta: {(memEnd - memStart) / 1024} KB");
            }
            
            return result;
        }

        public ResultObject<T> PostToServer<T>(string url, object parameter, string token = "")
        {
            var sw = Stopwatch.StartNew();
            long memStart = GC.GetTotalMemory(false);
            string paramType = parameter?.GetType().Name ?? "null";
            _logger.LogCritical($"[MEMORY] PostToServer START - URL: {url}, ParamType: {paramType}, Memory: {memStart / 1024 / 1024} MB");
            
            ResultObject<T> result = new ResultObject<T>();
            HttpResponseMessage responseToolsSupported = null;
            HttpRequestMessage httpRequestMessage = null;
            
            try
            {
                HttpClient httpClient = GetHttpClient(token);
                
                long memBeforeSerialize = GC.GetTotalMemory(false);
                if (parameter is MultipartFormDataContent)
                {
                    httpRequestMessage = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(httpClient.BaseAddress, url),
                        Method = HttpMethod.Post,
                        Content = (MultipartFormDataContent)parameter
                    };
                    _logger.LogCritical($"[MEMORY] PostToServer - MultipartFormDataContent request created");
                }
                else
                {
                    string json = JsonConvert.SerializeObject(parameter);
                    long memAfterSerialize = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] PostToServer - JSON serialized, Length: {json.Length} chars ({json.Length / 1024} KB), Memory Delta: {(memAfterSerialize - memBeforeSerialize) / 1024} KB");
                    
                    httpRequestMessage = new HttpRequestMessage()
                    {
                        RequestUri = new Uri(httpClient.BaseAddress, url),
                        Method = HttpMethod.Post,
                        Content = new StringContent(json, Encoding.UTF8, "application/json")
                    };
                    
                    // Clear JSON string
                    json = null;
                }
                
                long memBeforeSend = GC.GetTotalMemory(false);
                responseToolsSupported = httpClient.SendAsync(httpRequestMessage).Result;
                long memAfterSend = GC.GetTotalMemory(false);
                _logger.LogCritical($"[MEMORY] PostToServer - SendAsync completed, StatusCode: {responseToolsSupported.StatusCode}, Memory Delta: {(memAfterSend - memBeforeSend) / 1024} KB");
                
                if (responseToolsSupported.IsSuccessStatusCode)
                {
                    long memBeforeRead = GC.GetTotalMemory(false);
                    var data = responseToolsSupported.Content.ReadAsStringAsync().Result;
                    long memAfterRead = GC.GetTotalMemory(false);
                    _logger.LogCritical($"[MEMORY] PostToServer - Response read, Length: {data?.Length ?? 0} chars, Memory Delta: {(memAfterRead - memBeforeRead) / 1024} KB");

                    if (data != null)
                    {
                        long memBeforeDeserialize = GC.GetTotalMemory(false);
                        result = JsonConvert.DeserializeObject<ResultObject<T>>(data);
                        long memAfterDeserialize = GC.GetTotalMemory(false);
                        _logger.LogCritical($"[MEMORY] PostToServer - Response deserialized, Memory Delta: {(memAfterDeserialize - memBeforeDeserialize) / 1024} KB");
                        
                        data = null;
                        return result;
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
                long memError = GC.GetTotalMemory(false);
                result.AddError(ex.Message ?? "");
                _logger.LogCritical(ex, $"[MEMORY] PostToServer EXCEPTION - Type: {ex.GetType().Name}, Memory: {memError / 1024 / 1024} MB, StackTrace: {ex.StackTrace}");
            }
            finally
            {
                if (httpRequestMessage != null)
                {
                    httpRequestMessage.Dispose();
                }
                if (responseToolsSupported != null)
                {
                    responseToolsSupported.Dispose();
                }
                
                long memEnd = GC.GetTotalMemory(false);
                sw.Stop();
                _logger.LogCritical($"[MEMORY] PostToServer END - Duration: {sw.ElapsedMilliseconds}ms, Total Delta: {(memEnd - memStart) / 1024} KB");
            }

            return result;
        }

        private HttpClient GetHttpClient(string token)
        {
            long memBefore = GC.GetTotalMemory(false);
            _httpClient = new HttpClient();
            _httpClient.Timeout = new TimeSpan(0, 5, 0);
            _httpClient.BaseAddress = new Uri(URL);
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            long memAfter = GC.GetTotalMemory(false);
            _logger.LogCritical($"[MEMORY] GetHttpClient - Created new HttpClient, URL: {URL}, Memory Delta: {(memAfter - memBefore) / 1024} KB");
            return _httpClient;
        }
    }
}
