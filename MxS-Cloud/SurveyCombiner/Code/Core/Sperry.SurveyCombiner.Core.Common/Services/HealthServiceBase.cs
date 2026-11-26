using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Enums;
using Sperry.SurveyCombiner.Core.Common.Helpers;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;
using Sperry.SurveyCombiner.Core.Common.Models.Health;

namespace Sperry.SurveyCombiner.Core.Common.Services
{
    public class HealthServiceBase
    {
        private readonly IServerCommunicator _serverCommunicator;
        private readonly ApplicationConfiguration _applicationConfiguration;
        public HealthServiceBase(IServerCommunicator serverCommunicator, ApplicationConfiguration applicationConfiguration)
        {
            _serverCommunicator = serverCommunicator;
            _applicationConfiguration = applicationConfiguration;
        }

        public HealthState GetDefaultHealthState(string server)
        {
            HealthState healthState = new HealthState()
            {
                Name = server
            };
            healthState.Message.Add("Version: " + GetServerVersion());
            healthState.Message.Add("SURVEYCOMBINER_ENVIRONMENT: " + EnvironmentHelper.GetEnvironmentName());
            return healthState;
        }


        public async Task<List<HealthState>> GetServerHealth(ServerEnum serverName)
        {
            List<HealthState> resultHealthState = new List<HealthState>();
            try
            {
                SurveyCombinerResult<List<HealthState>> response = await _serverCommunicator.GetAsync<SurveyCombinerResult<List<HealthState>>>(
                    serverName,
                    RouteMapConstants.HealthControllerRoute);
                if (response != null)
                {
                    if (response.State)
                    {
                        resultHealthState.AddRange(response.Result);
                    }
                    else
                    {
                        resultHealthState = UpdateError(serverName, response.Message.Message);
                    }
                }
                else
                {
                    resultHealthState = UpdateError(serverName, "Response from server is null.");
                }
            }
            catch (Exception ex)
            {
                resultHealthState = UpdateError(serverName, ex.Message);
            }
            return resultHealthState;
        }

        public async Task<string> GetServerVersion(ServerEnum serverName)
        {
            try
            {
                SurveyCombinerResult<string> response = await _serverCommunicator.GetAsync<SurveyCombinerResult<string>>(
                    serverName,
                    RouteMapConstants.VersionControllerRoute);
                if (response != null)
                {
                    if (response.State)
                    {
                        return $"Successfully connected to {serverName}. Version : {response.Result}";
                    }
                    else
                    {
                        return $"Failed to connect to {serverName}. URL : {_applicationConfiguration.BaseAddress[serverName]}{RouteMapConstants.VersionControllerRoute} Reason : {response.Message.Message}";
                    }
                }
                else
                {
                    return $"Failed to connect to {serverName}. URL : {_applicationConfiguration.BaseAddress[serverName]}{RouteMapConstants.VersionControllerRoute} Reason : Response from server is null.";
                }
            }
            catch (Exception ex)
            {
                return $"Failed to connect to {serverName}. URL : {_applicationConfiguration.BaseAddress[serverName]}{RouteMapConstants.VersionControllerRoute} Reason : {ex.Message}";
            }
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

        private List<HealthState> UpdateError(ServerEnum serverName, string message = "")
        {
            return new List<HealthState>
            {
                 new HealthState
                 {
                     Name = serverName.ToString(),
                     Status = HealthStatusEnum.Fail,
                     Message = new List<string>
                     {
                         $"Failed to connect to {serverName}: {_applicationConfiguration.BaseAddress[serverName]}{RouteMapConstants.HealthControllerRoute}. {message}"
                     }
                 }
            };
        }
    }
}
