using Newtonsoft.Json;
using MaxSurvey.Agent.Common.ObsoleteResponses;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.ObsoleteResponses
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class SurveysSubmission : DataModelBase
    {
        public SurveysSubmission()
        {
            RunSet = new List<SubmittedRun>();
        }
       [JsonProperty]
        public string InsiteWellId { get; set; }
		[JsonProperty]
		public List<SubmittedRun> RunSet { get; set; }
    }
}
