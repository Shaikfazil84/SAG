using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public  class SurveyQCHealthService:ISurveyQCHealthService
    {
        public async Task<SurveyQCAPIResult<List<HealthState>>> GetHealthState()
        {
            return await Task.Run(() =>
            {
                SurveyQCAPIResult<List<HealthState>> result = new SurveyQCAPIResult<List<HealthState>> { Result = new List<HealthState>() };
                HealthState healthState = GetDefaultHealthState("SurveyQC");
                result.Result.Add(healthState);

                return result;
            });
        }

        public HealthState GetDefaultHealthState(string server)
        {
            HealthState healthState = new HealthState()
            {
                Name = server
            };
            healthState.Message.Add("Version: " + GetServerVersion());
            healthState.Message.Add("SurveyQC_ENVIRONMENT: " + Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_SurveyQC"));
            return healthState;
        }
        public string GetServerVersion()
        {
            Version serverVersion = GetType().Assembly.GetName().Version;
            if (serverVersion != null)
            {
                return serverVersion.ToString();
            }
            return "Not Found";
        }
    }
}
