using Microsoft.AspNetCore.SignalR;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class WellUpdateHandlerService : IWellUpdateHandlerService
    {
        private readonly ISurveyQCStateManager _surveyQCStateManager;
        private IServerCommunicator _serverCommunicator;
        private readonly IWellboreConversionService _wellboreConversionService;
        private IHubContext<RealtimeServiceHub> _hubContext;
        private IWellboreRepository _wellboreRepository;

        public WellUpdateHandlerService(ISurveyQCStateManager surveyQCStateManager, IServerCommunicator serverCommunicator, IHubContext<RealtimeServiceHub> hubContext, IWellboreRepository wellboreRepository)
        {
            _hubContext = hubContext;
            _surveyQCStateManager = surveyQCStateManager;
            _serverCommunicator = serverCommunicator;
            _wellboreRepository = wellboreRepository;
        }

        public void HandleWellUpdated(Guid wellId)
        {
            if (wellId == Guid.Empty)
            {
                return;
            }
            var wellFromServer = GetWellFromMxSServer(wellId);
            if (wellFromServer == null)
            {
                return;
            }
            var well = GZipCompression.DecompressAndDeserialize<Well>(wellFromServer);
            if (well == null)
            {
                return;
            }
            var wellBoreSurveys = _surveyQCStateManager.GetWellboreSurveys(well.Name);
            var wellBoreSurveyIds = new HashSet<Guid>(wellBoreSurveys.Select(s => s.Id));

            var correctedSurveys = well.AllRawSurveys
                .Where(cs => wellBoreSurveyIds.Contains(cs.Id))
                .Select(cs => cs.CorrectedSurvey)
                .ToList();
            foreach (var survey in wellBoreSurveys)
            {
                var correctedSurvey = correctedSurveys.FirstOrDefault(cs => cs != null && cs.Depth == survey.MeasuredDepth.Value);
                if (correctedSurvey != null)
                {
                    if (correctedSurvey.SurveyType == MxSSurveyType.Definitive)
                    {
                        survey.MSASolutionAz.Value = correctedSurvey.SolAzm;
                        survey.MSASolutionAz.ValueUnit = "dega";
                        survey.MSASolutionInc.Value = correctedSurvey.SolInc;
                        survey.MSASolutionInc.ValueUnit = "dega";
                        survey.MSASolutionBt.Value = correctedSurvey.SolBt;
                        survey.MSASolutionBt.ValueUnit = "nT";
                        survey.MSASolutionGt.Value = correctedSurvey.SolGt;
                        survey.MSASolutionGt.ValueUnit = "g";
                        survey.MSASolutionDip.Value = correctedSurvey.SolDip;
                        survey.MSASolutionDip.ValueUnit = "dega";
                        survey.MSAService.Value = correctedSurvey.AppliedService;
                        survey.MSAComments.Value = correctedSurvey.Comment;
                        _wellboreRepository.SaveWellBoreSurveys(survey,well.Name);
                    }
                }
            }
            _hubContext.Clients.All.SendAsync("OnSurveysUpdated", well.Name.ToString());
        }

        public byte[] GetWellFromMxSServer(Guid wellId)
        {
            string route = $"{SurveyQCConstants.MxSBaseRoute}/{WellRouteConstants.GetCompressedWell.Replace("{id}", wellId.ToString())}";
            var well = _serverCommunicator.GetAsync<ResultObject<byte[]>>(ServerEnum.MxSServer, route).Result;
            return well?.Success == true && well.Data != null ? well.Data : null;
        }

    }
}
