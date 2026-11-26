namespace Sperry.MxS.QueryInsite.Server.Domain.Routes
{
    public static class QueryInsiteRouteConstants
    {
        public const string BaseRoute = "api/v3";
        public const string QueryInsiteRoute = "queryinsite";
        public const string GetWellListRoute = QueryInsiteRoute + "/welllist";
        public const string GetWellSummaryRoute = QueryInsiteRoute + "/wellsummary";
        public const string GetRunDataRoute = QueryInsiteRoute + "/rundata";
        public const string GetSurveysRoute = QueryInsiteRoute + "/GetSurveys";
        public const string GetSurveyHierarchyRoute = QueryInsiteRoute + "/survey-hierarchy";  
        public const string GetRunsRoute = QueryInsiteRoute + "/runs";
        public const string GetRunByNumberRoute = QueryInsiteRoute + "/runs/{runNumber}";
        public const string GetRunTimeRangeRoute = QueryInsiteRoute + "/runs/time-range";
        public const string CurrentServerRoute = QueryInsiteRoute + "/runs/current-server";
        public const string ValidateRoute = QueryInsiteRoute + "/validate";
        
       
        public const string ConnectServerRoute = QueryInsiteRoute+"/servers/connect";
        public const string ServerListRoute = QueryInsiteRoute+"/servers/list";
        public const string SelectServerRoute = QueryInsiteRoute + "/servers/select";
        public const string RemoveServerRoute = QueryInsiteRoute+ "/servers/{ipAddress}";
        public const string BrowseServerWithDomainRoute = QueryInsiteRoute + "/servers/browse-with-domain";
        
        
        public const string VersionRoute = QueryInsiteRoute + "/version";
        public const string AssemblyInfoRoute = QueryInsiteRoute + "/version/assembly";
    }
}
