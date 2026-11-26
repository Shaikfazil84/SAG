using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Interfaces
{
    /// <summary>
    /// Interface for communicating with microservices in the system.
    /// </summary>
    public interface IServerCommunicator
    {
        /// <summary>
        /// Sends a GET request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        Task<TResponse> GetAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string>? customHeaders = null);
        
        /// <summary>
        /// Sends a POST request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="data">The data to send in the request body.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        Task<TResponse> PostAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string>? customHeaders = null);
        
        /// <summary>
        /// Sends a PUT request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="data">The data to send in the request body.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        Task<TResponse> PutAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string>? customHeaders = null);
        
        /// <summary>
        /// Sends a DELETE request to the specified microservice endpoint.
        /// </summary>
        /// <typeparam name="TResponse">The type of the response object.</typeparam>
        /// <param name="serverEnum">The target microservice.</param>
        /// <param name="endpoint">The API endpoint path.</param>
        /// <param name="customHeaders">Optional custom HTTP headers.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response object.</returns>
        Task<TResponse> DeleteAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string>? customHeaders = null);
    }
}
