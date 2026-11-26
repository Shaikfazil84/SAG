using System;
using System.Threading;
using System.Collections.Generic;
using MaxSurvey.ThirdPartyIFS.Models;
using System.Threading.Tasks;
using MaxSurvey.ThirdPartyIFS;

namespace MaxSurvey.IFSSampleCode
{
    public class IfsSurveyProcessingService
    {
        private bool _notificationReceived = false;
        private string _monitoredFileName = String.Empty;
        private NewWellDataDelegate _newWellDataDelegate = null;
        public delegate void NewWellDataDelegate(ThirdPartyWell well);
        private MaxSurveyIfsServices _maxSurveyIfsServices = new MaxSurveyIfsServices();

        public async Task<bool> Initialize(MxSConnectionCredentials mxSConnectionCredentials, string monitoredFileName, NewWellDataDelegate newWellDataDelegate)
        {
            _monitoredFileName = monitoredFileName;
            _newWellDataDelegate = newWellDataDelegate;
            if (!string.IsNullOrEmpty(_monitoredFileName))
            {
                return await _maxSurveyIfsServices.Initialize(mxSConnectionCredentials, NotificationHandlerDelegate);
            }
            return false;
        }

        public async void ProcessFile()
        {
            if (!string.IsNullOrEmpty(_monitoredFileName) && _maxSurveyIfsServices.IsConnected())
            {
                ResultObject<List<ThirdPartyWell>> thirdPartyWellList = await _maxSurveyIfsServices.GetWellList();
                if (thirdPartyWellList.Success)
                {
                    ThirdPartyWell well = thirdPartyWellList.Data[0];
                    Console.WriteLine("The well data is received for the well Name: " + well.WellName + " & id: " + well.Id);

                    // IFS requires at least 2 MWD surveys on the well before processing
                    ResultObject<ThirdPartyWell> wellDetail = await _maxSurveyIfsServices.GetWell(well.Id);
                    if (!wellDetail.Success || wellDetail.Data == null)
                    {
                        throw new Exception($"Failed to get well details for well Id: {well.Id}. {wellDetail.Message}");
                    }

                    int mwdSurveyCount = wellDetail.Data.RawSurveys?.Rows?.Count ?? 0;
                    if (mwdSurveyCount < 2)
                    {
                        throw new Exception($"IFS processing requires at least 2 MWD surveys on the well. Well '{well.WellName}' currently has {mwdSurveyCount}. Please submit MWD surveys first using the MWD Third-Party API.");
                    }

                    Console.WriteLine($"Well has {mwdSurveyCount} MWD surveys - proceeding with IFS processing.");

                    // The IFS run/session for the well needs to be resolved before parsing/submitting
                    ResultObject<ThirdPartyIfsResult> ifsResult = await _maxSurveyIfsServices.GetIfsResult(well.Id);
                    if (!ifsResult.Success || ifsResult.Data == null || ifsResult.Data.Runs == null || ifsResult.Data.Runs.Count == 0)
                    {
                        throw new Exception($"Failed to get an IFS run for well Id: {well.Id}. {ifsResult.Message}");
                    }

                    ThirdPartyIfsRunOption selectedRun = ifsResult.Data.Runs.Find(r => r.RunId == ifsResult.Data.SelectedRunId) ?? ifsResult.Data.Runs[0];

                    ResultObject<ImportSurveyResult> importedSurveyResult = await _maxSurveyIfsServices.ParseIfsExcelData(well.Id, _monitoredFileName, selectedRun.SessionId);
                    if (importedSurveyResult.Success)
                    {
                        UpdateSurveySelection(importedSurveyResult);
                        ProcessSurveys(well, selectedRun, importedSurveyResult);
                    }
                    else
                    {
                        throw new Exception($"Failed to parse data from excel. {Environment.NewLine} {importedSurveyResult.Message}");
                    }
                }
                else
                {
                    throw new Exception($"Failed to get well: Error Description {thirdPartyWellList.Message}");
                }
            }
            else
            {
                throw new Exception("Please call Initialize method before requesting for processing");
            }
        }

        private void UpdateSurveySelection(ResultObject<ImportSurveyResult> importedSurveyResult)
        {
            //Remove surveys that need not be processed (e.g. rows already marked as duplicates)
        }

        private async void ProcessSurveys(ThirdPartyWell thirdPartyWell, ThirdPartyIfsRunOption selectedRun, ResultObject<ImportSurveyResult> processSurveyResult)
        {
            ResultObject submitSurveyResults = await _maxSurveyIfsServices.SubmitIfsSurveys(thirdPartyWell.Id, selectedRun.RunId, processSurveyResult.Data);
            if (submitSurveyResults.Success)
            {
                while (true)
                {
                    Thread.Sleep(1000);
                    if (_notificationReceived)
                    {
                        _notificationReceived = false;
                        break;
                    }
                }
            }
            else
            {
                throw new Exception($"Failed to submit the surveys: {Environment.NewLine}{submitSurveyResults.Message}");
            }
        }

        private async void NotificationHandlerDelegate(Guid wellId)
        {
            ResultObject<List<ThirdPartyWell>> thirdPartyWell = await _maxSurveyIfsServices.GetWellList();
            if (thirdPartyWell.Success && thirdPartyWell.Data != null)
            {
                if (_newWellDataDelegate != null)
                {
                    _newWellDataDelegate(thirdPartyWell.Data[0]);
                }
            }
            else
            {
                if (_newWellDataDelegate != null)
                {
                    _newWellDataDelegate(null);
                }
            }
            _notificationReceived = true;
        }
    }
}
