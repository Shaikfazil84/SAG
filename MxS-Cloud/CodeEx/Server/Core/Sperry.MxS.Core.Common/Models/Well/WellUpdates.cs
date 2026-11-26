using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.JsonDiff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class WellUpdates
    {
        [JsonProperty]
        public List<ChangeInfo> EntitiesToAdd { get; set; }

        [JsonProperty]
        public List<ChangeInfo> EntitiesToDelete { get; set; }

        [JsonProperty]
        public List<string> UpdateQuerys { get; set; }
    }
}
