using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request model for the IFS calculation endpoint.
    /// Contains all parameters and survey data needed for IFS processing.
    /// </summary>
    public class IfsCalculationRequest
    {
        /// <summary>
        /// The session identifier linking this calculation request back to the persisted IfsSession.
        /// </summary>
        public Guid SessionId { get; set; }

        /// <summary>
        /// The well this IFS session belongs to.
        /// </summary>
        public Guid WellId { get; set; }

        /// <summary>
        /// Optional run within the well.
        /// </summary>
        public Guid? RunId { get; set; }

        /// <summary>
        /// Maximum allowed inclination jump (degrees) between consecutive CI readings.
        /// </summary>
        public double IncDiffLimit { get; set; }

        /// <summary>
        /// Depth window size for the sliding-window median smoothing.
        /// </summary>
        public double DepthIncrement { get; set; }

        /// <summary>
        /// Minimum number of CI readings required within a depth window.
        /// </summary>
        public int MinNMeas { get; set; }

        /// <summary>
        /// Depth at which smoothed CI output begins.
        /// </summary>
        public double StartDepth { get; set; }

        /// <summary>
        /// Whether to tie the smoothed CI inclination to MWD inclination.
        /// </summary>
        public bool TieMWD { get; set; }

        /// <summary>
        /// When true, both Inc and Az differences are checked against IncDiffLimit during filtering.
        /// After 7 consecutive Az-only rejections, the filter resets to prevent lockout.
        /// </summary>
        public bool UseAngDiffFilter { get; set; }

        /// <summary>
        /// Sparse MWD survey stations (Depth, Inc, Az).
        /// </summary>
        public List<IfsMwdStation> MwdData { get; set; } = new();

        /// <summary>
        /// Dense continuous inclination readings (Depth, Inc).
        /// </summary>
        public List<IfsCiReading> CiData { get; set; } = new();
    }

    public class IfsMwdStation
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double Az { get; set; }

        /// <summary>
        /// True when this station came from a Definitive static survey. The Processor anchors
        /// the position track (N/E/TVD = 0) at the shallowest Definitive station of the run.
        /// Excel-upload paths leave this false on all rows; the Processor then falls back to
        /// the shallowest MWD station as the anchor (matches macro behaviour).
        /// </summary>
        public bool IsDefinitive { get; set; }

        /// <summary>
        /// Survey timestamp. Distinguishes legitimately separate stations that share the same Depth.
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class IfsCiReading
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double? Az { get; set; }
        public DateTime? DateTime { get; set; }
    }

    /// <summary>
    /// Response model containing both intermediate and final results.
    /// </summary>
    public class IfsCalculationResponse
    {
        public IfsCalcOutput CalcOutput { get; set; }
        public IfsResultsOutput Results { get; set; }
    }
}
