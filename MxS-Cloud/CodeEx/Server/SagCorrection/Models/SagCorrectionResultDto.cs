using System.Collections.Generic;
using SagCorrection.Algorithm.Models;

namespace Spery.MxS.SagCorrection.Server.Models
{
    /// <summary>API response contract for a sag-correction run. Mirrors the library's result.</summary>
    public sealed class SagCorrectionResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<SagStationResultDto> Stations { get; set; } = new List<SagStationResultDto>();
    }

    /// <summary>Per-station result. Angles are in DEGREES; DLS is in deg/100ft.</summary>
    public sealed class SagStationResultDto
    {
        /// <summary>Zero-based position in the original request's station list.</summary>
        public int StationIndex { get; set; }

        public double Depth { get; set; }
        public double RawInclination { get; set; }
        public double CorrectedInclination { get; set; }
        public double DeltaInclination { get; set; }
        public double Azimuth { get; set; }
        public double DoglegSeverity { get; set; }

        /// <summary>
        /// Per-station status mirroring the desktop MaxBHA app: Success is a corrected row,
        /// NoSolution means no correction could be found (desktop marks it with an asterisk),
        /// NotProcessed means the station was skipped.
        /// </summary>
        public SagStationStatus Status { get; set; }
    }
}
