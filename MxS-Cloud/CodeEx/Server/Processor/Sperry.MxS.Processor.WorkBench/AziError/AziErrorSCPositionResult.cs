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
    class AziErrorSCPositionResult : AziErrorSCPositionData, IWorkBenchResult<AziErrorSCPositionResult, AziErrorSCPositionData>
    {
        public AziErrorSCPositionResult BuildWorkBenchResult(AziErrorSCPositionData aziErrorSCPositionData)
        {
            var aziErrorSCPositionResult = TypeConverter.DynamicMap<AziErrorSCPositionResult>(aziErrorSCPositionData);
            aziErrorSCPositionResult.IsShowMSAState = false;
            return aziErrorSCPositionResult;
        }

        [JsonProperty]
        public bool IsShowMSAState { get; set; }
    }
}
