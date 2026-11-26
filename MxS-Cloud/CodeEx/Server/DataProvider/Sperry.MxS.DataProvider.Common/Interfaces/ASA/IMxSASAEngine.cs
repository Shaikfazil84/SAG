using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;

namespace Sperry.MxS.DataProvider.Common.Interfaces.ASA
{
    public interface IMxSASAEngine
    {

        MaxSurveyRuleSetResponse RunRulesEngine(CorrectedSurvey previousSurvey, ref CorrectedSurvey correctedSurvey, ref Well well);

        bool SetupRulesEngine(Solution solution, bool overwrite = true);

        bool RemoveRulesEngine(Guid solutionId);

        void CreateSessionManager(Guid wellId, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent);

        bool StopSessionManager();

        bool StartSessionManager(int sessionCount);

        IMxSRulesEngineSessionManager SessionManager { get; }
    }
}
