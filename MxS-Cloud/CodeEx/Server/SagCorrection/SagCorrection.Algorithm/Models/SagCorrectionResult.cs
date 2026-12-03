using System.Collections.Generic;

namespace SagCorrection.Algorithm.Models
{
    /// <summary>Outcome of a sag-correction run.</summary>
    public sealed class SagCorrectionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<SagStationResult> Stations { get; set; } = new List<SagStationResult>();
    }

    /// <summary>Per-station result. Angles are in DEGREES; DLS is in deg/100ft.</summary>
    public sealed class SagStationResult
    {
        public int StationIndex { get; set; }

        public double Depth { get; set; }
        public double RawInclination { get; set; }
        public double CorrectedInclination { get; set; }
        public double DeltaInclination { get; set; }
        public double Azimuth { get; set; }
        public double DoglegSeverity { get; set; }
        public SagStationStatus Status { get; set; }
    }

    /// <summary>Per-station calculation status, mirroring the old app's SagResult codes.</summary>
    public enum SagStationStatus
    {
        /// <summary>SagResult == 4.</summary>
        Success,
        /// <summary>SagResult == 0.</summary>
        NoSolution,
        /// <summary>SagResult &lt; 0 (not processed).</summary>
        NotProcessed,
    }
}
