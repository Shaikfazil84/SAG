using System.Collections.Generic;
using System.Linq;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Processor.Services.Helpers
{
    /// <summary>
    /// Mode-agnostic IFS calculation helpers shared by <see cref="IfsIncOnlyProcessor"/>
    /// and <see cref="IfsIncAziProcessor"/>.
    ///
    /// Mirrors the IFSIncCalcs console app (validated bit-for-bit against the NoPwd_IFSIncCalcs
    /// and NoPwd_IFSIncAzCalcs Excel workbooks). Steps that branch on input mode
    /// (FilterInclination, TieToMwd) live in the per-mode processors; everything else
    /// (Smooth, MWD interpolation, final merge, position calculation) is shared here.
    /// </summary>
    public static class IfsCalcShared
    {
        // =========================================================================
        // Step 2: SMOOTH CI — Sliding-Window Median
        // =========================================================================

        public static List<IfsSmoothedCi> SmoothInclination(
            List<IfsFilteredCi> filteredCi, double depthIncrement, int minNMeas, double startDepth)
        {
            if (filteredCi.Count == 0) return new List<IfsSmoothedCi>();

            double depLast = filteredCi[^1].Depth;
            double depthSmStart = startDepth;

            int nSmMeas = (int)((depLast - depthSmStart) / depthIncrement) + 1;
            var smoothed = new List<IfsSmoothedCi>();

            double depthSm = depthSmStart;

            int sRow = 0;
            double lowerBound = depthSm - IfsConstants.SmoothWindowHalfWidthFraction * depthIncrement;
            while (sRow < filteredCi.Count && filteredCi[sRow].Depth <= lowerBound)
                sRow++;

            for (int i = 0; i < nSmMeas; i++)
            {
                double depthE = depthSm + IfsConstants.SmoothWindowHalfWidthFraction * depthIncrement;

                int eRow = sRow;
                while (eRow < filteredCi.Count && filteredCi[eRow].Depth < depthE)
                    eRow++;
                eRow--;

                var entry = new IfsSmoothedCi { Depth = depthSm };

                int count = eRow - sRow + 1;
                if (count > 0 && count >= minNMeas)
                {
                    var incValues = new List<double>(count);
                    for (int j = sRow; j <= eRow; j++)
                        incValues.Add(filteredCi[j].Inc);
                    entry.IncSm = ComputeMedian(incValues);
                    entry.NMeas = count;

                    var azValues = new List<double>(count);
                    for (int j = sRow; j <= eRow; j++)
                    {
                        if (filteredCi[j].Az.HasValue)
                            azValues.Add(filteredCi[j].Az.Value);
                    }
                    if (azValues.Count >= minNMeas)
                    {
                        entry.AzSm = ComputeMedian(azValues);
                        entry.NMeasAz = azValues.Count;
                    }
                }

                smoothed.Add(entry);
                depthSm += depthIncrement;
                sRow = eRow + 1;
            }

            return smoothed;
        }

        public static double ComputeMedian(List<double> values)
        {
            values.Sort();
            int n = values.Count;
            if (n % 2 == 1) return values[n / 2];
            return (values[n / 2 - 1] + values[n / 2]) / 2.0;
        }

        // =========================================================================
        // Step 3: INTERPOLATE MWD at Smoothed Depths — Minimum Curvature
        // =========================================================================

        public static List<IfsInterpolatedMwd> InterpolateMwdAtSmoothedDepths(
            List<IfsSmoothedCi> smoothedCi, List<IfsMwdStation> mwdData)
        {
            var result = new List<IfsInterpolatedMwd>(smoothedCi.Count);
            foreach (var sm in smoothedCi)
            {
                var entry = new IfsInterpolatedMwd { Depth = sm.Depth };
                if (sm.IncSm.HasValue)
                {
                    var (inc, az) = MinCurvatureInterpolate(sm.Depth, mwdData);
                    entry.IncInterp = inc;
                    entry.AzInterp = az;
                }
                result.Add(entry);
            }
            return result;
        }

        /// <summary>
        /// Full 3D Min-Curvature interpolation of (Inc, Az) at a depth between two MWD stations.
        /// Returns (null, null) outside the MWD depth range.
        /// </summary>
        public static (double? Inc, double? Az) MinCurvatureInterpolate(double targetDepth, List<IfsMwdStation> mwdData)
        {
            if (mwdData.Count == 0) return (null, null);
            if (targetDepth < mwdData[0].Depth || targetDepth > mwdData[^1].Depth) return (null, null);
            if (Math.Abs(targetDepth - mwdData[^1].Depth) < IfsConstants.DepthEqualityTolerance) return (mwdData[^1].Inc, mwdData[^1].Az);

            int idx = FindBracketingStation(targetDepth, mwdData);
            var s = mwdData[idx];
            var f = mwdData[idx + 1];

            double[] dcS = CalcDirectionCosines(s.Inc, s.Az);
            double[] dcF = CalcDirectionCosines(f.Inc, f.Az);

            double dot = dcS[0] * dcF[0] + dcS[1] * dcF[1] + dcS[2] * dcF[2];
            dot = Math.Clamp(dot, -1.0, 1.0);
            double alpha = Math.Acos(dot);

            double k1, k2;
            if (Math.Abs(alpha) < IfsConstants.SlerpSmallAngleThreshold)
            {
                k1 = IfsConstants.SlerpLinearK1;
                k2 = IfsConstants.SlerpLinearK2;
            }
            else
            {
                double sinA = Math.Sin(alpha);
                double alphaI = (targetDepth - s.Depth) * alpha / (f.Depth - s.Depth);
                k1 = Math.Sin(alpha - alphaI) / sinA;
                k2 = Math.Sin(alphaI) / sinA;
            }

            double[] dcI = new double[3];
            for (int ii = 0; ii < 3; ii++) dcI[ii] = k1 * dcS[ii] + k2 * dcF[ii];

            double incMC = Atan2Safe(dcI[2], Math.Sqrt(dcI[0] * dcI[0] + dcI[1] * dcI[1])) * IfsConstants.RadToDeg;
            double azMC = Atan2Safe(dcI[0], dcI[1]) * IfsConstants.RadToDeg;
            azMC = AdjustAzimuthRange(azMC);
            return (incMC, azMC);
        }

        /// <summary>
        /// 2D inc-only Min-Curvature interpolation against the smoothed CI table.
        /// Used by TieToMwd (IncOnly) — matches VBA MinCInterpInc.
        /// </summary>
        public static double? MinCurvatureInterpolateInc(double targetDepth, List<IfsSmoothedCi> smoothedCi)
        {
            var validDepths = new List<double>();
            var validIncs = new List<double>();
            foreach (var s in smoothedCi)
            {
                if (s.IncSm.HasValue)
                {
                    validDepths.Add(s.Depth);
                    validIncs.Add(s.IncSm.Value);
                }
            }

            if (validDepths.Count < 2) return null;
            if (targetDepth < validDepths[0] || targetDepth > validDepths[^1]) return null;
            if (Math.Abs(targetDepth - validDepths[^1]) < IfsConstants.DepthEqualityTolerance) return validIncs[^1];

            int idx = 0;
            for (int i = 0; i < validDepths.Count - 1; i++)
            {
                if (validDepths[i] <= targetDepth && targetDepth < validDepths[i + 1])
                {
                    idx = i;
                    break;
                }
            }

            double mdS = validDepths[idx], incS = validIncs[idx];
            double mdF = validDepths[idx + 1], incF = validIncs[idx + 1];

            double alpha = (incF - incS) * IfsConstants.DegToRad;
            double k1, k2;
            if (Math.Abs(alpha) < IfsConstants.SlerpSmallAngleThreshold)
            {
                k1 = IfsConstants.SlerpLinearK1;
                k2 = IfsConstants.SlerpLinearK2;
            }
            else
            {
                double sinA = Math.Sin(alpha);
                double alphaI = (targetDepth - mdS) * alpha / (mdF - mdS);
                k1 = Math.Sin(alpha - alphaI) / sinA;
                k2 = Math.Sin(alphaI) / sinA;
            }

            double dcI1 = k1 * Math.Sin(incS * IfsConstants.DegToRad) + k2 * Math.Sin(incF * IfsConstants.DegToRad);
            double dcI3 = k1 * Math.Cos(incS * IfsConstants.DegToRad) + k2 * Math.Cos(incF * IfsConstants.DegToRad);
            return Atan2Safe(dcI3, Math.Sqrt(dcI1 * dcI1)) * IfsConstants.RadToDeg;
        }

        // =========================================================================
        // Step 5: BUILD FINAL RESULTS — Merge + Position Calculation
        // =========================================================================

        public static IfsResultsOutput BuildFinalResults(IfsCalculationRequest request, IfsCalcOutput calc)
        {
            var results = new IfsResultsOutput { TieMWD = request.TieMWD };

            var smoothed = calc.SmoothedCi;
            var interp = calc.InterpolatedMwd;
            var tied = calc.TiedInc;

            var tiedIncLookup = new Dictionary<double, double>();
            var tiedAzLookup = new Dictionary<double, double>();
            foreach (var t in tied)
            {
                tiedIncLookup[t.Depth] = t.IncSmTie;
                if (t.AzSmTie.HasValue) tiedAzLookup[t.Depth] = t.AzSmTie.Value;
            }

            int i = 0, j = 0;
            var mwd = request.MwdData;

            while (i < mwd.Count || j < smoothed.Count)
            {
                bool useMwd;
                if (i >= mwd.Count) useMwd = false;
                else if (j >= smoothed.Count) useMwd = true;
                else useMwd = mwd[i].Depth <= smoothed[j].Depth;

                if (useMwd)
                {
                    results.FinalSurvey.Add(new IfsFinalSurveyRow
                    {
                        Depth = mwd[i].Depth,
                        IncFinal = mwd[i].Inc,
                        AzFinal = mwd[i].Az,
                        IsMwdStation = true
                    });
                    results.MwdReferenceSurvey.Add(new IfsMwdReferenceRow
                    {
                        Depth = mwd[i].Depth,
                        Inc = mwd[i].Inc,
                        Az = mwd[i].Az
                    });
                    i++;
                }
                else
                {
                    double? incVal = null;
                    if (request.TieMWD && tiedIncLookup.TryGetValue(smoothed[j].Depth, out double tiedIncVal))
                        incVal = tiedIncVal;
                    else if (smoothed[j].IncSm.HasValue)
                        incVal = smoothed[j].IncSm.GetValueOrDefault();

                    if (incVal.HasValue)
                    {
                        double? azVal;
                        if (request.TieMWD && tiedAzLookup.TryGetValue(smoothed[j].Depth, out double tiedAzVal))
                            azVal = tiedAzVal;
                        else if (smoothed[j].AzSm.HasValue)
                            azVal = smoothed[j].AzSm;
                        else
                            azVal = (j < interp.Count) ? interp[j].AzInterp : null;

                        double? incInterp = (j < interp.Count) ? interp[j].IncInterp : null;
                        double? azInterp = (j < interp.Count) ? interp[j].AzInterp : null;

                        results.FinalSurvey.Add(new IfsFinalSurveyRow
                        {
                            Depth = smoothed[j].Depth,
                            IncFinal = incVal.GetValueOrDefault(),
                            AzFinal = azVal,
                            IsMwdStation = false
                        });

                        if (incInterp.HasValue && azInterp.HasValue)
                        {
                            results.MwdReferenceSurvey.Add(new IfsMwdReferenceRow
                            {
                                Depth = smoothed[j].Depth,
                                Inc = incInterp.Value,
                                Az = azInterp.Value
                            });
                        }
                    }
                    j++;
                }
            }

            results.FinalSurvey.Sort((a, b) => a.Depth.CompareTo(b.Depth));
            results.MwdReferenceSurvey.Sort((a, b) => a.Depth.CompareTo(b.Depth));

            ComputePositions(results.FinalSurvey, request.MwdData);
            ComputeMwdReferencePositions(results.MwdReferenceSurvey, request.MwdData);

            return results;
        }

        private static void ComputePositions(List<IfsFinalSurveyRow> survey, List<IfsMwdStation> mwdData)
        {
            if (survey.Count == 0 || mwdData.Count == 0) return;

            // Spec: N/E/TVD originates at the FIRST DEFINITIVE static survey of the run.
            // Fall back to the shallowest MWD station when no Definitive flag is set (Excel-
            // upload paths don't carry SurveyType — that fallback matches macro behaviour).
            double initDepth = (mwdData.FirstOrDefault(m => m.IsDefinitive) ?? mwdData[0]).Depth;
            double finalDepth = mwdData[^1].Depth;

            bool started = false;
            double north = 0, east = 0, vert = 0;
            double prevDepth = 0, prevInc = 0, prevAz = 0;

            for (int k = 0; k < survey.Count; k++)
            {
                var row = survey[k];
                if (!row.AzFinal.HasValue) continue;

                if (Math.Abs(row.Depth - initDepth) < IfsConstants.DepthEqualityTolerance)
                {
                    started = true;
                    north = 0; east = 0; vert = 0;
                    row.North = 0; row.East = 0; row.TVD = 0;
                    prevDepth = row.Depth;
                    prevInc = row.IncFinal;
                    prevAz = row.AzFinal.Value;
                }
                else if (started && row.Depth <= finalDepth)
                {
                    var (dN, dE, dV, dl) = ComputeMinCurvaturePosition(
                        prevDepth, prevInc, prevAz,
                        row.Depth, row.IncFinal, row.AzFinal.Value);
                    north += dN; east += dE; vert += dV;
                    row.North = north; row.East = east; row.TVD = vert;
                    row.DL = dl;
                    prevDepth = row.Depth;
                    prevInc = row.IncFinal;
                    prevAz = row.AzFinal.Value;
                }
            }
        }

        private static void ComputeMwdReferencePositions(List<IfsMwdReferenceRow> survey, List<IfsMwdStation> mwdData)
        {
            if (survey.Count == 0 || mwdData.Count == 0) return;

            // Same anchor rule as ComputePositions: first Definitive station, falling back to
            // the shallowest MWD station when no Definitive flag is set.
            double initDepth = (mwdData.FirstOrDefault(m => m.IsDefinitive) ?? mwdData[0]).Depth;
            double finalDepth = mwdData[^1].Depth;

            bool started = false;
            double north = 0, east = 0, vert = 0;
            double prevDepth = 0, prevInc = 0, prevAz = 0;

            for (int k = 0; k < survey.Count; k++)
            {
                var row = survey[k];

                if (Math.Abs(row.Depth - initDepth) < IfsConstants.DepthEqualityTolerance)
                {
                    started = true;
                    north = 0; east = 0; vert = 0;
                    row.North = 0; row.East = 0; row.TVD = 0;
                    prevDepth = row.Depth;
                    prevInc = row.Inc;
                    prevAz = row.Az;
                }
                else if (started && row.Depth <= finalDepth)
                {
                    var (dN, dE, dV, dl) = ComputeMinCurvaturePosition(
                        prevDepth, prevInc, prevAz,
                        row.Depth, row.Inc, row.Az);
                    north += dN; east += dE; vert += dV;
                    row.North = north; row.East = east; row.TVD = vert;
                    row.DL = dl;
                    prevDepth = row.Depth;
                    prevInc = row.Inc;
                    prevAz = row.Az;
                }
            }
        }

        // =========================================================================
        // Min-Curvature position increment (delSPos from VBA)
        // =========================================================================

        public static (double dN, double dE, double dV, double dlDeg) ComputeMinCurvaturePosition(
            double s1, double inc1, double az1,
            double s2, double inc2, double az2)
        {
            double dInc = (inc2 - inc1) * IfsConstants.DegToRad;
            double dAz = (az2 - az1) * IfsConstants.DegToRad;

            double cosDL = Math.Cos(dInc)
                - Math.Sin(inc2 * IfsConstants.DegToRad) * Math.Sin(inc1 * IfsConstants.DegToRad) * (1.0 - Math.Cos(dAz));
            cosDL = Math.Clamp(cosDL, -1.0, 1.0);
            double dl = Math.Acos(cosDL);

            double f = dl > IfsConstants.SlerpSmallAngleThreshold ? Math.Tan(0.5 * dl) / dl : IfsConstants.SlerpLinearK1;
            double ds = s2 - s1;

            double sinInc1 = Math.Sin(inc1 * IfsConstants.DegToRad);
            double sinInc2 = Math.Sin(inc2 * IfsConstants.DegToRad);
            double cosInc1 = Math.Cos(inc1 * IfsConstants.DegToRad);
            double cosInc2 = Math.Cos(inc2 * IfsConstants.DegToRad);
            double cosAz1 = Math.Cos(az1 * IfsConstants.DegToRad);
            double cosAz2 = Math.Cos(az2 * IfsConstants.DegToRad);
            double sinAz1 = Math.Sin(az1 * IfsConstants.DegToRad);
            double sinAz2 = Math.Sin(az2 * IfsConstants.DegToRad);

            double dN = ds * f * (sinInc2 * cosAz2 + sinInc1 * cosAz1);
            double dE = ds * f * (sinInc2 * sinAz2 + sinInc1 * sinAz1);
            double dV = ds * f * (cosInc2 + cosInc1);
            // VBA delSPos: dPos(4) = DL / (S2 - S1) * 180 / Pi, with guard
            //   If Abs(S2 - S1) < 0.01 Then dPos(4) = 0
            // Result is dogleg rate (deg per depth-unit), NOT raw segment angle.
            double dlDeg = Math.Abs(ds) < IfsConstants.DlSegmentLengthEpsilon
                ? 0.0
                : (dl / ds) * IfsConstants.RadToDeg;
            return (dN, dE, dV, dlDeg);
        }

        // =========================================================================
        // Piecewise-linear segment helpers (shared by both TieToMwd variants)
        // =========================================================================

        /// <summary>
        /// Selects the segment index whose station-depth range contains <paramref name="depthSm"/>.
        /// Clamps to the first/last segment when <paramref name="depthSm"/> is out of range.
        /// </summary>
        public static int SegmentIndex(double depthSm, List<double> depthStat, int nVal, int nSegs)
        {
            if (depthSm > depthStat[nVal - 1]) return nSegs - 1;
            if (depthSm < depthStat[0]) return 0;

            int sIdx = nSegs - 1;
            for (int j = 1; j < nVal; j++)
            {
                if (depthSm <= depthStat[j]) { sIdx = j - 1; break; }
            }
            if (sIdx >= nSegs) sIdx = nSegs - 1;
            return sIdx;
        }

        /// <summary>
        /// VBA evaluates the boundary-segment offset at the clamping station depth, not at the
        /// out-of-range query depth — replicate that here.
        /// </summary>
        public static double EvalDepth(double depthSm, List<double> depthStat, int nVal)
        {
            if (depthSm > depthStat[nVal - 1]) return depthStat[nVal - 1];
            if (depthSm < depthStat[0]) return depthStat[0];
            return depthSm;
        }

        // =========================================================================
        // Trig helpers
        // =========================================================================

        public static double[] CalcDirectionCosines(double incDeg, double azDeg)
        {
            double incRad = incDeg * IfsConstants.DegToRad;
            double azRad = azDeg * IfsConstants.DegToRad;
            return new[]
            {
                Math.Sin(incRad) * Math.Cos(azRad),
                Math.Sin(incRad) * Math.Sin(azRad),
                Math.Cos(incRad)
            };
        }

        /// <summary>
        /// VBA atanc(den, num) — returns atan2(num, den) with explicit zero-denominator handling.
        /// Note: arg order matches the VBA helper, not <see cref="Math.Atan2"/>.
        /// </summary>
        public static double Atan2Safe(double den, double num)
        {
            if (den == 0.0)
            {
                if (num > 0) return 0.5 * Math.PI;
                if (num < 0) return -0.5 * Math.PI;
                return 0.0;
            }
            return Math.Atan2(num, den);
        }

        public static double AdjustAzimuthRange(double angle)
        {
            if (angle < 0.0) return angle + IfsConstants.FullCircleDegrees;
            if (angle >= IfsConstants.FullCircleDegrees) return angle - IfsConstants.FullCircleDegrees;
            return angle;
        }

        public static int FindBracketingStation(double targetDepth, List<IfsMwdStation> stations)
        {
            for (int i = 0; i < stations.Count - 1; i++)
            {
                if (stations[i].Depth <= targetDepth && targetDepth < stations[i + 1].Depth)
                    return i;
            }
            return stations.Count - 2;
        }
    }
}
