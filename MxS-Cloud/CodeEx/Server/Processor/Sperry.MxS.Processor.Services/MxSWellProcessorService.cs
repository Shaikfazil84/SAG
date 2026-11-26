using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Core.SurveyProcessor;
using Microsoft.VisualBasic;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Ifs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Processor.ASA.Interfaces;

namespace Sperry.MxS.Processor.Services
{
    public class MxSWellProcessorService : IMxSWellProcessorService
    {
        private const int LIMIT_TIME_RANGE_SECOND = 600;
        private const int LIMIT_DEPTH_RANGE_FEET = 50;
        private ISurveyProcessorService _surveyProcessor = null;
        private readonly IMxSWaitObservatoryCorrectedSurveyRepository _mxsWaitObsRepository;
        private readonly IMxSObservatoryRepository _observatoryRepository;
        private IMxSClientRealtimeservice _clientRealtimeService;
        private readonly IMxSWebAppCommunicator _webAppCommunicator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger _logger;
        private IASAParameter _asaParameters = null;
        private readonly IMxSProcessorTokenService _tokenService;
        public MxSWellProcessorService(ILoggerFactory loggerFactory,
            ISurveyProcessorService surveyProcessor,
            IHttpContextAccessor httpContextAccessor,
            IMxSWebAppCommunicator webAppCommunicator,
            IMxSObservatoryRepository mxSObservatoryRepository,
            IMxSClientRealtimeservice mxSClientRealtimeservice,
            IMxSWaitObservatoryCorrectedSurveyRepository mxsWaitObsRepository,
            IASAParameter asaParameter,
            IMxSProcessorTokenService tokenService)
        {
            _surveyProcessor = surveyProcessor;
            _webAppCommunicator = webAppCommunicator;
            _httpContextAccessor = httpContextAccessor;
            _mxsWaitObsRepository = mxsWaitObsRepository;
            _observatoryRepository = mxSObservatoryRepository;
            _clientRealtimeService = mxSClientRealtimeservice;
            _asaParameters = asaParameter;
            _tokenService = tokenService;
            _logger = loggerFactory.CreateLogger<MxSWellProcessorService>();
        }

        public ResultObject<SubmitSurveysResponse> SubmitSurveysFromThirdParty(Well well, ThirdPartySurveysSubmission submission)
        {
            var submitSurveysResponse = new SubmitSurveysResponse();
            bool isSuccess = true;
            var result = new ResultObject<SubmitSurveysResponse>();
            try
            {
                if (submission == null || submission.WellId == null || submission.RunSet == null)
                {
                    throw new ArgumentNullException();
                }
                if (well == null)
                {
                    isSuccess = false;
                    submitSurveysResponse.ErrorSubmitSurveyResponses.Add(new SubmitSurveyResult()
                    {
                        ErrorCode = MxSSurveySubmissionErrorCodes.WellNotExisted
                    });
                }
                else
                {
                    isSuccess = ProcessSurveys(well, submission, ref submitSurveysResponse);
                    if (!isSuccess)
                    {
                        result.AddError(submitSurveysResponse.ErrorMessage);
                        foreach (var response in submitSurveysResponse.ErrorSubmitSurveyResponses)
                        {
                            result.AddError(response.ErrorMessage);
                        }
                    }
                }

                result.Data = submitSurveysResponse;
                if (isSuccess)
                    result.Data.Succeeded = true;
            }

            catch (Exception ex)
            {
                result.Data = new SubmitSurveysResponse { Succeeded = false, ErrorMessage = ex.Message };
                result.AddException(ex);
            }
            return result;
        }

