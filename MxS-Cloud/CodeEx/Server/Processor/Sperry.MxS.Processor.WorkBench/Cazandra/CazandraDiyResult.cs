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
    public class CazandraDiyResult : CazandraDiyData, IWorkBenchResult<CazandraDiyResult, CazandraDiyData>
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

        public CazandraDiyResult BuildWorkBenchResult(CazandraDiyData cazandraData)
        {
            var cazandraDiyResult = TypeConverter.DynamicMap<CazandraDiyResult>(cazandraData);
            SetVisibleProperty(cazandraDiyResult);
            return cazandraDiyResult;
        }

        private void SetVisibleProperty(CazandraDiyResult cazandraDiyResult)
        {
            cazandraDiyResult.BGmVisible = WorkBenchDataHelper.GetValue(cazandraDiyResult.BGm);
            cazandraDiyResult.BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraDiyResult.BGmMav);
            cazandraDiyResult.SxyVisible = WorkBenchDataHelper.GetValue(cazandraDiyResult.Sxy);
            cazandraDiyResult.SxyMavVisible = WorkBenchDataHelper.GetValue(cazandraDiyResult.SxyMav);
            cazandraDiyResult.IsShowMSAState = true;
        }

        public CazandraDiyResult()
        {
            BGmVisible = string.Empty;
            BGmMavVisible = string.Empty;
            SxyVisible = string.Empty;
            SxyMavVisible = string.Empty;
            MsaState = null;
            Depth = null;
        }

        public CazandraDiyResult(CazandraDiyAveData cazandraDiyAveData)
        {
            if (cazandraDiyAveData != null)
            {
                Bc = cazandraDiyAveData.BcAve;
                Dipc = cazandraDiyAveData.DipcAve.GetValueOrNull();
                BcMav = cazandraDiyAveData.BcMavAve;
                DipcMav = cazandraDiyAveData.DipcMavAve.GetValueOrNull();
                dB = cazandraDiyAveData.dBAve;
                dDip = cazandraDiyAveData.dDipAve.GetValueOrNull();
                BtDip = cazandraDiyAveData.BtDipAve;
                dBMav = cazandraDiyAveData.dBMavAve;
                dDipMav = cazandraDiyAveData.dDipMavAve.GetValueOrNull();
                BtDipMav = cazandraDiyAveData.BtDipMavAve;
                BGmVisible = WorkBenchDataHelper.GetValue(cazandraDiyAveData.BGmAve).ToString();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraDiyAveData.BGmMavAve).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraDiyAveData.SxyAve).ToString();
                dBzSc = cazandraDiyAveData.dBzSCAve;
                dBzMAv = cazandraDiyAveData.dBzMavAve;
            }
        }

        public CazandraDiyResult(CazandraDiyStdData cazandraDiyStdData)
        {
            if (cazandraDiyStdData != null)
            {
                Bc = cazandraDiyStdData.BcStd;
                Dipc = cazandraDiyStdData.DipcStd.GetValueOrNull();
                BcMav = cazandraDiyStdData.BcMavStd;
                DipcMav = cazandraDiyStdData.DipcMavStd.GetValueOrNull();
                dB = cazandraDiyStdData.dBStd;
                dDip = cazandraDiyStdData.dDipStd.GetValueOrNull();
                BtDip = cazandraDiyStdData.BtDipStd;
                dBMav = cazandraDiyStdData.dBMavStd;
                dDipMav = cazandraDiyStdData.dDipMavStd.GetValueOrNull();
                BtDipMav = cazandraDiyStdData.BtDipMavStd;
                BGmVisible = WorkBenchDataHelper.GetValue(cazandraDiyStdData.BGmStd).ToString();
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraDiyStdData.BGmMavStd).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraDiyStdData.SxyStd).ToString();
                dBzSc = cazandraDiyStdData.dBzSCStd;
                dBzMAv = cazandraDiyStdData.dBzMavStd;
            }
        }
    }
}
