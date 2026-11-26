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
    class AziErrorLCPositionResult : AziErrorLCPositionData, IWorkBenchResult<AziErrorLCPositionResult, AziErrorLCPositionData>
    {
        public AziErrorLCPositionResult BuildWorkBenchResult(AziErrorLCPositionData aziErrorLCPositionData)
        {
            var aziErrorLCPositionResult = TypeConverter.DynamicMap<AziErrorLCPositionResult>(aziErrorLCPositionData);
            aziErrorLCPositionResult.IsShowMSAState = false;
            return aziErrorLCPositionResult;
        }

        [JsonProperty]
        public bool IsShowMSAState { get; set; }
    }
}
