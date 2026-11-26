using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services.ASAService
{
    public class RulesEngineSessionManagerProvider : IMxSRulesEngineSessionManagerProvider
    {
        private Dictionary<Guid, IMxSRulesEngineSessionManager> _rulesEngineSessions = new Dictionary<Guid, IMxSRulesEngineSessionManager>();

        public bool CreateSessionManager(Guid id, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent)
        {
            lock (_rulesEngineSessions)
            {
                if (!_rulesEngineSessions.ContainsKey(id))
                {
                    _rulesEngineSessions.Add(id, new RulesEngineSessionManager());
                    _rulesEngineSessions[id].RegisterSessionExpiredEvent(expiredEvent);
                    _rulesEngineSessions[id].RegisterSessionNotValidEvent(notValidEvent);
                    return true;
                }
                return false;
            }
        }

        public IMxSRulesEngineSessionManager GetSessionManager(Guid id)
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
    }
}
