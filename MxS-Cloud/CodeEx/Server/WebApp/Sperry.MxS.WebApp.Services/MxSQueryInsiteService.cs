using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using System.Collections.Generic;

namespace Sperry.MxS.WebApp.Services
{
    /// <summary>
    /// Service implementation for QueryInsite operations
    /// Follows the same pattern as MxSWellService
    /// </summary>
    public class MxSQueryInsiteService : IMxSQueryInsiteService
    {
        private readonly IMxSQueryInsiteCommunicator _queryInsiteCommunicator;

        public MxSQueryInsiteService(IMxSQueryInsiteCommunicator queryInsiteCommunicator)
        {
            _queryInsiteCommunicator = queryInsiteCommunicator;
        }

        public ResultObject<List<string>> GetWellList(string accessToken, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetWellList(accessToken, ipAddress);
        }

        public ResultObject<Well> GetWellSummary(string accessToken, string wellName, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetWellSummary(accessToken, wellName, ipAddress);
        }

        public ResultObject<List<Run>> GetRuns(string accessToken, string wellId, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetRuns(accessToken, wellId, ipAddress);
        }

        public ResultObject<Run> GetRun(string accessToken, string wellId, string runNumber, string toolType = null, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetRun(accessToken, wellId, runNumber, toolType, ipAddress);
        }

        public ResultObject<object> GetRunTimeRange(string accessToken, string wellId, string runNumber, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetRunTimeRange(accessToken, wellId, runNumber, ipAddress);
        }

        public ResultObject<byte[]> GetCompleteSurveys(string accessToken, string ipAddress, string wellId, string runNumber, string record = "Survey", string description = "Realtime")
        {
            return _queryInsiteCommunicator.GetCompleteSurveys(accessToken, ipAddress, wellId, runNumber, record, description);
        }

        public ResultObject<List<InsiteHierarchy>> GetSurveyHierarchy(string accessToken, string wellId, string ipAddress = null)
        {
            return _queryInsiteCommunicator.GetSurveyHierarchy(accessToken, wellId, ipAddress);
        }

        public ResultObject<bool> ValidateConnection(string accessToken, string ipAddress)
        {
            return _queryInsiteCommunicator.ValidateConnection(accessToken, ipAddress);
        }

        public ResultObject<string> GetDefaultServer(string accessToken)
        {
            return _queryInsiteCommunicator.GetDefaultServer(accessToken);
        }

        public ResultObject<IList<string>> GetServerHistory(string accessToken)
        {
            return _queryInsiteCommunicator.GetServerHistory(accessToken);
        }

        public ResultObject<string> AddServerToHistory(string accessToken, string ipAddress)
        {
            return _queryInsiteCommunicator.AddServerToHistory(accessToken, ipAddress);
        }

        public ResultObject<string> GetCurrentServer(string accessToken)
        {
            return _queryInsiteCommunicator.GetCurrentServer(accessToken);
        }
        
        public ResultObject<object> ConnectToServer(string accessToken, string ipAddress, string username = "", string password = "")
        {
            return _queryInsiteCommunicator.ConnectToServer(accessToken, ipAddress, username, password);
        }
        
        public ResultObject<object> GetServerList(string accessToken)
        {
            return _queryInsiteCommunicator.GetServerList(accessToken);
        }
        
        public ResultObject<object> SelectServer(string accessToken, string ipAddress)
        {
            return _queryInsiteCommunicator.SelectServer(accessToken, ipAddress);
        }
        
        public ResultObject<bool> RemoveServer(string accessToken, string ipAddress)
        {
            return _queryInsiteCommunicator.RemoveServer(accessToken, ipAddress);
        }

        public ResultObject<object> BrowseServerWithDomain(string accessToken)
        {
            return _queryInsiteCommunicator.BrowseServerWithDomain(accessToken);
        }
    }
}
