using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Interfaces;
using SDS.SurveyQC.Common.Models.Configuration;
using System.Text;

namespace SDS.SurveyQC.Common.Services
{
    /// <summary>
    /// Communicates with configured servers using HTTP methods.
    /// </summary>
    public class ServerCommunicator : IServerCommunicator
    {
        private readonly Dictionary<ServerEnum, string> _serverAddresses;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServerCommunicator"/> class.
        /// </summary>
        /// <param name="applicationConfiguration">The application configuration containing microservice addresses.</param>
        public ServerCommunicator(
            ApplicationConfiguration applicationConfiguration)
        {
            _serverAddresses = applicationConfiguration.ServerAddresses;
        }

        /// <summary>
        /// Sends a GET request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        public async Task<TResponse> GetAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string>? customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).GetAsync(endpoint);
            return await HandleResponse<TResponse>(response);
        }

        /// <summary>
        /// Sends a POST request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="data">The data to send in the request body.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        public async Task<TResponse> PostAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string>? customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).PostAsync(endpoint, new StringContent(JsonConvert.SerializeObject(data, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }), Encoding.UTF8, "application/json"));
            return await HandleResponse<TResponse>(response);
        }

        /// <summary>
        /// Sends a PUT request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="data">The data to send in the request body.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        public async Task<TResponse> PutAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string>? customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).PutAsync(endpoint, new StringContent(JsonConvert.SerializeObject(data, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }), Encoding.UTF8, "application/json"));
            return await HandleResponse<TResponse>(response);
        }

        /// <summary>
        /// Sends a DELETE request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        public async Task<TResponse> DeleteAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string>? customHeaders = null)
        {
            HttpResponseMessage response = await GetHttpClient(serverEnum, customHeaders).DeleteAsync(endpoint);
            return await HandleResponse<TResponse>(response);
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                string problemDetailsJson = await response.Content.ReadAsStringAsync();
                ProblemDetails? problemDetails = JsonConvert.DeserializeObject<ProblemDetails>(problemDetailsJson);
                throw new Exception(problemDetails?.Detail ?? "Unknown error occurred");
            }
            return await response.Content.ReadAsAsync<T>();
        }

        private HttpClient GetHttpClient(ServerEnum serverEnum, Dictionary<string, string>? customHeaders)
        {
            HttpClient httpClient = new HttpClient()
            {
                BaseAddress = new Uri(_serverAddresses[serverEnum]),
                Timeout = new TimeSpan(0, 5, 0)
            };

            if (customHeaders != null && customHeaders.Count > 0)
            {
                foreach (KeyValuePair<string, string> header in customHeaders)
                {
                    if (!httpClient.DefaultRequestHeaders.Contains(header.Key))
                    {
                        httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                    }
                }
            }
            return httpClient;
        }
    }
}
