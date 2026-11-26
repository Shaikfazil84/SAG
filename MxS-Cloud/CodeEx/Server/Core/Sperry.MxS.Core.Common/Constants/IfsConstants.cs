using System;

namespace Sperry.MxS.Core.Common.Constants
{
    /// <summary>
    /// Constants used by the IFS (In-Fill Survey) calculation pipeline.
    /// Values that originate from the Excel/VBA reference (NoPwd_IFSIncCalcs /
    /// NoPwd_IFSIncAzCalcs) are tagged with the VBA expression they replace so
    /// any future workbook revision can be traced back here.
    /// </summary>
    public static class IfsConstants
    {
        // ---------------------------------------------------------------------
        // Trig conversions
        // ---------------------------------------------------------------------
        public const double DegToRad = Math.PI / 180.0;
        public const double RadToDeg = 180.0 / Math.PI;

        // ---------------------------------------------------------------------
        // Angle wrapping (VBA: If AzDiff > 180# Then AzDiff = 360# - AzDiff)
        // ---------------------------------------------------------------------
        public const double HalfCircleDegrees = 180.0;
        public const double FullCircleDegrees = 360.0;

        // ---------------------------------------------------------------------
        // Min-Curvature / SLERP small-angle threshold.
        // Below this dogleg/alpha the interpolation collapses to linear and the
        // ratio factor collapses to 0.5 (VBA: If Abs(Alpha) < 0.001).
        // ---------------------------------------------------------------------
        public const double SlerpSmallAngleThreshold = 0.001;
        public const double SlerpLinearK1 = 0.5;
        public const double SlerpLinearK2 = 0.5;

        // ---------------------------------------------------------------------
        // Tie-to-MWD piecewise-linear builder: skip stations whose depth is
        // separated from the previous accepted station by less than this delta
        // (VBA: If CurDepth - PrevDepth > 0.1).
        // ---------------------------------------------------------------------
        public const double TieMinSegmentDepthGap = 0.1;

        // ---------------------------------------------------------------------
        // Floating-point depth comparisons (sliding-window edge equality).
        // ---------------------------------------------------------------------
        public const double DepthEqualityTolerance = 1e-10;

        // ---------------------------------------------------------------------
        // Min-curvature segment-length guard for DL rate.
        // (VBA delSPos: If Abs(S2 - S1) < 0.01 Then dPos(4) = 0).
        // ---------------------------------------------------------------------
        public const double DlSegmentLengthEpsilon = 0.01;

        // ---------------------------------------------------------------------
        // Sliding-window median: window half-width = DepthIncrement * this.
        // (VBA: DepthS = DepthSm - 0.5 * DepIncr).
        // ---------------------------------------------------------------------
        public const double SmoothWindowHalfWidthFraction = 0.5;
    }
}
