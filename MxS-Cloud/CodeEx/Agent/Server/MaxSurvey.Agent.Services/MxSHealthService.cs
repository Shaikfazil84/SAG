using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    public class MxSHealthService : IMxSHealthService
    {
        private readonly ILogger _logger;

        public MxSHealthService(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<MxSHealthService>();
        }


        public HealthState GetHealthState()
        {
            HealthState healthState = new HealthState()
            {
                Name = "Agent",
                Message = new List<string> {"Successfully connected to Agent"},
                Status = MxSHealthStatusEnum.Pass
            };
            return healthState;
        }
    }
}
