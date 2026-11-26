using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.RulesEngine.SessionManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.ASA.Interfaces
{
    public interface IASAEngine
    {
        MaxSurveyRuleSetResponse RunRulesEngine(CorrectedSurvey previousSurvey, ref CorrectedSurvey correctedSurvey, ref Well well, bool isBroadCast = false);

        bool SetupRulesEngine(Solution solution, bool overwrite = true);

        bool RemoveRulesEngine(Guid solutionId);

        void CreateSessionManager(Guid wellId, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent);

        bool StopSessionManager();

        bool StartSessionManager(int sessionCount);

        IRulesEngineSessionManager SessionManager { get; }
    }
}
