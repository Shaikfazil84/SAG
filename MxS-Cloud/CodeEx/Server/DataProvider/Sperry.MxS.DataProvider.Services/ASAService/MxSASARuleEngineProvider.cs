using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;
using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services.ASAService
{
    public class AsaRuleEngineProvider : IMxSAsaRuleEngineProvider
    {
        private Dictionary<Guid, IMxSASAEngine> _asaEngines = new Dictionary<Guid, IMxSASAEngine>();
        private IMxSRulesEngineSessionManagerProvider _sessionManagerProvider;

        [ImportingConstructor]
        public AsaRuleEngineProvider(IMxSRulesEngineSessionManagerProvider sessionManagerProvider)
        {
            _sessionManagerProvider = sessionManagerProvider;
        }
        public IMxSASAEngine GetRuleEngine(Well well)
        {
            IMxSASAEngine aSAEngine = null;
            lock (_asaEngines)
            {
                var wellId = well.Id;
                if (!_asaEngines.ContainsKey(wellId))
                {
                    var engine = new MxSASAEngine(_sessionManagerProvider, new MxSASAParameter());
                    // TODO : var ruleEngine = ServiceLocator.Current.GetInstance<IASAEngine>();
                    CreateSessionManger(engine, wellId, well.ASASessionCount);
                    _asaEngines[wellId] = engine;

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

        private void CreateSessionManger(IMxSASAEngine aSAEngine, Guid wellId, int sessionCount)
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
