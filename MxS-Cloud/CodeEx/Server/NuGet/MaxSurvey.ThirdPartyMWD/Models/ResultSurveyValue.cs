using MaxSurvey.ThirdPartyMWD.Enums;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class ResultSurveyValue
    {
        public object Value { get; set; }

        public string ToolTip { get; set; }

        public ImportState State { get; set; }
    }
}
