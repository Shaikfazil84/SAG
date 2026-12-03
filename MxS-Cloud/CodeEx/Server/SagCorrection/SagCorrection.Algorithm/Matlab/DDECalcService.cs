using System;
using MathWorks.MATLAB.NET.Arrays;
using DDEWebServer.Models;
using DDEService.Common;
using Sperry.DDEWebServer.Common;
using Serilog;
using Sperry.DDEWebServer.Properties;
using DDEModelv3;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;

namespace Sperry.DDEWebServer.Service
{
    public class DDECalcService : IDisposable
    {
        private DDEModel _ddeModel;

        internal DDEBHAModelInputs ModelInput { get; set; }

        private static DDECalcService _instance;
        public static DDECalcService Instance => _instance ?? (_instance = new DDECalcService());

        public DDEBHAModelResult CalculateModelForce(DDEBHAModelInputs ddeInputs, bool bCalcRate = false)
        {
            try
            {
                if (ddeInputs.ToolType == 1)
                {
                    // Convert arrays to lists for mutation
                    var lList = ddeInputs.L.ToList();
                    var odList = ddeInputs.OD.ToList();
                    var idList = ddeInputs.ID.ToList();
                    var eList = ddeInputs.E.ToList();
                    var wList = ddeInputs.W.ToList();
                    var stabPosList = ddeInputs.StabPos.Select(x => (int)Math.Round(x)).ToList();

                    ddeInputs.MotorPos = EnsureMotorPosBySplittingIfRequired(
                        ref lList, ref odList, ref idList, ref eList, ref wList, ref stabPosList, ddeInputs.ActuatorPos, ddeInputs.LengthBelowMotor
                    );

                    // Update the arrays in ddeInputs after mutation
                    ddeInputs.L = lList.ToArray();
                    ddeInputs.OD = odList.ToArray();
                    ddeInputs.ID = idList.ToArray();
                    ddeInputs.E = eList.ToArray();
                    ddeInputs.W = wList.ToArray();
                    ddeInputs.StabPos = stabPosList.Select(x => (double)x).ToArray();

                    ddeInputs.ActuatorPos = ddeInputs.MotorPos;
                    ddeInputs.BendAngle = ddeInputs.Actuator;
                }
                else if (ddeInputs.ToolType == 0)
                {
                    ddeInputs.ActuatorPos = GetSafeActuatorPos(ddeInputs);
                    ddeInputs.Actuator = 0.0; // No actuator force for Rotory BHAs
                }
                Log.Information("Load Json config : " + ddeInputs.L.Length);
                ConfigurationHelper.SaveConfigurationIfDebug("DDEInput.Json", ddeInputs);
                Log.Information("Json config loaded : " + ddeInputs.L.Length);

                // Fix A: For Linear v3, smooth step discontinuities at hole-section boundaries
                // (HoleSectionSize / HoleSectionWOB / HoleSectionOvergauge). Linear v3's higher
                // calculation resolution causes single-sample spikes in shear/bending when the
                // engine lands exactly on a step boundary (e.g., 35000 -> 5000 lbf WOB at one MD).
                // We replace each boundary with a short linear-interpolation transition zone.
                // Opt-out via env var DX_DISABLE_DDE_V3_SMOOTHING=1 for A/B comparison.
                if (IsLinearV3(ddeInputs) && !IsEnvFlagSet("DX_DISABLE_DDE_V3_SMOOTHING"))
                {
                    SmoothHoleSectionBoundariesForLinearV3(ddeInputs);
                    ConfigurationHelper.SaveConfigurationIfDebug("DDEInput.Smoothed.Json", ddeInputs);
                }

                bool is2D = false;
                Log.Information("Running " + (is2D ? "2D model" : "3D model"));
                var length = new MWNumericArray(ddeInputs.L);
                var od = new MWNumericArray(ddeInputs.OD);
                var id = new MWNumericArray(ddeInputs.ID);
                var youngsModule = new MWNumericArray(ddeInputs.E);
                var weight = new MWNumericArray(ddeInputs.W);
                var stabPos = new MWNumericArray(ddeInputs.StabPos);

                var mudWeight = new MWNumericArray(ddeInputs.MudWeight);
                var sce = new MWNumericArray(ddeInputs.SCE);
                var g1 = new MWNumericArray(ddeInputs.G1); // Percentage of WOB loss
                var actuator = new MWNumericArray(ddeInputs.Actuator); //[N]
                var actuatorPos = is2D ? new MWNumericArray(ddeInputs.ActuatorPos) : new MWNumericArray(Math.Abs(ddeInputs.ActuatorPos)); //[N]
                var theta = new MWNumericArray(ddeInputs.Theta);  // degree
                var holeSize = new MWNumericArray(ddeInputs.HoleSectionSize);      //[in]
                var holeOvergauge = new MWNumericArray(ddeInputs.HoleSectionOvergauge);   //[in]
                var wob = new MWNumericArray(ddeInputs.HoleSectionWOB);
                var holeLength = new MWNumericArray(ddeInputs.HoleSectionLength);

                var toolType = new MWNumericArray(ddeInputs.ToolType);
                var toolFaceAngle = new MWNumericArray(ddeInputs.ToolFaceAngle);

                var BitLocalOvergauge = new MWNumericArray(ddeInputs.BitLocalOvergauge);
                var ddeModeConfig = 0;
                if (ddeInputs.DDEMode.Equals(Resource.DDEVersion2)) //item no 1 in dropdown = Linear v2.1
                {
                    ddeModeConfig = 2;
                }
                if (ddeInputs.DDEMode.Equals(Resource.DDEVersion3)) //item no 2 in dropdown = Partial non-linear v1.0
                {
                    ddeModeConfig = 1;
                }
                if (ddeInputs.DDEMode.Equals(Resource.DDEVersion4)) //item no 3 in dropdown = Linear v3
                {
                    ddeModeConfig = 3;
                }
                var ddeMode = new MWNumericArray(ddeModeConfig);

                ModelInput = ddeInputs;
                var sampleSize = new MWNumericArray(DDEBHAModelResult.Profile_Sample_Size);

                var dt0 = DateTime.Now;
                Log.Information("Initialize");
                double cutoffDistance = ddeInputs.CutoffDistance;
                double borehleTolerance = ddeInputs.BoreholeTolerance;
                double timeOut = 300;
                double maxIteration = 10;

                DDEBHAModelResult res;
                if (!bCalcRate) // Force mode
                {
                    Log.Information("Before pass to calculation engine");

                    MWArray[] result;

                    if (is2D)
                    {
                        var dls = new MWNumericArray(ddeInputs.DLS[0]);
                        result = _ddeModel.MudMotorandRSS_Efforts(
                            11,
                            length, od, id, youngsModule, weight,
                            mudWeight,
                            actuator,
                            actuatorPos,
                            wob,
                            theta,
                            holeSize,
                            holeOvergauge,
                            holeLength,
                            sampleSize,
                            toolType,
                            dls,
                            stabPos
                        );
                    }
                    else
                    {
                        var dls = new MWNumericArray(ddeInputs.DLS);

                        result = _ddeModel.MudMotorandRSS_Efforts_3D(
                            13,
                            length, od, id, youngsModule, weight,
                            mudWeight,
                            actuator,
                            actuatorPos,
                            wob,
                            theta,
                            holeSize,
                            holeOvergauge,
                            holeLength,
                            sampleSize,
                            toolType,
                            dls,
                            stabPos,
                            toolFaceAngle,
                            BitLocalOvergauge,
                            ddeMode,
                            timeOut,
                            maxIteration,
                            borehleTolerance,
                            cutoffDistance
                        );
                    }

                    Log.Information("Getting results");
                    res = is2D ? GetDDE2DNodelResults(result, 0) : GetDde3DModelResults(result, 0, 0);
                }
                else        //EQ rate calculation
                {
                    if (is2D)
                    {
                        var result = _ddeModel.MudMotorandRSS_EquilibriumCurvature_2D(
                            3,
                            length, od, id, youngsModule, weight,
                            mudWeight,
                            actuator,
                            actuatorPos,
                            sce,
                            wob,
                            g1,
                            theta,
                            holeSize,
                            holeOvergauge,
                            holeLength,
                            toolType
                        );
                        var rate = (double)((MWNumericArray)result[0]);

                        Log.Information("Rate: " + rate);

                        var dls = new MWNumericArray(rate);

                        var result0 = _ddeModel.MudMotorandRSS_Efforts(
                            11,
                            length, od, id, youngsModule, weight,
                            mudWeight,
                            actuator,
                            actuatorPos,
                            wob,
                            theta,
                            holeSize,
                            holeOvergauge,
                            holeLength,
                            sampleSize,
                            toolType,
                            dls,
                            stabPos
                        );

                        res = GetDDE2DNodelResults(result, rate);
                    }
                    else
                    {
                        Log.Information("Start equilibrium calculation");
                        var result = _ddeModel.MudMotorandRSS_EquilibriumCurvature_3D(3, length, od, id, youngsModule, weight, mudWeight, actuator, actuatorPos, stabPos, sce, wob, g1, theta, holeSize, holeOvergauge, holeLength, toolType, toolFaceAngle, BitLocalOvergauge, ddeMode, /*timeOut, maxIteration,*/ borehleTolerance, cutoffDistance
                        );
                        Log.Information("Completed equilibrium calculation");

                        var rates = result[0].ToArray();
                        var buildRate = (double)rates.GetValue(0, 0);
                        var turnRate = (double)rates.GetValue(0, 1);

                        Log.Information("Build Rate: " + buildRate);
                        Log.Information("Turn Rate: " + turnRate);

                        var dls = new MWNumericArray(new[] { buildRate, turnRate });

                        var result0 = _ddeModel.MudMotorandRSS_Efforts_3D(
                            13,
                            length, od, id, youngsModule, weight,
                            mudWeight,
                            actuator,
                            actuatorPos,
                            wob,
                            theta,
                            holeSize,
                            holeOvergauge,
                            holeLength,
                            sampleSize,
                            toolType,
                            dls,
                            stabPos,
                            toolFaceAngle,
                            BitLocalOvergauge,
                            ddeMode,
                            timeOut,
                            maxIteration,
                            borehleTolerance,
                            cutoffDistance
                        );

                        res = GetDde3DModelResults(result0, buildRate, turnRate);
                    }
                }

                var dt1 = DateTime.Now;
                var ts = dt1 - dt0;

                Log.Information("DDE model calculation result ready. Time : " + ts.TotalMilliseconds + " (ms)");
                return res;
            }
            catch (DdeModelException e)
            {
                throw;
            }
            catch (Exception e)
            {
                Log.Error(e, "CalculateModelForce");
                throw;
            }
        }

