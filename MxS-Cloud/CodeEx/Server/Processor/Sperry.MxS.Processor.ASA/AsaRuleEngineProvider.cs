using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Processor.ASA;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Processor.RulesEngine.SessionManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.ASA
{
    public class AsaRuleEngineProvider : IAsaRuleEngineProvider
    {
        private Dictionary<Guid, IASAEngine> _asaEngines = new Dictionary<Guid, IASAEngine>();
        private IRulesEngineSessionManagerProvider _sessionManagerProvider;

        public AsaRuleEngineProvider(IRulesEngineSessionManagerProvider sessionManagerProvider)
        {
            _sessionManagerProvider = sessionManagerProvider;
        }

        public IASAEngine GetRuleEngine(Well well)
        {
            IASAEngine aSAEngine = null;
            lock (_asaEngines)
            {
                _asaEngines.Clear();
                var wellId = well.Id;
                if (!_asaEngines.ContainsKey(wellId))
                {
                    var engine = new ASAEngine(_sessionManagerProvider, new ASAParameter());
                    // TODO : var ruleEngine = ServiceLocator.Current.GetInstance<IASAEngine>();
                    CreateSessionManger(engine, wellId, well.ASASessionCount);
                    _asaEngines[wellId] = engine;

                    engine.SessionManager.SessionCount = well.ASAPendingSessionCount;
                    
                }

                _asaEngines.TryGetValue(wellId, out aSAEngine);
                return aSAEngine;
            }
        }

        public bool ResetASASessionCount(Guid wellId, int sessionCount)
        {
            lock (_asaEngines)
            {
                if (_asaEngines.ContainsKey(wellId))
                {
                    return _asaEngines[wellId].StartSessionManager(sessionCount);
                }
                return false;
            }
        }

        private void CreateSessionManger(IASAEngine aSAEngine, Guid wellId, int sessionCount)
        {
            lock (_asaEngines)
            {
                aSAEngine.CreateSessionManager(wellId, new SessionExpiredEvent(SessionExpiredEventHandler), new SessionNotValidEvent(SessionNotValidEventHandler));
                aSAEngine.StartSessionManager(sessionCount);
            }
        }

        private void SessionExpiredEventHandler(Guid wellId)
        {
            //TODO: For now we dont need to set through event handler as the process is sync
        }

        private void SessionNotValidEventHandler(Guid wellId)
        {
            //TODO: For now we dont need to set through event handler as the process is sync
        }
    }
}
