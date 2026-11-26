using Energistics.DataAccess.WITSML141;
using Energistics.DataAccess.WITSML141.ReferenceData;
using Newtonsoft.Json;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using Sperry.Witsml.Service.Enums;
using Sperry.Witsml.Service;
using Sperry.Witsml.Service.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Sperry.Survey.QC.Witsml.DataProvider;
using Newtonsoft.Json.Converters;
using Sperry.Survey.QC.WITSML.Services;
using Sperry.Witsml.Service.CustomDataModels;
using System.IO;
using System.Xml.Serialization;

namespace Sperry.Survey.QC.Witsml.Services
{
    public class JobManagerService : IJobManagerService
    {
        private const int ProcessTimePeriod = 2 * 60 * 1000;
        private const int SimulationTimePeriod = 1 * 60 * 1000;
        private IWitsmlConnectionInfoManager _witsmlConnectionInfoManager;
        private IServerCommunicator _serverCommunicator;
        private IWitsmlModelTranslator _witsmlModelTranslator;
        private IProcessPayloadStateManager _processPayloadStateManager;
        private Timer _timer;
        private SimulationService _simulationService = null;
        private bool _createLogFiles = true;
        private const double MdMatchTolerance = 0.01;

        public JobManagerService(IWitsmlConnectionInfoManager witsmlConnectionInfoManager,
                                        IWitsmlModelTranslator witsmlModelTranslator,
                                        IServerCommunicator serverCommunicator,
                                        IProcessPayloadStateManager processPayloadStateManager,
                                        ApplicationConfiguration applicationConfiguration)
        {
            _witsmlConnectionInfoManager = witsmlConnectionInfoManager;
            _serverCommunicator = serverCommunicator;
            _witsmlModelTranslator = witsmlModelTranslator;
            _processPayloadStateManager = processPayloadStateManager;
            if (applicationConfiguration.IsSimulation)
            {
                Serilog.Log.Error($"Running in simulation mode");
                _simulationService = new SimulationService(_serverCommunicator, processPayloadStateManager);
            }
            else
            {
                Serilog.Log.Error($"Running in realtime mode");
            }
        }

        #region InterfaceImplementation

        public bool StartProcessing()
        {
            StopTimer();
            if (_witsmlConnectionInfoManager.IsActiveWitsmlConnectionValid())
            {
                lock (_lock)
                {
                    if (_simulationService == null)
                    {
                        _timer = new Timer(ProcessSurveysFromWell, null, 1000, ProcessTimePeriod);
                    }
                    else
                    {
                        _timer = new Timer(ProcessSurveysFromWell, null, 1000, SimulationTimePeriod);
                    }
                    return true;
                }
            }
            return false;
        }

        public bool StopProcessing()
        {
            StopTimer();
            return true;
        }

        public bool IsSimulationMode()
        {
            return _simulationService != null;
        }

        #endregion InterfaceImplementation

        #region SupportMethods

        private void StopTimer()
        {
            lock (_lock)
            {
                if (_timer != null)
                {
                    try
                    {
                        _timer.Change(int.MaxValue, int.MaxValue);
                        _timer.Dispose();
                        _timer = null;
                    }
                    catch (Exception ex)
                    {
                        Serilog.Log.Error(ex, "An error occurred in StopTimer . Exception: {Message}", ex.Message);
                    }
                }
            }
        }

