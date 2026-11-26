using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.QueryInsite;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using System.Collections.Generic;
using System.Web;

namespace Sperry.MxS.Core.Infrastructure.Services
{
    /// <summary>
    /// Communicator implementation for QueryInsite microservice
    /// Follows the same pattern as MxSObservatoryServiceCommunicator
    /// </summary>
    public class MxSQueryInsiteCommunicator : CommunicatorServiceBase, IMxSQueryInsiteCommunicator
    {
        public MxSQueryInsiteCommunicator(ILoggerFactory loggerFactory, MxSQueryInsiteCommunicationInfo mxsQueryInsiteCommunicationInfo) : base(loggerFactory)
        {
            URL = mxsQueryInsiteCommunicationInfo.Address;
        }

        public override string URL { get; protected set; }

        public ResultObject<List<string>> GetWellList(string accessToken, string ipAddress = null)
        {
            string endpoint = string.IsNullOrEmpty(ipAddress) 
                ? QueryInsiteRouteConstants.GetWellList
                : $"{QueryInsiteRouteConstants.GetWellList}?ipAddress={ipAddress}";
            return GetServerResponse<List<string>>(endpoint, accessToken);
        }

        public ResultObject<Well> GetWellSummary(string accessToken, string wellName, string ipAddress = null)
        {
            string encodedWellName = HttpUtility.UrlEncode(wellName);
            string endpoint = string.IsNullOrEmpty(ipAddress)
                ? $"{QueryInsiteRouteConstants.GetWellSummary}?wellName={encodedWellName}"
                : $"{QueryInsiteRouteConstants.GetWellSummary}?wellName={encodedWellName}&ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            return GetServerResponse<Well>(endpoint, accessToken);
        }

        public ResultObject<List<Run>> GetRuns(string accessToken, string wellId, string ipAddress = null)
        {
            string encodedWellId = HttpUtility.UrlEncode(wellId);
            string endpoint = string.IsNullOrEmpty(ipAddress)
                ? $"{QueryInsiteRouteConstants.GetRuns}?wellId={encodedWellId}"
                : $"{QueryInsiteRouteConstants.GetRuns}?wellId={encodedWellId}&ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            return GetServerResponse<List<Run>>(endpoint, accessToken);
        }

        public ResultObject<Run> GetRun(string accessToken, string wellId, string runNumber, string toolType = null, string ipAddress = null)
        {
            string endpoint = $"{QueryInsiteRouteConstants.GetRunByNumberFull}/{HttpUtility.UrlEncode(runNumber)}?wellId={HttpUtility.UrlEncode(wellId)}";
            
            if (!string.IsNullOrEmpty(toolType))
                endpoint += $"&toolType={HttpUtility.UrlEncode(toolType)}";
            
            if (!string.IsNullOrEmpty(ipAddress))
                endpoint += $"&ipAddress={HttpUtility.UrlEncode(ipAddress)}";

            return GetServerResponse<Run>(endpoint, accessToken);
        }

        public ResultObject<object> GetRunTimeRange(string accessToken, string wellId, string runNumber, string ipAddress = null)
        {
            string endpoint = string.IsNullOrEmpty(ipAddress)
                ? $"{QueryInsiteRouteConstants.GetRunTimeRange}?wellId={HttpUtility.UrlEncode(wellId)}&runNumber={HttpUtility.UrlEncode(runNumber)}"
                : $"{QueryInsiteRouteConstants.GetRunTimeRange}?wellId={HttpUtility.UrlEncode(wellId)}&runNumber={HttpUtility.UrlEncode(runNumber)}&ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            return GetServerResponse<object>(endpoint, accessToken);
        }

        public ResultObject<byte[]> GetCompleteSurveys(string accessToken, string ipAddress, string wellId, string runNumber, string record = "Survey", string description = "Realtime")
        {
            string endpoint = $"{QueryInsiteRouteConstants.GetCompleteSurveys}?wellId={HttpUtility.UrlEncode(wellId)}&runNumber={HttpUtility.UrlEncode(runNumber)}&record={HttpUtility.UrlEncode(record)}&description={HttpUtility.UrlEncode(description)}";
            
            if (!string.IsNullOrEmpty(ipAddress))
                endpoint += $"&ipAddress={HttpUtility.UrlEncode(ipAddress)}";

            return GetServerResponse<byte[]>(endpoint, accessToken);
        }

        public ResultObject<List<InsiteHierarchy>> GetSurveyHierarchy(string accessToken, string wellId, string ipAddress = null)
        {
            string endpoint = string.IsNullOrEmpty(ipAddress)
                ? $"{QueryInsiteRouteConstants.GetSurveyHierarchy}?wellId={HttpUtility.UrlEncode(wellId)}"
                : $"{QueryInsiteRouteConstants.GetSurveyHierarchy}?wellId={HttpUtility.UrlEncode(wellId)}&ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            return GetServerResponse<List<InsiteHierarchy>>(endpoint, accessToken);
        }

        public ResultObject<bool> ValidateConnection(string accessToken, string ipAddress)
        {
            return GetServerResponse<bool>($"{QueryInsiteRouteConstants.ValidateConnection}?ipAddress={HttpUtility.UrlEncode(ipAddress)}", accessToken);
        }

        public ResultObject<string> GetDefaultServer(string accessToken)
        {
            return GetServerResponse<string>(QueryInsiteRouteConstants.GetDefaultServer, accessToken);
        }

        public ResultObject<IList<string>> GetServerHistory(string accessToken)
        {
            return GetServerResponse<IList<string>>(QueryInsiteRouteConstants.GetServerHistory, accessToken);
        }

        public ResultObject<string> AddServerToHistory(string accessToken, string ipAddress)
        {
            return PostToServer<string>(QueryInsiteRouteConstants.AddServerToHistory, ipAddress, accessToken);
        }

        public ResultObject<string> GetCurrentServer(string accessToken)
        {
            return GetServerResponse<string>(QueryInsiteRouteConstants.GetCurrentServer, accessToken);
        }
        
        public ResultObject<object> ConnectToServer(string accessToken, string ipAddress, string username = "", string password = "")
        {
            string endpoint = $"{QueryInsiteRouteConstants.ConnectToServer}?ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            
            if (!string.IsNullOrEmpty(username))
                endpoint += $"&username={HttpUtility.UrlEncode(username)}";
            
            if (!string.IsNullOrEmpty(password))
                endpoint += $"&password={HttpUtility.UrlEncode(password)}";
            
            return PostToServer<object>(endpoint, null, accessToken);
        }
        
        public ResultObject<object> GetServerList(string accessToken)
        {
            return GetServerResponse<object>(QueryInsiteRouteConstants.GetServerList, accessToken);
        }
        
        public ResultObject<object> SelectServer(string accessToken, string ipAddress)
        {
            string endpoint = $"{QueryInsiteRouteConstants.SelectServer}?ipAddress={HttpUtility.UrlEncode(ipAddress)}";
            return PostToServer<object>(endpoint, null, accessToken);
        }
        
        public ResultObject<bool> RemoveServer(string accessToken, string ipAddress)
        {
            string endpoint = $"{QueryInsiteRouteConstants.RemoveServer}/{HttpUtility.UrlEncode(ipAddress)}";
            return DeleteFromServer<bool>(endpoint, accessToken);
        }

        public ResultObject<object> BrowseServerWithDomain(string accessToken)
        {
            return PostToServer<object>(QueryInsiteRouteConstants.BrowseServerWithDomainRoute, null, accessToken);
        }
    }
}
