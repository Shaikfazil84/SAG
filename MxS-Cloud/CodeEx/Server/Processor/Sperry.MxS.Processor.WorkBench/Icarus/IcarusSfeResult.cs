using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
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
    class IcarusSfeResult : IcarusSfeData, IWorkBenchResult<IcarusSfeResult, IcarusSfeData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }

        public IcarusSfeResult BuildWorkBenchResult(IcarusSfeData icarusData)
        {
            var icarusSfeResult = TypeConverter.DynamicMap<IcarusSfeResult>(icarusData);
            icarusSfeResult.IsShowMSAState = true;
            return icarusSfeResult;
        }

        public IcarusSfeResult()
        {
            MsaState = null;
            Depth = null;
        }

        public IcarusSfeResult(IcarusSfeAveData icarusSfeAveData)
        {
            if (icarusSfeAveData != null)
            {
                Gt = icarusSfeAveData.GtAve;
                dGz = icarusSfeAveData.dGzAve;
                dGx = icarusSfeAveData.dGxAve;
                dGy = icarusSfeAveData.dGyAve;
                sGx = icarusSfeAveData.sGxAve;
                sGy = icarusSfeAveData.sGyAve;
            }
        }

        public IcarusSfeResult(IcarusSfeStdData icarusSfeStdData)
        {
            if (icarusSfeStdData != null)
            {
                Gt = icarusSfeStdData.GtStd;
                dGz = icarusSfeStdData.dGzStd;
                dGx = icarusSfeStdData.dGxStd;
                dGy = icarusSfeStdData.dGyStd;
                sGx = icarusSfeStdData.sGxStd;
                sGy = icarusSfeStdData.sGyStd;
            }
        }

        public IcarusSfeResult(IcarusSfeAvexData icarusSfeAvexData)
        {
            if (icarusSfeAvexData != null)
            {
                dGx = icarusSfeAvexData.dGxAvex;
                dGy = icarusSfeAvexData.dGyAvex;
                dGz = icarusSfeAvexData.dGzAvex;
                sGx = icarusSfeAvexData.sGxAvex;
                sGy = icarusSfeAvexData.sGyAvex;
            }
        }

        public IcarusSfeResult(IcarusSfeStdxData icarusSfeStdxData)
        {
            if (icarusSfeStdxData != null)
            {
                dGx = icarusSfeStdxData.dGxStdx;
                dGy = icarusSfeStdxData.dGyStdx;
                dGz = icarusSfeStdxData.dGzStdx;
                sGx = icarusSfeStdxData.sGxStdx;
                sGy = icarusSfeStdxData.sGyStdx;
            }
        }
    }
}
