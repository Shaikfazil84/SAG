using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class MemoryProcessResponse
    {
        [JsonProperty]
        public WellRunIdentifier WellRunIdentifier { get; set; }

        [JsonProperty]
        public List<Survey> PrimarySurveyInputs {  get; set; } = new List<Survey>();

        [JsonProperty]
        public List<Survey> SecondarySurveyInputs { get; set; } = new List<Survey>();

        [JsonProperty]
        public List<Survey> ResultSurveyInputs { get; set; } = new List<Survey>();

        [JsonProperty]
        public MeasurementUnit MeasurementUnit { get; set; } = new MeasurementUnit();
    }
}
