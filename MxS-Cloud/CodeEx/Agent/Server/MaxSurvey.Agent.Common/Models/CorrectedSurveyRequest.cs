using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class CorrectedSurveyRequest
    {
        public string InsiteWellId { get; set; }
        public DateTime UniversalTime { get; set; }
    }
}