        private object _lock = new object();
        private void ProcessSurveysFromWell(object state)
        {
            lock (_lock)
            {
                _timer.Change(int.MaxValue, int.MaxValue);
                try
                {
                    if (_simulationService == null)
                    {
                        WitsmlConnectionInfo witsmlConnectionInfo = _witsmlConnectionInfoManager.GetWitsmlConnectionInfo();
                        ISoapConnectionService soapConnectionService = new SoapConnectionService();
                        soapConnectionService.CreateWITSMLConnection(WMLSVersionEnum.WITSML141, witsmlConnectionInfo);
                        WellList wellList = soapConnectionService.GetWellListIds();
                        foreach (Well well in wellList.Well)
                        {
                            WellboreList wellboreList = soapConnectionService.GetWellboreListIds(well.Uid);
                            ProcessConfiguration processConfig  = _serverCommunicator.GetAsync<ProcessConfiguration>(ServerEnum.Server, $"{SurveyQCConstants.ConfigurationManagerControllerRoute}/{SurveyQCConstants.GetProcessConfigurationRoute}").Result;
                            foreach (Wellbore wellbore in wellboreList.Wellbore)
                            {
                                if (processConfig.AllowAllWellbores ||(wellbore.IsActive.HasValue && wellbore.IsActive.Value))
                                {
                                    Serilog.Log.Error($"Active wellbore found {wellbore.Name}");
                                    WellboreInfo wellboreInfo = new WellboreInfo();
                                    List<WellboreSurvey> surveys = new List<WellboreSurvey>();
                                    TrajectoryList trajectoryList = soapConnectionService.GetTrajectoryIds(well.Uid, wellbore.Uid);
                                    List<Energistics.DataAccess.WITSML141.Trajectory> surveyTrajectories = trajectoryList.Trajectory.Where(l => l.Name.Contains("Survey")).ToList();
                                    if (surveyTrajectories != null && surveyTrajectories.Count > 0)
                                    {
                                        Serilog.Log.Error($"surveyTrajectories found for wellbore {wellbore.Name} and survey trajectory count is {surveyTrajectories.Count}");
                                        foreach (Energistics.DataAccess.WITSML141.Trajectory surveyTrajectory in surveyTrajectories)
                                        {
                                            if (surveyTrajectory != null)
                                            {
                                                Serilog.Log.Error($"Getting trajectory data");
                                                TrajectoryList trajectoryData = soapConnectionService.GetTrajectoryData(well.Uid, wellbore.Uid, surveyTrajectory.Uid);
                                                try
                                                {
                                                    CreateWitsmlFeedFile($"{wellbore.Name}_{surveyTrajectory.Name}", trajectoryData);
                                                    Energistics.DataAccess.WITSML141.Trajectory trajectoryFromWitsml = trajectoryData.Trajectory.FirstOrDefault();
                                                    Sperry.Survey.QC.WitsmlDataProvider.Models.Trajectory localTrajectoryModel = GetLocalTrajectoryModel(trajectoryFromWitsml);
                                                    Serilog.Log.Error($"Converted trajectory data");
                                                    WellboreInfo trajectoryWellboreInfo = _witsmlModelTranslator.GetWellboreState(localTrajectoryModel);
                                                    UpdateWellboreInfoWithTrajectory(trajectoryWellboreInfo, ref wellboreInfo);
                                                    WellboreServiceCompanyInfo wellboreServiceCompanyInfo = _witsmlModelTranslator.GetWellboreServiceCompanyInfo(localTrajectoryModel);

                                                    string logKey = "";
                                                    if (!string.IsNullOrEmpty(wellboreServiceCompanyInfo.ServiceCompany.Value))
                                                    {
                                                        if(ServiceCompanyNameMapping.Mapping.ContainsKey(wellboreServiceCompanyInfo.ServiceCompany.Value.ToUpper()))
                                                        {
                                                            logKey = ServiceCompanyNameMapping.Mapping[wellboreServiceCompanyInfo.ServiceCompany.Value.ToUpper()];
                                                        }
                                                        else if(ServiceCompanyNameMapping.Mapping.ContainsKey(surveyTrajectory.Name.ToUpper()))
                                                        {
                                                            logKey = ServiceCompanyNameMapping.Mapping[surveyTrajectory.Name.ToUpper()];
                                                        }
                                                    }
                                                    if (string.IsNullOrEmpty(logKey))
                                                    {
                                                        logKey = $"{surveyTrajectory.Name}_{wellboreServiceCompanyInfo.ServiceCompany.Value}";
                                                    }
                                                    wellboreInfo.ServiceCompanyInfos.Add(logKey, wellboreServiceCompanyInfo);
                                                    Serilog.Log.Error($"Got wellbore data");
                                                    foreach (Energistics.DataAccess.WITSML141.ComponentSchemas.TrajectoryStation trajectoryStation in trajectoryFromWitsml.TrajectoryStation)
                                                    {
                                                        Sperry.Survey.QC.WitsmlDataProvider.Models.TrajectoryStation localTrajectoryStationModel = GetLocalTrajectoryStationModel(trajectoryStation);
                                                        WellboreSurvey newWellboreSurvey = _witsmlModelTranslator.GetWellboreSurvey(localTrajectoryStationModel);
                                                        newWellboreSurvey.LogName.Value = logKey;
                                                        surveys.Add(newWellboreSurvey);
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    Serilog.Log.Error(ex, "An error occurred while ProcessSurveysFromWell. Exception: {Message}", ex.Message);
                                                }
                                            }
                                        }
                                        Serilog.Log.Error($"Got wellbore surveys");
                                        MergeRawSensorDataFromLogs(soapConnectionService, well.Uid, wellbore.Uid, surveys);
                                        ProcessRequestPayload processRequestPayload = new ProcessRequestPayload()
                                        {
                                            WellboreInfo = wellboreInfo,
                                            WellboreSurveys = surveys
                                        };
                                        CreateJsonPayloadFile(wellbore, processRequestPayload);
                                        if (_processPayloadStateManager.AddPayload(processRequestPayload))
                                        {
                                            bool result = _serverCommunicator.PostAsync<bool>(ServerEnum.Server, $"{SurveyQCConstants.ProcessManagerControllerRoute}/{SurveyQCConstants.ProcessRequestRoute}", processRequestPayload).Result;
                                            Serilog.Log.Error($"Sent payload");
                                        }
                                        else
                                        {
                                            Serilog.Log.Error($"Skipped payload as no change");
                                        }
                                    }
                                }
                            }
                        }
                        _createLogFiles = false;
                    }
                    else
                    {
                        _simulationService.SendSurvey();
                    }
                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(ex, "An error occurred while ProcessSurveysFromWell. Exception: {Message}", ex.Message);
                }
                finally
                {
                    _timer.Change(ProcessTimePeriod, ProcessTimePeriod);
                    _timer.Change(SimulationTimePeriod, SimulationTimePeriod);
                }
            }
        }

        //ToDo: Temp Code need to delete
        private void CreateWitsmlFeedFile(string name, TrajectoryList trajectoryData)
        {
            if (_createLogFiles)
            {
                if (trajectoryData != null)
                {
                    if (!Directory.Exists(@"c:\temp\SurveyQCXMLs"))
                    {
                        Directory.CreateDirectory(@"c:\temp\SurveyQCXMLs");
                    }
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(TrajectoryList));
                    using (FileStream fileStream = new FileStream($@"c:\temp\SurveyQCXMLs\{name}_{DateTime.Now.ToString("hh_mm_ss")}.xml", FileMode.CreateNew))
                    {
                        xmlSerializer.Serialize(fileStream, trajectoryData);
                    }
                }
            }
        }

