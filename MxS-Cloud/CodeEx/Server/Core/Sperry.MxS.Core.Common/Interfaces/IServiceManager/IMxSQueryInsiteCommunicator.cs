using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Interfaces.IServiceManager
{
    /// <summary>
    /// Communicator interface for QueryInsite microservice operations
    /// </summary>
    public interface IMxSQueryInsiteCommunicator : IMxSCommunicatorBase
    {
        ResultObject<List<string>> GetWellList(string accessToken, string ipAddress = null);
        ResultObject<Well> GetWellSummary(string accessToken, string wellName, string ipAddress = null);
        ResultObject<List<Run>> GetRuns(string accessToken, string wellId, string ipAddress = null);
        ResultObject<Run> GetRun(string accessToken, string wellId, string runNumber, string toolType = null, string ipAddress = null);
        ResultObject<object> GetRunTimeRange(string accessToken, string wellId, string runNumber, string ipAddress = null);
        ResultObject<byte[]> GetCompleteSurveys(string accessToken, string ipAddress, string wellId, string runNumber, string record = "Survey", string description = "Realtime");
        ResultObject<List<InsiteHierarchy>> GetSurveyHierarchy(string accessToken, string wellId, string ipAddress = null);
        ResultObject<bool> ValidateConnection(string accessToken, string ipAddress);
        ResultObject<string> GetDefaultServer(string accessToken);
        ResultObject<IList<string>> GetServerHistory(string accessToken);
        ResultObject<string> AddServerToHistory(string accessToken, string ipAddress);
        ResultObject<string> GetCurrentServer(string accessToken);
        
        // Server management
        ResultObject<object> ConnectToServer(string accessToken, string ipAddress, string username = "", string password = "");
        ResultObject<object> GetServerList(string accessToken);
        ResultObject<object> SelectServer(string accessToken, string ipAddress);
        ResultObject<bool> RemoveServer(string accessToken, string ipAddress);
        ResultObject<object> BrowseServerWithDomain(string accessToken);
    }
}
