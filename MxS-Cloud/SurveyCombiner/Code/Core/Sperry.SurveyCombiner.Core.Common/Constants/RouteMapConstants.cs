namespace Sperry.SurveyCombiner.Core.Common.Constants
{
    public static class RouteMapConstants
    {
        public const string BaseRoute = "api/v1";

        //Version
        public const string VersionControllerRoute = BaseRoute + "/version";

        //ErrorController
        public const string ErrorControllerRoute = "/error";

        //HealthController
        public const string HealthControllerRoute = BaseRoute + "/health";

        //Job-Manager
        public const string JobManagerControllerRoute = BaseRoute + "/job-manager";
        public const string DatabaseWellsRoute = "wells";
        public const string ProcessRoute = "process";
    }
}
