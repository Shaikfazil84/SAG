using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.RulesEngine.SessionManager
{
    public interface IRulesEngineSessionManagerProvider : IDisposable
    {
        bool CreateSessionManager(Guid id, SessionExpiredEvent expiredEvent, SessionNotValidEvent notValidEvent);

        bool RemoveSessionManager(Guid id);

        IRulesEngineSessionManager GetSessionManager(Guid id);
    }
}
