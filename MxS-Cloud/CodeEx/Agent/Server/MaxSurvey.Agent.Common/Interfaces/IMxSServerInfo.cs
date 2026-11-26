using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using MaxSurvey.Agent.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IMxSServerInfo
    {
        Task<ResultObject<MxSServerDeatils>> GetMxSServerDetails(string serverName);

        ResultObject<string> GetMxSWebApp();
    }
}
