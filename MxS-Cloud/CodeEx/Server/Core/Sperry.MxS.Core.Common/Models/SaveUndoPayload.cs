using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class SaveUndoPayload
    {
        [JsonProperty]
        public Guid WellId { get; set; }
        [JsonProperty]
        public string WellName { get; set; }
        [JsonProperty]
        public string InsiteWellId { get; set; }
        [JsonProperty]
        public byte[] WellData { get; set; }
        [JsonProperty]
        public string LoggedInUser { get;set; }
        [JsonProperty]
        public DateTime LastUpdated { get; set; }

    }
}
