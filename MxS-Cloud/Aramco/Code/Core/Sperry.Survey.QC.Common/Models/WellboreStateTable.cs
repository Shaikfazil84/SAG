using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WellboreStateTable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreInfoId { get; set; }

        public WellboreInfoTable WellboreInfo { get; set; } 

        public int TotalSurveys { get; set; } = 0;

        public Dictionary<string, SurveyStatusSummary> ProcessSummary { get; set; } = new Dictionary<string, SurveyStatusSummary>();

        public DateTime? LastSurveyReceivedTime { get; set; }

    }

}
