using MaxSurvey.Agent.Common.Models.Results;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces.IServiceManager
{
    public interface IMxSCommunicatorBase
    {
        string URL { get; set; }

        string ServerName { get; set; }
        //Task<ResultObject<T>> PostServerAsync<T>(string url, object parameter, string token = "");

        //Task<ResultObject<T>> PostToServerAsync<T>(string url, object parameter, string token = "");

        //ResultObject<T> GetServerResponse<T>(string url, string token = "");

        //Task<ResultObject<T>> GetServerResponseAsync<T>(string url, string token = "");

        T Execute<T>(RestRequest request, string token) where T : ResultObject, new();

        RestRequest CreateRequest(Method requestMethod, string endPoint, int? timeOut = null);
    }
}
