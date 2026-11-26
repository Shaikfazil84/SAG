using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Processor.RulesEngine.Interfaces;

namespace Sperry.MxS.Processor.RulesEngine.SessionManager
{
    public class RulesEngineSessionManager : IRulesEngineSessionManager
    {
        private int _currentSessionCount = int.MaxValue;
        private SessionExpiredEvent _sessionExpiredEvent = null;
        private SessionNotValidEvent _sessionNotValidEvent = null;
        private Guid _sessionId = Guid.NewGuid();
        private int _sessionCount = 0;

        public Guid SessionId
        {
            get { return _sessionId; }
        }

        public int CurrentSessionCount
        {
            get 
            { 
                return _currentSessionCount;
            }
            
        }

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
            set { SessionCount = value; }
        }

        public int SessionCount
        {
            get { return _sessionCount; }
            set { _sessionCount = value; }
        }

        private bool _isSessionExpired = true;
        public bool IsSessionExpired
        {
            get { return _isSessionExpired; }
        }

        public void StartSession(int sessionCount)
        {
            _currentSessionCount = 0;
            SessionCount = sessionCount;
            ChangeSessionExpired(false);
        }

        public void StopSession()
        {
            _currentSessionCount = 0;
            SessionCount = 0;
            ChangeSessionExpired(true);
        }

        public void RegisterSessionExpiredEvent(SessionExpiredEvent sessionExpiredEvent)
        {
            _sessionExpiredEvent = sessionExpiredEvent;
        }

        public void RegisterSessionNotValidEvent(SessionNotValidEvent sessionNotValidEvent)
        {
            _sessionNotValidEvent = sessionNotValidEvent;
        }

        public RuleSetResponse RunActionInSession(IRulesEngine rulesEngine, bool isSimulation, Dictionary<string, object> parameterInputs, ref List<object> inputsForAction, bool isBroadCast = false)
        {
            if (!IsSessionExpired)
            {
                var returnValue = rulesEngine.RunRulesEngine(isSimulation, parameterInputs, ref inputsForAction);
                if(!isBroadCast)
                {
                    _currentSessionCount++;
                }
                if (_currentSessionCount >= SessionCount)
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

        private void ChangeSessionExpired(bool state)
        {
            _isSessionExpired = state;
        }

        private void ExpireSession(Guid wellId)
        {
            _currentSessionCount = int.MaxValue;
            ChangeSessionExpired(true);
            if (_sessionExpiredEvent != null)
                _sessionExpiredEvent(wellId);
        }

        public void Dispose()
        {
            _sessionExpiredEvent = null;
            _sessionNotValidEvent = null;
        }
    }
}
