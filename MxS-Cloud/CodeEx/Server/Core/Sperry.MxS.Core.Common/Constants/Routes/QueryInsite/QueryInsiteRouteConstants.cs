using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes.QueryInsite
{
    /// <summary>
    /// Route constants for QueryInsite microservice endpoints
    /// </summary>
    public static class QueryInsiteRouteConstants
    {
        /// <summary>
        /// Base URL for QueryInsite API
        /// </summary>
        public const string BaseUrl = "api/v3";

        /// <summary>
        /// Base route for QueryInsite controller
        /// </summary>
        public const string QueryInsiteBase = "queryinsite";

        // WebApp Controller Routes (without "queryinsite/" prefix) - these go in [HttpGet(...)] attributes
        public const string WellListRoute = QueryInsiteBase + "/welllist";
        public const string GetSurveysRoute = QueryInsiteBase + "/GetSurveys";
        public const string SurveyHierarchyRoute = QueryInsiteBase + "/survey-hierarchy";
        public const string WellSummaryRoute = QueryInsiteBase + "/wellsummary";
        public const string RunsRoute = QueryInsiteBase + "/runs";
        public const string GetRunByNumber = QueryInsiteBase + "/runs/{runNumber}";
        public const string RunsTimeRangeRoute = QueryInsiteBase + "/runs/time-range";
        public const string ValidateRoute = QueryInsiteBase + "/validate";
        public const string DefaultServerRoute = QueryInsiteBase + "/default-server";
        public const string ServerHistoryRoute = QueryInsiteBase + "/server-history";
        public const string CurrentServerRoute = QueryInsiteBase + "/current-server";
        
        // Server management routes - WebApp Controller
        public const string ConnectServerRoute = QueryInsiteBase + "/servers/connect";
        public const string ServerListRoute = QueryInsiteBase + "/servers/list";
        public const string SelectServerRoute = QueryInsiteBase + "/servers/select";
        public const string RemoveServerRoute = QueryInsiteBase + "/servers/{ipAddress}";

        // Full routes for Communicator (with "queryinsite/" prefix) - these are used in communicator to call microservice
        /// <summary>
        /// Get list of wells from INSITE server
        /// GET queryinsite/welllist?ipAddress={ipAddress}
        /// </summary>
        public const string GetWellList = "queryinsite/welllist";

        /// <summary>
        /// Get detailed well information for a specific well
        /// GET queryinsite/wellsummary?wellName={wellName}&ipAddress={ipAddress}
        /// </summary>
        public const string GetWellSummary = "queryinsite/wellsummary";

        /// <summary>
        /// Get all runs for a specific well
        /// GET queryinsite/runs?wellId={wellId}&ipAddress={ipAddress}
        /// </summary>
        public const string GetRuns = "queryinsite/runs";

        /// <summary>
        /// Get specific run by run number
        /// GET queryinsite/runs/{runNumber}?wellId={wellId}&toolType={toolType}&ipAddress={ipAddress}
        /// </summary>
        public const string GetRunByNumberFull = "queryinsite/runs";

        /// <summary>
        /// Get time range for a specific run
        /// GET queryinsite/runs/time-range?wellId={wellId}&runNumber={runNumber}&ipAddress={ipAddress}
        /// </summary>
        public const string GetRunTimeRange = "queryinsite/runs/time-range";

        /// <summary>
        /// Get complete surveys for a specific run
        /// GET queryinsite/GetSurveys?ipAddress={ipAddress}&wellId={wellId}&runNumber={runNumber}&record={record}&description={description}
        /// </summary>
        public const string GetCompleteSurveys = "queryinsite/GetSurveys";

        /// <summary>
        /// Get survey hierarchy for a specific well
        /// GET queryinsite/survey-hierarchy?wellId={wellId}&ipAddress={ipAddress}
        /// </summary>
        public const string GetSurveyHierarchy = "queryinsite/survey-hierarchy";

        /// <summary>
        /// Validate connection to INSITE server
        /// GET queryinsite/validate?ipAddress={ipAddress}
        /// </summary>
        public const string ValidateConnection = "queryinsite/validate";

        /// <summary>
        /// Get default INSITE server from cache
        /// GET queryinsite/default-server
        /// </summary>
        public const string GetDefaultServer = "queryinsite/default-server";

        /// <summary>
        /// Get server history from cache
        /// GET queryinsite/server-history
        /// </summary>
        public const string GetServerHistory = "queryinsite/server-history";

        /// <summary>
        /// Add server to history cache
        /// POST queryinsite/server-history
        /// </summary>
        public const string AddServerToHistory = "queryinsite/server-history";

        /// <summary>
        /// Get current ADI server being used
        /// GET queryinsite/current-server
        /// </summary>
        public const string GetCurrentServer = "queryinsite/current-server";
        
        // Server management - full routes for Communicator
        /// <summary>
        /// Connect to INSITE server with credentials
        /// POST queryinsite/servers/connect?ipAddress={ipAddress}&username={username}&password={password}
        /// </summary>
        public const string ConnectToServer = "queryinsite/servers/connect";
        
        /// <summary>
        /// Get list of all cached server connections
        /// GET queryinsite/servers/list
        /// </summary>
        public const string GetServerList = "queryinsite/servers/list";
        
        /// <summary>
        /// Select a server from cache
        /// POST queryinsite/servers/select?ipAddress={ipAddress}
        /// </summary>
        public const string SelectServer = "queryinsite/servers/select";
        
        /// <summary>
        /// Remove server from cache
        /// DELETE queryinsite/servers/{ipAddress}
        /// </summary>
        public const string RemoveServer = "queryinsite/servers";

        /// <summary>
        /// Browse server with domain
        /// GET queryinsite/servers/browse-with-domain
        /// </summary>
        public const string BrowseServerWithDomainRoute = QueryInsiteBase + "/servers/browse-with-domain";
    }
}
