using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.WITSML.Services
{
    public  class SurveyQCWitsmlHealthService: ISurveyQCWitsmlHealthService
    {
        private IServerCommunicator _serverCommunicator;
        private const string PayloadFolderPath = @"c:\Temp\TestPayloads";
        public SurveyQCWitsmlHealthService(IServerCommunicator serverCommunicator)
        {
                _serverCommunicator  = serverCommunicator;
        }
        public async Task<SurveyQCAPIResult<SurveyQCHelathState>> GetHealthState<T>()
        {
            return await Task.Run(() =>
            {
                SurveyQCAPIResult<SurveyQCHelathState> result = new SurveyQCAPIResult<SurveyQCHelathState>
                {
                    Result = new SurveyQCHelathState()
                };

                result.Result.Message.Add("SurveyQCWITSML_ENVIRONMENT: " + Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_SurveyQC"));
                result.Result.Message.Add($"Successfully connected to SurveyQCWITSML Server. Version: {GetServerVersion()}");
                result.Result.Message.Add($"Test Payloads folder exits : {CheckDirectoryExists()}");


                var serverHealthTasks = new[]
                {
                    GetServerHealth(ServerEnum.Server)
                    
                };

                var serverHealthResults = Task.WhenAll(serverHealthTasks).Result.ToList();
                serverHealthResults.ForEach(res =>
                {
                    result.Result.HealthStates.AddRange(res);
                });

                return result;
            });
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

        private  async Task<List<HealthState>> GetServerHealth(ServerEnum serverName)
        {
            List<HealthState> resultHealthState = new List<HealthState>();
            try
            {
                SurveyQCAPIResult<List<HealthState>> response = await _serverCommunicator.GetAsync<SurveyQCAPIResult<List<HealthState>>>(
                     serverName,
                      $"{SurveyQCConstants.BaseRoute}{SurveyQCConstants.GetHealthRoute}");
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
                        $"Failed to connect to {serverName}: {SurveyQCConstants.BaseRoute}{SurveyQCConstants.GetHealthRoute}. {message}"
                    }
                }
            };
        }

        public HealthState GetDefaultHealthState(string server)
        {
            HealthState healthState = new HealthState()
            {
                Name = server
            };
            healthState.Message.Add("Version: " + GetServerVersion());
            healthState.Message.Add("SurveyQCWITSML_ENVIRONMENT: " + Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT_SurveyQC"));
            return healthState;
        }

        private bool CheckDirectoryExists()
        {
            return Directory.Exists(PayloadFolderPath);
        }
    }
}
