using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.RulesEngine.SessionManager
{
    public class RulesEngineSessionManagerProvider : IRulesEngineSessionManagerProvider
    {
        private  Dictionary<Guid, IRulesEngineSessionManager> _rulesEngineSessions = new Dictionary<Guid, IRulesEngineSessionManager>();

        public bool CreateSessionManager(Guid id, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent)
        {
            lock (_rulesEngineSessions)
            {
                if (!_rulesEngineSessions.ContainsKey(id))
                {
                    //TODO: Get the rules engine object through ServiceLocator
                    _rulesEngineSessions.Add(id, new RulesEngineSessionManager());
                    _rulesEngineSessions[id].RegisterSessionExpiredEvent(expiredEvent);
                    _rulesEngineSessions[id].RegisterSessionNotValidEvent(notValidEvent);
                    return true;
                }
                return false;
            }
        }

        public IRulesEngineSessionManager GetSessionManager(Guid id)
        {
            lock (_rulesEngineSessions)
            {
                if (_rulesEngineSessions.ContainsKey(id))
                {
                    return _rulesEngineSessions[id];
                }
                else
                {
                    return null;
                }
            }
        }

        public bool RemoveSessionManager(Guid id)
        {
            lock (_rulesEngineSessions)
            {
                if (_rulesEngineSessions.ContainsKey(id))
                {
                    _rulesEngineSessions.Remove(id);
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public void Dispose()
        {
            lock (_rulesEngineSessions)
            {
                foreach (Guid id in _rulesEngineSessions.Keys)
                {
                    _rulesEngineSessions[id].Dispose();
                }
                _rulesEngineSessions.Clear();
            }
        }
    }
}
