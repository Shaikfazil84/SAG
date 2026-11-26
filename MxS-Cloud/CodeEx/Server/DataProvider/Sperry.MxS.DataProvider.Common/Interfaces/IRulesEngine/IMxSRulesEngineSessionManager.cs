using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine
{
    public interface IMxSRulesEngineSessionManager
    {
        Guid SessionId { get; }

        int CurrentSessionCount { get; }

        int ASAPendingSessionCount { get; }

        int SessionCount { get; set; }

        bool IsSessionExpired { get; }

        void StopSession();

        void StartSession(int sesssionCount);

        RuleSetResponse RunActionInSession(IMxSRulesEngine rulesEngine, bool isSimulation, Dictionary<string, object> parameterInputs, ref List<object> inputsForAction);

        void RegisterSessionExpiredEvent(SessionExpiredEvent sessionExpiredEvent);

        void RegisterSessionNotValidEvent(SessionNotValidEvent sessionNotValidEvent);

    }
}
