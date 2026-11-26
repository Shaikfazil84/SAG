using Sperry.Survey.QC.Witsml.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Common.Interfaces
{
    public interface IServerCommunicator
    {
        Task<TResponse> GetAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string> customHeaders = null);

        Task<TResponse> PostAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string> customHeaders = null);

        Task<TResponse> PutAsync<TResponse>(ServerEnum serverEnum, string endpoint, object data, Dictionary<string, string> customHeaders = null);

        Task<TResponse> DeleteAsync<TResponse>(ServerEnum serverEnum, string endpoint, Dictionary<string, string> customHeaders = null);
    }
}
