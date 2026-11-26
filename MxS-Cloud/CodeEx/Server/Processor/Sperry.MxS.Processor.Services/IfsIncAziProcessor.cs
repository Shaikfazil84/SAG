using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.Services.Helpers;

namespace Sperry.MxS.Processor.Services
{
    /// <summary>
    /// Inclination + Azimuth IFS calculator. Accepts CI readings that carry
    /// Depth + Inc + Az and produces smoothed / tied / merged surveys that tie
    /// both inclination and azimuth back to MWD.
    /// Mirrors the NoPwd_IFSIncAzCalcs workbook (FiltInc + TieToMWD variants),
    /// reproducing the VBA selection-sort azimuth bug bit-for-bit so output
    /// matches the Excel reference.
    /// </summary>
    public class IfsIncAziProcessor : IIfsIncAziProcessor
    {
        public IfsCalculationResponse Process(IfsCalculationRequest request)
        {
            var calc = new IfsCalcOutput
            {
                FilteredCi = FilterInclination(request.CiData, request.IncDiffLimit, request.DepthIncrement)
            };

            calc.SmoothedCi = IfsCalcShared.SmoothInclination(
                calc.FilteredCi, request.DepthIncrement, request.MinNMeas, request.StartDepth);

            calc.InterpolatedMwd = IfsCalcShared.InterpolateMwdAtSmoothedDepths(calc.SmoothedCi, request.MwdData);

            if (request.MwdData.Count > 1)
            {
                calc.TiedInc = TieToMwd(calc.SmoothedCi, calc.InterpolatedMwd, request.MwdData, request.DepthIncrement);
            }

            var results = IfsCalcShared.BuildFinalResults(request, calc);

            return new IfsCalculationResponse
            {
                CalcOutput = calc,
                Results = results
            };
        }

        // =========================================================================
        // Step 1: FILTER CI — IncAzi Spike Filter (VBA FiltInc, NoPwd_IFSIncAzCalcs)
        // =========================================================================

        /// <summary>
        /// Selection-sorts rows by depth (reproducing the VBA azimuth-swap bug),
        /// then walks rows. Accepts row N when DepthDiff &lt;= DepthIncrement AND
        /// |IncDiff| &lt; limit AND wrapped |AzDiff| &lt; limit. On a depth gap larger
        /// than DepthIncrement the baseline is reset to the current row WITHOUT
        /// writing it; on Inc/Az rejection the baseline is unchanged.
        /// </summary>
        private static List<IfsFilteredCi> FilterInclination(
            List<IfsCiReading> ciData, double angleLimit, double depthIncrement)
        {
            if (ciData.Count == 0) return new List<IfsFilteredCi>();

            int n = ciData.Count;
            var depths = new double[n];
            var incs = new double[n];
            var azs = new double[n];
            for (int k = 0; k < n; k++)
            {
                depths[k] = ciData[k].Depth;
                incs[k] = ciData[k].Inc;
                azs[k] = ciData[k].Az ?? 0.0;
            }

            // VBA FiltInc (IncAzi) selection sort by depth. The original VBA omits
            // the `RCaz(i) = RCaz(j)` assignment in the swap: every swap leaves
            // azs[i] untouched and overwrites azs[j] with the old azs[i]. This is a
            // real bug in the workbook macro, but the Excel reference outputs depend
            // on it — reproduce bit-for-bit so we match the .xlsx results exactly.
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (depths[j] < depths[i])
                    {
                        double td = depths[i];
                        double ti = incs[i];
                        double ta = azs[i];
                        depths[i] = depths[j];
                        incs[i] = incs[j];
                        // azs[i] = azs[j];  // intentional: missing in VBA source
                        depths[j] = td;
                        incs[j] = ti;
                        azs[j] = ta;
                    }
                }
            }

            var filtered = new List<IfsFilteredCi>
            {
                new() { Depth = depths[0], Inc = incs[0], Az = azs[0] }
            };

            double prevDepth = depths[0];
            double prevInc = incs[0];
            double prevAz = azs[0];

