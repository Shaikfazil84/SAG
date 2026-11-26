using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class SurveyRow
    {
        public List<ResultSurveyValue> Values { get; set; } = new List<ResultSurveyValue>();
    }
}
