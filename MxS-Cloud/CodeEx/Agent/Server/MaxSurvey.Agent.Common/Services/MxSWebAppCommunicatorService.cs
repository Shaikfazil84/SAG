using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using Microsoft.Extensions.Logging;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Services
{
    public class MxSWebAppCommunicatorService : CommunicatorServiceBase, IMxSWebAppCommunicator
    {
        IRestClient _client;
        public MxSWebAppCommunicatorService(ILoggerFactory loggerFactory, IRestClient client, MxSWebAppCommunicationInfo mxSWebAppCommunicationInfo,List<ServerDetails> serverDetails)
            : base(loggerFactory,client,serverDetails)
        {
            URL = mxSWebAppCommunicationInfo.Address;
        }

        public override string URL { get; set; }
        public override string ServerName { get; set; }
    }
}
