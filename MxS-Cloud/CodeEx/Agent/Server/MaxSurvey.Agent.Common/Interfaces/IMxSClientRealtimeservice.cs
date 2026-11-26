using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IMxSClientRealtimeservice
    {
        bool IsConnected();

        void Pin(List<string> wells);

        void Unpin(string wellId);

        SignalRConnectionInfo CheckSignalRConnection(string serverName);
    }
}
