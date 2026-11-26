using MaxSurvey.ThirdPartyIFS.Enums;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    public class ResultSurveyValue
    {
        public object Value { get; set; }

        public string ToolTip { get; set; }

        public ImportState State { get; set; }
    }
}
