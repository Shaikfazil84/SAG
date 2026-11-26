using System;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request model for saving IFS results to the database.
    /// Contains both the final survey and the MWD reference survey.
    /// </summary>
    public class SaveIfsResultsRequest
    {
        public Guid SessionId { get; set; }
        public List<IfsFinalSurvey> FinalSurveyResults { get; set; } = new();
        public List<IfsMwdSurvey> MwdSurveyResults { get; set; } = new();

        /// <summary>
        /// When true, the raw input data (MWD + CI) will also be persisted to the IfsInput table.
        /// </summary>
        public bool StoreInputData { get; set; }

        /// <summary>
        /// Raw input rows to persist when StoreInputData is true.
        /// </summary>
        public List<IfsInput> InputData { get; set; } = new();

        /// <summary>
        /// Controls how the input rows are persisted to the IfsInput table.
        /// Replace (default): overwrite the existing CI Data for the session.
        /// Append: merge with existing CI Data, skipping duplicate (DateTime + Depth) records.
        /// </summary>
        public MxSIfsInputMode InputMode { get; set; } = MxSIfsInputMode.Replace;

        /// <summary>
        /// When true, intermediate calculation outputs will be persisted.
        /// </summary>
        public bool StoreCalcOutput { get; set; }

        /// <summary>
        /// Filtered CI rows from the calculation pipeline.
        /// </summary>
        public List<IfsCalcFilteredCi> CalcFilteredCi { get; set; } = new();

        /// <summary>
        /// Smoothed CI rows from the calculation pipeline.
        /// </summary>
        public List<IfsCalcSmoothedCi> CalcSmoothedCi { get; set; } = new();

        /// <summary>
        /// Interpolated MWD rows from the calculation pipeline.
        /// </summary>
        public List<IfsCalcInterpolatedMwd> CalcInterpolatedMwd { get; set; } = new();

        /// <summary>
        /// Tied inclination rows from the calculation pipeline.
        /// </summary>
        public List<IfsCalcTiedInc> CalcTiedInc { get; set; } = new();

        /// <summary>
        /// When true, approval is preserved after save (auto-approve flow).
        /// Default false: new imports/reprocess move session to Unapproved state.
        /// </summary>
        public bool SkipApprovalReset { get; set; }
    }
}