        public ResultObject<SubmitSurveysResponse> SubmitSurveys(SurveysSubmission submission)
        {
            var submitSurveysResponse = new SubmitSurveysResponse();
            bool isSuccess = true;
            var result = new ResultObject<SubmitSurveysResponse>();
            try
            {
                if (submission == null || submission.InsiteWellId == null || submission.RunSet == null)
                {
                    throw new ArgumentNullException();
                }
                ResultObject<Well> wellResult = new ResultObject<Well>();
                wellResult.Data = _webAppCommunicator.GetServerResponse<Well>($"{WellRouteConstants.GetWellWithInsiteId.Replace("{insitewellid}", Uri.EscapeDataString(submission.InsiteWellId))}", _tokenService.GetAccessToken()).Data;
                if (wellResult.Data == null)
                {
                    isSuccess = false;
                    result.Success = false;
                    submitSurveysResponse.ErrorSubmitSurveyResponses.Add(new SubmitSurveyResult()
                    {
                        ErrorCode = MxSSurveySubmissionErrorCodes.WellNotExisted
                    });
                }
                else
                {
                    isSuccess = ProcessSurveys(wellResult.Data, submission, ref submitSurveysResponse);
                }

                result.Data = submitSurveysResponse;
                if (isSuccess)
                    result.Data.Succeeded = true;
            }

            catch (Exception ex)
            {
                result.Data = new SubmitSurveysResponse { Succeeded = false, ErrorMessage = ex.Message };
                result.AddException(ex);
            }
            return result;
        }

        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey(string insiteWellId, DateTime universalTime)
        {
            ResultObject<CorrectedSurveyResponse> response = new ResultObject<CorrectedSurveyResponse>();
            try
            {
                ResultObject<Well> wellResult = new ResultObject<Well>();

                wellResult.Data = _webAppCommunicator.GetServerResponse<Well>($"{WellRouteConstants.GetWellWithInsiteId.Replace("{insitewellid}", Uri.EscapeDataString(insiteWellId ?? string.Empty))}", _tokenService.GetAccessToken()).Data;
                if (wellResult.Data == null)
                {
                    wellResult.AddError($"Well with insiteWellId {insiteWellId} was not found");
                }

                response.Data = new CorrectedSurveyResponse();
                if (!wellResult.Success)
                {
                    response.Data.ErrorCode = MxSSurveySubmissionErrorCodes.WellNotExisted;
                    response.Success = false;
                }
                else
                {
                    var correctedSurveys = RetrieveCorrectedSurveys(wellResult.Data, universalTime);
                    response.Data.CorrectedSurveys = correctedSurveys;
                    response.Data.TotalDefinitiveCorrectedSurveysInWell = RetrieveTotalDefinitiveCorrectedSurveys(wellResult.Data) + RetrieveTotalDefinitiveShortSurveys(wellResult.Data);
                    response.Data.Succeeded = true;
                }
            }
            catch (Exception ex)
            {
                response.AddException(ex);
            }
            return response;
        }

        public string Convert(object[] values)
        {
            string unit = MxSConstant.Unitless;
            foreach (var value in values)
            {
                if (!IsValidParameter(value))
                {
                    return "";
                }
            }
            if (values != null && values.Length == 3)
            {
                string expression1 = (string)values[0];
                string expression2 = (string)values[1];
                MxSUnitSystemEnum unitSystem = (MxSUnitSystemEnum)Enum.Parse(typeof(MxSUnitSystemEnum), (string)values[2]);
                unit = _asaParameters.GetUnitnameFromExpressionParameter(expression1, unitSystem);
                if (unit.Equals(MxSConstant.Unitless))
                {
                    return _asaParameters.GetUnitnameFromExpressionParameter(expression2, unitSystem);
                }
            }
            return unit;
        }
        private bool IsValidParameter(object value)
        {
            if (value == null  || string.IsNullOrEmpty(value.ToString()))
            {
                return false;
            }
            return true;
        }

        private List<CorrectedInsiteSurvey> RetrieveCorrectedSurveys(Well well, DateTime universalTime)
        {
            var correctsurveys = new List<CorrectedInsiteSurvey>();
            foreach (var correctedSurvey in well.AllCorrectedSurveys)
            {
                if ((correctedSurvey.LastEditedTime - universalTime).TotalSeconds >= 1 &&
                            (correctedSurvey.SurveyStatus == MxSSurveyStatus.Processed || correctedSurvey.SurveyStatus == MxSSurveyStatus.BackCorrected ||
                             correctedSurvey.Deleted) && (correctedSurvey.SurveyType == MxSSurveyType.Definitive || correctedSurvey.SurveyType == MxSSurveyType.Undefined))
                {
                    var correctedInsiteSurvey = CorrectedInsiteSurveyExtensions.FromCorrectedSurvey(correctedSurvey);
                    correctsurveys.Add(correctedInsiteSurvey);
                }
            }
            foreach (var shortSurvey in well.AllShortSurveys)
            {
                if ((shortSurvey.LastEditedTime - universalTime).TotalSeconds >= 1 &&
                    (shortSurvey.SurveyType == MxSSurveyType.Definitive || shortSurvey.SurveyType == MxSSurveyType.Undefined))
                {
                    var corrSurvey = new CorrectedSurvey(shortSurvey);
                    var correctedInsiteSurvey = CorrectedInsiteSurveyExtensions.FromCorrectedSurvey(corrSurvey);
                    correctsurveys.Add(correctedInsiteSurvey);
                }
            }
            return correctsurveys;
        }

