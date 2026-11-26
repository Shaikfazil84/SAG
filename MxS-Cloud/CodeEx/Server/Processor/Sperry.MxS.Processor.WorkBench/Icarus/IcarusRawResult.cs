using Newtonsoft.Json;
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
    public class IcarusRawResult : IcarusRawData, IWorkBenchResult<IcarusRawResult, IcarusRawData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }

        public IcarusRawResult BuildWorkBenchResult(IcarusRawData icarusData)
        {
            var icarusRawResult = TypeConverter.DynamicMap<IcarusRawResult>(icarusData);
            icarusRawResult.IsShowMSAState = true;
            return icarusRawResult;
        }

        public IcarusRawResult()
        {
            MsaState = null;
            Depth = null;
        }

        public IcarusRawResult(IcarusRawAveData icarusRawAveData)
        {
            if (icarusRawAveData != null)
            {
                Gtm = icarusRawAveData.GtmAve;
            }
        }

        public IcarusRawResult(IcarusRawStdData icarusRawStdData)
        {
            if (icarusRawStdData != null)
            {
                Gtm = icarusRawStdData.GtmStd;
            }
        }
    }
}