            for (int i = 1; i < n; i++)
            {
                double depthN = depths[i];
                double incN = incs[i];
                double azN = azs[i];
                double depthDiff = depthN - prevDepth;

                if (depthDiff <= depthIncrement)
                {
                    double incDiff = Math.Abs(incN - prevInc);
                    double azDiff = Math.Abs(azN - prevAz);
                    if (azDiff > IfsConstants.HalfCircleDegrees)
                        azDiff = IfsConstants.FullCircleDegrees - azDiff;

                    if (incDiff < angleLimit && azDiff < angleLimit)
                    {
                        filtered.Add(new IfsFilteredCi { Depth = depthN, Inc = incN, Az = azN });
                        prevDepth = depthN;
                        prevInc = incN;
                        prevAz = azN;
                    }
                    // else: silent reject, baseline unchanged
                }
                else
                {
                    // Depth gap larger than DepthIncrement — reset baseline, do not write
                    prevDepth = depthN;
                    prevInc = incN;
                    prevAz = azN;
                }
            }
            return filtered;
        }

        // =========================================================================
        // Step 4: TIE TO MWD — IncAzi (VBA TieToMWD, NoPwd_IFSIncAzCalcs)
        // =========================================================================

        /// <summary>
        /// Builds piecewise-linear Inc + Az offset models from MWD-station depths
        /// and applies them to every smoothed-CI row. IncAzi variant — port of
        /// VBA TieToMWD in NoPwd_IFSIncAzCalcs:
        ///   • IntMin/IntMax (Depth + Inc + Az) come from the boundary row of the
        ///     interpolated-MWD column. When IncInterp is null at the boundary
        ///     (smoothing window had insufficient data), inc/az fall back to 0.0;
        ///     Phase 2 then silently drops that knot via its smoothed-interp null
        ///     check, matching observed Excel/VBA behaviour.
        ///   • Shallow and high branches always append (no dedup) — duplicates are
        ///     filtered later by Phase 2's `(DepthMWD - DepthMWDP) > 0.1` guard.
        ///   • In-range branch: first entry always added; subsequent only when
        ///     `mwd.Depth - depthStat[k-1] > DepthIncrement` (VBA: `If k = 1 Then ...
        ///     ElseIf DepthMWD - DepthStat(k-1) > DepthIncr`).
        ///   • Smoothed-CI (Inc, Az) interpolated via the 3D MinCurvatureInterpolate
        ///     over the smoothed survey.
        /// </summary>
        private static List<IfsTiedInc> TieToMwd(
            List<IfsSmoothedCi> smoothedCi,
            List<IfsInterpolatedMwd> interpolatedMwd,
            List<IfsMwdStation> mwdData,
            double depthIncrement)
        {
            if (smoothedCi.Count == 0 || mwdData.Count < 2) return new List<IfsTiedInc>();

            double depthSmMin = smoothedCi[0].Depth;
            double depthSmMax = smoothedCi[^1].Depth;

            // IntMin/IntMax = the depth + Inc + Az at the FIRST / LAST row of the
            // interpolated-MWD column (which is aligned 1:1 to the smoothed grid).
            // When IncInterp is null at the boundary row (smoothing window had
            // insufficient data there), the inc/az fall back to 0.0 — Phase 2's
            // MinCurvatureInterpolateInc on the smoothed survey then returns null
            // for that depth and the IntMin/IntMax knot is silently skipped, which
            // is exactly the Excel/VBA behaviour observed across all six test cases.
            double depthIntMin = smoothedCi[0].Depth;
            double incIntMin = interpolatedMwd.Count > 0 ? (interpolatedMwd[0].IncInterp ?? 0.0) : 0.0;
            double azIntMin = interpolatedMwd.Count > 0 ? (interpolatedMwd[0].AzInterp ?? 0.0) : 0.0;

            double depthIntMax = smoothedCi[^1].Depth;
            double incIntMax = interpolatedMwd.Count > 0 ? (interpolatedMwd[^1].IncInterp ?? 0.0) : 0.0;
            double azIntMax = interpolatedMwd.Count > 0 ? (interpolatedMwd[^1].AzInterp ?? 0.0) : 0.0;

            var depthStat = new List<double>();
            var incStat = new List<double>();
            var azStat = new List<double>();
            int k = 0;

            void WriteAt(int slot, double d, double inc, double az)
            {
                while (depthStat.Count <= slot) { depthStat.Add(0.0); incStat.Add(0.0); azStat.Add(0.0); }
                depthStat[slot] = d;
                incStat[slot] = inc;
                azStat[slot] = az;
            }

            foreach (var mwd in mwdData)
            {
                if (mwd.Depth < depthSmMin)
                {
                    if (depthIntMin >= depthSmMin)
                    {
                        WriteAt(k, depthIntMin, incIntMin, azIntMin);
                        k++;
                    }
                }
                else if (mwd.Depth > depthSmMax)
                {
                    if (depthIntMax <= depthSmMax)
                    {
                        WriteAt(k, depthIntMax, incIntMax, azIntMax);
                        k++;
                    }
                }
                else
                {
                    // VBA: If k = 1 Then ... ElseIf DepthMWD - DepthStat(k - 1) > DepthIncr Then ...
                    if (k == 0)
                    {
                        WriteAt(k, mwd.Depth, mwd.Inc, mwd.Az);
                        k++;
                    }
                    else if (mwd.Depth - depthStat[k - 1] > depthIncrement)
                    {
                        WriteAt(k, mwd.Depth, mwd.Inc, mwd.Az);
                        k++;
                    }
                }
            }

            int nVal = k;
            if (depthStat.Count > nVal)
            {
                depthStat.RemoveRange(nVal, depthStat.Count - nVal);
                incStat.RemoveRange(nVal, incStat.Count - nVal);
                azStat.RemoveRange(nVal, azStat.Count - nVal);
            }
            if (nVal < 2) return new List<IfsTiedInc>();

            // Build smoothed-CI "survey" for 3D Min-Curvature interpolation
            var smoothedStations = new List<IfsMwdStation>(smoothedCi.Count);
            foreach (var s in smoothedCi)
            {
                if (s.IncSm.HasValue && s.AzSm.HasValue)
                {
                    smoothedStations.Add(new IfsMwdStation
                    {
                        Depth = s.Depth,
                        Inc = s.IncSm.Value,
                        Az = s.AzSm.Value
                    });
                }
            }
            if (smoothedStations.Count < 2) return new List<IfsTiedInc>();

            var segM = new double[nVal];
            var segC = new double[nVal];
            var azSegM = new double[nVal];
            var azSegC = new double[nVal];

            double prevDepth = 0.0;
            double prevIncOff = 0.0;
            double prevAzOff = 0.0;
            int segIdx = 0;

            for (int i = 0; i < nVal; i++)
            {
                double curDepth = depthStat[i];
                var (curIncSm, curAzSm) = IfsCalcShared.MinCurvatureInterpolate(curDepth, smoothedStations);
                if (!curIncSm.HasValue || !curAzSm.HasValue) continue;

                double curIncOff = curIncSm.Value - incStat[i];
                double curAzOff = curAzSm.Value - azStat[i];

                if (i > 0 && curDepth - prevDepth > IfsConstants.TieMinSegmentDepthGap)
                {
                    double dx = curDepth - prevDepth;
                    segM[segIdx] = (curIncOff - prevIncOff) / dx;
                    segC[segIdx] = curIncOff - segM[segIdx] * curDepth;
                    azSegM[segIdx] = (curAzOff - prevAzOff) / dx;
                    azSegC[segIdx] = curAzOff - azSegM[segIdx] * curDepth;
                    segIdx++;
                }

                prevDepth = curDepth;
                prevIncOff = curIncOff;
                prevAzOff = curAzOff;
            }

            int nSegs = segIdx;
            if (nSegs == 0) return new List<IfsTiedInc>();

            var tied = new List<IfsTiedInc>(smoothedCi.Count);
            for (int i = 0; i < smoothedCi.Count; i++)
            {
                if (!smoothedCi[i].IncSm.HasValue) continue;

                double depthSm = smoothedCi[i].Depth;
                int sIdx = IfsCalcShared.SegmentIndex(depthSm, depthStat, nVal, nSegs);
                double xEval = IfsCalcShared.EvalDepth(depthSm, depthStat, nVal);

                double incOff = segM[sIdx] * xEval + segC[sIdx];
                double incSmTie = smoothedCi[i].IncSm.Value - incOff;

                double? azSmTie = null;
                if (smoothedCi[i].AzSm.HasValue)
                {
                    double azOff = azSegM[sIdx] * xEval + azSegC[sIdx];
                    azSmTie = smoothedCi[i].AzSm.Value - azOff;
                }

                tied.Add(new IfsTiedInc { Depth = depthSm, IncSmTie = incSmTie, AzSmTie = azSmTie });
            }
            return tied;
        }
    }
}
