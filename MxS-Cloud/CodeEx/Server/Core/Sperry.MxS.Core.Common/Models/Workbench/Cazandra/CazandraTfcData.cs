using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraTfcData : CazandraTfcTxySfeDataBase
    {
        public CazandraTfcData()
        {
            DataGridName = "WbCazTfcGrid";
        }
        [JsonProperty]
        public double? dBz { get; set; }
        [JsonProperty]
        public double? dBzAcc { get; set; }
        [JsonProperty]
        public double? Sxy { get; set; }
        [JsonProperty]
        public double? SxyMav { get; set; }
    }

}
