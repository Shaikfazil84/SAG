using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.SurveyCombiner.Core.Common.Enums;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;

namespace Sperry.SurveyCombiner.Core.Common.Services
{
    public class ServerCommunicator: IServerCommunicator
    {
        private readonly ILogger _logger;
        private readonly Dictionary<ServerEnum, string> _baseAddress;
        public ServerCommunicator(ILoggerFactory loggerFactory, ApplicationConfiguration applicationConfiguration)
        {
            _logger = loggerFactory.CreateLogger<ServerCommunicator>();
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

        private HttpClient GetHttpClient(ServerEnum serverEnum, Dictionary<string, string> customHeaders)
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri(_baseAddress[serverEnum]),
                Timeout = new TimeSpan(0,5,0)
            };
            if (customHeaders != null && customHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> header in customHeaders)
                {
                    if (!client.DefaultRequestHeaders.Contains(header.Key))
                    {
                        client.DefaultRequestHeaders.Add(header.Key, header.Value);
                    }
                }
            }
            return client;
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                string problemDetailsJson = await response.Content.ReadAsStringAsync();
                _logger.LogCritical("API Error : " + problemDetailsJson);
                ProblemDetails problemDetails = JsonConvert.DeserializeObject<ProblemDetails>(problemDetailsJson);
                throw new Exception(problemDetails.Detail);
            }
            return await response.Content.ReadAsAsync<T>();
        }
    }
}