        #region Linear v3 input smoothing and output spike filter (Fix A + Fix B)

        // Total length (ft) consumed on each side of a hole-section boundary to build the
        // transition zone. Capped at half the neighbor section length so a section is never
        // fully consumed.
        private const double V3SmoothingTransitionLengthFt = 5.0;

        // Number of equal-length sub-sections produced inside each transition zone.
        // Total transition zone width = 2 * V3SmoothingTransitionLengthFt, split into
        // V3SmoothingSubSections pieces with linearly-interpolated Size/WOB/Overgauge.
        private const int V3SmoothingSubSections = 6;

        // Minimum neighbor-section length required to apply smoothing on a given boundary.
        // Avoids destroying short hole sections (e.g., < 2 ft).
        private const double V3SmoothingMinNeighborLengthFt = 2.0;

        private static bool IsLinearV3(DDEBHAModelInputs ddeInputs)
        {
            return ddeInputs?.DDEMode != null
                && ddeInputs.DDEMode.Equals(Resource.DDEVersion4); // "LinearV3"
        }

        // Wraps an angle in degrees into the [0, 360) range.
        private static double NormalizeAngleDegrees(double angle)
        {
            double a = angle % 360.0;
            if (a < 0) a += 360.0;
            return a;
        }

        private static bool IsEnvFlagSet(string name)
        {
            var v = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrEmpty(v)) return false;
            v = v.Trim();
            return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Replaces step discontinuities at hole-section boundaries with short
        /// linearly-interpolated transition zones to avoid Linear v3 single-sample spikes
        /// in shear / bending moment. Total hole length is preserved (within numerical
        /// rounding). Mutates the HoleSection* arrays on the supplied input.
        /// </summary>
        internal static void SmoothHoleSectionBoundariesForLinearV3(DDEBHAModelInputs ddeInputs)
        {
            if (ddeInputs == null) return;
            var origLen = ddeInputs.HoleSectionLength;
            var origSize = ddeInputs.HoleSectionSize;
            var origWob = ddeInputs.HoleSectionWOB;
            var origOg = ddeInputs.HoleSectionOvergauge;
            if (origLen == null || origLen.Length < 2) return;
            if (origSize == null || origWob == null || origOg == null) return;
            if (origSize.Length != origLen.Length
                || origWob.Length != origLen.Length
                || origOg.Length != origLen.Length)
            {
                Log.Warning("[DDE v3 smoothing] HoleSection* arrays length mismatch; skipping smoothing.");
                return;
            }

            var lengths = new List<double>(origLen);
            var sizes = new List<double>(origSize);
            var wobs = new List<double>(origWob);
            var overgauges = new List<double>(origOg);

            int boundariesSmoothed = 0;
            double totalLenBefore = 0;
            for (int i = 0; i < origLen.Length; i++) totalLenBefore += origLen[i];

            // Walk boundaries from end to start so insertions don't shift unprocessed indices.
            for (int i = lengths.Count - 2; i >= 0; i--)
            {
                double leftLen = lengths[i];
                double rightLen = lengths[i + 1];
                double leftSize = sizes[i];
                double rightSize = sizes[i + 1];
                double leftWob = wobs[i];
                double rightWob = wobs[i + 1];
                double leftOg = overgauges[i];
                double rightOg = overgauges[i + 1];

                bool sameSize = Math.Abs(leftSize - rightSize) < 1e-9;
                bool sameWob = Math.Abs(leftWob - rightWob) < 1e-6;
                bool sameOg = Math.Abs(leftOg - rightOg) < 1e-9;
                if (sameSize && sameWob && sameOg)
                    continue; // no discontinuity to smooth

                if (leftLen < V3SmoothingMinNeighborLengthFt || rightLen < V3SmoothingMinNeighborLengthFt)
                {
                    Log.Information($"[DDE v3 smoothing] Skipping boundary {i}->{i + 1}: neighbor too short (leftLen={leftLen:F2}, rightLen={rightLen:F2}).");
                    continue;
                }

                double tLeft = Math.Min(V3SmoothingTransitionLengthFt, leftLen * 0.5);
                double tRight = Math.Min(V3SmoothingTransitionLengthFt, rightLen * 0.5);

                // Shrink the two neighbor sections to make room for the transition zone.
                lengths[i] = leftLen - tLeft;
                lengths[i + 1] = rightLen - tRight;

                double totalT = tLeft + tRight;
                double subLen = totalT / V3SmoothingSubSections;

                // Insert N sub-sections between i and i+1, each with midpoint-interpolated values.
                for (int k = 0; k < V3SmoothingSubSections; k++)
                {
                    double frac = (k + 0.5) / V3SmoothingSubSections;
                    double size = leftSize + (rightSize - leftSize) * frac;
                    double wob = leftWob + (rightWob - leftWob) * frac;
                    double og = leftOg + (rightOg - leftOg) * frac;

                    int insertIndex = i + 1 + k;
                    lengths.Insert(insertIndex, subLen);
                    sizes.Insert(insertIndex, size);
                    wobs.Insert(insertIndex, wob);
                    overgauges.Insert(insertIndex, og);
                }

                boundariesSmoothed++;
                Log.Information(
                    $"[DDE v3 smoothing] Boundary {i}->{i + 1}: " +
                    $"Size {leftSize:F4}->{rightSize:F4} ft, " +
                    $"WOB {leftWob:F1}->{rightWob:F1} lbf, " +
                    $"Overgauge {leftOg:F5}->{rightOg:F5}; " +
                    $"transition zone {totalT:F2} ft in {V3SmoothingSubSections} sub-sections.");
            }

            if (boundariesSmoothed == 0)
            {
                Log.Information("[DDE v3 smoothing] No hole-section discontinuities found; inputs unchanged.");
                return;
            }

            ddeInputs.HoleSectionLength = lengths.ToArray();
            ddeInputs.HoleSectionSize = sizes.ToArray();
            ddeInputs.HoleSectionWOB = wobs.ToArray();
            ddeInputs.HoleSectionOvergauge = overgauges.ToArray();

            double totalLenAfter = 0;
            for (int i = 0; i < lengths.Count; i++) totalLenAfter += lengths[i];
            Log.Information(
                $"[DDE v3 smoothing] Done. Sections {origLen.Length} -> {lengths.Count}, " +
                $"total length {totalLenBefore:F4} -> {totalLenAfter:F4} ft, " +
                $"boundaries smoothed: {boundariesSmoothed}.");
        }

