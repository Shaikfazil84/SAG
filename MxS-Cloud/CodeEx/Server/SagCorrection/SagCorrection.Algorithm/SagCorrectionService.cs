using System;
using System.Collections.Generic;
using GenericBHAModel;
using SagCorrection.Algorithm.Calc;
using SagCorrection.Algorithm.Models;

namespace SagCorrection.Algorithm
{
    /// <summary>
    /// Entry point for the sag-correction calculation. Converts a portable
    /// <see cref="SagCorrectionRequest"/> into the physics model, runs the ported algorithm and
    /// returns a <see cref="SagCorrectionResult"/>. No UI, database, HTTP or threading.
    /// </summary>
    public sealed class SagCorrectionService
    {
        /// <summary>
        /// Runs the sag correction. Mechanical tools (Motor/Rotary/Geo-Pilot/V-Pilot/EZ-Pilot) are
        /// self-contained. Regulus/iCruise auto-uses the in-process MATLAB force solver (no server).
        /// </summary>
        public SagCorrectionResult Correct(SagCorrectionRequest request)
        {
            GenericBHAModel.DDE.IDdeForceSolver solver =
                (request != null && request.ToolType == SagToolType.REGULUS)
                    ? new Matlab.MatlabDdeForceSolver()
                    : null;
            return Correct(request, solver);
        }

        /// <summary>
        /// Runs the sag correction with an explicit in-process RSS force solver. Pass null for
        /// mechanical tools; Regulus/iCruise requires a solver (see the no-arg overload).
        /// </summary>
        public SagCorrectionResult Correct(SagCorrectionRequest request, GenericBHAModel.DDE.IDdeForceSolver solver)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Stations == null || request.Stations.Count == 0)
                return new SagCorrectionResult { Success = false, Message = "No survey stations supplied." };

            ComplexModel model = SagModelBuilder.Build(request, out EngineArg arg);
            model.ForceSolver = solver;
            return Run(model, arg, request.Stations);
        }

        private static SagCorrectionResult Run(ComplexModel model, EngineArg arg, List<SagSurveyStation> stations)
        {
            List<SurveyPoint> points = BuildPoints(stations);

            try
            {
                new SagCorrectionCalculator(model, arg, points).Run(stations);
            }
            catch (Exception ex)
            {
                return new SagCorrectionResult { Success = false, Message = ex.Message };
            }

            return MapResult(points, stations);
        }

        private static List<SurveyPoint> BuildPoints(List<SagSurveyStation> stations)
        {
            List<SurveyPoint> points = new List<SurveyPoint>(stations.Count);
            foreach (SagSurveyStation s in stations)
            {
                points.Add(new SurveyPoint
                {
                    Depth = s.Depth,
                    RawInclination = s.RawInclination * UnitConv.CONV_DR, // deg -> rad (algorithm works in radians)
                    Azimuth = s.Azimuth,
                    Toolface = s.Toolface,
                    GPToolface = s.GpToolface,
                    GPDeflection = s.GpDeflection,
                    HoleSize = s.HoleSize,
                    SurveySource = s.SurveySource,
                    Time = s.Time,
                });
            }
            return points;
        }

        private static SagCorrectionResult MapResult(List<SurveyPoint> points, List<SagSurveyStation> stations)
        {
            SagCorrectionResult result = new SagCorrectionResult { Success = true };
            for (int i = 0; i < points.Count; i++)
            {
                if (!stations[i].Calculate)
                    continue;

                SurveyPoint p = points[i];
                result.Stations.Add(new SagStationResult
                {
                    StationIndex = i,
                    Depth = p.Depth,
                    RawInclination = stations[i].RawInclination,
                    CorrectedInclination = p.CorrectedInclination,
                    DeltaInclination = p.DeltaInclination,
                    Azimuth = p.Azimuth,
                    DoglegSeverity = p.DLS,
                    Status = ToStatus(p.SagResult),
                });
            }
            return result;
        }

        private static SagStationStatus ToStatus(int sagResult)
        {
            switch (sagResult)
            {
                case 4: return SagStationStatus.Success;
                case 0: return SagStationStatus.NoSolution;
                default: return SagStationStatus.NotProcessed;
            }
        }
    }
}
