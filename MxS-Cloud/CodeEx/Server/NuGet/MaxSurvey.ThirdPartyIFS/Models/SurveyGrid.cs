using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class SurveyGrid
    {
        public List<string> Columns { get; set; } = new List<string>();

        public List<SurveyRow> Rows { get; set; } = new List<SurveyRow>();
    }
}
