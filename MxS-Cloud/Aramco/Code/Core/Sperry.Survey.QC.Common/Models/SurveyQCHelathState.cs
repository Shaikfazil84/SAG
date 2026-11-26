using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class SurveyQCHelathState
    {
        public HealthStatusEnum Status { get; set; } = HealthStatusEnum.Pass;

        public List<string> Message { get; set; } = new List<string>();

        public List<HealthState> HealthStates { get; set; } = new List<HealthState>();
    }
}
