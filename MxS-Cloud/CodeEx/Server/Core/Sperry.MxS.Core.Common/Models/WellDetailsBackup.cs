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
    public class WellDetailsBackup
    {
        [JsonProperty]
        public Guid DetailId { get;set; }
        [JsonProperty]
        public Guid WellId { get;set; }
        [JsonProperty]
        public DateTime LastUpdated { get; set; }
        [JsonProperty]
        public string LastUpdatedBy { get; set;}
        [JsonProperty]
        public byte[] WellData { get; set;}
    }
}
