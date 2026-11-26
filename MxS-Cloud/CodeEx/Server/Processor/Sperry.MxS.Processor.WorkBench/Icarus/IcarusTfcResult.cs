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
    public class IcarusTfcResult : IcarusTfcData, IWorkBenchResult<IcarusTfcResult, IcarusTfcData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }

        public IcarusTfcResult BuildWorkBenchResult(IcarusTfcData icarusData)
        {
            var icarusTfcResult = TypeConverter.DynamicMap<IcarusTfcResult>(icarusData);
            icarusTfcResult.IsShowMSAState = true;
            return icarusTfcResult;
        }

        public IcarusTfcResult()
        {
            MsaState = null;
            Depth = null;
        }

        public IcarusTfcResult(IcarusTfcAveData icarusTfcAveData)
        {
            if (icarusTfcAveData != null)
            {
                Gt = icarusTfcAveData.GtAve;
                dGz = icarusTfcAveData.dGzAve;
                dGx = icarusTfcAveData.dGxAve;
                dGy = icarusTfcAveData.dGyAve;
            }
        }

        public IcarusTfcResult(IcarusTfcStdData icarusTfcStdData)
        {
            if (icarusTfcStdData != null)
            {
                Gt = icarusTfcStdData.GtStd;
                dGz = icarusTfcStdData.dGzStd;
                dGx = icarusTfcStdData.dGxStd;
                dGy = icarusTfcStdData.dGyStd;
            }
        }

        public IcarusTfcResult(IcarusTfcAvexData icarusTfcAvexData)
        {
            if (icarusTfcAvexData != null)
            {
                dGx = icarusTfcAvexData.dGxAvex;
                dGy = icarusTfcAvexData.dGyAvex;
                dGz = icarusTfcAvexData.dGzAvex;
            }
        }

        public IcarusTfcResult(IcarusTfcStdxData icarusTfcStdxData)
        {
            if (icarusTfcStdxData != null)
            {
                dGx = icarusTfcStdxData.dGxStdx;
                dGy = icarusTfcStdxData.dGyStdx;
                dGz = icarusTfcStdxData.dGzStdx;
            }
        }
    }
}
