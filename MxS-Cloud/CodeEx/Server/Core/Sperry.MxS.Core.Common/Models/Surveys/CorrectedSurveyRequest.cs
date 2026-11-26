using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Surveys
{
    [Serializable]
    public class CorrectedSurveyRequest
    {
        public string InsiteWellId { get; set; }
        public DateTime UniversalTime { get; set; }
    }
}