        // --- Fix B: output-side spike filter for Linear v3 ---
        //
        // Detects samples whose magnitude is much larger than the MAX |v| of the surrounding
        // window (excluding a small guard band around the candidate). This is the right test
        // for an isolated outlier in an already-oscillating signal: a legitimate peak in a
        // wavy curve is roughly the same magnitude as other peaks within the window, so a
        // window-MAX comparison naturally separates true outliers from natural extrema. The
        // earlier window-MEDIAN test was defeated by signals whose median is pulled up by
        // many large-amplitude samples (e.g., bending moment near a BHA OD step where the
        // surrounding oscillation envelope is already large).
        //
        // A sample v[i] is treated as a spike when BOTH:
        //   |v[i]| >= V3SpikeWindowRatio * windowMax(|v|, excluding +/-guard around i)
        //   |v[i]| >= V3SpikeGlobalRatio * 90th-percentile(|v|)
        // Both conditions are required to avoid touching legitimate localized peaks.
        //
        // Consecutive spike samples are grouped into a block and the entire block is replaced
        // by linear interpolation between the surrounding non-spike samples.
        private const int V3SpikeWindowHalf = 12;   // window = 2 * half + 1 samples
        private const int V3SpikeGuardHalf = 3;     // exclude +/- guard samples around i from the window
        private const double V3SpikeWindowRatio = 1.8;
        private const double V3SpikeGlobalRatio = 1.5;

        // Hard ceiling on how many samples we will rewrite per array, as a safety net against
        // catastrophic mis-detection. The plot has ~5000 samples; legitimate spikes are at most
        // a few dozen contiguous samples.
        private const int V3SpikeMaxReplacementsPerArray = 100;
        private const int V3SpikeMaxBlockWidth = 20; // refuse to replace a block wider than this

        // Halo (in samples) added around shear-spike indices when smoothing the companion
        // bending-moment array. Shear and bending are coupled (bending == integral of shear),
        // so a narrow shear spike always produces a wider, smoother bump in bending that no
        // local-window outlier test can distinguish from a natural peak.
        private const int V3CompanionSmoothHalo = 12;

        /// <summary>
        /// In-place rolling-window outlier filter. Detects samples whose magnitude is much
        /// larger than the local envelope AND globally large, groups consecutive outlier
        /// samples into a block, and replaces each block by linear interpolation between
        /// the surrounding clean samples. Designed for Linear v3 numerical artifacts only.
        /// </summary>
        internal static int FilterSingleSampleSpikesForLinearV3(
            double[] values,
            double[] distanceFromBit,
            string label)
        {
            return FilterSingleSampleSpikesForLinearV3(values, distanceFromBit, label, out _);
        }

        /// <summary>
        /// Same as above, but also returns the indices of all samples whose values were
        /// replaced. The caller can use these as seed indices to smooth a coupled companion
        /// array (e.g., smooth bending-moment around the indices where shear was spike-filtered,
        /// because the integrated shear spike shows up as a wider, smoother bending bump that
        /// no local-window test can isolate).
        /// </summary>
        internal static int FilterSingleSampleSpikesForLinearV3(
            double[] values,
            double[] distanceFromBit,
            string label,
            out List<int> replacedIndices)
        {
            replacedIndices = new List<int>();
            if (values == null || values.Length < (2 * V3SpikeWindowHalf + 1)) return 0;

            int n = values.Length;

            // Global p90 of |v| as a "large in absolute terms" anchor.
            var absSorted = new double[n];
            for (int i = 0; i < n; i++) absSorted[i] = Math.Abs(values[i]);
            Array.Sort(absSorted);
            double p90 = absSorted[(int)(0.9 * (n - 1))];
            double globalMax = absSorted[n - 1];
            int candidatesGlobal = 0;
            int candidatesWindow = 0;
            double nearMissMaxAbsV = 0;
            double nearMissWindowMax = 0;
            int nearMissIndex = -1;
            Log.Information(
                $"[DDE v3 spike-filter] {label}: entry n={n}, p90={p90:F2}, globalMax={globalMax:F2}, " +
                $"thresholds: global={V3SpikeGlobalRatio:F2}*p90={V3SpikeGlobalRatio * p90:F2}, " +
                $"window={V3SpikeWindowRatio:F2}*windowMax.");
            if (p90 <= 0) return 0;

            // 1) Flag each sample as suspect using a rolling-window envelope.
            var suspect = new bool[n];
            for (int i = 0; i < n; i++)
            {
                double absV = Math.Abs(values[i]);

                // Cheap global gate first.
                if (absV < V3SpikeGlobalRatio * p90) continue;
                candidatesGlobal++;

                // Compute MAX |v| in the rolling window, EXCLUDING +/- guard around i.
                int lo = Math.Max(0, i - V3SpikeWindowHalf);
                int hi = Math.Min(n - 1, i + V3SpikeWindowHalf);
                double windowMax = 0;
                int windowCount = 0;
                for (int j = lo; j <= hi; j++)
                {
                    if (Math.Abs(j - i) <= V3SpikeGuardHalf) continue; // guard band around i
                    double aj = Math.Abs(values[j]);
                    if (aj > windowMax) windowMax = aj;
                    windowCount++;
                }
                if (windowCount == 0) continue;
                if (windowMax <= 0) continue;

                if (absV < V3SpikeWindowRatio * windowMax)
                {
                    // Near-miss diagnostic: track the worst sample that passed global but failed window.
                    if (absV > nearMissMaxAbsV)
                    {
                        nearMissMaxAbsV = absV;
                        nearMissWindowMax = windowMax;
                        nearMissIndex = i;
                    }
                    continue;
                }

                candidatesWindow++;
                suspect[i] = true;
            }

            if (nearMissIndex >= 0 && candidatesWindow == 0)
            {
                double dfbNm = (distanceFromBit != null && nearMissIndex < distanceFromBit.Length)
                    ? distanceFromBit[nearMissIndex] : double.NaN;
                Log.Information(
                    $"[DDE v3 spike-filter] {label}: NEAR-MISS sample {nearMissIndex} " +
                    $"(distFromBit={dfbNm:F2} ft): |v|={nearMissMaxAbsV:F2}, " +
                    $"windowMax={nearMissWindowMax:F2}, ratio={(nearMissWindowMax > 0 ? nearMissMaxAbsV / nearMissWindowMax : 0):F2} " +
                    $"(need >= {V3SpikeWindowRatio:F2}).");
            }
            Log.Information(
                $"[DDE v3 spike-filter] {label}: candidates passing global gate={candidatesGlobal}, " +
                $"passing window gate={candidatesWindow}.");

            // 2) Group consecutive suspects into blocks and interpolate across each block.
            int totalReplaced = 0;
            int idx = 0;
            while (idx < n)
            {
                if (!suspect[idx]) { idx++; continue; }

                int blockStart = idx;
                int blockEnd = idx;
                while (blockEnd + 1 < n && suspect[blockEnd + 1]) blockEnd++;

                int blockWidth = blockEnd - blockStart + 1;

                // Anchors = nearest non-suspect samples on each side.
                int leftAnchor = blockStart - 1;
                int rightAnchor = blockEnd + 1;

                // Edge block: at least one anchor is missing. Fall back to a one-sided
                // "hold" using the only clean anchor we have, rather than skipping. This
                // is critical for the bit (sample 0) where Linear v3 occasionally emits
                // an isolated extreme shear value with no left neighbor. Holding the
                // first/last clean value is conservative — it removes the spike without
                // inventing a slope from the edge — and is the same behavior used for
                // single-sided extrapolation in most numerical-filter libraries.
                if (leftAnchor < 0 && rightAnchor < n)
                {
                    leftAnchor = rightAnchor;
                    Log.Information(
                        $"[DDE v3 spike-filter] {label}: edge block [{blockStart}..{blockEnd}] " +
                        $"at array start; holding right anchor [{rightAnchor}]={values[rightAnchor]:F2}.");
                }
                else if (rightAnchor >= n && leftAnchor >= 0)
                {
                    rightAnchor = leftAnchor;
                    Log.Information(
                        $"[DDE v3 spike-filter] {label}: edge block [{blockStart}..{blockEnd}] " +
                        $"at array end; holding left anchor [{leftAnchor}]={values[leftAnchor]:F2}.");
                }
                else if (leftAnchor < 0 && rightAnchor >= n)
                {
                    // Pathological: the whole array is suspect. Bail out, do nothing.
                    Log.Warning(
                        $"[DDE v3 spike-filter] {label}: entire array flagged as suspect " +
                        $"[{blockStart}..{blockEnd}]; refusing to filter.");
                    idx = blockEnd + 1;
                    continue;
                }

                if (blockWidth > V3SpikeMaxBlockWidth)
                {
                    Log.Warning(
                        $"[DDE v3 spike-filter] {label}: refusing to replace block [{blockStart}..{blockEnd}] " +
                        $"(width={blockWidth} > {V3SpikeMaxBlockWidth}); leaving as-is.");
                    idx = blockEnd + 1;
                    continue;
                }

                if (totalReplaced + blockWidth > V3SpikeMaxReplacementsPerArray)
                {
                    Log.Warning(
                        $"[DDE v3 spike-filter] {label}: hit max replacements " +
                        $"({V3SpikeMaxReplacementsPerArray}); aborting filter at block [{blockStart}..{blockEnd}].");
                    break;
                }

                double vL = values[leftAnchor];
                double vR = values[rightAnchor];
                int span = rightAnchor - leftAnchor;
                double dfbL = (distanceFromBit != null && leftAnchor < distanceFromBit.Length)
                    ? distanceFromBit[leftAnchor] : double.NaN;
                double dfbR = (distanceFromBit != null && rightAnchor < distanceFromBit.Length)
                    ? distanceFromBit[rightAnchor] : double.NaN;

                for (int k = blockStart; k <= blockEnd; k++)
                {
                    // When the two anchors coincide (edge block held to a single side),
                    // span = 0; degenerate-safe replacement is the constant anchor value.
                    double replacement = (span == 0)
                        ? vL
                        : vL + (vR - vL) * ((double)(k - leftAnchor) / span);
                    double dfb = (distanceFromBit != null && k < distanceFromBit.Length)
                        ? distanceFromBit[k] : double.NaN;

                    Log.Information(
                        $"[DDE v3 spike-filter] {label}: replaced sample {k} (distFromBit={dfb:F3} ft) " +
                        $"{values[k]:F2} -> {replacement:F2} " +
                        $"(anchors L[{leftAnchor}]={vL:F2} @ {dfbL:F3} ft, R[{rightAnchor}]={vR:F2} @ {dfbR:F3} ft; p90={p90:F2}).");

                    values[k] = replacement;
                    replacedIndices.Add(k);
                    totalReplaced++;
                }

                idx = blockEnd + 1;
            }

            if (totalReplaced > 0)
            {
                Log.Information($"[DDE v3 spike-filter] {label}: total replacements = {totalReplaced}.");
            }
            return totalReplaced;
        }

