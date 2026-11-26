using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Workbench.AziError;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.AziError
{
    public class AziErrorSCResult : AziErrorSCData, IWorkBenchResult<AziErrorSCResult, AziErrorSCData>
    {
        public AziErrorSCResult BuildWorkBenchResult(AziErrorSCData aziErrorSCData)
        {
            var aziErrorSCResult = TypeConverter.DynamicMap<AziErrorSCResult>(aziErrorSCData);
            aziErrorSCResult.IsShowMSAState = false;
            return aziErrorSCResult;
        }
        [JsonProperty]
        public bool IsShowMSAState { get; set; }
    }
}
