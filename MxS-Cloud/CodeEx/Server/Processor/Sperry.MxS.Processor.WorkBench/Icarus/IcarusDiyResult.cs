using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Icarus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    class IcarusDiyResult : IcarusDiyData, IWorkBenchResult<IcarusDiyResult, IcarusDiyData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }

        public IcarusDiyResult BuildWorkBenchResult(IcarusDiyData icarusData)
        {
            var icarusDiyResult = TypeConverter.DynamicMap<IcarusDiyResult>(icarusData);
            icarusDiyResult.IsShowMSAState = true;
            return icarusDiyResult;
        }

        public IcarusDiyResult()
        {
            MsaState = null;
            Depth = null;
        }

        public IcarusDiyResult(IcarusDiyAveData icarusDiyAveData)
        {
            if (icarusDiyAveData != null)
            {
                Gt = icarusDiyAveData.GtAve;
            }
        }

        public IcarusDiyResult(IcarusDiyStdData icarusDiyStdData)
        {
            if (icarusDiyStdData != null)
            {
                Gt = icarusDiyStdData.GtStd;
            }
        }
    }
}
