using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.ObservatoryService.Common.Extensions;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using Sperry.MxS.ObservatoryService.Common.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Newtonsoft.Json;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class WaitObservatoryProcessor : IMxSWaitObservatoryProcessor
    {
        private CancellationTokenSource _tokenSource;
        private readonly ILogger _logger;
        private readonly IMxSWellService _serverWellService;
        private readonly IMxSServerObservatoryService _observatoryService;
        private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(10);
        private const string WaitObservatoryFlag = "WaitObservatory";
        private readonly ISurveyProcessorService _surveyProcessor;
        private readonly ILogger<WaitObservatoryProcessor> _maxSurveyLogger;

        public WaitObservatoryProcessor(ILogger<WaitObservatoryProcessor> maxSurveyLogger, IMxSWellService serverWellService, IMxSServerObservatoryService observatoryService, ISurveyProcessorService surveyProcessor)
        {
            _maxSurveyLogger = maxSurveyLogger;
            _serverWellService = serverWellService;
            _observatoryService = observatoryService;
            _surveyProcessor = surveyProcessor;

        }
        public void Run()
        {
            _tokenSource = new CancellationTokenSource();
            var cancellationToken = _tokenSource.Token;
            cancellationToken.ThrowIfCancellationRequested();
            while (!_tokenSource.IsCancellationRequested)
            {
                try
                {
                    //PurgeContext();//Lijun - follow same solution to clean datacontext
                    var result = _serverWellService.GetSurveysWaitingToBeProcessed();
                    if (result.Success && result.Data != null && result.Data.Any())
                    {
                        List<Guid> wellIds = result.Data.Select(w => w.WellId).Distinct().ToList();
                        List<WaitObservatoryCorrectedSurvey> deleteWaitObservatoryCorrectedSurveys = new List<WaitObservatoryCorrectedSurvey>();
                        foreach (Guid wellId in wellIds)
                        {
                            ResultObject<Well> well = GetWell(wellId);
                            if (CanProcessWell(well.Data))
                            {
                                bool isSaveWell = false;
                                List<WaitObservatoryCorrectedSurvey> waitObservatoryCorrectedSurveys = result.Data.Where(w => w.WellId == wellId).ToList();
                                List<Guid> correctedSurveyIdsProcessed = new List<Guid>();
                                var sortedCorrectedSurveysSurveys = well.Data.GetCorrectedSurveys().OrderBy(x => x.DateTime).ThenBy(y => y.Depth).ToList();
                                waitObservatoryCorrectedSurveys = SortwaitObservatoryCorrectedSurveys(waitObservatoryCorrectedSurveys, sortedCorrectedSurveysSurveys);
                                foreach (WaitObservatoryCorrectedSurvey waitingSurvey in waitObservatoryCorrectedSurveys)
                                {
                                    if (DateTime.UtcNow < waitingSurvey.ReserveTime)
                                    {
                                        continue;
                                    }
                                    var correctedSurvey = GetCorrectedSurvey(waitingSurvey, well.Data);
                                    if (correctedSurvey != null)
                                    {
                                        if (IsCorrectedSurveyWaitObs(correctedSurvey))
                                        {
                                            var readings = GetObservatoryReadings(waitingSurvey, correctedSurvey);
                                            well.Data.AddObservatoryReadings(waitingSurvey.ObservatoryStationId, readings);
                                            if (!readings.Any())
                                            {                                                
                                                if(UpdateAndSaveWaitingSurveyStatus(waitingSurvey, correctedSurvey))
                                                {
                                                    isSaveWell = true;
                                                }
                                                continue;
                                            }                                           
                                            if (ReprocessCorrectedSurvey(waitingSurvey, correctedSurvey,true) && !IsCorrectedSurveyWaitObs(correctedSurvey))
                                            {
                                                correctedSurveyIdsProcessed.Add(correctedSurvey.Id);
                                                deleteWaitObservatoryCorrectedSurveys.Add(waitingSurvey);
                                                isSaveWell = true;
                                            }
                                        }
                                        else
                                        {
                                            deleteWaitObservatoryCorrectedSurveys.Add(waitingSurvey);
                                        }
                                    }
                                    else
                                    {
                                        deleteWaitObservatoryCorrectedSurveys.Add(waitingSurvey);
                                    }
                                }
                                if (isSaveWell)
                                {
                                    SaveWell(well.Data, correctedSurveyIdsProcessed);                               
                                }
                                DeleteWaitObservatoryCorrectedSurveyRecord(deleteWaitObservatoryCorrectedSurveys);
                            }
                            else
                            {
                                deleteWaitObservatoryCorrectedSurveys.AddRange(result.Data.Where(w => w.WellId == wellId).ToList());
                                DeleteWaitObservatoryCorrectedSurveyRecord(deleteWaitObservatoryCorrectedSurveys);
                            }
                        }
                    }
                }
                catch (System.OperationCanceledException)
                {
                    break;//terminate when cancel 
                }
                catch (Exception ex)
                {
                    LogException(ex, "wait observatory processing exception.");//continue to ignore exception                    
                }
                if (cancellationToken.WaitHandle.WaitOne(CheckInterval)) break;
            }
            _tokenSource = null;
        }

        internal bool UpdateAndSaveWaitingSurveyStatus(WaitObservatoryCorrectedSurvey waitingSurvey, CorrectedSurvey correctedSurvey)
        {
            MxSSurveyStatus surveyStatus = correctedSurvey.SurveyStatus;
            var waitTimeSpan = waitingSurvey.ReserveTime - correctedSurvey.CalculationDateTime;
            DateTime? reserveTime = null;
            if (waitTimeSpan.TotalSeconds > Constants.LevelThreeWaitObservatoryTime)
            {
                reserveTime= DateTime.UtcNow.AddSeconds(Constants.LastCheckObservatoryTimeSpan);
                UpdateCorrectedSurveyStatus(correctedSurvey, MxSSurveyStatus.WaitObsOver20Minutes);
            }
            if (waitTimeSpan.TotalSeconds > Constants.LevelTwoWaitObservatoryTime && waitTimeSpan.TotalSeconds <= Constants.LevelThreeWaitObservatoryTime)
            {
                reserveTime = DateTime.UtcNow.AddSeconds(Constants.LevelThreeCheckObservatoryTimeSpan);
                UpdateCorrectedSurveyStatus(correctedSurvey, MxSSurveyStatus.WaitObsOver10Minutes);
            }
            if (waitTimeSpan.TotalSeconds > Constants.LevelOneWaitObservatoryTime && waitTimeSpan.TotalSeconds <= Constants.LevelTwoWaitObservatoryTime)
            {
                reserveTime = DateTime.UtcNow.AddSeconds(Constants.LevelTwoCheckObservatoryTimeSpan);
                UpdateCorrectedSurveyStatus(correctedSurvey, MxSSurveyStatus.WaitObsOver5Minutes);
            }
            if (waitTimeSpan.TotalSeconds <= Constants.LevelOneWaitObservatoryTime)
            {
                reserveTime= DateTime.UtcNow.AddSeconds(Constants.LevelOneCheckObservatoryTimeSpan);
            }
            var observatoryTime = correctedSurvey.GetQueryObservatoryReadingDateTime();
            waitingSurvey.UpdateObsTime(reserveTime, observatoryTime);
            _serverWellService.UpdateSurveysWaitingToBeProcessed(new List<WaitObservatoryCorrectedSurvey>() { waitingSurvey });
            if(surveyStatus != correctedSurvey.SurveyStatus)
            {
                return true;
            }
            return false;
        }

        internal virtual void InvokeProcessCorrectedSurveyWorkflow(CorrectedSurvey correctedSurvey,bool isWaitObs = false)
       {
            MxSProcessingOptions processingOptions = new MxSProcessingOptions();
            processingOptions.IsProcessMSA = true;
            processingOptions.RunASA = true;
            processingOptions.ProcessingCaller = MxSSurveyProcessCaller.MaxSurveyServer;

            correctedSurvey.SurveyStatus = MxSSurveyStatus.New;
            correctedSurvey.SetState(MxSState.Modified);
            correctedSurvey.ErrorMessage = string.Empty;
            _surveyProcessor.ProcessSurveys(new List<CorrectedSurvey>() { correctedSurvey }, processingOptions);
        }

        internal bool SaveWell(Well well, List<Guid> correctedSurveyIds)
        {
            RoundHelper.CorrectAzimuth(well);

            if (well != null)
            {
                if (correctedSurveyIds != null && correctedSurveyIds.Any())
                {
                    List<CorrectedSurvey> correctedSurveys = well.AllCorrectedSurveys.Where(s => correctedSurveyIds.Contains(s.Id)).ToList();
                    if (correctedSurveys != null && correctedSurveyIds.Any())
                    {
                        _surveyProcessor.RunASAAction(correctedSurveys, true);
                    }
                }
            }

            var responseWell = _serverWellService.SaveWell(well);
            //PurgeContext();
            //BroadcastWellChange(well.Id, correctedSurveyIds,true);
            return responseWell != null ? responseWell.Success : false;
        }

        //TODO: Suhail - Need to remove once reviewed
        //private void BroadcastWellChange(Guid wellId, List<Guid> correctedSurveyIds,bool isBrodCast = false)
        //{
        //    var resultObject = BroadcastWell(wellId, correctedSurveyIds, isBrodCast);
        //}

        //private ResultObject BroadcastWell(Guid wellId, List<Guid> correctedSurveyIds,bool isBroadCast = false)
        //{
        //    var result = new ResultObject<List<ObservatoryReading>>();
        //    try
        //    {
        //        ResultObject<Well> wellResult = _serverWellService.GetWell(wellId);
        //        if (wellResult.Success && wellResult.Data != null)
        //        {
        //            if (correctedSurveyIds != null && correctedSurveyIds.Any())
        //            {
        //                List<CorrectedSurvey> correctedSurveys = wellResult.Data.AllCorrectedSurveys.Where(s => correctedSurveyIds.Contains(s.Id)).ToList();
        //                if (correctedSurveys != null && correctedSurveyIds.Any())
        //                {
        //                    _surveyProcessor.RunASAAction(correctedSurveys, isBroadCast);
        //                }
        //                _serverWellService.SaveWell(wellResult.Data, MxSSaveCallerEnum.Agent);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var errorMsg = $"exception on BroadcastWellChange {wellId}";
        //        result.AddMessageWithException(errorMsg, ex);
        //    }
        //    return result;
        //}

        internal void UpdateCorrectedSurveyStatus(CorrectedSurvey correctedSurvey, MxSSurveyStatus status)
        {
            if (correctedSurvey.SurveyStatus != status)
            {
                Log(string.Format("{0} try to update  survey:{1} of well:{2} to  {3}", WaitObservatoryFlag, correctedSurvey.Id, correctedSurvey.Run.Well.Id, status));
                correctedSurvey.SurveyStatus = status;
            }
        }

        internal bool IsCorrectedSurveyWaitObs(CorrectedSurvey correctedSurvey)
        {
            return correctedSurvey != null &&
                (
                    correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObs ||
                    correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver5Minutes ||
                    correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver10Minutes ||
                    correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver20Minutes
                );
        }

        internal CorrectedSurvey GetCorrectedSurvey(WaitObservatoryCorrectedSurvey waitingSurvey, Well well)
        {
            var existingCorrectedSurveys = well.AllCorrectedSurveys;
            var correctedSurvey = existingCorrectedSurveys.FirstOrDefault(item => item.Id == waitingSurvey.CorrectedSurveyId);
            return correctedSurvey;
        }

        internal void DeleteWaitObservatoryCorrectedSurveyRecord(List<WaitObservatoryCorrectedSurvey> records)
        {
            //foreach (WaitObservatoryCorrectedSurvey record in records)
            //    record.Delete();// ToDo : need to ask Kiran sir   
            _serverWellService.SaveSurveysWaitingToBeDeleted(records);
        }

        internal bool CanProcessWell(Well well)
        {
            return well != null && (well.Status == MxSWellStatus.Active ||
                     well.Status == MxSWellStatus.PendingReview ||
                     well.Status == MxSWellStatus.PreSpud);
        }

        internal ResultObject<Well> GetWell(Guid id)
        {
            return _serverWellService.GetWell(id);
        }

        internal bool ReprocessCorrectedSurvey(WaitObservatoryCorrectedSurvey record, CorrectedSurvey correctedSurvey,bool isWaitObs = false)
        {
            if (correctedSurvey != null)
            {
                DeletePreviousCorrectedSurveyValues(correctedSurvey);
                InvokeProcessCorrectedSurveyWorkflow(correctedSurvey, isWaitObs);
                return true;
            }
            else
            {
                return false;
            }
        }

        internal List<ObservatoryReading> GetObservatoryReadings(WaitObservatoryCorrectedSurvey waitingSurvey, CorrectedSurvey correctedSurvey)
        {
            //  var observatoryStation = _observatoryService.GetBgsObservatoryStationWithoutReadings(record.ObservatoryStationId).Data;
            var startTime = correctedSurvey.GetQueryObservatoryReadingDateTime().AddMinutes(-Constants.RangeObservatoryTime);
            var endTime = correctedSurvey.GetQueryObservatoryReadingDateTime().AddMinutes(Constants.RangeObservatoryTime);
            var observatoryReadingsResult = _observatoryService.GetBgsObservatoryReadings(waitingSurvey.ObservatoryStationId, startTime, endTime);
            if (observatoryReadingsResult.Success)
            { 
                return observatoryReadingsResult.Data;
            }
            //ensure we do not return null.
            return new List<ObservatoryReading>();

        }

        private List<WaitObservatoryCorrectedSurvey> SortwaitObservatoryCorrectedSurveys(List<WaitObservatoryCorrectedSurvey> waitObservatoryCorrectedSurveys, List<CorrectedSurvey> sortedCorrectedSurveys)
        {
            var matchedCorrectedSurveysIds = sortedCorrectedSurveys.Where(x => waitObservatoryCorrectedSurveys.Any(y => y.CorrectedSurveyId == x.Id)).OrderBy(x => x.Depth).Select(x => x.Id).ToList();
            var sortedWaitObservatoryCorrectedSurveys = waitObservatoryCorrectedSurveys.OrderBy(x => matchedCorrectedSurveysIds.IndexOf(x.Id)).ToList();
            return sortedWaitObservatoryCorrectedSurveys;
        }

        internal void DeletePreviousCorrectedSurveyValues(CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey!= null && correctedSurvey.Values != null)
                //foreach (var value in correctedSurvey.Values)
                //{
                //    // value.Delete();  // need to ask kiran sir
                //}
                correctedSurvey.Values.Clear();

        }

        private void LogException(Exception ex, string message = null)
        {
            if (string.IsNullOrEmpty(message))
                message = ex.FormatException();
            else
                message = string.Format("{0}\n    {1}", message, ex.FormatException());
            _maxSurveyLogger.LogCritical(message);
        }

        private void Log(string message)
        {
            _maxSurveyLogger.LogInformation(message);
        }

        public void Dispose()
        {
            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }
        }

        public void Stop()
        {

            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }

        }

    }
}
