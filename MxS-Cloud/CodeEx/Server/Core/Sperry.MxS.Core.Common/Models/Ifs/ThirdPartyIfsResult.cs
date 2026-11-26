using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.ImportSurveys;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// A single run/session option the external (3rd party) user can pick to view IFS results.
    /// Mirrors the internal "one session per run" concept.
    /// </summary>
    public class ThirdPartyIfsRunOption
    {
        [JsonProperty]
        public Guid RunId { get; set; }

        [JsonProperty]
        public string RunNumber { get; set; }

        [JsonProperty]
        public string SerialNumber { get; set; }

        [JsonProperty]
        public Guid SessionId { get; set; }
    }

    /// <summary>
    /// DTO returned to the external (3rd party) user for the IFS Results view.
    /// Follows the same Columns/Rows shape as <see cref="ThirdPartyWell"/> so the client renders it identically.
    /// The columns are the IFS delta result columns (Depth, Inclination Final, Azimuth Final,
    /// DNorthing, DEasting, Ddisplacement, DPosition) filtered/ordered by the assigned IFS Export template.
    /// </summary>
    public class ThirdPartyIfsResult
    {
        [JsonProperty]
        public Guid Id { get; set; }

        [JsonProperty]
        public string WellName { get; set; }

        [JsonProperty]
        public string InsiteWellId { get; set; }

        [JsonProperty]
        public string UnitSystem { get; set; }

        [JsonProperty]
        public string DepthUnit { get; set; }

        [JsonProperty]
        public List<ThirdPartyIfsRunOption> Runs { get; set; } = new List<ThirdPartyIfsRunOption>();

        [JsonProperty]
        public Guid SelectedRunId { get; set; }

        [JsonProperty]
        public string SelectedRunNumber { get; set; }

        [JsonProperty]
        public string SelectedSerialNumber { get; set; }

        /// <summary>
        /// The IFS input surveys (Time &amp; Date, Depth, Inclination, optional Azimuth) stored for the
        /// selected run's session, with columns driven by the assigned IFS Import template mapping.
        /// This is the IFS analog of <see cref="ThirdPartyWell.RawSurveys"/>.
        /// </summary>
        [JsonProperty]
        public SurveyGrid<ResultSurveyValue> IfsInputs { get; set; } = new SurveyGrid<ResultSurveyValue>();

        [JsonProperty]
        public SurveyGrid<ResultSurveyValue> IfsResults { get; set; } = new SurveyGrid<ResultSurveyValue>();

        [JsonProperty]
        public bool IsApproved { get; set; }
    }
}
