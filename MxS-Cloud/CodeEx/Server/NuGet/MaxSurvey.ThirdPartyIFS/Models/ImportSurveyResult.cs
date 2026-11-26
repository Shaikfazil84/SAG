using System;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    /// <summary>
    /// Same Columns/Rows preview grid shape returned by ParseIfsSurveys, as used by the IFS Excel import.
    /// </summary>
    public class ImportSurveyResult
    {
        public Guid ImportId { get; set; } = Guid.Empty;

        public bool ShowPreview { get; set; } = false;

        public Guid WellId { get; set; } = Guid.Empty;

        /// <summary>The IFS run this parse resolved to. Null for non-IFS (MWD) parses.</summary>
        public Guid? RunId { get; set; }

        public SurveyGrid ImportGridData { get; set; } = new SurveyGrid();

        public SurveyGrid ResultsGridData { get; set; } = new SurveyGrid();
    }
}
