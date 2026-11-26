using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Helpers
{
    public static class EnvironmentHelper
    {
        private static string ENVIRONMENT_VARIABLE_NAME = "MAXSURVEY_ENVIRONMENT";

        public static string GetConfigFileName()
        {
            string environment = "Development";
#if !DEBUG
            environment = Environment.GetEnvironmentVariable(ENVIRONMENT_VARIABLE_NAME);
#endif
            return $"appsettings.{environment}.json";
        }

        public static bool IsRigSite()
        {
            return GetEnvironmentName() == "RigSite";
        }

        public static string GetEnvironmentName()
        {
            return Environment.GetEnvironmentVariable(ENVIRONMENT_VARIABLE_NAME);
        }
    }
}
