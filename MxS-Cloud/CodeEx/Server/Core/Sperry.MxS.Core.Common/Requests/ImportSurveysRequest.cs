using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ImportSurveysRequest
    {
        [JsonProperty]
        public string ImportTemplateId { get; set; }

        [JsonProperty]
        public byte[] CompressedWell { get; set; }
    }
}
