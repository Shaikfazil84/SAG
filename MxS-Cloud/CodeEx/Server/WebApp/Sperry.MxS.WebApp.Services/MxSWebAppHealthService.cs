using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Results;
using System.Diagnostics;
using System.Net;
using Sperry.MxS.Core.Common.Helper;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSWebAppHealthService : IMxSWebAppHealthService
    {
        private IMxSDataProviderCommunicator _dataProviderCommunicator;
        private IMxSProcessorCommunicator _processorCommunicator;
        private IMxSArchiveCommunicator _archiveCommunicator;
        private IMxSCoordSysCommunicator _coordSysCommunicator;
        private IMxSObservatoryServiceCommunicator _observatoryServiceCommunicator;
        private IMxSReportingCommunicator _reportingCommunicator;
        private ILogger _logger;

        public MxSWebAppHealthService(
            IMxSDataProviderCommunicator dataProviderCommunicator, 
            IMxSProcessorCommunicator processorCommunicator, 
            ILoggerFactory loggerFactory, 
            IMxSArchiveCommunicator archiveCommunicator, 
            IMxSCoordSysCommunicator coordSysCommunicator, 
            IMxSObservatoryServiceCommunicator observatoryServiceCommunicator,
            IMxSReportingCommunicator reportingCommunicator)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
            _processorCommunicator = processorCommunicator;
            _logger = loggerFactory.CreateLogger<MxSWebAppHealthService>();
            _archiveCommunicator = archiveCommunicator;
            _coordSysCommunicator = coordSysCommunicator;
            _observatoryServiceCommunicator = observatoryServiceCommunicator;
            _reportingCommunicator = reportingCommunicator;
        }
        
        public WebAppHealthState GetHealthState(string accessToken)
        {
            WebAppHealthState healthState = new WebAppHealthState();
            Process process = Process.GetCurrentProcess();
            long memoryUsed = process.PrivateMemorySize64;
            double memoryUsedMB = memoryUsed / (1024.0 * 1024.0);
            var hostName = Dns.GetHostName();
            try
            {
                healthState.Message.Add($"Environment variable: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");
                healthState.Message.Add($"HostName: {hostName}");
                healthState.Message.Add($"Memory used by the application: {memoryUsedMB} MB");
                healthState.Message.Add("Successfully connected to WebApp. Version: " + GetServerVersion());
               
                HealthState processorHealthState = GetHealthState(_processorCommunicator, "Processor", accessToken);
                if (processorHealthState != null)
                {
                    healthState.HealthStates.Add(processorHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to Processor");
                }

                HealthState dataProviderHealthState = GetHealthState(_dataProviderCommunicator, "Data Provider", accessToken);
                if (dataProviderHealthState != null)
                {
                    healthState.HealthStates.Add(dataProviderHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to Data Provider");
                }

                HealthState archiveHealthState = GetHealthState(_archiveCommunicator, "Archive", accessToken);
                if (archiveHealthState != null)
                {
                    healthState.HealthStates.Add(archiveHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to Archive");
                }

                HealthState coordSysHealthState = GetHealthState(_coordSysCommunicator, "CoordSys", accessToken);
                if (coordSysHealthState != null)
                {
                    healthState.HealthStates.Add(coordSysHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to CoordSys");
                }

                HealthState observatoryServiceHealthState = GetHealthState(_observatoryServiceCommunicator, "ObservatoryService", accessToken);
                if (observatoryServiceHealthState != null)
                {
                    healthState.HealthStates.Add(observatoryServiceHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to ObservatoryService");
                }

                HealthState reportingHealthState = GetHealthState(_reportingCommunicator, "Reporting", accessToken);
                if (reportingHealthState != null)
                {
                    healthState.HealthStates.Add(reportingHealthState);
                }
                else
                {
                    healthState.Message.Add("Failed to connect to Reporting");
                }

                int count = healthState.HealthStates.Count(h => h.Status == MxSHealthStatusEnum.Pass);
                if (count == 6)
                {
                    healthState.Status = MxSHealthStatusEnum.Pass;
                }
                else
                {
                    count = healthState.HealthStates.Count(h => h.Status == MxSHealthStatusEnum.Fail);
                    if (count > 0)
                    {
                        healthState.Status = MxSHealthStatusEnum.PassedWithWarning;
                    }
                    else
                    {
                        healthState.Status = MxSHealthStatusEnum.Fail;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add($"Failed to get health states {ex.Message}");
            }
            return healthState;
        }

        private HealthState GetHealthState(IMxSCommunicatorBase mxSCommunicatorBase, string tag, string accessToken)
        {
            HealthState healthState = new HealthState()
            {
                Name = tag
            };
            try
            {
                ResultObject<HealthState> resultHealthState = mxSCommunicatorBase.GetServerResponse<HealthState>(HealthRouteConstants.GetHealthRoute, accessToken);
                if (resultHealthState == null)
                {
                    healthState = new HealthState()
                    {
                        Name = tag
                    };
                    healthState.Status = MxSHealthStatusEnum.Fail;
                    healthState.Message.Add($"Failed to connect to {tag}: {mxSCommunicatorBase.URL}{HealthRouteConstants.GetHealthRoute}");
                }
                else if (!resultHealthState.Success)
                {
                    healthState = new HealthState()
                    {
                        Name = tag
                    };
                    healthState.Status = MxSHealthStatusEnum.Fail;
                    healthState.Message.Add($"Failed to connect to {tag}: {mxSCommunicatorBase.URL}{HealthRouteConstants.GetHealthRoute} \n {resultHealthState.Message}");
                }
                else
                {
                    return resultHealthState.Data;
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add($"{message}  Failed to connect to {tag}: {mxSCommunicatorBase.URL}{HealthRouteConstants.GetHealthRoute}");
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
