using System;
using System.Collections.Generic;
using System.Threading;
using Halliburton.INSITE.ClassAdi;
using Microsoft.Extensions.Logging;
using Sperry.SurveyCombiner.ADI.Processor.Common.Constants;
using Sperry.SurveyCombiner.ADI.Processor.Common.Helpers;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.ADI.Processor.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.DataReader
{
    public class AdiDataProvider : IAdiDataProvider
    {
        private readonly ILogger _logger;
        private readonly IAdiUnitConverter _adiUnitConverter;

        private List<string> records = new List<string>() { "Survey", "Survey Disabled"};

        public AdiDataProvider(ILoggerFactory loggerFactory, IAdiUnitConverter adiUnitConverter)
        {
            _logger = loggerFactory.CreateLogger<AdiDataProvider>();
            _adiUnitConverter = adiUnitConverter;
        }
        
        public DatabaseWellsInformation GetDatabaseWellList(DatabaseServerInfo databaseServerInfo)
        {
            DatabaseWellsInformation databaseWellsInformation = new DatabaseWellsInformation();

            try
            {
                using (AdiDB adiConnection = AdiDBHelper.CreateAdiConnection(databaseServerInfo))
                {
                    if (adiConnection != null && adiConnection.IsConnected())
                    {
                        List<string> wellList = adiConnection.QueryWellList();
                        if (wellList != null && wellList.Count > 0)
                        {
                            databaseWellsInformation.ActiveWell = adiConnection.CurrentWell;
                            databaseWellsInformation.ActiveRun = adiConnection.CurrentRun;

                            foreach (string well in wellList)
                            {
                                WellInformation wellInformation = new WellInformation()
                                {
                                    WellId = well
                                };

                                List<string> runList = adiConnection.QueryRunList(well, false);
                                if (runList != null && runList.Count > 0)
                                {
                                    foreach (var run in runList)
                                    {
                                        RunInformation runInformation = new RunInformation()
                                        {
                                            Run = run
                                        };

                                        foreach(var record in records)
                                        {
                                            RecordInformation recordInformation = new RecordInformation()
                                            {
                                                Record = record
                                            };

                                            List<string> descriptions = adiConnection.QueryRecDesc(well, run, record);
                                            if(descriptions == null || descriptions.Count == 0)
                                            {
                                                descriptions = new List<string> { "Realtime" };
                                            }
                                            else
                                            {
                                                if (descriptions.Contains("Realtime"))
                                                {
                                                    descriptions.Remove("Realtime");
                                                    descriptions.Insert(0, "Realtime");
                                                }
                                                else
                                                {
                                                    descriptions.Insert(0, "Realtime");
                                                }
                                            }

                                            recordInformation.Descriptions.AddRange(descriptions);
                                            runInformation.PrimaryRecordInformation.Add(recordInformation);
                                            runInformation.SecondaryRecordInformation.Add(recordInformation);
                                            runInformation.ResultRecordInformation.Add(recordInformation);
                                        }
                                        wellInformation.RunInformation.Add(runInformation);
                                    }
                                }

                                databaseWellsInformation.Wells.Add(wellInformation);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex.Message);
                throw ex;
            }
            return databaseWellsInformation;
        }

        public MemoryProcessResponse GetMemoryProcessInputs(MemoryProcessPayload processPayload)
        {
            MemoryProcessResponse memoryProcessResponse = new MemoryProcessResponse();
            try
            {
                using (AdiDB adiConnection = AdiDBHelper.CreateAdiConnection(processPayload.DatabaseServerInfo))
                {
                    if(adiConnection != null && adiConnection.IsConnected())
                    {
                        WellRunIdentifier wellRunIdentifier = processPayload.WellRunIdentifier;
                        string server = processPayload.DatabaseServerInfo.ServerName;
                        string wellId = wellRunIdentifier.WellId;

                        memoryProcessResponse.WellRunIdentifier = wellRunIdentifier;
                        string key = "";
                        if (processPayload.PrimaryRecordInfo != null)
                        {
                            key = wellRunIdentifier.WellId + "|" + wellRunIdentifier.RunNumber + "|" + processPayload.PrimaryRecordInfo.Record + "|" +
                                                             processPayload.PrimaryRecordInfo.Description;

                            memoryProcessResponse.PrimarySurveyInputs.AddRange(GetAllInputsSurveys(GetRows(key, server, wellId, adiConnection)));
                        }

                        if (processPayload.SecondaryRecordInfo != null)
                        {
                            key = wellRunIdentifier.WellId + "|" + wellRunIdentifier.RunNumber + "|" + processPayload.SecondaryRecordInfo.Record + "|" +
                                                             processPayload.SecondaryRecordInfo.Description;

                            memoryProcessResponse.SecondarySurveyInputs.AddRange(GetAllInputsSurveys(GetRows(key, server, wellId, adiConnection)));
                        }

                        if (processPayload.ResultRecordInfo != null)
                        {
                            key = wellRunIdentifier.WellId + "|" + wellRunIdentifier.RunNumber + "|" + processPayload.ResultRecordInfo.Record + "|" +
                                                             processPayload.ResultRecordInfo.Description;

                            memoryProcessResponse.ResultSurveyInputs.AddRange(GetAllInputsSurveys(GetRows(key, server, wellId, adiConnection)));
                        }

                        memoryProcessResponse.MeasurementUnit.DepthUnit = _adiUnitConverter.GetDisplayUnit(SurveyDataConstants.DepthVarName);
                        memoryProcessResponse.MeasurementUnit.AzimuthUnit = _adiUnitConverter.GetDisplayUnit(SurveyDataConstants.AzimuthVarName);
                        memoryProcessResponse.MeasurementUnit.InclinationUnit = _adiUnitConverter.GetDisplayUnit(SurveyDataConstants.InclinationVarName);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex.Message);
                throw ex;
            }
            return memoryProcessResponse;
        }

        private List<Survey> GetAllInputsSurveys(List<DataPacket> data)
        {
            if (data.Count > 0)
            {   
                List<Survey> surveys = new List<Survey>();

                foreach (DataPacket packet in data)
                {
                   surveys.Add(GetSurveyData(packet));
                }
                return surveys;
            }
            return new List<Survey>();
        }

        private Survey GetSurveyData(DataPacket data)
        {
            Survey survey = new Survey();

            if (data.DataRow.ContainsKey(SurveyDataConstants.DateTimeVarName) && data.DataRow[SurveyDataConstants.DateTimeVarName] != null)
            {
                survey.DateTime = Convert.ToDateTime(data.DataRow[SurveyDataConstants.DateTimeVarName]);
            }

            if (data.DataRow.ContainsKey(SurveyDataConstants.DepthVarName) && data.DataRow[SurveyDataConstants.DepthVarName] != null)
            {
                survey.Depth = Convert.ToDouble(data.DataRow[SurveyDataConstants.DepthVarName]);
            }

            if (data.DataRow.ContainsKey(SurveyDataConstants.AzimuthVarName) && data.DataRow[SurveyDataConstants.AzimuthVarName] != null)
            {
                survey.Azimuth = Convert.ToDouble(data.DataRow[SurveyDataConstants.AzimuthVarName]);
            }

            if (data.DataRow.ContainsKey(SurveyDataConstants.InclinationVarName) && data.DataRow[SurveyDataConstants.InclinationVarName] != null)
            {
                survey.Inclination = Convert.ToDouble(data.DataRow[SurveyDataConstants.InclinationVarName]);
            }

            return survey;
        }

        private List<DataPacket> GetRows(string databaseKey, string server, string wellId, AdiDB adiConnection)
        {
            try
            {
                AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                return GetRowsFromDataset(databaseKey, server, wellId, adiKey, adiConnection);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Get rows from database failed: {ex.Message}");

            }
            return new List<DataPacket>();
        }

        private AdiBasePrimaryKey GetAdiPrimaryKey(string databaseKey)
        {
            string[] splitKeys = databaseKey.Split('|');
            AdiBasePrimaryKey adiKey = null;
            if (splitKeys.Length == 4)
            {
                adiKey = new AdiBasePrimaryKey
                {
                    Well = splitKeys[0],
                    Run = splitKeys[1],
                    RecordName = splitKeys[2],
                    Description = splitKeys[3]
                };
            }

            return adiKey;
        }

        private List<DataPacket> GetRowsFromDataset(string databaseKey, string server, string wellId, AdiBasePrimaryKey adiKey, AdiDB adiConnection)
        {
            if (adiConnection.IsConnected())
            {
                AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
                using (AdiDataSet ds = new AdiDataSet(adiConnection, adiKey, openMode, true, false, true))
                {
                    Dictionary<string, int> variableList = GetVariableIndexes(ds);
                    return ReadRows(databaseKey, server, wellId, adiKey, ds, variableList, adiConnection);
                }
            }
            return new List<DataPacket>();
        }

        private Dictionary<string, int> GetVariableIndexes(AdiDataSet dataset)
        {
            Dictionary<string, int> variableList = new Dictionary<string, int>();
            foreach (AdiVariable adiVar in dataset.VariableList)
            {
                variableList.Add(adiVar.Name, dataset.GetVariableIndex(adiVar.Name));
            }
            return variableList;
        }

        private List<DataPacket> ReadRows(string databaseKey, string server, string wellId, AdiBasePrimaryKey adiKey, AdiDataSet ds, Dictionary<string, int> variableList, AdiDB adiConnection)
        {
            List<DataPacket> rows = new List<DataPacket>();
            ds.BagDataMode = true;
            for (int r = 0; r < 3; r++) //re-try database reads 
            {
                if (ds.Open() || ds.ReOpen())
                {
                    int rowsRead = 0;
                    ds.AllocateBitFieldsAndBuffers(1024);
                    while (ds.Read(1024, ref rowsRead))
                    {
                        for (int i = 0; i < rowsRead; i++)
                        {
                            rows.Add(GetDataPacket(databaseKey, server, wellId, ds, variableList, i));
                        }
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                    break;
                }
                else
                {
                    int recordCount = adiConnection.QueryPKMatchCount(adiKey);
                    if (recordCount <= 0)
                    {
                        break;
                    }
                    else
                    {
                        Thread.Sleep(100);
                    }
                }
            }
            return rows;
        }

        private DataPacket GetDataPacket(string databaseKey, string server, string wellId, AdiDataSet ds, Dictionary<string, int> variableList,
          int bufferIndex)
        {
            DataPacket packet = new DataPacket();
            packet.ServerName = server;
            packet.WellID = wellId;
            packet.Key = databaseKey;
            packet.DataRow = new Dictionary<string, object>();
            foreach (string varname in variableList.Keys)
            {
                object value = null;
                if (ds.GetVariantValue(ref value, variableList[varname], bufferIndex))
                    packet.DataRow.Add(varname, value);
            }
            return packet;
        }
    }
}
