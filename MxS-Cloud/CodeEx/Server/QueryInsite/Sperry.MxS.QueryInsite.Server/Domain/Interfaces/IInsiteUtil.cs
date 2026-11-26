using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using System.Collections.Generic;
using Sperry.MxS.QueryInsite.Server.Domain.Models.DTOs;
using Sperry.MxS.QueryInsite.Server.Services;

namespace Sperry.MxS.QueryInsite.Server.Domain.Interfaces
{
    /// <summary>
    /// Interface for INSITE utility operations
    /// </summary>
    public interface IInsiteUtil
    {
        /// <summary>
        /// Browse and select INSITE server
        /// </summary>
        string BrowseInsiteServer();

        /// <summary>
        ServerBrowseResult BrowseInsiteServerWithDomain();

        /// <summary>
        /// Gets list of wells from INSITE server
        /// </summary>
        List<string> GetWellListAsync(string insiteServer);

        /// <summary>
        /// Gets list of wells from INSITE server with credentials
        /// </summary>
        List<string> GetWellListAsync(string insiteServer, string username, string password);

        /// <summary>
        /// Gets surveys for a specific description
        /// </summary>
        List<RawSurvey> GetSurveysOfDescriptionAsync(
            string insiteServer, 
            string wellName, 
            string run, 
            string record,
            string description);

        /// <summary>
        /// Gets surveys for a specific description with credentials
        /// </summary>
        List<RawSurvey> GetSurveysOfDescriptionAsync(
            string insiteServer, 
            string wellName, 
            string run, 
            string record,
            string description,
            string username,
            string password);

        /// <summary>
        /// Gets survey descriptions/hierarchy for a well
        /// </summary>
        List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWellAsync(string insiteServer, string well);

        /// <summary>
        /// Gets survey descriptions/hierarchy for a well with credentials
        /// </summary>
        List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWellAsync(string insiteServer, string well, string username, string password);

        /// <summary>
        /// Gets current well name from server
        /// </summary>
        string GetCurrentWellName(string insiteServer);

        /// <summary>
        /// Gets current well name from server with credentials
        /// </summary>
        string GetCurrentWellName(string insiteServer, string username, string password);

        /// <summary>
        /// Validates connection to INSITE server with credentials
        /// </summary>
        bool ValidateConnection(string insiteServer, string username, string password);

        #region Domain/Server Discovery Methods

        /// <summary>
        /// Gets all available domains on the network
        /// </summary>
        List<InsiteDomain> GetAvailableDomains();

        /// <summary>
        /// Gets all servers within a specific domain
        /// </summary>
        List<string> GetServersInDomain(string domainName);

        /// <summary>
        /// Gets detailed server information
        /// </summary>
        InsiteServerInfo GetServerInfo(string serverAddress);

        /// <summary>
        /// Validates if a server is accessible
        /// </summary>
        bool ValidateServerConnection(string serverAddress);

        /// <summary>
        /// Opens native browser dialog to discover and select domain/server
        /// </summary>
        ServerConnection BrowseForServerWithDomain();

        #endregion
    }
}
