using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models.RulesEngine;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    public class MxSWebServerInfo : IMxSServerInfo
    {
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private IMxSClientRealtimeservice _mxSClientRealtimeservice;
        private List<ServerDetails> _serverDeatils;

        public MxSWebServerInfo(IMxSWebAppCommunicator mxSWebAppCommunicator, List<ServerDetails> serverDeatils, IMxSClientRealtimeservice mxSClientRealtimeservice)
        {
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _mxSClientRealtimeservice = mxSClientRealtimeservice;
            _serverDeatils = serverDeatils;
        }

        public async Task<ResultObject<MxSServerDeatils>> GetMxSServerDetails(string serverName)
        {
            return await Task.Run(() =>
            {
                try
                {
                    if (!string.IsNullOrEmpty(serverName))
                    {
                        _mxSWebAppCommunicator.URL = GetServerInfo(serverName);
                        _mxSWebAppCommunicator.ServerName = serverName;
                        ResultObject<MxSServerDeatils> result = GetMxSServerDetails(_mxSWebAppCommunicator.URL, serverName).Result;
                        if (result.Data != null && result.Success)
                        {
                            return result;
                        }
                        else
                        {
                            result.AddError($"Failed to connect to {serverName} server");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, ex.Message);
                }
                return null;
            });
        }

        private async Task<ResultObject<MxSServerDeatils>> GetMxSServerDetails(string url, string serverName)
        {
            Log.Information($" Current MxS Server is {_mxSWebAppCommunicator?.ServerName} ");
            ResultObject<MxSServerDeatils> result = new ResultObject<MxSServerDeatils>();
            var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetVersion);
            ResultObject<string> mxsServerDetails = _mxSWebAppCommunicator.Execute<ResultObject<string>>(request, "");
            //ResultObject<string> mxsServerDetails =_mxSWebAppCommunicator.GetServerResponse<string>($"{MxSWebAppEndPointConstants.GetVersion}");

            SignalRConnectionInfo signalRConnectioninfo = _mxSClientRealtimeservice.CheckSignalRConnection(serverName);

            if (mxsServerDetails != null && mxsServerDetails.Success && signalRConnectioninfo != null)
            {
                result.Data = new MxSServerDeatils()
                {
                    Version = mxsServerDetails.Data,
                    SignalInfo = signalRConnectioninfo
                };
            }
            else
            {
                result.Success = result.Success;
                result.Message = String.IsNullOrEmpty(mxsServerDetails.Message) ? "signalRConnectioninfo is null" : mxsServerDetails.Message;
                Log.Information($" SignalR is faied to connect to the {serverName}");
            }
            return result;
        }

        public ResultObject<string> GetMxSWebApp()
        {
            var request = _mxSWebAppCommunicator.CreateRequest(Method.GET, MxSWebAppEndPointConstants.GetVersion);
            return _mxSWebAppCommunicator.Execute<ResultObject<string>>(request, "");
        }

        private string GetServerInfo(string serverName)
        {
            ServerDetails server = _serverDeatils.FirstOrDefault(s => s.Name == serverName);
            if (server != null)
            {
                return server.Address;
            }
            return null;
        }
    }
}
