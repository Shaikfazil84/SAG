using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.Services.Helpers;

namespace Sperry.MxS.Processor.Services
{
    /// <summary>
    /// Inclination-only IFS calculator. Accepts CI readings that carry Depth + Inc
    /// (no Azimuth) and produces inclination-only smoothed / tied / merged surveys.
    /// Mirrors the NoPwd_IFSIncCalcs workbook (FiltInc + TieToMWD2 variants).
    /// </summary>
    public class IfsIncOnlyProcessor : IIfsIncOnlyProcessor
    {
        public IfsCalculationResponse Process(IfsCalculationRequest request)
        {
            var calc = new IfsCalcOutput
            {
                FilteredCi = FilterInclination(request.CiData, request.IncDiffLimit)
            };

            calc.SmoothedCi = IfsCalcShared.SmoothInclination(
                calc.FilteredCi, request.DepthIncrement, request.MinNMeas, request.StartDepth);

            calc.InterpolatedMwd = IfsCalcShared.InterpolateMwdAtSmoothedDepths(calc.SmoothedCi, request.MwdData);

            if (request.MwdData.Count > 1)
            {
                calc.TiedInc = TieToMwd(calc.SmoothedCi, calc.InterpolatedMwd, request.MwdData);
            }

            var results = IfsCalcShared.BuildFinalResults(request, calc);

            return new IfsCalculationResponse
            {
                CalcOutput = calc,
                Results = results
            };
        }

        // =========================================================================
        // Step 1: FILTER CI — IncOnly Spike Filter (VBA FiltInc, NoPwd_IFSIncCalcs)
        // =========================================================================

        /// <summary>
        /// Walks rows in INPUT order (no sort). Accepts row N when |IncN - IncPrev| &lt; limit.
        /// On reject the previous baseline is unchanged. Az is carried through untouched
        /// even though IncOnly mode does not use it downstream.
        /// </summary>
        private static List<IfsFilteredCi> FilterInclination(List<IfsCiReading> ciData, double incLimit)
        {
            if (ciData.Count == 0) return new List<IfsFilteredCi>();

            var filtered = new List<IfsFilteredCi>
            {
                new() { Depth = ciData[0].Depth, Inc = ciData[0].Inc, Az = ciData[0].Az }
            };
            double prevInc = ciData[0].Inc;

            for (int i = 1; i < ciData.Count; i++)
            {
                if (Math.Abs(ciData[i].Inc - prevInc) < incLimit)
                {
                    filtered.Add(new IfsFilteredCi
                    {
                        Depth = ciData[i].Depth,
                        Inc = ciData[i].Inc,
                        Az = ciData[i].Az
                    });
                    prevInc = ciData[i].Inc;
                }
            }
            return filtered;
        }

        // =========================================================================
        // Step 4: TIE TO MWD — IncOnly (VBA TieToMWD2, NoPwd_IFSIncCalcs)
        // =========================================================================

