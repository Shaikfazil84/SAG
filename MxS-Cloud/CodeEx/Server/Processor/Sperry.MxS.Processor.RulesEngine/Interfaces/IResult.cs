using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.RulesEngine.Interfaces
{
    public interface IResult
    {
        MxSRuleResultEnum Result { get; set; }
        
        string Message { get; set; }
    }
}
