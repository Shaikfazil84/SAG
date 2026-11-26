using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Infrastructure.Helper;
using Sperry.MxS.Reporting.Common.Constants.Routes;
using Sperry.MxS.Reporting.Common.Interfaces.IServiceManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Reporting.Services
{
    public class MxSHealthService : IMxSHealthService
    {
        private readonly ILogger _logger;
        private readonly ILoggerFactory _loggerFactory;
        private IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSHealthService(ILoggerFactory loggerFactory, IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger<MxSHealthService>();
            _dataProviderCommunicator = dataProviderCommunicator;
        }


        public HealthState GetHealthState()
        {
            HealthState healthState = new HealthState()
            {
                Name = "Reporting",
            };
            try
            {
                healthState.Message.Add($"Environment variable: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");
                healthState.Message.Add("Successfully connected to Reporting. Version: " + GetServerVersion() );
                AppendResult(healthState, CheckDataProviderManager(_dataProviderCommunicator, "Data Provider"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add("Failed to connect to dataprovider");
            }
           
            return healthState;
        }

        private void AppendResult(HealthState healthStateResult, HealthState newHealthState)
        {
            healthStateResult.Message.AddRange(newHealthState.Message);
            healthStateResult.Status = healthStateResult.Status & newHealthState.Status;
        }
        private HealthState CheckDataProviderManager(IMxSCommunicatorBase mxsCommunicatorBase, string tag)
        {
            HealthState healthState = new HealthState()
            {
                Name = tag
            };

            try
            {
                ResultObject<string> resultHealthState = mxsCommunicatorBase.GetServerResponse<string>($"{VersionRouteConstants.GetVersion}");
                if (string.IsNullOrEmpty(resultHealthState.Data))
                {
                    healthState.Status = MxSHealthStatusEnum.Fail;
                    healthState.Message.Add($"Failed to connect to {tag}: {mxsCommunicatorBase.URL}{VersionRouteConstants.GetVersion}");
                }
                else
                {
                    healthState.Message.Add($"Connected to {tag} and version: {resultHealthState.Data}");
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add($"{message}  Failed to connect to {tag}: {mxsCommunicatorBase.URL}{VersionRouteConstants.GetVersion}");
            }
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
