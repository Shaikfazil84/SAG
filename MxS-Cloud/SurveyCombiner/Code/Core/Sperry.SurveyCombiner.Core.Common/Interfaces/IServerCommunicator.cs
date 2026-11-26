using Sperry.SurveyCombiner.Core.Common.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sperry.SurveyCombiner.Core.Common.Interfaces
{
    public interface IServerCommunicator
    {
        Task<TResponse> GetAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string> customHeaders = null);
        Task<TResponse> PostAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string> customHeaders = null);
    }
}
