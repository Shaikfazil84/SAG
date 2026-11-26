using Newtonsoft.Json;
using Sperry.Survey.QC.Witsml.Common.Enums;
using Sperry.Survey.QC.Witsml.Common.Interfaces;
using Sperry.Survey.QC.Witsml.Common.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Services
{
    public class ServerCommunicator : IServerCommunicator
    {
        private readonly Dictionary<ServerEnum, string> _baseAddress;

        public ServerCommunicator(ApplicationConfiguration applicationConfiguration)
        {
            _baseAddress = applicationConfiguration.BaseAddress;
        }

        public async Task<TResponse> GetAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string> customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).GetAsync(endpoint);
            return await HandleResponse<TResponse>(response);
        }

        public async Task<TResponse> PostAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string> customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).PostAsync(endpoint, new StringContent(JsonConvert.SerializeObject(data, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }), Encoding.UTF8, "application/json"));
            return await HandleResponse<TResponse>(response);
        }

        public async Task<TResponse> PutAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string> customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).PutAsync(endpoint, new StringContent(JsonConvert.SerializeObject(data, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }), Encoding.UTF8, "application/json"));
            return await HandleResponse<TResponse>(response);
        }

        public async Task<TResponse> DeleteAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string> customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).DeleteAsync(endpoint);
            return await HandleResponse<TResponse>(response);
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                string problemDetailsJson = await response.Content.ReadAsStringAsync();
                //_logger.LogCritical("API Error : " + problemDetailsJson);
                throw new Exception(problemDetailsJson);
                //ProblemDetails problemDetails = JsonConvert.DeserializeObject<ProblemDetails>(problemDetailsJson);
                //throw new Exception(problemDetails.Detail);
            }
            return JsonConvert.DeserializeObject<T>(await response.Content.ReadAsStringAsync());
        }

        private HttpClient GetHttpClient(ServerEnum serverEnum, Dictionary<string, string> customHeaders)
        {
            HttpClient httpClient = new HttpClient()
            {
                BaseAddress = new Uri(_baseAddress[serverEnum]),
                Timeout = new TimeSpan(0, 5, 0)
            };
            if (customHeaders != null && customHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> header in customHeaders)
                {
                    httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                }
            }
            return httpClient;
        }
    }
}
