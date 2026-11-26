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
    public class CazandraTxyResult : CazandraTxyData, IWorkBenchResult<CazandraTxyResult, CazandraTxyData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }
        [JsonProperty]
        public string BGmMavVisible { get; set; }
        [JsonProperty]
        public string SxyVisible { get; set; }
        [JsonProperty]
        public string SxyMavVisible { get; set; }

        public CazandraTxyResult BuildWorkBenchResult(CazandraTxyData cazandraData)
        {
            var cazandraTxyResult = TypeConverter.DynamicMap<CazandraTxyResult>(cazandraData);
            SetVisibleProperty(cazandraTxyResult);
            return cazandraTxyResult;
        }

        private void SetVisibleProperty(CazandraTxyResult cazandraTxyResult)
        {
            cazandraTxyResult.BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTxyResult.BGmMav);
            cazandraTxyResult.SxyVisible = WorkBenchDataHelper.GetValue(cazandraTxyResult.Sxy);
            cazandraTxyResult.SxyMavVisible = WorkBenchDataHelper.GetValue(cazandraTxyResult.SxyMav);
            cazandraTxyResult.IsShowMSAState = true;
        }

        public CazandraTxyResult()
        {
            BGmMavVisible = string.Empty;
            SxyVisible = string.Empty;
            SxyMavVisible = string.Empty;
            MsaState = null;
            Depth = null;
        }

        public CazandraTxyResult(CazandraTxyAveData cazandraTxyAveData)
        {
            if (cazandraTxyAveData != null)
            {
                dBx = cazandraTxyAveData.dBxAve;
                dBy = cazandraTxyAveData.dByAve;
                K = cazandraTxyAveData.KAve;
                Bc = cazandraTxyAveData.BcAve;
                Dipc = cazandraTxyAveData.DipcAve.GetValueOrNull();
                BcMav = cazandraTxyAveData.BcMavAve;
                DipcMav = cazandraTxyAveData.DipcMavAve.GetValueOrNull();
                dB = cazandraTxyAveData.dBAve;
                dDip = cazandraTxyAveData.dDipAve.GetValueOrNull();
                BtDip = cazandraTxyAveData.BtDipAve;
                dBMav = cazandraTxyAveData.dBMavAve;
                dDipMav = cazandraTxyAveData.dDipMavAve.GetValueOrNull();
                BtDipMav = cazandraTxyAveData.BtDipMavAve;
                BGm = cazandraTxyAveData.BGmAve.GetValueOrNull();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTxyAveData.BGmMavAve).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraTxyAveData.SxyAve).ToString();
                dBzSc = cazandraTxyAveData.dBzSCAve;
                dBzMAv = cazandraTxyAveData.dBzMavAve;
            }
        }

        public CazandraTxyResult(CazandraTxyStdData cazandraTxyStdData)
        {
            if (cazandraTxyStdData != null)
            {
                dBx = cazandraTxyStdData.dBxStd;
                dBy = cazandraTxyStdData.dByStd;
                K = cazandraTxyStdData.KStd;
                Bc = cazandraTxyStdData.BcStd;
                Dipc = cazandraTxyStdData.DipcStd.GetValueOrNull();
                BcMav = cazandraTxyStdData.BcMavStd;
                DipcMav = cazandraTxyStdData.DipcMavStd.GetValueOrNull();
                dB = cazandraTxyStdData.dBStd;
                dDip = cazandraTxyStdData.dDipStd.GetValueOrNull();
                BtDip = cazandraTxyStdData.BtDipStd;
                dBMav = cazandraTxyStdData.dBMavStd;
                dDipMav = cazandraTxyStdData.dDipMavStd.GetValueOrNull();
                BtDipMav = cazandraTxyStdData.BtDipMavStd;
                BGm = cazandraTxyStdData.BGmStd.GetValueOrNull();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraTxyStdData.BGmMavStd).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraTxyStdData.SxyStd).ToString();
                dBzSc = cazandraTxyStdData.dBzSCStd;
                dBzMAv = cazandraTxyStdData.dBzMavStd;
            }
        }

        public CazandraTxyResult(CazandraTxyAvexData cazandraTxyAvexData)
        {
            if (cazandraTxyAvexData != null)
            {
                dBx = cazandraTxyAvexData.dBxAvex;
                dBy = cazandraTxyAvexData.dByAvex;
            }
        }

        public CazandraTxyResult(CazandraTxyStdxData cazandraTxyStdxData)
        {
            if (cazandraTxyStdxData != null)
            {
                dBx = cazandraTxyStdxData.dBxStdx;
                dBy = cazandraTxyStdxData.dByStdx;
            }
        }
    }
}
