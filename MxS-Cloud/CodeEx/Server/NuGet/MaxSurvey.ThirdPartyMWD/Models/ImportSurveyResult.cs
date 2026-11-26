using System;

namespace MaxSurvey.ThirdPartyMWD.Models
{
    public class ImportSurveyResult
    {
        public Guid ImportId { get; set; } = Guid.Empty;

        public bool ShowPreview { get; set; } = false;

        public SurveyGrid ImportGridData { get; set; } = new SurveyGrid();

        public SurveyGrid ResultsGridData { get; set; } = new SurveyGrid();

    }
}
