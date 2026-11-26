using System;
using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Models
{
    /// <summary>
    /// Payload for Ifs/SubmitIfsSurveys. Mirrors the server's IfsSubmitSurveysRequest contract.
    /// </summary>
    public class IfsSubmitSurveysRequest
    {
        public Guid? WellId { get; set; }

        public Guid? RunId { get; set; }

        public IfsImportGridData ImportGridData { get; set; }
    }

    public class IfsImportGridData
    {
        public List<string> Columns { get; set; } = new List<string>();

        public List<IfsImportRow> Rows { get; set; } = new List<IfsImportRow>();
    }

    public class IfsImportRow
    {
        public List<IfsImportCell> Values { get; set; } = new List<IfsImportCell>();
    }

    public class IfsImportCell
    {
        public object Value { get; set; }

        public int State { get; set; }
    }
}
