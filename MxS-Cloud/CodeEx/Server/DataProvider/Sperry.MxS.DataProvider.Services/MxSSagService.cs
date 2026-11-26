using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSSagService : IMxSSagService
    {
        private readonly ILogger _logger;
        private readonly IMxSSagRepository _sagRepository;

        public MxSSagService(ILoggerFactory loggerFactory, IMxSSagRepository sagRepository)
        {
            _logger = loggerFactory.CreateLogger<MxSSagService>();
            _sagRepository = sagRepository;
        }

        public ResultObject<SagInputResponse> SaveSagInputs(SagProcessRequest request)
        {
            ResultObject<SagInputResponse> result = new ResultObject<SagInputResponse>();

            try
            {
                if (request?.WellInfo == null)
                {
                    result.AddError("Sag input request is missing well/run information");
                    return result;
                }

                // Resolve Well by GUID PK when provided; otherwise fall back to InsiteWellId.
                ResultObject<Well> wellResult = request.WellInfo.WellId.HasValue
                    ? _sagRepository.GetWellById(request.WellInfo.WellId.Value)
                    : _sagRepository.GetWellByInsiteId(request.WellInfo.InsiteWellId);
                if (!wellResult.Success || wellResult.Data == null)
                {
                    string wellIdentifier = request.WellInfo.WellId.HasValue
                        ? $"PK '{request.WellInfo.WellId.Value}'"
                        : $"InsiteWellId '{request.WellInfo.InsiteWellId}'";
                    result.AddError($"Well with {wellIdentifier} not found in MaxSurvey. " +
                        "Sag inputs require the well to already exist — ensure the Send service has run and synced the well first.");
                    return result;
                }

                Well well = wellResult.Data;

                // Resolve Run by well and run number (+ serial number when provided).
                ResultObject<Run> runResult = !string.IsNullOrWhiteSpace(request.WellInfo.SerialNumber)
                    ? _sagRepository.GetRunByWellNumberAndSerial(well.Id, request.WellInfo.RunNumber, request.WellInfo.SerialNumber)
                    : _sagRepository.GetRunByWellAndNumber(well.Id, request.WellInfo.RunNumber);
                if (!runResult.Success || runResult.Data == null)
                {
                    result.AddError($"Run number '{request.WellInfo.RunNumber}' not found for well '{well.InsiteWellId}'. " +
                        "Sag inputs require the run to already exist — ensure the Send service has created the run first.");
                    return result;
                }

                Run run = runResult.Data;

                SagInput input = MapToEntity(request, well.Id, run.Id);

                ResultObject<SagInput> saveResult = _sagRepository.SaveSagInputs(input);
                if (!saveResult.Success || saveResult.Data == null)
                {
                    result.AddError($"Failed to save sag inputs: {saveResult.Message}");
                    return result;
                }

                result.Data = new SagInputResponse
                {
                    SagInputId = saveResult.Data.Id,
                    WellId = well.Id,
                    RunId = run.Id
                };
                return result;
            }
            catch (Exception ex)
            {
                result.AddMessageWithException("Error saving sag inputs", ex);
                _logger.LogError(ex, "Error saving sag inputs");
                return result;
            }
        }

        private static SagInput MapToEntity(SagProcessRequest request, Guid wellId, Guid runId)
        {
            SagParameters p = request.Parameters ?? new SagParameters();

            SagInput input = new SagInput
            {
                WellId = wellId,
                RunId = runId,
                RecordName = request.WellInfo.RecordName,
                Description = request.WellInfo.Description,
                MudWeightPpg = p.MudWeightPpg,
                FormationIndex = p.FormationIndex,
                ToolType = p.ToolType,
                Rss = p.Rss,
                UsePseudoStabilizers = p.UsePseudoStabilizers,
                SurveyToBit = p.SurveyToBit,
                DlsUnitFactor = p.DlsUnitFactor,
                DepthUnitFactor = p.DepthUnitFactor,
                CalcHoleSize = p.CalcHoleSize,
                GeoPilotIsEdl = p.GeoPilotIsEdl,
                RegulusActuatorForce = p.RegulusActuatorForce,
                RegulusActuatorPos = p.RegulusActuatorPos,
                DdeMode = p.DdeMode,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = request.WellInfo.CreatedBy
            };

            int order = 0;
            foreach (SagComponentDto c in request.Components ?? Enumerable.Empty<SagComponentDto>())
            {
                input.Components.Add(new SagComponent
                {
                    SagInputId = input.Id,
                    SortOrder = order++,
                    Kind = c.Kind,
                    BitDistance = c.BitDistance,
                    Od = c.Od,
                    InnerDiameter = c.InnerDiameter,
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
                    AngleDegrees = c.AngleDegrees
                });
            }

            order = 0;
            foreach (SagHoleSectionDto h in request.HoleSections ?? Enumerable.Empty<SagHoleSectionDto>())
            {
                input.HoleSections.Add(new SagHoleSection
                {
                    SagInputId = input.Id,
                    SortOrder = order++,
                    Distance = h.Distance,
                    GaugeInches = h.GaugeInches,
                    Wob = h.Wob,
                    Length = h.Length,
                    OvergaugeInches = h.OvergaugeInches
                });
            }

            return input;
        }
    }
}