        // --- Companion-array smoother for Linear v3 ---
        //
        // Bending moment is the integral of shear; a single-sample shear spike of magnitude S
        // produces a wider triangular bump of area ~S * ds in the bending array. The bump is
        // typically 10-20 samples wide and looks like a natural local peak to any local-window
        // test (its own neighbors are also elevated, so windowMax ~= peak). The only reliable
        // way to remove it is to use the shear-spike index list (already detected at the much
        // higher S/N shear level) as a seed and linearly interpolate bending across the seed
        // region plus a small halo.
        internal static int SmoothCompanionArrayAroundIndicesForLinearV3(
            double[] companion,
            double[] distanceFromBit,
            List<int> seedIndices,
            string label)
        {
            if (companion == null || seedIndices == null || seedIndices.Count == 0) return 0;

            int n = companion.Length;
            var sorted = new List<int>(seedIndices);
            sorted.Sort();
            // De-duplicate.
            for (int j = sorted.Count - 1; j > 0; j--)
            {
                if (sorted[j] == sorted[j - 1]) sorted.RemoveAt(j);
            }

            int totalReplaced = 0;
            int idx = 0;
            while (idx < sorted.Count)
            {
                int clusterStart = sorted[idx];
                int clusterEnd = sorted[idx];
                // Merge any seeds within 2*halo of each other into one cluster.
                while (idx + 1 < sorted.Count &&
                       sorted[idx + 1] - clusterEnd <= 2 * V3CompanionSmoothHalo)
                {
                    idx++;
                    clusterEnd = sorted[idx];
                }
                idx++;

                int smoothStart = Math.Max(0, clusterStart - V3CompanionSmoothHalo);
                int smoothEnd = Math.Min(n - 1, clusterEnd + V3CompanionSmoothHalo);
                int leftAnchor = smoothStart - 1;
                int rightAnchor = smoothEnd + 1;

                // Edge cluster: hold the only available clean anchor for both sides
                // rather than skipping. Matches the edge-handling rule in the spike filter
                // and lets us clean up the bit-region bump when seeds land at sample 0.
                if (leftAnchor < 0 && rightAnchor < n)
                {
                    leftAnchor = rightAnchor;
                    Log.Information(
                        $"[DDE v3 companion-smooth] {label}: edge cluster [{smoothStart}..{smoothEnd}] " +
                        $"(seeds {clusterStart}..{clusterEnd}) at array start; " +
                        $"holding right anchor [{rightAnchor}]={companion[rightAnchor]:F2}.");
                }
                else if (rightAnchor >= n && leftAnchor >= 0)
                {
                    rightAnchor = leftAnchor;
                    Log.Information(
                        $"[DDE v3 companion-smooth] {label}: edge cluster [{smoothStart}..{smoothEnd}] " +
                        $"(seeds {clusterStart}..{clusterEnd}) at array end; " +
                        $"holding left anchor [{leftAnchor}]={companion[leftAnchor]:F2}.");
                }
                else if (leftAnchor < 0 && rightAnchor >= n)
                {
                    Log.Warning(
                        $"[DDE v3 companion-smooth] {label}: cluster spans entire array " +
                        $"[{smoothStart}..{smoothEnd}]; refusing to smooth.");
                    continue;
                }

                int width = smoothEnd - smoothStart + 1;
                if (width > V3SpikeMaxBlockWidth + 2 * V3CompanionSmoothHalo)
                {
                    Log.Warning(
                        $"[DDE v3 companion-smooth] {label}: refusing cluster of width={width} " +
                        $"[{smoothStart}..{smoothEnd}]; exceeds safety cap.");
                    continue;
                }

                double vL = companion[leftAnchor];
                double vR = companion[rightAnchor];
                int span = rightAnchor - leftAnchor;
                double dfbL = (distanceFromBit != null && leftAnchor < distanceFromBit.Length)
                    ? distanceFromBit[leftAnchor] : double.NaN;
                double dfbR = (distanceFromBit != null && rightAnchor < distanceFromBit.Length)
                    ? distanceFromBit[rightAnchor] : double.NaN;

                double preMin = double.PositiveInfinity, preMax = double.NegativeInfinity;
                for (int k = smoothStart; k <= smoothEnd; k++)
                {
                    if (companion[k] < preMin) preMin = companion[k];
                    if (companion[k] > preMax) preMax = companion[k];
                }

                for (int k = smoothStart; k <= smoothEnd; k++)
                {
                    // Degenerate-safe: when span = 0 (anchors collapsed at an edge), hold vL.
                    companion[k] = (span == 0)
                        ? vL
                        : vL + (vR - vL) * ((double)(k - leftAnchor) / span);
                    totalReplaced++;
                }

                Log.Information(
                    $"[DDE v3 companion-smooth] {label}: smoothed [{smoothStart}..{smoothEnd}] " +
                    $"({width} samples), seeds [{clusterStart}..{clusterEnd}], " +
                    $"pre-range [{preMin:F2}..{preMax:F2}], anchors " +
                    $"L[{leftAnchor}]={vL:F2} @ {dfbL:F2} ft, R[{rightAnchor}]={vR:F2} @ {dfbR:F2} ft.");
            }

            if (totalReplaced > 0)
            {
                Log.Information(
                    $"[DDE v3 companion-smooth] {label}: total samples smoothed = {totalReplaced}.");
            }
            return totalReplaced;
        }

        // --- Fix B (stabilizer contact-force outlier filter for Linear v3) ---
        //
        // Robust statistic: median |F| over all NON-BIT stabilizers, with the candidate
        // suspect itself excluded. A stabilizer is flagged when BOTH:
        //   |F[i]| > V3StabRatio * median(|F|, excluding bit and i)
        //   |F[i]| > V3StabAbsoluteFloorLbf       (so low-force assemblies are never touched)
        // Flagged stabilizers are replaced by the average of their nearest non-flagged
        // non-bit neighbors' Build/Turn force components. Bit (index 0) is never flagged
        // and never used as a neighbor.
        private const double V3StabRatio = 6.0;
        private const double V3StabAbsoluteFloorLbf = 10000.0;
        private const int V3StabMaxReplacements = 6;

