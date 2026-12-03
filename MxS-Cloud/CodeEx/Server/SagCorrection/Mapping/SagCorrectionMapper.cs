using System.Collections.Generic;
using System.Linq;
using SagCorrection.Algorithm.Models;
using Spery.MxS.SagCorrection.Server.Models;

namespace Spery.MxS.SagCorrection.Server.Mapping
{
    /// <summary>Maps between the public API DTOs and the algorithm library's models.</summary>
    public static class SagCorrectionMapper
    {
        public static SagCorrectionRequest ToDomain(SagCorrectionRequestDto dto)
        {
            return new SagCorrectionRequest
            {
                Components = dto.Components?.Select(ToDomain).ToList() ?? new List<SagBhaComponent>(),
                HoleSections = dto.HoleSections?.Select(ToDomain).ToList() ?? new List<SagHoleSection>(),
                Stations = dto.Stations?.Select(ToDomain).ToList() ?? new List<SagSurveyStation>(),
                MudWeightPpg = dto.MudWeightPpg,
                FormationIndex = dto.FormationIndex,
                ToolType = dto.ToolType,
                Rss = dto.Rss,
                UsePseudoStabilizers = dto.UsePseudoStabilizers,
                SurveyToBit = dto.SurveyToBit,
                DlsUnitFactor = dto.DlsUnitFactor,
                DepthUnitFactor = dto.DepthUnitFactor,
                CalcHoleSize = dto.CalcHoleSize,
                GeoPilotIsEdl = dto.GeoPilotIsEdl,
                RegulusActuatorForce = dto.RegulusActuatorForce,
                RegulusActuatorPos = dto.RegulusActuatorPos,
                DdeMode = dto.DdeMode,
            };
        }

        private static SagBhaComponent ToDomain(SagBhaComponentDto c)
        {
            return new SagBhaComponent
            {
                Kind = c.Kind,
                BitDistance = c.BitDistance,
                Od = c.Od,
                Id = c.Id,
                Weight = c.Weight,
                Material = c.Material,
                EnduranceBendingStress = c.EnduranceBendingStress,
                YoungsModulus = c.YoungsModulus,
                Gauge = c.Gauge,
                Blades = c.Blades,
                StabilizerType = c.StabilizerType,
                Bearing = c.Bearing,
                Removable = c.Removable,
                Force = c.Force,
                AngleDegrees = c.AngleDegrees,
            };
        }

        private static SagHoleSection ToDomain(SagHoleSectionDto h)
        {
            return new SagHoleSection
            {
                Distance = h.Distance,
                GaugeInches = h.GaugeInches,
                Wob = h.Wob,
                Length = h.Length,
                OvergaugeInches = h.OvergaugeInches,
            };
        }

        private static SagSurveyStation ToDomain(SagSurveyStationDto s)
        {
            return new SagSurveyStation
            {
                Calculate = s.Calculate,
                Depth = s.Depth,
                RawInclination = s.RawInclination,
                Azimuth = s.Azimuth,
                Toolface = s.Toolface,
                GpToolface = s.GpToolface,
                GpDeflection = s.GpDeflection,
                HoleSize = s.HoleSize,
                SurveySource = s.SurveySource,
                Time = s.Time,
            };
        }

        public static SagCorrectionResultDto ToDto(SagCorrectionResult result)
        {
            return new SagCorrectionResultDto
            {
                Success = result.Success,
                Message = result.Message,
                Stations = result.Stations?.Select(ToDto).ToList() ?? new List<SagStationResultDto>(),
            };
        }

        private static SagStationResultDto ToDto(SagStationResult s)
        {
            return new SagStationResultDto
            {
                StationIndex = s.StationIndex,
                Depth = s.Depth,
                RawInclination = s.RawInclination,
                CorrectedInclination = s.CorrectedInclination,
                DeltaInclination = s.DeltaInclination,
                Azimuth = s.Azimuth,
                DoglegSeverity = s.DoglegSeverity,
                Status = s.Status,
            };
        }
    }
}