        private int RetrieveTotalDefinitiveCorrectedSurveys(Well well)
        {
            return well.AllCorrectedSurveys.Count(correctedSurvey => (correctedSurvey.SurveyStatus == MxSSurveyStatus.Processed || correctedSurvey.SurveyStatus == MxSSurveyStatus.BackCorrected) &&
                                                                     (correctedSurvey.SurveyType == MxSSurveyType.Definitive) && correctedSurvey.Enabled);
        }

        private int RetrieveTotalDefinitiveShortSurveys(Well well)
        {
            return well.AllShortSurveys.Count(shortSurvey => shortSurvey.SurveyType == MxSSurveyType.Definitive && shortSurvey.Enabled);
        }

        private bool ProcessSurveys(Well well, SurveysSubmission submission, ref SubmitSurveysResponse submitSurveysResponse)
        {
            bool isSuccess = true;
            List<CorrectedSurvey> correctedSurveysToReprocess = GetSurveysToProcess(well, submission, ref submitSurveysResponse, ref isSuccess);
            //TODO: Swaroop -  Need proper testing
            //if (!UpdateWell(well))
            //{
            //    isSuccess = false;
            //    submitSurveysResponse.ErrorSubmitSurveyResponses.Add(new SubmitSurveyResult()
            //    {
            //        ErrorCode = MxSSurveySubmissionErrorCodes.SaveSurveyFailed
            //    });
            //}
            BuildSurveyIds2SubmitSurveysResponse(ref submitSurveysResponse, submission, well);
            var waitObservatoryCorrectedSurveys = new List<WaitObservatoryCorrectedSurvey>();

            // Track surveys not yet Definitive before processing (for auto-definitive IFS trigger)
            var surveysNotDefinitiveBefore = new HashSet<Guid>(
                correctedSurveysToReprocess
                    .Where(cs => cs.SurveyType != MxSSurveyType.Definitive)
                    .Select(cs => cs.Id));

            if (correctedSurveysToReprocess.Any())
            {
                ProcessSurveys(correctedSurveysToReprocess, well, waitObservatoryCorrectedSurveys);
            }

            //TODO: Suhail - Added need proper testing
            if (!UpdateWell(well))
            {
                isSuccess = false;
                submitSurveysResponse.ErrorSubmitSurveyResponses.Add(new SubmitSurveyResult()
                {
                    ErrorCode = MxSSurveySubmissionErrorCodes.SaveSurveyFailed
                });
            }
            if (correctedSurveysToReprocess.Any())
            {
                SaveWaitObservatoryCorrectedSurveyRecords(correctedSurveysToReprocess);
            }

            // Trigger IFS reprocessing if ASA auto-set any surveys to Definitive
            TriggerIfsReprocessingForAutoDefinitive(well, correctedSurveysToReprocess, surveysNotDefinitiveBefore);

            _clientRealtimeService.BroadcastWellChange(well.Id, MxSSaveCallerEnum.Agent);
            return isSuccess;
        }

