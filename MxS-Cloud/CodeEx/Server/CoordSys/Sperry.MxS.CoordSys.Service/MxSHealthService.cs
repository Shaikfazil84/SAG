using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Service
{
    public class MxSHealthService : IMxSHealthService
    {
        private readonly ILogger _logger;
        private readonly ILoggerFactory _loggerFactory;

        public MxSHealthService(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger<MxSHealthService>();
        }


        public HealthState GetHealthState()
        {
            HealthState healthState = new HealthState()
            {
                Name = "CoordSys",
                Status = MxSHealthStatusEnum.Pass
            };
            healthState.Message.Add("Successfully connected to CoordSys. Version: " + GetServerVersion());
            return healthState;
        }
        private string GetServerVersion()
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
