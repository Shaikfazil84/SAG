using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Processor.RulesEngine.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.RulesEngine.SessionManager
{
    public delegate void SessionExpiredEvent(Guid wellId);
    public delegate void SessionNotValidEvent(Guid wellId);

    public interface IRulesEngineSessionManager : IDisposable
    {
        Guid SessionId { get; }

        int CurrentSessionCount { get; }

        int ASAPendingSessionCount { get; set; }

        int SessionCount { get; set; }

        bool IsSessionExpired { get; }

        void StopSession();

        void StartSession(int sesssionCount);

        RuleSetResponse RunActionInSession(IRulesEngine rulesEngine, bool isSimulation, Dictionary<string, object> parameterInputs, ref List<object> inputsForAction,bool isBroadCast = false);

        void RegisterSessionExpiredEvent(SessionExpiredEvent sessionExpiredEvent);

        void RegisterSessionNotValidEvent(SessionNotValidEvent sessionNotValidEvent);
    }
}