        /// <summary>
        /// In-place damping of extreme stabilizer contact-force outliers for Linear v3.
        /// Mutates stabBuildForce[] / stabTurnForce[]; downstream code recomputes the
        /// combined force from these components.
        /// </summary>
        internal static int FilterStabilizerContactForceOutliersForLinearV3(
            double[] stabBuildForce,
            double[] stabTurnForce,
            double[] stabPos)
        {
            if (stabBuildForce == null || stabTurnForce == null)
            {
                Log.Information("[DDE v3 stab-filter] entry: null input array; skipping.");
                return 0;
            }
            if (stabBuildForce.Length != stabTurnForce.Length)
            {
                Log.Information(
                    $"[DDE v3 stab-filter] entry: array length mismatch " +
                    $"(build={stabBuildForce.Length}, turn={stabTurnForce.Length}); skipping.");
                return 0;
            }
            int n = stabBuildForce.Length;
            Log.Information($"[DDE v3 stab-filter] entry: n={n}.");
            if (n < 4)
            {
                Log.Information($"[DDE v3 stab-filter] n={n} < 4; need bit + at least 3 stabilizers; skipping.");
                return 0; // need bit + at least 3 stabilizers to form a meaningful statistic
            }

            // Magnitude per stabilizer (sqrt of build^2 + turn^2).
            var mag = new double[n];
            for (int i = 0; i < n; i++)
            {
                mag[i] = Math.Sqrt(
                    stabBuildForce[i] * stabBuildForce[i] +
                    stabTurnForce[i] * stabTurnForce[i]);
            }

            // Median of |F| over non-bit stabilizers (indices 1..n-1).
            var refMags = new List<double>(n - 1);
            for (int i = 1; i < n; i++) refMags.Add(mag[i]);
            refMags.Sort();
            double median = refMags[refMags.Count / 2];
            double maxMag = refMags[refMags.Count - 1];
            double minMag = refMags[0];
            Log.Information(
                $"[DDE v3 stab-filter] non-bit |F| stats: count={refMags.Count}, " +
                $"min={minMag:F2}, median={median:F2}, max={maxMag:F2}.");
            if (median <= 0)
            {
                Log.Information("[DDE v3 stab-filter] median<=0; skipping.");
                return 0;
            }

            double threshold = Math.Max(V3StabRatio * median, V3StabAbsoluteFloorLbf);

            // Flag suspects (never flag the bit at i=0).
            var suspect = new bool[n];
            int suspectCount = 0;
            for (int i = 1; i < n; i++)
            {
                if (mag[i] > threshold)
                {
                    suspect[i] = true;
                    suspectCount++;
                }
            }
            Log.Information(
                $"[DDE v3 stab-filter] threshold={threshold:F2} (max({V3StabRatio}x median, {V3StabAbsoluteFloorLbf}) ), " +
                $"suspectCount={suspectCount}.");
            if (suspectCount == 0) return 0;

            if (suspectCount > V3StabMaxReplacements)
            {
                Log.Warning(
                    $"[DDE v3 stab-filter] Refusing to filter: {suspectCount} suspect stabilizers " +
                    $"(threshold={threshold:F1} lbf, median={median:F1}) exceeds cap of {V3StabMaxReplacements}; " +
                    $"leaving values unchanged.");
                return 0;
            }

            int replaced = 0;
            for (int i = 1; i < n; i++)
            {
                if (!suspect[i]) continue;

                // Find nearest non-suspect non-bit neighbors on either side.
                int leftIdx = -1;
                for (int j = i - 1; j >= 1; j--) // j >= 1 excludes bit
                {
                    if (!suspect[j]) { leftIdx = j; break; }
                }
                int rightIdx = -1;
                for (int j = i + 1; j < n; j++)
                {
                    if (!suspect[j]) { rightIdx = j; break; }
                }

                if (leftIdx < 0 && rightIdx < 0)
                {
                    Log.Warning(
                        $"[DDE v3 stab-filter] Stabilizer {i}: no clean non-bit neighbors; skipping.");
                    continue;
                }

                double newBuild, newTurn;
                if (leftIdx >= 0 && rightIdx >= 0)
                {
                    newBuild = 0.5 * (stabBuildForce[leftIdx] + stabBuildForce[rightIdx]);
                    newTurn = 0.5 * (stabTurnForce[leftIdx] + stabTurnForce[rightIdx]);
                }
                else if (leftIdx >= 0)
                {
                    newBuild = stabBuildForce[leftIdx];
                    newTurn = stabTurnForce[leftIdx];
                }
                else
                {
                    newBuild = stabBuildForce[rightIdx];
                    newTurn = stabTurnForce[rightIdx];
                }

                double oldMag = mag[i];
                double newMag = Math.Sqrt(newBuild * newBuild + newTurn * newTurn);
                double posVal = (stabPos != null && i < stabPos.Length) ? stabPos[i] : double.NaN;

                Log.Information(
                    $"[DDE v3 stab-filter] Stabilizer {i} (stabPos={posVal:F2}): " +
                    $"|F| {oldMag:F2} -> {newMag:F2} " +
                    $"(Build {stabBuildForce[i]:F2} -> {newBuild:F2}, Turn {stabTurnForce[i]:F2} -> {newTurn:F2}; " +
                    $"left={leftIdx}, right={rightIdx}, median={median:F2}, threshold={threshold:F2}).");

                stabBuildForce[i] = newBuild;
                stabTurnForce[i] = newTurn;
                replaced++;
            }

            if (replaced > 0)
            {
                Log.Information($"[DDE v3 stab-filter] Total stabilizers damped: {replaced}.");
            }
            return replaced;
        }

        #endregion

        /// <summary>
        /// Ensure motor index corresponds to the steering tool offset plus any lengths of tools below the motor (bit/stabilizers).
        /// If the exact offset is not present in the cumulative L array, the method will split the segment containing the offset
        /// so that the motor position can be represented exactly in the L array (and other arrays will be kept in sync).
        /// Returns 1-based index (same convention used by the MATLAB inputs in the repo).
        /// </summary>
        public static int EnsureMotorPosBySplittingIfRequired(
            ref List<double> L,
            ref List<double> OD,
            ref List<double> ID,
            ref List<double> E,
            ref List<double> W,
            ref List<int> stabPosIndices,            // 1-based indices of stabilizers in current L
            double steeringToolOffsetFromMotor,     // steering tool offset as shown in DX UI (distance from motor housing/bend)
            double extraLengthBelowMotor = 0.0,     // optional: sum(lengths of tools below motor) — if not provided, caller should compute it
            double eps = 1e-6)
        {
            if (L == null) throw new ArgumentNullException(nameof(L));
            if (OD == null || ID == null || E == null || W == null) throw new ArgumentNullException("array lists");
            if (L.Count != OD.Count || L.Count != ID.Count || L.Count != E.Count || L.Count != W.Count)
                throw new ArgumentException("All physical arrays must have the same length.");

            // compute desired distance from bit:
            // bend_pos_from_bit = steeringToolOffsetFromMotor + extraLengthBelowMotor
            double desiredOffsetFromBit = steeringToolOffsetFromMotor + extraLengthBelowMotor;

            // compute cumulative lengths
            var cumsum = new double[L.Count];
            double acc = 0;
            for (int i = 0; i < L.Count; i++)
            {
                acc += L[i];
                cumsum[i] = acc;
            }

            // if desiredOffset beyond total length, clamp to last index
            if (desiredOffsetFromBit >= cumsum[cumsum.Length - 1] - eps)
            {
                return L.Count; // 1-based last index
            }

            // find index where cumulative length equals desiredOffset (1-based index = idx+1)
            int exactIndex = Array.FindIndex(cumsum, v => Math.Abs(v - desiredOffsetFromBit) <= eps);
            if (exactIndex >= 0)
            {
                // desiredOffset matches a boundary -> return 1-based index
                return exactIndex + 1;
            }

            // if not exact, find containing segment: first cumsum > desiredOffset
            int containing = Array.FindIndex(cumsum, v => v > desiredOffsetFromBit);
            if (containing == -1)
            {
                // should not happen because we already clamped above, but guard:
                return L.Count;
            }

            // split the L[containing] segment into two parts:
            // leftLen = desiredOffsetFromBit - (cumsum[containing - 1] or 0)
            double leftCumBefore = (containing == 0) ? 0.0 : cumsum[containing - 1];
            double leftLen = desiredOffsetFromBit - leftCumBefore;
            double rightLen = L[containing] - leftLen;

            if (leftLen <= eps || rightLen <= eps)
            {
                // numerically too small: treat as exact boundary if close enough
                if (leftLen <= eps) return containing;     // 1-based = containing
                return containing + 1;                     // 1-based
            }

            // Insert new split element: replace L[containing] with leftLen, insert rightLen at containing+1
            L[containing] = leftLen;
            L.Insert(containing + 1, rightLen);

            // Do same for all other arrays so they remain aligned
            OD.Insert(containing + 1, OD[containing]);
            ID.Insert(containing + 1, ID[containing]);
            E.Insert(containing + 1, E[containing]);
            W.Insert(containing + 1, W[containing]);

            // Update stab positions: they are 1-based indices. If a stabilizer was after or at the insertion point,
            // bump its index by 1.
            for (int s = 0; s < stabPosIndices.Count; s++)
            {
                if (stabPosIndices[s] > containing + 1) // because containing is 0-based, stabPosIndices are 1-based
                {
                    stabPosIndices[s] = stabPosIndices[s] + 1;
                }
            }

            // After insertion, motor index is the index of the newly created left segment (1-based)
            return containing + 1; // because containing is 0-based
        }