        //ToDo: Temp Code need to delete
        private void CreateJsonPayloadFile(Wellbore wellbore, ProcessRequestPayload processRequestPayload)
        {
            if (!Directory.Exists(@"c:\temp\\SurveyQCPayloads"))
            {
                Directory.CreateDirectory(@"c:\temp\\SurveyQCPayloads");
            }
            Serilog.Log.Error($"Created payload");
            if (_createLogFiles)
            {
                File.WriteAllText($"c:\\temp\\SurveyQCPayloads\\{wellbore.Name}_Payload.Json", JsonConvert.SerializeObject(processRequestPayload, Formatting.Indented));
            }
        }

        private static void UpdateWellboreInfoWithTrajectory(WellboreInfo trajectoryWellboreInfo, ref WellboreInfo wellboreInfo)
        {
            if (string.IsNullOrEmpty(wellboreInfo.WellboreId.Value))
            {
                wellboreInfo.WellboreId.Value = trajectoryWellboreInfo.WellboreId.Value;
            }
            if (string.IsNullOrEmpty(wellboreInfo.WellId.Value))
            {
                wellboreInfo.WellId.Value = trajectoryWellboreInfo.WellId.Value;
            }
            if (string.IsNullOrEmpty(wellboreInfo.CustomerName.Value))
            {
                wellboreInfo.CustomerName.Value = trajectoryWellboreInfo.CustomerName.Value;
            }
            if (!wellboreInfo.Latitude.Value.HasValue)
            {
                wellboreInfo.Latitude.Value = trajectoryWellboreInfo.Latitude.Value;
            }
            if (!wellboreInfo.Longitude.Value.HasValue)
            {
                wellboreInfo.Longitude.Value = trajectoryWellboreInfo.Longitude.Value;
            }
        }

