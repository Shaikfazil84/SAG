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
    public class CazandraRawResult : CazandraRawData, IWorkBenchResult<CazandraRawResult, CazandraRawData>
    {
        [JsonProperty]
        public bool IsShowMSAState { get; set; }
        [JsonProperty]
        public string BGmMavVisible { get; set; }
        [JsonProperty]
        public string SxyVisible { get; set; }
        [JsonProperty]
        public string SxyMavVisible { get; set; }

        public CazandraRawResult()
        {
            BGmMavVisible = string.Empty;
            SxyVisible = string.Empty;
            SxyMavVisible = string.Empty;
            MsaState = null;
            Depth = null;
        }

        public CazandraRawResult BuildWorkBenchResult(CazandraRawData cazandraRawData)
        {
            var cazandraRawResult = TypeConverter.DynamicMap<CazandraRawResult>(cazandraRawData);
            SetVisibleProperty(cazandraRawResult);
            return cazandraRawResult;
        }

        private void SetVisibleProperty(CazandraRawResult cazandraRawResult)
        {
            cazandraRawResult.BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraRawResult.BGmMav);
            cazandraRawResult.SxyVisible = WorkBenchDataHelper.GetValue(cazandraRawResult.Sxy);
            cazandraRawResult.SxyMavVisible = WorkBenchDataHelper.GetValue(cazandraRawResult.SxyMav);
            cazandraRawResult.IsShowMSAState = true;
        }

        public CazandraRawResult(CazandraRawAveData cazandraRawAveData)
        {
            if (cazandraRawAveData != null)
            {
                Gt = cazandraRawAveData.GtAve;
                Bc = cazandraRawAveData.BcAve;
                Dipc = cazandraRawAveData.DipcAve.GetValueOrNull();
                BcMav = cazandraRawAveData.BcMavAve;
                DipcMav = cazandraRawAveData.DipcMavAve.GetValueOrNull();
                dB = cazandraRawAveData.dBAve;
                dDip = cazandraRawAveData.dDipAve.GetValueOrNull();
                BtDip = cazandraRawAveData.BtDipAve;
                dBMav = cazandraRawAveData.dBMavAve;
                dDipMav = cazandraRawAveData.dDipMavAve.GetValueOrNull();
                BtDipMav = cazandraRawAveData.BtDipMavAve;
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraRawAveData.BGmMavAve).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraRawAveData.SxyAve).ToString();
                dBzSc = cazandraRawAveData.dBzSCAve;
                dBzMAv = cazandraRawAveData.dBzMavAve;
            }
        }

        public CazandraRawResult(CazandraRawStdData cazandraRawStdData)
        {
            if (cazandraRawStdData != null)
            {
                Gt = cazandraRawStdData.GtStd;
                Bc = cazandraRawStdData.BcStd;
                Dipc = cazandraRawStdData.DipcStd.GetValueOrNull();
                BcMav = cazandraRawStdData.BcMavStd;
                DipcMav = cazandraRawStdData.DipcMavStd.GetValueOrNull();
                dB = cazandraRawStdData.dBStd;
                dDip = cazandraRawStdData.dDipStd.GetValueOrNull();
                BtDip = cazandraRawStdData.BtDipStd;
                dBMav = cazandraRawStdData.dBMavStd;
                dDipMav = cazandraRawStdData.dDipMavStd.GetValueOrNull();
                BtDipMav = cazandraRawStdData.BtDipMavStd;
                BGmMavVisible = WorkBenchDataHelper.GetValue(cazandraRawStdData.BGmMavStd).ToString();
                SxyVisible = WorkBenchDataHelper.GetValue(cazandraRawStdData.SxyStd).ToString();
                dBzSc = cazandraRawStdData.dBzSCStd;
                dBzMAv = cazandraRawStdData.dBzMavStd;
            }
        }
    }
}