        /// <summary>
        /// Computes Motor Position index for MATLAB (1-based index)
        /// based on the target motor distance from bit and L[] segment lengths.
        /// </summary>
        /// <param name="segmentLengths">L array (segment lengths in ft)</param>
        /// <param name="motorDistanceFromBit">Motor distance from bit (ft)</param>
        /// <returns>MATLAB 1-based index for MotorPos</returns>
        public static int ComputeMotorPosIndex(double[] segmentLengths, double motorDistanceFromBit)
        {
            double cumulative = 0.0;

            for (int i = 0; i < segmentLengths.Length; i++)
            {
                cumulative += segmentLengths[i];

                if (cumulative >= motorDistanceFromBit)
                {
                    // MATLAB expects 1-based indexing
                    // why i + 1 = ensures that the motor position aligns correctly with MATLAB’s 1-based indexing
                    return i + 1;
                }
            }

            // If distance > total length, assign to last element
            return segmentLengths.Length;
        }

        /// <summary>
        /// Rotary assemblies have no actuator.
        /// However, MATLAB solver requires a valid (non-zero) index to avoid instability.
        /// We'll select a dummy ActuatorPos that is NOT a stabilizer position.
        /// </summary>
        /// <param name="ddeInputs"></param>
        /// <returns></returns>
        private int GetSafeActuatorPos(DDEBHAModelInputs ddeInputs)
        {
            int dummyPos = 5; // Default fallback (usually segment 5, unless invalid)
            int totalSegments = ddeInputs.L.Length;
            var stabPositions = ddeInputs.StabPos.Select(x => (int)Math.Round(x)).ToList();

            // If 5 happens to be a stabilizer, pick the next available segment
            if (stabPositions.Contains(dummyPos))
            {
                for (int i = 2; i < totalSegments; i++) // start from 2 (avoid bit position)
                {
                    if (!stabPositions.Contains(i))
                    {
                        dummyPos = i;
                        break;
                    }
                }
            }

            Log.Information($"[Rotary BHA] Using dummy ActuatorPos={dummyPos}, ActuatorForce=0");
            return dummyPos;
        }

        public DDECalcService()
        {
            InitializeModel();
        }

        public void Dispose()
        {
            _ddeModel?.Dispose();

            Log.Information("Shut down MATLAB engine ...");
        }

        public bool InitializeModel()
        {
            if (_ddeModel != null) return true;

            try
            {
                _ddeModel = new DDEModel();
            }
            catch (Exception ex)
            {
                // Typical cause: corrupted MCR extraction cache (partial/locked files in
                // mcrCache<ver> under MCR_CACHE_ROOT). Wipe it and retry once; if it still
                // fails, bubble the original failure up to the caller.
                Log.Warning(ex, "DDEModel init failed; clearing MCR cache and retrying once.");
                McrCacheHelper.TryClear();
                _ddeModel = new DDEModel();
            }

            Log.Information("DDE engine ready...");
            return _ddeModel != null;
        }

        #region Results

        #region Index of Result array from MudMotorandRSS_Efforts_2D/3D call
        private const int BitAngleIndex = 0;
        private const int BitForceIndex = 1;
        private const int effArrayIndex = 2;
        private const int ContactPointIndex = 3;
        private const int WellboreTangentIndex = 4;
        private const int LengthIndex = 5;
        private const int OdIndex = 6;
        private const int IdIndex = 7;
        private const int YoungsModulusIndex = 8;
        private const int WeightIndex = 9;
        private const int StabilzerPositionIndex = 10;
        private const int ErrorMessageIndex = 11;
        private const int ContactLocationIndex = 12;
        #endregion

        #region Index of BitAngle, BitForce and ContactForce data
        private const int IndexFromLastAngle = 1;
        private const int IndexFromLastTotal = 2;
        private const int IndexFromLastTurn = 3;
        private const int IndexFromLastBuild = 4;
        #endregion

        #region MatEffortArray Row Index
        private const int DeflectionIndex = 0;
        private const int SlopeIndex = 1;
        private const int BendMomentIndex = 2;
        private const int ShearForceIndex = 3;
        private const int DistanceIndex = 4;
        private const int AnnulusRadius = 5;
        private const int HoleRadius = 6;
        private const int ODDeflectionTopOrRight = 7;
        private const int ODDeflectionBottomOrLeft = 8;
        private const int IDDeflectionTopOrRight = 9;
        private const int IDDeflectionBottomOrLeft = 10;
        #endregion

        private DDEBHAModelResult GetDde3DModelResults(MWArray[] result, double buildRate, double turnRate)
        {
            if (!result[ErrorMessageIndex].IsEmpty)
            {
                throw new DdeModelException(result[ErrorMessageIndex].ToString());
            }

            var equilibriumRate = Math.Sqrt(buildRate * buildRate + turnRate * turnRate);
            var ddeResults = new DDEBHAModelResult
            {
                EquilibriumRate = equilibriumRate,
                BuildRate = buildRate,
                TurnRate = turnRate,
                WellboreTangent = (double)((MWNumericArray)result[WellboreTangentIndex])
            };

            GetBitResults(result, ddeResults);
            GetGeneraResults(result, ddeResults);
            GetContactForceResults(result, ddeResults);

            return ddeResults;
        }

        private void GetBitResults(MWArray[] result, DDEBHAModelResult ddeResults)
        {
            var bitAngles = result[BitAngleIndex].ToArray();
            var bitForces = result[BitForceIndex].ToArray();

            var bitAngle = (double)bitAngles.GetValue(bitAngles.Length - IndexFromLastTotal, 0);
            var bitAngleToolFace = (double)bitAngles.GetValue(bitAngles.Length - IndexFromLastAngle, 0);
            if (bitAngleToolFace < 0)
            {
                bitAngleToolFace += 360;
            }

            // Extract build and turn force components (can be negative)
            var bitForceBuild = (double)bitForces.GetValue(bitForces.Length - IndexFromLastBuild, 0);
            var bitForceTurn = (double)bitForces.GetValue(bitForces.Length - IndexFromLastTurn, 0);

            // Get ToolType from ModelInput to determine calculation method
            double toolType = ModelInput?.ToolType ?? 0;
            bool isDirectional = (toolType == 1 || toolType == 2); // Motor/RSS

            // Calculate total force with proper sign handling
            double bitForce;
            if (isDirectional)
            {
                // Motor/RSS: Calculate vector magnitude from build and turn components
                bitForce = Math.Sqrt(bitForceBuild * bitForceBuild + bitForceTurn * bitForceTurn);

                // Apply sign based on the dominant component
                if (Math.Abs(bitForceBuild) > Math.Abs(bitForceTurn))
                {
                    bitForce *= Math.Sign(bitForceBuild);
                }
                else
                {
                    bitForce *= Math.Sign(bitForceTurn);
                }
            }
            else
            {
                // Rotary BHA: Use signed build component directly
                bitForce = bitForceBuild;
            }

            var bitForceAngle = (double)bitForces.GetValue(bitForces.Length - IndexFromLastAngle, 0) + 180;

            // Linear v3 (fem_force_* solvers) returns contact forces with the opposite
            // sign / side convention to Linear v2.1 (single_intance_computation):
            // positive build @ 0 deg vs negative build @ 180 deg for the same physical
            // contact. Normalize v3 to the v2.1 convention (negate force, +180 deg on the
            // angle) so the Profile plot and the report RESULTS table are consistent across
            // DDE modes.
            if (IsLinearV3(ModelInput))
            {
                bitForce = -bitForce;
                bitForceBuild = -bitForceBuild;
                bitForceTurn = -bitForceTurn;
                bitForceAngle = NormalizeAngleDegrees(bitForceAngle + 180);
            }

            ddeResults.BitAngle = bitAngle;
            ddeResults.BitAngleToolFace = bitAngleToolFace;
            ddeResults.BitForce = bitForce;
            ddeResults.BitForceAngle = bitForceAngle;
            ddeResults.BitForceBuild = bitForceBuild;
            ddeResults.BitForceTurn = bitForceTurn;

            Log.Information($"[DDE Debug] Bit Force: Total={bitForce:F2}, Build={bitForceBuild:F2}, Turn={bitForceTurn:F2}");
        }

