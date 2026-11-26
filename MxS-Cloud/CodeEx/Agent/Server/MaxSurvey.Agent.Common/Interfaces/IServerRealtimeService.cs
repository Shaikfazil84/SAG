using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public  interface IServerRealtimeService
    {
        void BroadcastactiveWellRun(GetDefaultServerSettings activeWellRun, MxSSaveCallerEnum saveCallerEnum);
        void BroadcastAgentMessage(string message, MxSSaveCallerEnum saveCallerEnum);
        void BroadcastPlayAudioStatus(bool status, MxSSaveCallerEnum saveCallerEnum);
        void BroadcastIfsProcessingComplete(string description, bool success, int mwdCount, int finalCount, string message);
    }
}
