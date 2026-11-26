using Energistics.DataAccess.WITSML141;
using Newtonsoft.Json;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.WITSML.Services
{
    public class SimulationService
    {
        private const string PayloadFolderPath = @"c:\Temp\SurveyQC\TestPayloads";
        private List<ProcessRequestPayload> _payloads = new List<ProcessRequestPayload>();
        private IServerCommunicator _serverCommunicator;
        private IProcessPayloadStateManager _processPayloadStateManager;
        private int _totalSurveysToSend = 1;

        public SimulationService(IServerCommunicator serverCommunicator, IProcessPayloadStateManager processPayloadStateManager)
        {
            _serverCommunicator = serverCommunicator;
            _processPayloadStateManager = processPayloadStateManager;
            LoadPayloads();
        }

        public void SendSurvey()
        {
            List<Task<bool>> tasks = new List<Task<bool>>();
            foreach (var payload in _payloads)
            {
                if (payload.WellboreSurveys.Count > _totalSurveysToSend)
                {
                    List<WellboreSurvey> accumulatedSurveys = payload.WellboreSurveys.Take((_totalSurveysToSend * 20) + 1).ToList();
                    ProcessRequestPayload processRequestPayload = new ProcessRequestPayload
                    {
                        WellboreInfo = payload.WellboreInfo,
                        WellboreSurveys = accumulatedSurveys
                    };
                    foreach (WellboreSurvey wellboreSurvey in payload.WellboreSurveys)
                    {
                        string serviceCompanyName = wellboreSurvey.LogName.Value.Trim().Split('_').LastOrDefault();
                        serviceCompanyName = serviceCompanyName?.ToUpper();
                        if (!string.IsNullOrEmpty(serviceCompanyName) && ServiceCompanyNameMapping.Mapping.ContainsKey(serviceCompanyName))
                        {
                            if (payload.WellboreInfo.ServiceCompanyInfos.ContainsKey(wellboreSurvey.LogName.Value) &&
                                !payload.WellboreInfo.ServiceCompanyInfos.ContainsKey(ServiceCompanyNameMapping.Mapping[serviceCompanyName]))
                            {
                                payload.WellboreInfo.ServiceCompanyInfos.Add(ServiceCompanyNameMapping.Mapping[serviceCompanyName], payload.WellboreInfo.ServiceCompanyInfos[wellboreSurvey.LogName.Value]);
                                payload.WellboreInfo.ServiceCompanyInfos.Remove(wellboreSurvey.LogName.Value);
                            }
                            wellboreSurvey.LogName.Value = ServiceCompanyNameMapping.Mapping[serviceCompanyName];
                        }
                        else
                        {
                            string logName = wellboreSurvey.LogName.Value.Trim().Split('_').FirstOrDefault();
                            logName = logName?.ToUpper();
                            if (!string.IsNullOrEmpty(logName) && ServiceCompanyNameMapping.Mapping.ContainsKey(logName))
                            {
                                if (payload.WellboreInfo.ServiceCompanyInfos.ContainsKey(wellboreSurvey.LogName.Value) &&
                                        !payload.WellboreInfo.ServiceCompanyInfos.ContainsKey(ServiceCompanyNameMapping.Mapping[serviceCompanyName]))
                                {
                                    payload.WellboreInfo.ServiceCompanyInfos.Add(ServiceCompanyNameMapping.Mapping[serviceCompanyName], payload.WellboreInfo.ServiceCompanyInfos[wellboreSurvey.LogName.Value]);
                                    payload.WellboreInfo.ServiceCompanyInfos.Remove(wellboreSurvey.LogName.Value);
                                }
                                wellboreSurvey.LogName.Value = ServiceCompanyNameMapping.Mapping[logName];
                            }
                        }
                    }
                    if (_processPayloadStateManager.AddPayload(processRequestPayload))
                    {
                        tasks.Add(_serverCommunicator.PostAsync<bool>(
                            ServerEnum.Server,
                            $"{SurveyQCConstants.ProcessManagerControllerRoute}/{SurveyQCConstants.ProcessRequestRoute}",
                            processRequestPayload));
                    }
                }
            }
            bool[] results = Task.WhenAll(tasks).Result;
            _totalSurveysToSend++;
        }

        private  void LoadPayloads()
        {
            int count = 1;
            if (Directory.Exists(PayloadFolderPath))
            {
                List<string> files = Directory.GetFiles(PayloadFolderPath).ToList();
                Parallel.ForEach(files, file =>
                {
                    ProcessRequestPayload payload = JsonConvert.DeserializeObject<ProcessRequestPayload>(File.ReadAllText(file));
                    if (payload?.WellboreSurveys != null && payload.WellboreSurveys.Any())
                    {
                        lock (_payloads)
                        {
                            _payloads.Add(payload);
                        }
                    }
                });
            }
        }
    }
}
