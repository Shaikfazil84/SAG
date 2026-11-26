using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Macs;
using Sperry.MxS.Core.Common.Enums;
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
    public class CazandraTfcResult : CazandraTfcData, IWorkBenchResult<CazandraTfcResult, CazandraTfcData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }
        [JsonProperty]
        public string BGmVisible { get; set; }
        [JsonProperty]
        public string BGmMavVisible { get; set; }
        [JsonProperty]
        public string SxyVisible { get; set; }
        [JsonProperty]
        public string SxyMavVisible { get; set; }

        public CazandraTfcResult BuildWorkBenchResult(CazandraTfcData cazandraData)
        {
            var cazandraTfcResult = TypeConverter.DynamicMap<CazandraTfcResult>(cazandraData);
            SetVisibleProperty(cazandraTfcResult);
            return cazandraTfcResult;
        }

        private void SetVisibleProperty(CazandraTfcResult cazandraTfcResult)
        {
            cazandraTfcResult.BGmVisible = WorkBenchDataHelper.GetValue(cazandraTfcResult.BGm);
            cazandraTfcResult.BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTfcResult.BGmMav);
            cazandraTfcResult.SxyVisible = WorkBenchDataHelper.GetValue(cazandraTfcResult.Sxy);
            cazandraTfcResult.SxyMavVisible = WorkBenchDataHelper.GetValue(cazandraTfcResult.SxyMav);
            cazandraTfcResult.IsShowMSAState = true;
        }

        public CazandraTfcResult()
        {
            BGmVisible = string.Empty;
            BGmMavVisible = string.Empty;
            SxyVisible = string.Empty;
            SxyMavVisible = string.Empty;
            MsaState = null;
            Depth = null;
        }

        public CazandraTfcResult(CazandraTfcAveData cazandraTfcAveData)
        {
            if (cazandraTfcAveData != null)
            {
                dBx = cazandraTfcAveData.dBxAve;
                dBy = cazandraTfcAveData.dByAve;
                dBz = cazandraTfcAveData.dBzAve;
                Bc = cazandraTfcAveData.BcAve;
                Dipc = cazandraTfcAveData.DipcAve.GetValueOrNull();
                BcMav = cazandraTfcAveData.BcMavAve;
                DipcMav = cazandraTfcAveData.DipcMavAve.GetValueOrNull();
                dB = cazandraTfcAveData.dBAve;
                dDip = cazandraTfcAveData.dDipAve.GetValueOrNull();
                BtDip = cazandraTfcAveData.BtDipAve;
                dBMav = cazandraTfcAveData.dBMavAve;
                dDipMav = cazandraTfcAveData.dDipMavAve.GetValueOrNull();
                BtDipMav = cazandraTfcAveData.BtDipMavAve;
                BGmVisible = WorkBenchDataHelper.GetValue(cazandraTfcAveData.BGmAve).ToString();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTfcAveData.BGmMavAve).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraTfcAveData.SxyAve).ToString();
                dBzSc = cazandraTfcAveData.dBzSCAve;
                dBzMAv = cazandraTfcAveData.dBzMavAve;
            }
        }

        public CazandraTfcResult(CazandraTfcStdData cazandraTfcStdData)
        {
            if (cazandraTfcStdData != null)
            {
                dBx = cazandraTfcStdData.dBxStd;
                dBy = cazandraTfcStdData.dByStd;
                dBz = cazandraTfcStdData.dBzStd;
                Bc = cazandraTfcStdData.BcStd;
                Dipc = cazandraTfcStdData.DipcStd.GetValueOrNull();
                BcMav = cazandraTfcStdData.BcMavStd;
                DipcMav = cazandraTfcStdData.DipcMavStd.GetValueOrNull();
                dB = cazandraTfcStdData.dBStd;
                dDip = cazandraTfcStdData.dDipStd.GetValueOrNull();
                BtDip = cazandraTfcStdData.BtDipStd;
                dBMav = cazandraTfcStdData.dBMavStd;
                dDipMav = cazandraTfcStdData.dDipMavStd.GetValueOrNull();
                BtDipMav = cazandraTfcStdData.BtDipMavStd;
                BGmVisible = WorkBenchDataHelper.GetValue(cazandraTfcStdData.BGmStd).ToString();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTfcStdData.BGmMavStd).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraTfcStdData.SxyStd).ToString();
                dBzSc = cazandraTfcStdData.dBzSCStd;
                dBzMAv = cazandraTfcStdData.dBzMavStd;
            }
        }

        public CazandraTfcResult(CazandraTfcAvexData cazandraTfcAvexData)
        {
            if (cazandraTfcAvexData != null)
            {
                dBx = cazandraTfcAvexData.dBxAvex;
                dBy = cazandraTfcAvexData.dByAvex;
            }
        }

        public CazandraTfcResult(CazandraTfcStdxData cazandraTfcStdxData)
        {
            if (cazandraTfcStdxData != null)
            {
                dBx = cazandraTfcStdxData.dBxStdx;
                dBy = cazandraTfcStdxData.dByStdx;
            }
        }
    }
}
