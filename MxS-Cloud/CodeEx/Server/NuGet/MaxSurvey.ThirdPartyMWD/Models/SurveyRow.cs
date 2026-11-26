using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class SurveyRow
    {
        public List<ResultSurveyValue> Values { get; set; } = new List<ResultSurveyValue>();
    }
}
