using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsCalcInterpolatedMwd - Stores MWD data interpolated at each smoothed depth
    /// via Minimum Curvature spherical interpolation.
    /// Part of the intermediate calculation output (Calc sheet Group 3).
    /// </summary>
    public class IfsCalcInterpolatedMwd
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double? IncInterp { get; set; }

        public double? AzInterp { get; set; }

        public IfsSession Session { get; set; }

        public IfsCalcInterpolatedMwd()
        {
            Id = Guid.NewGuid();
        }
    }
}
