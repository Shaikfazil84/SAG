using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Combined response containing Inputs, Results, Calculation Outputs, and Configuration for a session.
    /// </summary>
    public class IfsResultsResponse
    {
        /// <summary>
        /// Inputs: raw MWD and CI data rows from the uploaded file.
        /// </summary>
        public List<IfsInput> Inputs { get; set; } = new();

        /// <summary>
        /// Results: final merged survey and MWD reference survey.
        /// </summary>
        public IfsResultsData Results { get; set; }

        /// <summary>
        /// Calculation Outputs: intermediate calculation data from the IFS pipeline.
        /// </summary>
        public IfsCalcOutputData CalcOutput { get; set; }

        /// <summary>
        /// Configuration: session parameters (IncDiffLimit, DepthIncrement, MinNMeas, StartDepth, TieMWD, etc.).
        /// </summary>
        public IfsSession Configuration { get; set; }

        /// <summary>
        /// Live MWD station data sourced from RawSurvey and ShortSurvey tables.
        /// </summary>
        public List<IfsMwdStation> MwdData { get; set; } = new();
    }

    /// <summary>
    /// Groups the final output survey data.
    /// </summary>
    public class IfsResultsData
    {
        /// <summary>
        /// Final merged survey rows (MWD stations + smoothed CI with 3D positions).
        /// </summary>
        public List<IfsFinalSurvey> FinalSurvey { get; set; } = new();

        /// <summary>
        /// MWD reference survey rows for comparison.
        /// </summary>
        public List<IfsMwdSurvey> MwdSurvey { get; set; } = new();
    }

    /// <summary>
    /// Groups the intermediate calculation output data.
    /// </summary>
    public class IfsCalcOutputData
    {
        public List<IfsCalcFilteredCi> FilteredCi { get; set; } = new();

        public List<IfsCalcSmoothedCi> SmoothedCi { get; set; } = new();

        public List<IfsCalcInterpolatedMwd> InterpolatedMwd { get; set; } = new();

        public List<IfsCalcTiedInc> TiedInc { get; set; } = new();
    }
}