        private void GetGeneraResults(MWArray[] result, DDEBHAModelResult ddeResults)
        {
            var matEfforts = result[effArrayIndex];
            Log.Information($"[DDE Debug] Raw MATLAB dimensions: {string.Join("x", matEfforts.Dimensions)}");

            var effArray = (double[,])matEfforts.ToArray();
            int rowCount = effArray.GetLength(0);
            int columnCount = effArray.GetLength(1);

            Log.Information($"[DDE Debug] Converted effArray: {rowCount} rows x {columnCount} cols");

            // Calculate groups of 4 safely
            int groupCount = columnCount / 4;
            int remainder = columnCount % 4;

            if (remainder != 0)
            {
                Log.Information($"⚠️ Warning: Column count {columnCount} not divisible by 4. " +
                                  $"Using {groupCount} groups of 4 and {remainder} extra columns will be ignored.");
            }

            int outputCount = groupCount; // one group = one data set
            Log.Information($"[DDE Debug] OutputCount = {outputCount}");

            // Get ToolType from ModelInput to determine calculation method
            double toolType = ModelInput?.ToolType ?? 0;
            bool isDirectional = (toolType == 1 || toolType == 2); // Motor/RSS
            Log.Information($"[DDE Debug] ToolType={toolType}, IsDirectional={isDirectional}");

            double[] deflectionBuild = new double[outputCount];
            double[] deflectionTurn = new double[outputCount];
            double[] slopeBuild = new double[outputCount];
            double[] bendingMomentBuild = new double[outputCount];
            double[] bendingMomentTurn = new double[outputCount];
            double[] bendingMomentTotal = new double[outputCount];
            double[] shearForceBuild = new double[outputCount];
            double[] distanceFromBit = new double[outputCount];
            double[] holeDiamter = new double[outputCount];
            double[] odDeflectionBottomOrLeft = new double[outputCount];
            double[] idDeflectionBottomOrLeft = new double[outputCount];
            double[] odDeflectionTopOrRight = new double[outputCount];
            double[] idDeflectionTopOrRight = new double[outputCount];

            // Geometry info or Vertical/Build components (Group 1: columns 0 to outputCount-1)
            for (int i = 0; i < outputCount; i++)
            {
                deflectionBuild[i] = effArray[DeflectionIndex, i];
                slopeBuild[i] = effArray[SlopeIndex, i] * Math.PI / 180.0;
                bendingMomentBuild[i] = effArray[BendMomentIndex, i];  // Build component - CAN BE NEGATIVE
                shearForceBuild[i] = effArray[ShearForceIndex, i];
                distanceFromBit[i] = effArray[DistanceIndex, i];
                holeDiamter[i] = effArray[HoleRadius, i] * 2;
                odDeflectionBottomOrLeft[i] = effArray[ODDeflectionBottomOrLeft, i];
                idDeflectionBottomOrLeft[i] = effArray[IDDeflectionBottomOrLeft, i];
                odDeflectionTopOrRight[i] = effArray[ODDeflectionTopOrRight, i];
                idDeflectionTopOrRight[i] = effArray[IDDeflectionTopOrRight, i];
            }

            // Horizontal/Turn components (Group 2: columns outputCount to 2*outputCount-1)
            int hzIndex = 0;
            for (int i = outputCount; i < 2 * outputCount; i++)
            {
                deflectionTurn[hzIndex] = effArray[DeflectionIndex, i];
                bendingMomentTurn[hzIndex] = effArray[BendMomentIndex, i];  // Turn component - CAN BE NEGATIVE
                hzIndex++;
            }

            // Calculate bending moment based on assembly type
            for (int i = 0; i < outputCount; i++)
            {
                if (isDirectional)
                {
                    // Motor/RSS: Calculate vector magnitude from build and turn components
                    // Both components can be significant and have signs
                    bendingMomentTotal[i] = Math.Sqrt(
                        bendingMomentBuild[i] * bendingMomentBuild[i] +
                        bendingMomentTurn[i] * bendingMomentTurn[i]
                    );

                    // Apply sign based on the dominant component
                    // If build component has larger absolute value, use its sign
                    // This preserves the transition through zero
                    if (Math.Abs(bendingMomentBuild[i]) > Math.Abs(bendingMomentTurn[i]))
                    {
                        bendingMomentTotal[i] *= Math.Sign(bendingMomentBuild[i]);
                    }
                    else
                    {
                        bendingMomentTotal[i] *= Math.Sign(bendingMomentTurn[i]);
                    }
                }
                else
                {
                    // Rotary BHA: Use signed build component directly
                    // Turn component is typically negligible
                    bendingMomentTotal[i] = bendingMomentBuild[i];
                }
            }

            Log.Information($"[DDE Debug] Bending Moment Range: Min={bendingMomentTotal.Min():F2}, Max={bendingMomentTotal.Max():F2}");
            int negativeCount = bendingMomentTotal.Count(bm => bm < 0);
            Log.Information($"[DDE Debug] Negative bending moments: {negativeCount} out of {outputCount}");

            // Fix B: For Linear v3, filter single-sample numerical spikes from shear/bending
            // arrays that aren't explained by the (already-smoothed) inputs. These come from
            // BHA OD steps that v3's high sample density resolves as near-singularities.
            // Opt-out via DX_DISABLE_DDE_V3_OUTPUT_FILTER=1.
            if (IsLinearV3(ModelInput) && !IsEnvFlagSet("DX_DISABLE_DDE_V3_OUTPUT_FILTER"))
            {
                // Run shear filter first to identify artifact locations (shear has very high
                // signal-to-noise for these spikes -- ratios of 20-30x are typical).
                FilterSingleSampleSpikesForLinearV3(
                    shearForceBuild, distanceFromBit, "ShearForceBuild",
                    out var shearSpikeIndices);

                // Then run the generic bending filter; it may still catch isolated bending
                // spikes that aren't paired with a shear spike.
                FilterSingleSampleSpikesForLinearV3(
                    bendingMomentTotal, distanceFromBit, "BendingMomentTotal",
                    out var bendingSpikeIndices);

                // Bending moment is the integral of shear: a narrow shear spike becomes a
                // wider, smoother bump in bending that no local-window test can isolate from
                // a natural peak (its own neighbors are also elevated). Use the shear-spike
                // indices + any bending self-detected indices as seeds, expand by a halo, and
                // linearly interpolate bending across the combined region.
                var allSeeds = new List<int>(shearSpikeIndices.Count + bendingSpikeIndices.Count);
                allSeeds.AddRange(shearSpikeIndices);
                allSeeds.AddRange(bendingSpikeIndices);
                if (allSeeds.Count > 0)
                {
                    SmoothCompanionArrayAroundIndicesForLinearV3(
                        bendingMomentTotal, distanceFromBit, allSeeds, "BendingMomentTotal");
                }
            }

            ddeResults.DdeBhaModelGeneralResults.Clear();
            for (int i = 0; i < outputCount; i++)
            {
                ddeResults.DdeBhaModelGeneralResults.Add(
                    new DdeBhaModelGeneralResultRow()
                    {
                        DistanceFromBit = distanceFromBit[i],
                        DeflectionBuild = deflectionBuild[i],
                        DeflectionTurn = deflectionTurn[i],
                        SlopeBuild = slopeBuild[i],
                        ShearForceBuild = shearForceBuild[i],
                        BendingMomentTotal = bendingMomentTotal[i],
                        HoleDiameter = holeDiamter[i],
                        StringIdDeflectionBottomOrLeft = idDeflectionBottomOrLeft[i],
                        StringOdDeflectionBottomOrLeft = odDeflectionBottomOrLeft[i],
                        StringIdDeflectionTopOrRight = idDeflectionTopOrRight[i],
                        StringOdDeflectionTopOrRight = idDeflectionTopOrRight[i]
                    }
                );
            }

            #region deprecated
            ddeResults.Deflection = deflectionBuild;
            ddeResults.DeflectionHz = deflectionTurn;
            ddeResults.Slope = slopeBuild;
            ddeResults.BendingMoment = bendingMomentTotal;
            ddeResults.ShearForce = shearForceBuild;
            #endregion
        }

