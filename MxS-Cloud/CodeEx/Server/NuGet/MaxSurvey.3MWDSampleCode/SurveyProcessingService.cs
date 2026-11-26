using System;
using System.Threading;
using System.Collections.Generic;
using MaxSurvey.ThirdPartyMWD.Models;
using System.Threading.Tasks;

namespace MaxSurvey.ThirdPartyMWD
{
    public class SurveyProcessingService
    {
        private bool _notificationReceived = false;
        private string _monitoredFileName = String.Empty;
        private NewWellDataDelegate _newWellDataDelegate = null;
        public delegate void NewWellDataDelegate(ThirdPartyWell well);
        private MaxSurveyServices _maxSurveyServices = new MaxSurveyServices();

        public async Task<bool> Initialize(MxSConnectionCredentials mxSConnectionCredentials, string monitoredFileName, NewWellDataDelegate newWellDataDelegate)
        {
            _monitoredFileName = monitoredFileName;
            _newWellDataDelegate = newWellDataDelegate;
            if (!string.IsNullOrEmpty(_monitoredFileName))
            {
                return await _maxSurveyServices.Initialize(mxSConnectionCredentials, NotificationHandlerDelegate);
            }
            return false;
        }

        public async void ProcessFile()
        {
            if (!string.IsNullOrEmpty(_monitoredFileName) && _maxSurveyServices.IsConnected())
            {
                ResultObject<List<ThirdPartyWell>> thirdPartyWellList = await  _maxSurveyServices.GetWellList();
                if (thirdPartyWellList.Success)
                {
                    ResultObject<ThirdPartyWell> thirdPartyWell = await _maxSurveyServices.GetWell(thirdPartyWellList.Data[0].Id);
                    if (thirdPartyWell.Success && thirdPartyWell.Data != null)
                    {
                        Console.WriteLine("The well data is received for the well Name: " + thirdPartyWellList.Data[0].WellName + " & id: "+ thirdPartyWellList.Data[0].Id);
                        ResultObject<ImportSurveyResult> importedSurveyResult = await _maxSurveyServices.ParseExcelData(thirdPartyWellList.Data[0].Id, _monitoredFileName);
                        if (importedSurveyResult.Success)
                        {
                            UpdateSurveySelection(importedSurveyResult);
                            ProcessSurveys(thirdPartyWellList.Data[0], importedSurveyResult);
                        }
                        else
                        {
                            throw new Exception($"Failed to parse data from excel. {Environment.NewLine} {importedSurveyResult.Message}");
                        }
                    }
                    else
                    {
                        throw new Exception("Failed to get the well data of well Id: " + thirdPartyWellList.Data[0].Id);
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
            //Remove surveys that need not be processed
        }

        private async void ProcessSurveys(ThirdPartyWell thirdPartyWell, ResultObject<ImportSurveyResult> processSurveyResult)
        {
            ResultObject submitSurveyResults = await _maxSurveyServices.ProcessSurveys(thirdPartyWell.Id, processSurveyResult.Data);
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
            ResultObject<List<ThirdPartyWell>> thirdPartyWell = await _maxSurveyServices.GetWellList();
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