        private List<CorrectedSurvey> GetSurveysToProcess(Well well, SurveysSubmission submission, ref SubmitSurveysResponse submitSurveysResponse, ref bool isSuccess)
        {
            var correctedSurveysToReprocess = new List<CorrectedSurvey>();
            foreach (var submittedRun in submission.RunSet)
            {
                Run runFromDb = well.GetRun(submittedRun.RunNumber);

                if (runFromDb == null)
                {
                    foreach (var rawSurvey in submittedRun.SurveySet)
                    {
                        submitSurveysResponse.AddErrorResult(rawSurvey.TransactionId, MxSSurveySubmissionErrorCodes.RunNotExisted, submittedRun.RunNumber);
                    }
                    continue;
                }
                List<SubmittedSurvey> deletedSubmittedSurveys = new List<SubmittedSurvey>();
                foreach (var submittedSurvey in submittedRun.SurveySet)
                {
                    var validationResults = Validate(runFromDb, submittedSurvey);
                    if (validationResults.Count > 0)
                    {
                        isSuccess = false;
                        submitSurveysResponse.ErrorSubmitSurveyResponses.AddRange(validationResults);
                        continue;
                    }

                    var submittedRawSurvey = submittedSurvey.Survey;
                    submittedRawSurvey.UpdateUser(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                    if (!IsShortSurvey(submittedRawSurvey))
                    {
                        validationResults = ValidateForGsBs(runFromDb, submittedSurvey);
                        if (validationResults.Count > 0)
                        {
                            isSuccess = false;
                            submitSurveysResponse.ErrorSubmitSurveyResponses.AddRange(validationResults);
                            continue;
                        }
                        var existingRawSurvey = runFromDb.FindExistingRawSurvey(submittedRawSurvey.DateTime, submittedRawSurvey.Depth);
                        //check to see if there is an existing survey
                        if (existingRawSurvey != null)
                        {
                            if (existingRawSurvey.CompareWithInsiteValue(submittedRawSurvey))
                            {
                                existingRawSurvey.UpdateValues(submittedRawSurvey);
                                existingRawSurvey.UpdateUser(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                                if (existingRawSurvey.CorrectedSurvey != null)
                                {
                                    existingRawSurvey.CorrectedSurvey.SagInclination = existingRawSurvey.SagInclination;
                                }
                                continue;
                            }
                            if (existingRawSurvey.Enabled && submittedRawSurvey.Enabled)
                            {
                                string email = RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor);
                                submittedRawSurvey.Run = existingRawSurvey.Run;
                                existingRawSurvey.UpdateValues(submittedRawSurvey);
                                existingRawSurvey.UpdateUser(email);
                                var existedCorrectedSurvey = existingRawSurvey.CorrectedSurvey;
                                if (existingRawSurvey.Enabled)
                                {
                                    if (existedCorrectedSurvey == null)
                                    {
                                        existingRawSurvey.CreateDefaultCorrectedSurvey();
                                        existingRawSurvey.UpdateUser(email, true);
                                        correctedSurveysToReprocess.Add(existingRawSurvey.CorrectedSurvey);
                                    }
                                    else if (existedCorrectedSurvey != null &&
                                             (existedCorrectedSurvey.SurveyStatus == MxSSurveyStatus.Error || existedCorrectedSurvey.SurveyStatus == MxSSurveyStatus.New ||
                                              existedCorrectedSurvey.SurveyStatus == MxSSurveyStatus.Processed))
                                    {
                                        existedCorrectedSurvey.UpdateUser(email);
                                        correctedSurveysToReprocess.Add(existedCorrectedSurvey);
                                    }
                                }
                            }
                            else
                            {
                                //Fix for Bug 430180
                                if (existingRawSurvey != null)
                                    existingRawSurvey.Enabled = false;
                            }
                            deletedSubmittedSurveys.Add(submittedSurvey);
                            continue;
                        }

                        //if no existing survey was found, then check using thresholds for the depth and time.
                        if (CheckSurveyIsIdenticalDuplicate(runFromDb, submittedRawSurvey))
                        {
                            submittedRawSurvey.Enabled = false;
                            if (!submittedRawSurvey.Enabled && CheckSurveyIsValidDepthTimeRange(runFromDb, submittedRawSurvey))
                            {
                                AddSurveys(submittedRawSurvey, runFromDb, correctedSurveysToReprocess);
                            }
                        }

                        if (submittedRawSurvey.Enabled == false)
                        {
                            submitSurveysResponse.AddErrorResult(submittedSurvey.TransactionId, MxSSurveySubmissionErrorCodes.SurveyIsDisabled, submittedRun.RunNumber);
                        }
                        else
                        {
                            if (existingRawSurvey == null || !existingRawSurvey.CompareWithInsiteValue(submittedRawSurvey))
                            {
                                AddSurveys(submittedRawSurvey, runFromDb, correctedSurveysToReprocess);
                                correctedSurveysToReprocess.Add(submittedRawSurvey.CorrectedSurvey);
                            }
                        }
                    }
                    else
                    {
                        var existingShortSurvey = runFromDb.FindExistingShortSurvey(submittedRawSurvey.DateTime, submittedRawSurvey.Depth);
                        if (existingShortSurvey != null)
                        {
                            if (submittedRawSurvey.Enabled)
                            {
                                if (existingShortSurvey.Enabled)
                                {
                                    // update logic here
                                    existingShortSurvey.Enabled = true;
                                }
                            }
                            else
                            {
                                //Fix for Bug 430180
                                existingShortSurvey.Enabled = false;
                                deletedSubmittedSurveys.Add(submittedSurvey);
                            }
                        }
                        else
                        {

                            if (submittedRawSurvey.Enabled)
                            {
                                runFromDb.AddShortSurvey(new ShortSurvey(submittedSurvey.Survey));
                            }

                        }
                    }
                }
                // ToDo: Suhail - Added this to add the  run to every rawsurvey as we have  cache in webApp
                foreach (var raw in runFromDb.RawSurveys)
                {
                    raw.Run = runFromDb;
                }
                //ToDo: Kiran - this logic is new and needs to be tested.
                submittedRun.SurveySet.RemoveAll(s => deletedSubmittedSurveys.Remove(s));
            }

            return correctedSurveysToReprocess;
        }

        private void ProcessSurveys(List<CorrectedSurvey> correctedSurveys, Well well, List<WaitObservatoryCorrectedSurvey> waitObservatoryCorrectedSurveys)
        {
            MxSProcessingOptions processingOptions = new MxSProcessingOptions();
            processingOptions.IsProcessMSA = true;
            processingOptions.RunASA = true;
            processingOptions.ProcessingCaller = MxSSurveyProcessCaller.MaxSurveyServer;
            foreach (var run in well.Runs)
            {
                foreach (var correctedSurvey in run.GetCorrectedSurveys())
                {
                    if (IsReadyForProcess(correctedSurvey, correctedSurveys))
                    {
                        //ProcessSurvey(well, correctedSurvey, false);
                        correctedSurvey.SurveyStatus = MxSSurveyStatus.New;
                        correctedSurvey.ErrorMessage = string.Empty;
                        SetObservatoryReadings(well, correctedSurvey);
                        TimeOffsetHelper.UpdateTimeOffsetAndCalculateAtomicTime(correctedSurvey);
                    }
                }
            }
            _surveyProcessor.ProcessSurveys(correctedSurveys, processingOptions);

            //TODO: Suhail - Moved this update well to its calling method to save the RawSurvey if it correctedsurvey is not processed
            //UpdateWell(well);
            //SaveWaitObservatoryCorrectedSurveyRecords(correctedSurveys);
        }

        private void SaveWaitObservatoryCorrectedSurveyRecords(List<CorrectedSurvey> correctedSurveys)
        {
            var surveysWaitingToBeProcessed = new List<WaitObservatoryCorrectedSurvey>();
            foreach (CorrectedSurvey correctedSurvey in correctedSurveys)
            {
                if (ShouldUpdateWaitObsStatus(correctedSurvey) && correctedSurvey.Solution != null)
                {
                    WaitObservatoryCorrectedSurvey item = new WaitObservatoryCorrectedSurvey
                    {
                        // State = State.Added,
                        CorrectedSurveyId = correctedSurvey.Id,
                        WellId = correctedSurvey.Run.Well.Id,
                        ObservatoryStationId = correctedSurvey.Solution.ObservatoryStation.Id,
                        ObservatoryTime = correctedSurvey.GetQueryObservatoryReadingDateTime(),
                        ReserveTime = DateTime.UtcNow.AddSeconds(MxSConstant.LevelOneCheckObservatoryTimeSpan)
                    };

                    surveysWaitingToBeProcessed.Add(item);
                }
            }
            SaveSurveysWaitingToBeProcessed(surveysWaitingToBeProcessed);
        }

        private ResultObject SaveSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            var result = new ResultObject();
            try
            {
                //ToDo: Kiran - Need to handle WaitObs processing
                //foreach (var surveyWaitingToProcess in surveysWaitingToProcess)
                //{
                //    _repository.Save(surveyWaitingToProcess);
                //}
                //_repository.Commit();

                foreach (var surveyWaitingToProcess in surveysWaitingToProcess)
                {
                    _mxsWaitObsRepository.AddWaitObservatory(surveyWaitingToProcess);
                }

            }
            catch (Exception ex)
            {
                var errorMsg = "exception in SaveSurveysWaitingToBeProcessed; saving survey waiting to be processed";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
                //_log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }

        private static bool ShouldUpdateWaitObsStatus(CorrectedSurvey correctedSurvey)
        {
            return (correctedSurvey.Solution != null && correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObs && (correctedSurvey.Solution.Run.Well.Status == MxSWellStatus.Active ||
                                                                             correctedSurvey.Solution.Run.Well.Status == MxSWellStatus.PendingReview ||
                                                                             correctedSurvey.Solution.Run.Well.Status == MxSWellStatus.PreSpud));
        }

        private void SetObservatoryReadings(Well well, CorrectedSurvey correctedSurvey)
        {
            var observatoryData = correctedSurvey.GetObservatoryTimeRange();
            if (observatoryData != null)
            {
                //ToDo: Kiran - Need to implement the below functionality
                var observatoryResult = _observatoryRepository.GetObservatoryReadings(observatoryData.Item1,
                    observatoryData.Item2.AddSeconds(-ObservatoryConstant.ObservatoryReadingRange),
                    observatoryData.Item2.AddSeconds(ObservatoryConstant.ObservatoryReadingRange));
                if (observatoryResult.Any())
                {
                    well.AddObservatoryReadings(observatoryData.Item1, observatoryResult);
                }
            }
        }

        private bool IsReadyForProcess(CorrectedSurvey correctedSurvey, List<CorrectedSurvey> correctedSurveys)
        {
            if (correctedSurvey.State == MxSState.Deleted)
            {
                return false;
            }
            var survey = correctedSurveys.Find(item => item.Equals(correctedSurvey));
            return survey != null;
        }

        private void AddSurveys(RawSurvey submittedRawSurvey, Run runFromDb, List<CorrectedSurvey> correctedSurveysToReprocess)
        {
            //TODO: Suhail - Updating LasteditedBy.
            //submittedRawSurvey.SetState(MxSState.Added);
            submittedRawSurvey.UpdateUser(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);

            submittedRawSurvey.Run = runFromDb;

            if (submittedRawSurvey.CorrectedSurvey == null)
            {
                submittedRawSurvey.CreateDefaultCorrectedSurvey();
            }
            runFromDb.AddRawSurvey(submittedRawSurvey);
        }

        private void BuildSurveyIds2SubmitSurveysResponse(ref SubmitSurveysResponse submitSurveysResponse, SurveysSubmission submission, Well updatedWell)
        {
            foreach (var run in submission.RunSet)
            {
                var runInDataBase = updatedWell.Runs.FirstOrDefault(r => r.RunNumber == run.RunNumber);
                if (runInDataBase == null)
                {
                    continue;
                }
                foreach (var surevy in run.SurveySet)
                {
                    var surveyInDataBase = runInDataBase.GetAllRawSurveys().FirstOrDefault(s => s.DateTime == surevy.Survey.DateTime);
                    if (surveyInDataBase != null && !submitSurveysResponse.SurveyIds.ContainsKey(surveyInDataBase.DateTime))
                    {
                        submitSurveysResponse.AddSuccessfulResult(surveyInDataBase.DateTime, surveyInDataBase.Id);
                    }
                    else
                    {
                        var shortSurveyInDataBase = runInDataBase.GetAllShortSurveys().FirstOrDefault(s => s.DateTime == surevy.Survey.DateTime);
                        if (shortSurveyInDataBase != null && !submitSurveysResponse.SurveyIds.ContainsKey(shortSurveyInDataBase.DateTime))
                        {
                            submitSurveysResponse.AddSuccessfulResult(shortSurveyInDataBase.DateTime, shortSurveyInDataBase.Id);
                        }
                    }
                }
            }
        }

        private List<SubmitSurveyResult> Validate(Run runFromDb, SubmittedSurvey submittedSurvey)
        {
            List<SubmitSurveyResult> result = new List<SubmitSurveyResult>();

            if (runFromDb == null || runFromDb.PrimaryOrSecondary != MxSPrimaryOrSecondary.Primary)
            {
                result.Add(new SubmitSurveyResult()
                {
                    ErrorCode = MxSSurveySubmissionErrorCodes.RunNotExisted,
                    RunNumber = runFromDb.RunNumber,
                    TransactionId = submittedSurvey.TransactionId
                });
            }

            var rawSurvey = submittedSurvey.Survey;
            if (rawSurvey == null || rawSurvey.Depth < 0)
            {
                result.Add(new SubmitSurveyResult()
                {
                    ErrorCode = MxSSurveySubmissionErrorCodes.SurveyDepthInvalid,
                    RunNumber = runFromDb.RunNumber,
                    TransactionId = submittedSurvey.TransactionId
                });
            }

            if (rawSurvey != null && rawSurvey.MWDInclination == null)
            {
                result.Add(new SubmitSurveyResult()
                {
                    ErrorCode = MxSSurveySubmissionErrorCodes.SurveyValuesInvalid,
                    RunNumber = runFromDb.RunNumber,
                    TransactionId = submittedSurvey.TransactionId
                });
            }

            return result;
        }

        private List<SubmitSurveyResult> ValidateForGsBs(Run runFromDb, SubmittedSurvey submittedSurvey)
        {
            List<SubmitSurveyResult> result = new List<SubmitSurveyResult>();
            if (!CheckSurveyValues(submittedSurvey.Survey))
            {
                result.Add(new SubmitSurveyResult()
                {
                    ErrorCode = MxSSurveySubmissionErrorCodes.SurveyValuesInvalid,
                    RunNumber = runFromDb.RunNumber,
                    TransactionId = submittedSurvey.TransactionId
                });
            }

            return result;
        }

        private bool CheckSurveyValues(RawSurvey survey)
        {
            return new List<double?> { survey.Bx, survey.By, survey.Bz, survey.Gx, survey.Gy, survey.Gz }.NotAllofNullOrZero();
        }

        private bool IsShortSurvey(RawSurvey survey)
        {
            return new List<double?> { survey.Bx, survey.By, survey.Bz, survey.Gx, survey.Gy, survey.Gz }.IsAllNull();
        }

        private bool CheckSurveyIsIdenticalDuplicate(Run runModel, RawSurvey survey)
        {
            var rawSurveys = runModel.GetAllRawSurveys();
            var identicalDuplicateCount = rawSurveys.Count(rawSurvey =>
                rawSurvey.Gx.CompareDouble(survey.Gx)
                && rawSurvey.Gy.CompareDouble(survey.Gy)
                && rawSurvey.Gz.CompareDouble(survey.Gz)
                && rawSurvey.Bx.CompareDouble(survey.Bx)
                && rawSurvey.By.CompareDouble(survey.By)
                && rawSurvey.Bz.CompareDouble(survey.Bz)
                && Math.Abs((rawSurvey.DateTime - survey.DateTime).TotalSeconds) <= LIMIT_TIME_RANGE_SECOND
                    && Math.Abs(rawSurvey.Depth - survey.Depth) <= LIMIT_DEPTH_RANGE_FEET);

            return identicalDuplicateCount > 0;
        }

        private bool CheckSurveyIsIdenticalDuplicateShortSurvey(Run runModel, RawSurvey survey)
        {
            var shortSurveys = runModel.GetAllShortSurveys();

            var identicalDuplicateCount = shortSurveys.Count(shortSurvey =>

                 Math.Abs((shortSurvey.DateTime - survey.DateTime).TotalSeconds) <= LIMIT_TIME_RANGE_SECOND
                && Math.Abs(shortSurvey.Depth - survey.Depth) <= LIMIT_DEPTH_RANGE_FEET);

            return identicalDuplicateCount > 0;
        }

        private bool CheckSurveyIsValidDepthTimeRange(Run runModel, RawSurvey survey)
        {
            var rawSurveys = runModel.GetAllRawSurveys();

            var identicalDuplicateCount = rawSurveys.Count(rawSurvey =>
                Math.Abs((rawSurvey.DateTime - survey.DateTime).TotalSeconds) <= LIMIT_TIME_RANGE_SECOND
                && Math.Abs(rawSurvey.Depth - survey.Depth) <= LIMIT_DEPTH_RANGE_FEET);

            return identicalDuplicateCount > 0;
        }

        private void TriggerIfsReprocessingForAutoDefinitive(Well well, List<CorrectedSurvey> processedSurveys, HashSet<Guid> surveysNotDefinitiveBefore)
        {
            try
            {
                if (!surveysNotDefinitiveBefore.Any())
                    return;

                var autoDefinitiveSurveys = processedSurveys
                    .Where(cs => cs.SurveyType == MxSSurveyType.Definitive && surveysNotDefinitiveBefore.Contains(cs.Id))
                    .ToList();

                if (!autoDefinitiveSurveys.Any())
                    return;

                var runIds = autoDefinitiveSurveys
                    .Where(cs => cs.Run != null)
                    .Select(cs => cs.Run.Id)
                    .Distinct()
                    .ToList();

                string accessToken = _tokenService.GetAccessToken();

                foreach (var runId in runIds)
                {
                    var sessionsResult = _webAppCommunicator.GetServerResponse<List<IfsSession>>(
                        $"{IfsRouteConstants.GetIfsSessionsByWell}?wellId={well.Id}&runId={runId}", accessToken);

                    if (sessionsResult?.Success == true && sessionsResult.Data != null)
                    {
                        foreach (var session in sessionsResult.Data)
                        {
                            var reprocessResult = _webAppCommunicator.PostToServer<IfsCalculationResponse>(
                                $"{IfsRouteConstants.ReprocessIfs}?sessionId={session.Id}", null, accessToken);

                            if (!reprocessResult.Success)
                            {
                                _logger.LogWarning("Auto-Definitive IFS reprocessing failed for session {SessionId}: {Message}", session.Id, reprocessResult.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error triggering IFS reprocessing after auto-definitive for well {WellId}", well.Id);
            }
        }

        private bool UpdateWell(Well well)
        {
            RoundHelper.CorrectAzimuth(well);

            //SaveWellPayload saveWellPayload = new SaveWellPayload
            //{
            //    CompressedWell = GZipCompression.SerializeAndCompress(well),
            //    InsiteWellId = well.InsiteWellId,
            //    LockedBy = well.LockedBy,
            //    MergeRequired = false,
            //    SaveFrom = "Processor",
            //    WellId = well.Id
            //};
            //var result = _webAppCommunicator.PostToServerAsync<bool>($"{WellRouteConstants.SaveWellFromCompressedRequest}", saveWellPayload, _tokenService.GetAccessToken()).Result;
            //return result.Success;

            //return _mxSWellRepository.SaveWell(well, MxSSaveCallerEnum.Agent, false, isBroadcast:true);

            ResultObject<bool> result = new ResultObject<bool>();

            ResultObject<byte[]> zippedContent = _webAppCommunicator.GetServerResponse<byte[]>($"{WellRouteConstants.GetCompressedWell.Replace("{id}", well.Id.ToString())}", _tokenService.GetAccessToken());
            Well existingWell = null;
            if (zippedContent != null && zippedContent.Data != null)
            {
                existingWell = GZipCompression.DecompressAndDeserialize<Well>(zippedContent?.Data);
            }
            if (existingWell != null)
            {
                UpdateWellPayload payload = SaveWellHelper.GetUpdateWellPayload(existingWell, well, "Processor", RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                result = _webAppCommunicator.PostToServerAsync<bool>($"{WellRouteConstants.UpdateWell}", payload, _tokenService.GetAccessToken()).Result;
            }
            else
            {
                string message = $"No Well was found with Id {well.Id}";
                result.AddError(message);
            }

            return result.Success;
        }
    }
}