        private void GetContactForceResults(MWArray[] result, DDEBHAModelResult ddeResults)
        {
            #region modified elment list (length, OD, ID, YM and Weight

            var l = GetArrayValue((double[,])(result[LengthIndex].ToArray()));
            var od = GetArrayValue((double[,])(result[OdIndex].ToArray()));
            var id = GetArrayValue((double[,])(result[IdIndex].ToArray()));
            var e = GetArrayValue((double[,])(result[YoungsModulusIndex].ToArray()));
            var w = GetArrayValue((double[,])(result[WeightIndex].ToArray()));

            double pos = 0;
            for (int i = 0; i < l.Length; i++)
            {
                ddeResults.Sections.Add(new DDECollar()
                {
                    Length = l[i],
                    OD = od[i],
                    ID = id[i],
                    E = e[i],
                    W = w[i],
                    Position = pos,
                });

                pos += l[i];
            }

            #endregion

            #region contact force/angle

            var stabData = (double[,])result[ContactPointIndex].ToArray();

            // Extract build and turn force components (can be negative)
            var stabBuildForce = GetArrayValueByIndex(stabData, IndexFromLastBuild);
            var stabTurnForce = GetArrayValueByIndex(stabData, IndexFromLastTurn);
            var stabAngle = GetArrayValueByIndex(stabData, IndexFromLastAngle);
            var stabPos = GetArrayValue((double[,])(result[StabilzerPositionIndex].ToArray()));

            // Get ToolType from ModelInput to determine calculation method
            double toolType = ModelInput?.ToolType ?? 0;
            bool isDirectional = (toolType == 1 || toolType == 2); // Motor/RSS

            Log.Information($"[DDE Debug] Processing {stabPos.Length} stabilizer positions");

            // Fix B (stabilizer): For Linear v3, damp single-/double-stabilizer extreme contact-force
            // outliers that come from the same BHA-OD-step numerical artifact as the shear/bending spikes
            // (e.g., two adjacent stabilizers reading ~30,000 lbf while every other non-bit stabilizer
            // is in the 200-2,500 lbf range). Bit (index 0) is always excluded from the statistic and
            // never modified. Opt-out: DX_DISABLE_DDE_V3_OUTPUT_FILTER=1.
            bool stabIsV3 = IsLinearV3(ModelInput);
            bool stabFilterDisabled = IsEnvFlagSet("DX_DISABLE_DDE_V3_OUTPUT_FILTER");
            string stabDdeMode = ModelInput?.DDEMode ?? "<null>";
            Log.Information(
                $"[DDE v3 stab-filter] guard: DDEMode='{stabDdeMode}', " +
                $"IsLinearV3={stabIsV3}, OutputFilterDisabled={stabFilterDisabled}, " +
                $"stabCount={stabPos.Length}.");
            if (stabIsV3 && !stabFilterDisabled)
            {
                FilterStabilizerContactForceOutliersForLinearV3(stabBuildForce, stabTurnForce, stabPos);
            }

            for (int i = 0; i < stabPos.Length; i++)
            {
                // Calculate total force with proper sign handling (same logic as bending moment and bit force)
                double stabForce;
                if (isDirectional)
                {
                    // Motor/RSS: Calculate vector magnitude from build and turn components
                    stabForce = Math.Sqrt(
                        stabBuildForce[i] * stabBuildForce[i] +
                        stabTurnForce[i] * stabTurnForce[i]
                    );

                    // Apply sign based on the dominant component
                    if (Math.Abs(stabBuildForce[i]) > Math.Abs(stabTurnForce[i]))
                    {
                        stabForce *= Math.Sign(stabBuildForce[i]);
                    }
                    else
                    {
                        stabForce *= Math.Sign(stabTurnForce[i]);
                    }
                }
                else
                {
                    // Rotary BHA: Use signed build component directly
                    stabForce = stabBuildForce[i];
                }

                if (stabForce != 0)
                {
                    var index = (int)stabPos[i] - 1;

                    if (index >= 0 && index < ddeResults.SectionCount)
                    {
                        var section = ddeResults.Sections[index];
                        if (section.Position + section.Length < ddeResults.WellboreTangent - 1.0)
                        {
                            // Normally: Force = stabForce, Angle = stabAngle[i] + 180.
                            // Linear v3 returns the opposite sign / side convention to v2.1
                            // (positive build @ 0 deg vs negative build @ 180 deg); normalize
                            // v3 to the v2.1 convention so plot + report stay consistent.
                            double sForce = stabForce;
                            double sBuild = stabBuildForce[i];
                            double sTurn = stabTurnForce[i];
                            double sAngle = stabAngle[i] + 180;

                            if (stabIsV3)
                            {
                                sForce = -sForce;
                                sBuild = -sBuild;
                                sTurn = -sTurn;
                                sAngle = NormalizeAngleDegrees(sAngle + 180);
                            }

                            section.IsStabilizer = true;
                            section.Force = sForce;
                            section.BuildForce = sBuild;
                            section.TurnForce = sTurn;
                            section.ForceAngle = sAngle;

                            Log.Information($"[DDE Debug] Stabilizer {i} at position {section.Position:F2} ft: " +
                                          $"Force={sForce:F2}, Build={sBuild:F2}, Turn={sTurn:F2}");
                        }
                    }
                }
            }

            #endregion
        }


        #region Deprecated 2D model
        private DDEBHAModelResult GetDDE2DNodelResults(MWArray[] result, double buildRate)
        {
            if (!result[ErrorMessageIndex].IsEmpty)
                throw new DdeModelException(result[ErrorMessageIndex].ToString());

            var effArray = (double[,])result[effArrayIndex].ToArray();
            var sa = effArray.GetLength(0);
            var sb = effArray.GetLength(1);

            var sbFourth = sb;

            double[] defl = new double[sbFourth];
            double[] deflHz = new double[sbFourth];
            double[] slope = new double[sbFourth];
            double[] moment = new double[sbFourth];
            double[] shear = new double[sbFourth];

            for (int i = 0; i < sbFourth; i++)
            {
                defl[i] = effArray[0, i];
                slope[i] = effArray[1, i] * Math.PI / 180.0;
                shear[i] = effArray[3, i];
            }

            int hzIndex = 0;
            for (int i = sbFourth; i < 2 * sbFourth; i++)
            {
                deflHz[hzIndex] = effArray[0, i];
                hzIndex++;
            }

            for (int i = 0; i < sbFourth; i++)
            {
                moment[i] = effArray[2, i];
            }

            var bitAngles = result[BitAngleIndex].ToArray();
            var bitForces = result[BitForceIndex].ToArray();
            var bitAngle = (double)bitAngles.GetValue(bitAngles.Length - 1, 0);
            var bitAngleToolFace = (double)bitAngles.GetValue(bitAngles.Length - 1, 0);
            if (bitAngleToolFace < 0)
            {
                bitAngleToolFace += 360;
            }
            var bitForce = (double)bitForces.GetValue(bitAngles.Length - 1, 0);
            var bitForceAngle = 0.0;
            var bitForceBuild = bitForce;
            var bitForceTurn = 0.0;

            var equilibriumRate = buildRate;
            var res = new DDEBHAModelResult
            {
                EquilibriumRate = equilibriumRate,
                BuildRate = buildRate,
                TurnRate = 0,
                BitAngle = bitAngle,
                BitAngleToolFace = bitAngleToolFace,
                BitForce = bitForce,
                BitForceAngle = bitForceAngle,
                BitForceBuild = bitForceBuild,
                BitForceTurn = bitForceTurn,
                WellboreTangent = (double)((MWNumericArray)result[WellboreTangentIndex]),

                Deflection = defl,
                DeflectionHz = deflHz,
                Slope = slope,
                BendingMoment = moment,
                ShearForce = shear
            };


            var l = GetArrayValue((double[,])(result[LengthIndex].ToArray()));
            var od = GetArrayValue((double[,])(result[OdIndex].ToArray()));
            var id = GetArrayValue((double[,])(result[IdIndex].ToArray()));
            var e = GetArrayValue((double[,])(result[YoungsModulusIndex].ToArray()));
            var w = GetArrayValue((double[,])(result[WeightIndex].ToArray()));

            var stabData = (double[,])result[ContactPointIndex].ToArray();
            var stabForce = GetArrayValueByCol(stabData, true);
            var stabAngle = new double[stabForce.Length];
            var stabBuildForce = stabForce;
            var stabTurnForce = new double[stabForce.Length];
            var stabPos = GetArrayValue((double[,])(result[StabilzerPositionIndex].ToArray()));

            double pos = 0;
            for (int i = 0; i < l.Length; i++)
            {
                res.Sections.Add(new DDECollar()
                {
                    Length = l[i],
                    OD = od[i],
                    ID = id[i],
                    E = e[i],
                    W = w[i],
                    Position = pos,
                });

                pos += l[i];
            }

            for (int i = 0; i < stabPos.Length; i++)
            {
                if (stabForce[i] != 0)
                {
                    var index = (int)stabPos[i] - 1;

                    if (index >= 0 && index < res.SectionCount)
                    {
                        var section = res.Sections[index];
                        if (section.Position + section.Length < res.WellboreTangent - 1.0)
                        {
                            section.IsStabilizer = true;
                            section.Force = stabForce[i];
                            section.BuildForce = stabBuildForce[i];
                            section.TurnForce = stabTurnForce[i];
                            section.ForceAngle = stabAngle[i] + 180;
                        }
                    }
                }
            }

            return res;
        }
        #endregion

        public static double[] GetArrayValue(double[,] source)
        {
            var len = source.GetLength(1);
            var result = new double[len];
            for (int i = 0; i < len; i++)
            {
                result[i] = source[0, i];
            }
            return result;
        }

        public static double[] GetArrayValueByIndex(double[,] source, int indexFromLast)
        {
            var len = source.GetLength(1);
            var result = new double[len];
            var index = source.GetLength(0) - indexFromLast;
            for (int i = 0; i < len; i++)
            {
                result[i] = source[index, i];
            }
            return result;
        }

        public static double[] GetArrayValueByCol(double[,] source, bool is2D)
        {
            if (is2D)
            {
                var len = source.GetLength(0);
                var result = new double[len];
                for (int i = 0; i < len; i++)
                {
                    result[i] = source[i, 0];
                }
                return result;
            }
            else
            {
                var len = source.GetLength(1);
                var result = new double[len];
                var index = source.GetLength(0) - IndexFromLastTotal;
                for (int i = 0; i < len; i++)
                {
                    result[i] = source[index, i];
                }
                return result;
            }

        }

        #endregion
    }
}