        private Survey.QC.WitsmlDataProvider.Models.TrajectoryStation GetLocalTrajectoryStationModel(Energistics.DataAccess.WITSML141.ComponentSchemas.TrajectoryStation trajectoryStationFromWitsml)
        {
            var converter = new StringEnumConverter();
            string content = JsonConvert.SerializeObject(trajectoryStationFromWitsml, converter);
            return JsonConvert.DeserializeObject<Survey.QC.WitsmlDataProvider.Models.TrajectoryStation>(content);
        }


        private static readonly Dictionary<string, Action<WellboreSurvey, double, string>> RawSensorCurveMap =
            new Dictionary<string, Action<WellboreSurvey, double, string>>(StringComparer.OrdinalIgnoreCase)
            {
                { "GZ",  (survey, value, unit) => { survey.GravAxialRaw.Value = value; survey.GravAxialRaw.ValueUnit = unit; } },
                { "GX",  (survey, value, unit) => { survey.GravTran1Raw.Value = value; survey.GravTran1Raw.ValueUnit = unit; } },
                { "GY",  (survey, value, unit) => { survey.GravTran2Raw.Value = value; survey.GravTran2Raw.ValueUnit = unit; } },
                { "BZM", (survey, value, unit) => { survey.MagAxialRaw.Value = value; survey.MagAxialRaw.ValueUnit = unit; } },
                { "BXM", (survey, value, unit) => { survey.MagTran1Raw.Value = value; survey.MagTran1Raw.ValueUnit = unit; } },
                { "BYM", (survey, value, unit) => { survey.MagTran2Raw.Value = value; survey.MagTran2Raw.ValueUnit = unit; } },
            };

