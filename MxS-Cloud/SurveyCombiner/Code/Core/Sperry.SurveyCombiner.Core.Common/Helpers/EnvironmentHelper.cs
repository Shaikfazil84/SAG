using System;

namespace Sperry.SurveyCombiner.Core.Common.Helpers
{
    public static class EnvironmentHelper
    {
        private static string ENVIRONMENT_VARIABLE_NAME = "SURVEYCOMBINER_ENVIRONMENT";

        public static string GetConfigFileName()
        {
            string environment = "Development";
#if !DEBUG
            environment = Environment.GetEnvironmentVariable(ENVIRONMENT_VARIABLE_NAME);
#endif
            return $"appsettings.{environment}.json";
        }

        public static string GetEnvironmentName()
        {
            return Environment.GetEnvironmentVariable(ENVIRONMENT_VARIABLE_NAME);
        }
    }
}
