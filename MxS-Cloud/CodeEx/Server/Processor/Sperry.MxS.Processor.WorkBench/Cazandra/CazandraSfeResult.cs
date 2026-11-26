using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Macs;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSfeResult : CazandraSfeData, IWorkBenchResult<CazandraSfeResult, CazandraSfeData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }
        [JsonProperty]
        public string BGmVisible { get; set; }
        [JsonProperty]
        public string BGmMavVisible { get; set; }

        public CazandraSfeResult()
        {
        }

        public CazandraSfeResult BuildWorkBenchResult(CazandraSfeData cazandraSfeData)
        {
            var cazandraSfeResult = TypeConverter.DynamicMap<CazandraSfeResult>(cazandraSfeData);
            SetVisibleProperty(cazandraSfeResult);
            return cazandraSfeResult;
        }

        private void SetVisibleProperty(CazandraSfeResult cazandraSfeResult)
        {
            cazandraSfeResult.IsShowMSAState = true;
            cazandraSfeResult.BGmVisible = WorkBenchDataHelper.GetValue(cazandraSfeResult.BGm);
            cazandraSfeResult.BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraSfeResult.BGmMav);
        }
     
        public CazandraSfeResult(CazandraSfeAveData cazandraSfeAveData)
        {
            if (cazandraSfeAveData != null)
            {
                dBx = cazandraSfeAveData.dBxAve;
                dBy = cazandraSfeAveData.dByAve;
                dBz = cazandraSfeAveData.dBzAve;
                Sx = cazandraSfeAveData.SxAve;
                Sy = cazandraSfeAveData.SyAve;
                Bc = cazandraSfeAveData.BcAve;
                Dipc = cazandraSfeAveData.DipcAve.GetValueOrNull();
                BcMav = cazandraSfeAveData.BcMavAve;
                DipcMav = cazandraSfeAveData.DipcMavAve.GetValueOrNull();
                dB = cazandraSfeAveData.dBAve;
                dDip = cazandraSfeAveData.dDipAve.GetValueOrNull();
                BtDip = cazandraSfeAveData.BtDipAve;
                dBMav = cazandraSfeAveData.dBMavAve;
                dDipMav = cazandraSfeAveData.dDipMavAve.GetValueOrNull();
                BtDipMav = cazandraSfeAveData.BtDipMavAve;
                BGm = cazandraSfeAveData.BGmAve.GetValueOrNull();
                BGmMav = cazandraSfeAveData.BGmMavAve.GetValueOrNull();
                dBzSc = cazandraSfeAveData.dBzSCAve;
                dBzMAv = cazandraSfeAveData.dBzMavAve;
            }
        }

        public CazandraSfeResult(CazandraSfeStdData cazandraSfeStdData)
        {
            if (cazandraSfeStdData != null)
            {
                dBx = cazandraSfeStdData.dBxStd;
                dBy = cazandraSfeStdData.dByStd;
                dBz = cazandraSfeStdData.dBzStd;
                Sx = cazandraSfeStdData.SxStd;
                Sy = cazandraSfeStdData.SyStd;
                Bc = cazandraSfeStdData.BcStd;
                Dipc = cazandraSfeStdData.DipcStd.GetValueOrNull();
                BcMav = cazandraSfeStdData.BcMavStd;
                DipcMav = cazandraSfeStdData.DipcMavStd.GetValueOrNull();
                dB = cazandraSfeStdData.dBStd;
                dDip = cazandraSfeStdData.dDipStd.GetValueOrNull();
                BtDip = cazandraSfeStdData.BtDipStd;
                dBMav = cazandraSfeStdData.dBMavStd;
                dDipMav = cazandraSfeStdData.dDipMavStd.GetValueOrNull();
                BtDipMav = cazandraSfeStdData.BtDipMavStd;
                BGm = cazandraSfeStdData.BGmStd.GetValueOrNull();
                BGmMav = cazandraSfeStdData.BGmMavStd.GetValueOrNull();
                dBzSc = cazandraSfeStdData.dBzSCStd;
                dBzMAv = cazandraSfeStdData.dBzMavStd;
            }
        }

        public CazandraSfeResult(CazandraSfeAvexData cazandraSfeAvexData)
        {
            if (cazandraSfeAvexData != null)
            {
                dBx = cazandraSfeAvexData.dBxAvex;
                dBy = cazandraSfeAvexData.dByAvex;
                Sx = cazandraSfeAvexData.SxAvex;
                Sy = cazandraSfeAvexData.SyAvex;
            }
        }

        public CazandraSfeResult(CazandraSfeStdxData cazandraSfeStdxData)
        {
            if (cazandraSfeStdxData != null)
            {
                dBx = cazandraSfeStdxData.dBxStdx;
                dBy = cazandraSfeStdxData.dByStdx;
                Sx = cazandraSfeStdxData.SxStdx;
                Sy = cazandraSfeStdxData.SyStdx;
            }
        }
    }
}
