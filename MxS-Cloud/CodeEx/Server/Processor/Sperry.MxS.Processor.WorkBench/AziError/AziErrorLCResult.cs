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
    public class AziErrorLCResult : AziErrorLCData, IWorkBenchResult<AziErrorLCResult, AziErrorLCData>
    {
        public AziErrorLCResult BuildWorkBenchResult(AziErrorLCData aziErrorLCData)
        {
            var aziErrorLCResult = TypeConverter.DynamicMap<AziErrorLCResult>(aziErrorLCData);
            aziErrorLCResult.IsShowMSAState = false;
            return aziErrorLCResult;
        }

        [JsonProperty]
        public bool IsShowMSAState { get; set; }
    }
}
