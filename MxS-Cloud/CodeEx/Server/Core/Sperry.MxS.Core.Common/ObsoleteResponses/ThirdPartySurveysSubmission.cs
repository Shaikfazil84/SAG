using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.ObsoleteResponses
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class ThirdPartySurveysSubmission : SurveysSubmission
    {
        [JsonProperty]
        public Guid WellId { get; set; }
    }
}
