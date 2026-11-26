using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WellBackup
    {
        [JsonProperty]
        public Guid WellId { get; set; }
        [JsonProperty]
        public string WellName { get; set; }
        [JsonProperty]
        public string  InsiteWellId { get; set; }
        [JsonProperty]
        public List<WellDetailsBackup> Wells { get; set; } = new List<WellDetailsBackup>();
    }
}
