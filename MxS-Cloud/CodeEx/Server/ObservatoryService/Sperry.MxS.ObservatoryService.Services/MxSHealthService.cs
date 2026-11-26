using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Helper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class MxSHealthService : IMxSHealthService
    {
        private ILogger _logger;
        private IMxSHealthRepository _mxSRepository;
        private MxSDatabaseConnectionInfo _databaseConnectionInfo;
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private MxSArchiveDBConnectionInfo _archiveDBConnectionInfo;

        public MxSHealthService(IMxSHealthRepository mxSRepository, MxSDatabaseConnectionInfo databaseConnectionInfo, ILoggerFactory loggerFactory,IMxSWebAppCommunicator mxSWebAppCommunicator,MxSArchiveDBConnectionInfo archiveDBConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSHealthService>();
            _mxSRepository = mxSRepository;
            _databaseConnectionInfo = databaseConnectionInfo;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _archiveDBConnectionInfo = archiveDBConnectionInfo;
        }

        public HealthState GetHealthState()
        {
            HealthState healthState = new HealthState()
            {
                Name = "ObservatoryService",
                Status = MxSHealthStatusEnum.Pass
            };
            Process process = Process.GetCurrentProcess();
            long memoryUsed = process.PrivateMemorySize64;
            double memoryUsedMB = memoryUsed / (1024.0 * 1024.0);
            var hostName = Dns.GetHostName();
            try
            {
                healthState.Message.Add($"HostName:{hostName}");
                healthState.Message.Add($"Memory used by the application: {memoryUsedMB} MB");
                healthState.Message.Add("Successfully connected to ObservatoryService. Version: " + GetServerVersion());
                if (_mxSRepository != null)
                {
                    // strip off user name and password info ..
                    int positionUser = _databaseConnectionInfo.ConnectionString.ToLower().IndexOf("user");
                    string maskedConnectionString = string.Empty;
                    //user found in connection string.
                    if (positionUser != -1)
                    {
                        maskedConnectionString = _databaseConnectionInfo.ConnectionString.Substring(0, positionUser);
                        maskedConnectionString += "User Id=XxXxXxX;Password=XxXxX; .. Username and Password are not shown";
                    }

                    string errorMessage = "";
                    if (!_mxSRepository.IsConnected(ref errorMessage))
                    {
                        healthState.Message.Add($"Failed to connect to active database. {errorMessage}");
                        healthState.Message.Add($"The Connection Info: {maskedConnectionString}");
                    }
                    else
                    {
                        healthState.Status = MxSHealthStatusEnum.Pass;
                        healthState.Message.Add($"Connected to active database: {maskedConnectionString}");
                    }

                    //For Archive database
                    // strip off user name and password info ..
                    int positionUserOfArchive = _archiveDBConnectionInfo.ConnectionString.ToLower().IndexOf("user");
                    string maskedConnectionStringOfArchive = string.Empty;
                    //user found in connection string.
                    if (positionUserOfArchive != -1)
                    {
                        maskedConnectionStringOfArchive = _archiveDBConnectionInfo.ConnectionString.Substring(0, positionUserOfArchive);
                        maskedConnectionStringOfArchive += "User Id=XxXxXxX;Password=XxXxX; .. Username and Password are not shown";
                    }

                    string errorMessageOfArchive = "";
                    if (!_mxSRepository.IsConnectedToArchive(ref errorMessageOfArchive))
                    {
                        healthState.Message.Add($"Failed to connect to archive database. {errorMessageOfArchive}");
                        healthState.Message.Add($"The Connection Info: {maskedConnectionStringOfArchive}");
                    }
                    else
                    {
                        healthState.Status = MxSHealthStatusEnum.Pass;
                        healthState.Message.Add($"Connected to archive database: {maskedConnectionStringOfArchive}");
                    }
                }
                else
                {
                    healthState.Status = MxSHealthStatusEnum.Fail;
                    healthState.Message.Add($"Failed to create IMxSRepository instance");
                }
                AppendResult(healthState, CheckWebAppManager(_mxSWebAppCommunicator, "WebApp"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add("Failed to connect to database");
            }
            return healthState;
        }

        private void AppendResult(HealthState healthStateResult, HealthState newHealthState)
        {
            healthStateResult.Message.AddRange(newHealthState.Message);
            healthStateResult.Status = healthStateResult.Status & newHealthState.Status;
        }

        private HealthState CheckWebAppManager(IMxSCommunicatorBase mxsCommunicatorBase, string tag)
        {
            HealthState healthState = new HealthState()
            {
                Name = "Processor"
            };

            try
            {
                ResultObject<string> resultHealthState = mxsCommunicatorBase.GetServerResponse<string>($"{VersionRouteConstants.GetVersion}");
                if (string.IsNullOrEmpty(resultHealthState.Data))
                {
                    healthState.Status = MxSHealthStatusEnum.Fail;
                    healthState.Message.Add($"Failed to connect to {tag}: {mxsCommunicatorBase.URL}/{VersionRouteConstants.BaseRoute}/{VersionRouteConstants.GetVersion}");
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
                healthState.Message.Add($"{message}  Failed to connect to {tag}: {mxsCommunicatorBase.URL}/{VersionRouteConstants.BaseRoute}/{VersionRouteConstants.GetVersion}");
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
