using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models.Sag;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using Serilog;
using Spery.MxS.SagCorrection.InsiteReader;
using SagInsiteReader = Spery.MxS.SagCorrection.InsiteReader.InsiteReader;
using System;
using System.ComponentModel.Composition;
using System.Linq;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(ISagInputService))]
    public class SagInputService : ISagInputService
    {
        private readonly IWellMonitor _wellMonitor;
        private readonly IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly ILogger<SagInputService> _logger;

        [ImportingConstructor]
        public SagInputService(
            ILoggerFactory loggerFactory,
            IWellMonitor wellMonitor,
            IMxSWebAppCommunicator mxSWebAppCommunicator,
            IServerRealtimeService clientRealtimeservice)
        {
            _logger = loggerFactory.CreateLogger<SagInputService>();
            _wellMonitor = wellMonitor;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _clientRealtimeservice = clientRealtimeservice;
        }

        public ResultObject<bool> SubmitSagInputsToWebApp(string well, string run, string token)
        {
            var result = new ResultObject<bool>();
            try
            {
                SagInputPayload payload = BuildPayloadFromInsite(well, run);
                if (payload == null)
                {
                    result.Success = false;
                    result.Message = "Failed to read sag inputs from InSite";
                    return result;
                }

                _clientRealtimeservice.BroadcastAgentMessage(
                    "Submitting sag correction inputs to MaxSurvey server...", MxSSaveCallerEnum.Agent);

                var request = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.SubmitSagInputs);
                var json = JsonConvert.SerializeObject(payload);
                request.AddParameter("application/json; charset=utf-8", json, ParameterType.RequestBody);
                request.RequestFormat = DataFormat.Json;

                var response = _mxSWebAppCommunicator.Execute<ResultObject<object>>(request, token);
                if (response != null && response.Success)
                {
                    result.Success = true;
                    result.Data = true;
                    _clientRealtimeservice.BroadcastAgentMessage(
                        "Sag correction inputs stored successfully", MxSSaveCallerEnum.Agent);
                }
                else
                {
                    result.Success = false;
                    result.Message = response?.Message ?? "Failed to submit sag inputs to WebApp";
                    _clientRealtimeservice.BroadcastAgentMessage(
                        "Failed to store sag correction inputs: " + result.Message, MxSSaveCallerEnum.Agent);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to submit sag inputs to MaxSurvey server");
                result.Success = false;
                result.Message = ex.Message;
            }
            return result;
        }

        private SagInputPayload BuildPayloadFromInsite(string well, string run)
        {
            if (!int.TryParse(run, out int runNumber))
            {
                Log.Warning("SagInputService: could not parse run number '{Run}' to int", run);
                return null;
            }

            var options = new Options
            {
                Server = _wellMonitor.ServerName,
                Well = well,
                Run = runNumber,
                DrillStringDesc = "CAN_Hz_675_MWDGWD",
            };

            var reader = new SagInsiteReader();
            reader.Connect(options.Server);
            SagRequest req = reader.BuildRequest(options);
            if (req == null)
                return null;

            var payload = new SagInputPayload
            {
                WellInfo = new SagWellInfoPayload
                {
                    InsiteWellId = well,
                    RunNumber = run,
                    RecordName = options.DrillStringDesc,
                    Description = options.DrillStringDesc,
                    CreatedBy = "Agent"
                },
                Parameters = new SagParametersPayload
                {
                    MudWeightPpg = req.MudWeightPpg,
                    FormationIndex = req.FormationIndex,
                    ToolType = req.ToolType,
                    Rss = req.Rss,
                    UsePseudoStabilizers = req.UsePseudoStabilizers,
                    SurveyToBit = req.SurveyToBit,
                    DlsUnitFactor = req.DlsUnitFactor,
                    DepthUnitFactor = req.DepthUnitFactor,
                    CalcHoleSize = req.CalcHoleSize,
                    GeoPilotIsEdl = req.GeoPilotIsEdl,
                    RegulusActuatorForce = req.RegulusActuatorForce,
                    RegulusActuatorPos = req.RegulusActuatorPos,
                    DdeMode = req.DdeMode
                },
                Components = req.Components.Select(c => new SagComponentPayload
                {
                    Kind = c.Kind,
                    BitDistance = c.BitDistance,
                    Od = c.Od,
                    InnerDiameter = c.Id,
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
                }).ToList(),
                HoleSections = req.HoleSections.Select(h => new SagHoleSectionPayload
                {
                    Distance = h.Distance,
                    GaugeInches = h.GaugeInches,
                    Wob = h.Wob,
                    Length = h.Length,
                    OvergaugeInches = h.OvergaugeInches
                }).ToList()
            };

            return payload;
        }
    }
}
