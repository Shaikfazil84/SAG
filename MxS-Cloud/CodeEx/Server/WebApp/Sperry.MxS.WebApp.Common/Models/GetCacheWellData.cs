using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Models
{
    [Serializable]
    public class GetCacheWellData
    {
        [JsonProperty]
        public string WellId { get; set; }
        
        [JsonProperty]
        public string Name { get; set; }

        [JsonProperty]
        public DateTime LastEditedTime { get; set; }

        [JsonProperty]
        public string LastEditedBy { get; set; }

        [JsonProperty]
        public string LockedBy { get; set; }

    }
}
