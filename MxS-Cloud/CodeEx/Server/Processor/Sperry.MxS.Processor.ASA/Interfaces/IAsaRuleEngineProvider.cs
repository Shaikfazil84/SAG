using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.ASA.Interfaces
{
   public interface IAsaRuleEngineProvider
    {
        IASAEngine GetRuleEngine(Well well);
        
        bool ResetASASessionCount(Guid wellId, int sessionCount);
    }
}