        /// <summary>
        /// Builds a piecewise-linear inclination-offset model from MWD-station depths
        /// and applies it to every smoothed-CI row. IncOnly variant — faithful port of
        /// VBA TieToMWD2 in NoPwd_IFSIncCalcs:
        ///   • IntMin/IntMax come from the first/last numeric InterpolatedMwd row
        ///     (top-down / bottom-up scan), not blindly from index 0 / ^1.
        ///   • The shallow-MWD branch reproduces the VBA k = 1 quirk (no `+ 1`),
        ///     so leading shallow MWDs are overwritten by the first in-range MWD.
        ///   • No in-range MWD-station deduplication (VBA TieToMWD2 has no `> DepthIncr` guard).
        ///   • Smoothed-CI inclination is interpolated via 2D MinCurvatureInterpolateInc.
        /// </summary>
        private static List<IfsTiedInc> TieToMwd(
            List<IfsSmoothedCi> smoothedCi,
            List<IfsInterpolatedMwd> interpolatedMwd,
            List<IfsMwdStation> mwdData)
        {
            if (smoothedCi.Count == 0 || mwdData.Count < 2) return new List<IfsTiedInc>();

            double depthSmMin = smoothedCi[0].Depth;
            double depthSmMax = smoothedCi[^1].Depth;

            // IntMin/IntMax = depth + Inc at the FIRST / LAST row of the interpolated
            // MWD column (aligned 1:1 to the smoothed grid). When IncInterp is null
            // at the boundary row, the inc falls back to 0.0 — Phase 2's smoothed
            // interpolation returns null for that depth and the boundary knot is
            // silently skipped, matching observed Excel/VBA behaviour.
            double depthIntMin = smoothedCi[0].Depth;
            double incIntMin = interpolatedMwd.Count > 0 ? (interpolatedMwd[0].IncInterp ?? 0.0) : 0.0;

            double depthIntMax = smoothedCi[^1].Depth;
            double incIntMax = interpolatedMwd.Count > 0 ? (interpolatedMwd[^1].IncInterp ?? 0.0) : 0.0;

            // VBA k is 1-indexed "next write slot". Mirror with 0-indexed k where
            // the WriteAt helper grows the list to accommodate slot k.
            var depthStat = new List<double>();
            var incStat = new List<double>();
            int k = 0;

            void WriteAt(int slot, double d, double inc)
            {
                while (depthStat.Count <= slot) { depthStat.Add(0.0); incStat.Add(0.0); }
                depthStat[slot] = d;
                incStat[slot] = inc;
            }

            foreach (var mwd in mwdData)
            {
                if (mwd.Depth < depthSmMin)
                {
                    if (depthIntMin >= depthSmMin)
                    {
                        WriteAt(k, depthIntMin, incIntMin);
                        k = 0;  // VBA TieToMWD2 bug: `k = 1` (no +1), 0-indexed → 0
                    }
                }
                else if (mwd.Depth > depthSmMax)
                {
                    if (depthIntMax <= depthSmMax)
                    {
                        WriteAt(k, depthIntMax, incIntMax);
                        k++;
                    }
                }
                else
                {
                    // VBA: every in-range MWD is appended unconditionally (no dedup).
                    WriteAt(k, mwd.Depth, mwd.Inc);
                    k++;
                }
            }

            int nVal = k;
            if (depthStat.Count > nVal)
            {
                depthStat.RemoveRange(nVal, depthStat.Count - nVal);
                incStat.RemoveRange(nVal, incStat.Count - nVal);
            }
            if (nVal < 2) return new List<IfsTiedInc>();

            var segM = new double[nVal];
            var segC = new double[nVal];

            // prev* default to 0; when interpolation returns null at a station, prev*
            // are NOT advanced — next segment will build back to the implicit origin.
            double prevDepth = 0.0;
            double prevIncOff = 0.0;
            int segIdx = 0;

            for (int i = 0; i < nVal; i++)
            {
                double curDepth = depthStat[i];
                double? curIncSm = IfsCalcShared.MinCurvatureInterpolateInc(curDepth, smoothedCi);
                if (!curIncSm.HasValue) continue;

                double curIncOff = curIncSm.Value - incStat[i];

                if (i > 0 && curDepth - prevDepth > IfsConstants.TieMinSegmentDepthGap)
                {
                    double dx = curDepth - prevDepth;
                    segM[segIdx] = (curIncOff - prevIncOff) / dx;
                    segC[segIdx] = curIncOff - segM[segIdx] * curDepth;
                    segIdx++;
                }

                prevDepth = curDepth;
                prevIncOff = curIncOff;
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

                tied.Add(new IfsTiedInc
                {
                    Depth = depthSm,
                    IncSmTie = smoothedCi[i].IncSm.Value - incOff,
                    AzSmTie = null
                });
            }
            return tied;
        }
    }
}
