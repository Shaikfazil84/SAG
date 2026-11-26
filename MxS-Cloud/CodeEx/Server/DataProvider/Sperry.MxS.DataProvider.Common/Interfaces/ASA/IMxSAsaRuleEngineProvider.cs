using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces.ASA
{
    public interface IMxSAsaRuleEngineProvider
    {
        IMxSASAEngine GetRuleEngine(Well well);

        bool ResetASASessionCount(Guid wellId, int sessionCount);
    }
}
