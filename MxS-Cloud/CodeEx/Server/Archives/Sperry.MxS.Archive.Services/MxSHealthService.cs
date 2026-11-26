using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Helper;

namespace Sperry.MxS.Archive.Services
{
    public class MxSHealthService : IMxSHealthService
    {
        private ILogger _logger;
        private IMxSHealthRepository _mxSRepository;
        private MxSDatabaseConnectionInfo _databaseConnectionInfo;
        private MxSArchiveDBConnectionInfo _archiveDBConnectionInfo;

        public MxSHealthService(IMxSHealthRepository mxSRepository, MxSDatabaseConnectionInfo databaseConnectionInfo, ILoggerFactory loggerFactory, MxSArchiveDBConnectionInfo archiveDBConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSHealthService>();
            _mxSRepository = mxSRepository;
            _databaseConnectionInfo = databaseConnectionInfo;
            _archiveDBConnectionInfo = archiveDBConnectionInfo;
        }

        public HealthState GetHealthState()
        {
            HealthState healthState = new HealthState()
            {
                Name = "Archive"
            };
            try
            {
                healthState.Message.Add($"Environment variable: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");
                healthState.Message.Add("Successfully connected to Archive. Version: " + GetServerVersion());
                if (_mxSRepository != null)
                {
                    //For Active database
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
                healthState.Status = MxSHealthStatusEnum.Fail;
                healthState.Message.Add("Failed to connect to database");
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
