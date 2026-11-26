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
    class IcarusTxyResult : IcarusTxyData, IWorkBenchResult<IcarusTxyResult, IcarusTxyData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }

        public IcarusTxyResult BuildWorkBenchResult(IcarusTxyData icarusData)
        {
            var icarusTxyResult = TypeConverter.DynamicMap<IcarusTxyResult>(icarusData);
            icarusTxyResult.IsShowMSAState = true;
            return icarusTxyResult;
        }

        public IcarusTxyResult()
        {
            MsaState = null;
            Depth = null;
        }

        public IcarusTxyResult(IcarusTxyAveData icarusTxyAveData)
        {
            if (icarusTxyAveData != null)
            {
                Gt = icarusTxyAveData.GtAve;
                K = icarusTxyAveData.KAve;
                dGx = icarusTxyAveData.dGxAve;
                dGy = icarusTxyAveData.dGyAve;
            }
        }

        public IcarusTxyResult(IcarusTxyStdData icarusTxyStdData)
        {
            if (icarusTxyStdData != null)
            {
                Gt = icarusTxyStdData.GtStd;
                K = icarusTxyStdData.KStd;
                dGx = icarusTxyStdData.dGxStd;
                dGy = icarusTxyStdData.dGyStd;
            }
        }

        public IcarusTxyResult(IcarusTxyAvexData icarusTxyAvexData)
        {
            if (icarusTxyAvexData != null)
            {
                dGx = icarusTxyAvexData.dGxAvex;
                dGy = icarusTxyAvexData.dGyAvex;
            }
        }

        public IcarusTxyResult(IcarusTxyStdxData icarusTxyStdxData)
        {
            if (icarusTxyStdxData != null)
            {
                dGx = icarusTxyStdxData.dGxStdx;
                dGy = icarusTxyStdxData.dGyStdx;
            }
        }
    }
}
