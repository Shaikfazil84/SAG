using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine
{
    public interface IMxSRulesEngineSessionManagerProvider
    {
        bool CreateSessionManager(Guid id, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent);

        bool RemoveSessionManager(Guid id);

        IMxSRulesEngineSessionManager GetSessionManager(Guid id);
    }
}
