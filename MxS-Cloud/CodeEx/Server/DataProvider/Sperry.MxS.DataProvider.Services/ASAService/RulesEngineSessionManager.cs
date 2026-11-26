using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services.ASAService
{
    public class RulesEngineSessionManager : IMxSRulesEngineSessionManager
    {
        private SessionExpiredEvent? _sessionExpiredEvent = null;

        private SessionNotValidEvent? _sessionNotValidEvent = null;

        public Guid SessionId { get; } = Guid.NewGuid();

        public int CurrentSessionCount { get; set; } = int.MaxValue;

        public int ASAPendingSessionCount
        {
            get
            {
                if (IsSessionExpired || CurrentSessionCount == int.MaxValue)
                {
                    return 0;
                }
                else
                {
                    return SessionCount - CurrentSessionCount;
                }
            }
        }

        public int SessionCount { get; set; } = 0;

        public bool IsSessionExpired { get; set; } = true;

        public void StartSession(int sessionCount)
        {
            CurrentSessionCount = 0;
            SessionCount = sessionCount;
            ChangeSessionExpired(false);
        }

        public void RegisterSessionExpiredEvent(SessionExpiredEvent sessionExpiredEvent)
        {
            _sessionExpiredEvent = sessionExpiredEvent;
        }

        public void RegisterSessionNotValidEvent(SessionNotValidEvent sessionNotValidEvent)
        {
            _sessionNotValidEvent = sessionNotValidEvent;
        }

        private void ChangeSessionExpired(bool state)
        {
            IsSessionExpired = state;
        }


        public void StopSession()
        {
            CurrentSessionCount = 0;
            SessionCount = 0;
            ChangeSessionExpired(true);
        }


        private void ExpireSession(Guid wellId)
        {
            CurrentSessionCount = int.MaxValue;
            ChangeSessionExpired(true);
            if (_sessionExpiredEvent != null)
                _sessionExpiredEvent(wellId);
        }


        public RuleSetResponse RunActionInSession(IMxSRulesEngine rulesEngine, bool isSimulation, Dictionary<string, object> parameterInputs, ref List<object> inputsForAction)
        {
            if (!IsSessionExpired)
            {
                var returnValue = rulesEngine.RunRulesEngine(isSimulation, parameterInputs, ref inputsForAction);
                CurrentSessionCount++;
                if (CurrentSessionCount >= SessionCount)
                    ExpireSession(SessionId);
                return returnValue;
            }
            else
            {
                if (_sessionNotValidEvent != null)
                    _sessionNotValidEvent(SessionId);
                return null;
            }
        }

        public void Dispose()
        {
            _sessionExpiredEvent = null;
            _sessionNotValidEvent = null;
        }
    }
}