        // Sperry delivers raw sensor channels in the depth-indexed survey log, not in trajectoryStation/rawData.
        private void MergeRawSensorDataFromLogs(ISoapConnectionService soapConnectionService, string wellUid, string wellboreUid, List<WellboreSurvey> surveys)
        {
            try
            {
                List<WellboreSurvey> targets = surveys
                    .Where(survey => survey.MeasuredDepth?.Value.HasValue == true && !survey.GravAxialRaw.Value.HasValue)
                    .ToList();
                if (targets.Count == 0)
                {
                    return;
                }

                string mdUom = targets.Select(survey => survey.MeasuredDepth.ValueUnit).FirstOrDefault(uom => !string.IsNullOrEmpty(uom));
                Energistics.DataAccess.WITSML141.ComponentSchemas.GenericMeasure startIndex =
                    new Energistics.DataAccess.WITSML141.ComponentSchemas.GenericMeasure() { Uom = mdUom, Value = targets.Min(survey => survey.MeasuredDepth.Value.Value) };
                Energistics.DataAccess.WITSML141.ComponentSchemas.GenericMeasure endIndex =
                    new Energistics.DataAccess.WITSML141.ComponentSchemas.GenericMeasure() { Uom = mdUom, Value = targets.Max(survey => survey.MeasuredDepth.Value.Value) };

                LogList depthLogs = soapConnectionService.GetLogListIds(wellUid, wellboreUid, LogIndexType.measureddepth);
                if (depthLogs?.Log == null)
                {
                    return;
                }

                foreach (Energistics.DataAccess.WITSML141.Log depthLog in depthLogs.Log)
                {
                    LogList logData = soapConnectionService.GetDepthBasedLogDataPoints(wellUid, wellboreUid, depthLog.Uid, startIndex, endIndex);
                    Energistics.DataAccess.WITSML141.Log populatedLog = logData?.Log?.FirstOrDefault();
                    if (populatedLog?.LogData == null)
                    {
                        continue;
                    }

                    foreach (Energistics.DataAccess.WITSML141.ComponentSchemas.LogData block in populatedLog.LogData)
                    {
                        ApplyRawSensorCurves(block, populatedLog.NullValue, targets);
                    }
                }

                int filled = targets.Count(survey => survey.GravAxialRaw.Value.HasValue);
                Serilog.Log.Information($"Raw sensor merge for wellbore {wellboreUid}: populated {filled} of {targets.Count} stations");
            }
            catch (Exception ex)
            {
                // Trajectory data is still usable without raw sensors, so never fail the poll over this.
                Serilog.Log.Error(ex, "An error occurred while merging raw sensor data from logs. Exception: {Message}", ex.Message);
            }
        }

        private void ApplyRawSensorCurves(Energistics.DataAccess.WITSML141.ComponentSchemas.LogData block, string nullValue, List<WellboreSurvey> surveys)
        {
            if (block?.Data == null || string.IsNullOrEmpty(block.MnemonicList))
            {
                return;
            }

            string[] mnemonics = block.MnemonicList.Split(',');
            string[] units = (block.UnitList ?? string.Empty).Split(',');

            // The index curve is always the first column of a WITSML log data row.
            Dictionary<int, string> sensorColumns = new Dictionary<int, string>();
            for (int column = 1; column < mnemonics.Length; column++)
            {
                string mnemonic = mnemonics[column].Trim();
                if (RawSensorCurveMap.ContainsKey(mnemonic))
                {
                    sensorColumns[column] = mnemonic;
                }
            }
            if (sensorColumns.Count == 0)
            {
                return;
            }

            foreach (string row in block.Data)
            {
                string[] values = row.Split(',');
                if (values.Length != mnemonics.Length)
                {
                    continue;
                }

                if (!double.TryParse(values[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double depth))
                {
                    continue;
                }

                WellboreSurvey survey = surveys.FirstOrDefault(s => Math.Abs(s.MeasuredDepth.Value.Value - depth) <= MdMatchTolerance);
                if (survey == null)
                {
                    continue;
                }

                foreach (KeyValuePair<int, string> sensorColumn in sensorColumns)
                {
                    string rawValue = values[sensorColumn.Key].Trim();
                    if (rawValue.Length == 0 || rawValue == nullValue)
                    {
                        continue;
                    }
                    if (!double.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        continue;
                    }

                    string unit = sensorColumn.Key < units.Length ? units[sensorColumn.Key].Trim() : null;
                    RawSensorCurveMap[sensorColumn.Value](survey, value, unit);
                }
            }
        }

        private Survey.QC.WitsmlDataProvider.Models.Trajectory GetLocalTrajectoryModel(Energistics.DataAccess.WITSML141.Trajectory trajectoryFromWitsml)
        {
            var converter = new StringEnumConverter();
            string content = JsonConvert.SerializeObject(trajectoryFromWitsml, converter);
            return JsonConvert.DeserializeObject<Survey.QC.WitsmlDataProvider.Models.Trajectory>(content);
        }

        #endregion SupportMethods
    }
}
