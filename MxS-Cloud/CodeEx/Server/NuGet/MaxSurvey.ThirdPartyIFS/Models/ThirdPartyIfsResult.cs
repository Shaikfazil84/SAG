using System;
using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    /// <summary>
    /// DTO returned for the IFS Results view for a well: available runs plus the currently
    /// selected run's IFS input surveys and calculated IFS results, both as Columns/Rows grids.
    /// </summary>
    public class ThirdPartyIfsResult
    {
        public Guid Id { get; set; }

        public string WellName { get; set; }

        public string InsiteWellId { get; set; }

        public string UnitSystem { get; set; }

        public string DepthUnit { get; set; }

        public List<ThirdPartyIfsRunOption> Runs { get; set; } = new List<ThirdPartyIfsRunOption>();

        public Guid SelectedRunId { get; set; }

        public string SelectedRunNumber { get; set; }

        public string SelectedSerialNumber { get; set; }

        public SurveyGrid IfsInputs { get; set; } = new SurveyGrid();

        public SurveyGrid IfsResults { get; set; } = new SurveyGrid();
    }
}
