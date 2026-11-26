using Halliburton.INSITE.ClassAdi;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Common.Constants;
using Microsoft.Extensions.Logging;
using MaxSurvey.Agent.Common.Interfaces;
using System.ComponentModel.Composition;
using MaxSurvey.Agent.Infrastructure.Helpers;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Agent.Common.BroadcastHub;

namespace MaxSurvey.Agent.AdiDataProvider
{
    [Export(typeof(IWellMonitor))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class AdiWellMonitor : IWellMonitor
    {
        private static object _adiConnectionLock = new object();
        private AdiDB _adiConnection;
        private Dictionary<string, AdiRtRecord> _datasetsForRtDataMonitored = new Dictionary<string, AdiRtRecord>();
        private Dictionary<string, int> _datasetsForChangeMonitored = new Dictionary<string, int>();
        private List<string> _recordsToMonitor = new List<string>();
        private string _ifsRecordName = string.Empty;
        private string _ifsDescription = string.Empty;
        private IEventAggregator _eventAggregator;
        private List<string> _monitoredKeys = new List<string>();
        private readonly ILogger<AdiWellMonitor> _logger;
        private List<string> DescriptorRecordList = new List<string>
        {
            "Desc Survey"
        };
        private const int ADI_CHANGE_START_VALUE = 10;
        public const double FEETTOMETRIC = 0.3048;
        private IServerRealtimeService _serverRealtimeservice;
        private const short RETRY_COUNT = 5;

        [ImportingConstructor]
        public AdiWellMonitor(ILoggerFactory loggerFactory, IEventAggregator eventAggregator, IServerRealtimeService serverRealtimeService)
        {
            _logger = loggerFactory.CreateLogger<AdiWellMonitor>();
            _eventAggregator = eventAggregator;
            _serverRealtimeservice = serverRealtimeService;
        }

        public bool IsConnectionActive
        {
            get
            {
                lock (_adiConnectionLock)
                {
                    if (_adiConnection != null)
                    {
                        return _adiConnection.IsConnected();
                    }
                    return false;
                }
            }
        }
        public string ServerName
        {
            get
            {
                lock (_adiConnectionLock)
                {
                    if (_adiConnection != null)
                    {
                        return _adiConnection.Server;
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }

        private string _wellID = "";
        public string WellID
        {
            get { return _wellID; }
        }

        private string _runNumber = "";
        public string RunNumber
        {
            get { return _runNumber; }
        }

        public List<string> GetWellRuns(string wellId)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    return _adiConnection.QueryRunList(wellId, false);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Get run list failed: {ex.Message}");
                }
                return new List<string>();
            }
        }

        public List<string> GetRecordDescriptions(string recordName, string well, string run)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection != null && _adiConnection.IsConnected())
                    {
                        List<AdiBasePrimaryKey> keys = _adiConnection.QueryPKMatches(new AdiBasePrimaryKey
                        {
                            Well = well,
                            Run = run,
                            RecordName = recordName
                        });

                        if (keys != null && keys.Count > 0)
                        {
                            return keys.Select(k => k.Description).Distinct().ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Get record descriptions failed for {recordName} ({well}/{run}): {ex.Message}");
                }
                return new List<string>();
            }
        }

        public List<string> GetRecordNames(string well, string run)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection != null && _adiConnection.IsConnected())
                    {
                        List<AdiBasePrimaryKey> keys = _adiConnection.QueryPKMatches(new AdiBasePrimaryKey
                        {
                            Well = well,
                            Run = run
                        });

                        if (keys != null && keys.Count > 0)
                        {
                            return keys.Select(k => k.RecordName).Distinct().ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Get record names failed for ({well}/{run}): {ex.Message}");
                }
                return new List<string>();
            }
        }

        public List<string> GetVariableNames(string well, string run, string recordName, string description)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection != null && _adiConnection.IsConnected())
                    {
                        AdiBasePrimaryKey adiKey = new AdiBasePrimaryKey
                        {
                            Well = well,
                            Run = run,
                            RecordName = recordName,
                            Description = description
                        };

                        AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, openMode, true, false, true))
                        {
                            Dictionary<string, int> variableList = GetVariableIndexes(ds);
                            return variableList.Keys.ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Get variable names failed for {recordName}/{description} ({well}/{run}): {ex.Message}");
                }
                return new List<string>();
            }
        }

        public List<DataPacket> GetRows(string databaseKey)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                    if (DescriptorRecordList.Contains(adiKey.RecordName))
                    {
                        return GetRowsFromDescriptor(databaseKey, adiKey);
                    }
                    else
                    {
                        return GetRowsFromDataset(databaseKey, adiKey);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Get rows from database failed: {ex.Message}");

                }
                return new List<DataPacket>();
            }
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
            else if (splitKeys.Length == 2)
            {
                adiKey = new AdiBasePrimaryKey
                {
                    Well = WellID,
                    Run = RunNumber,
                    RecordName = splitKeys[0],
                    Description = splitKeys[1]
                };
            }

            return adiKey;
        }
        private List<DataPacket> GetRowsFromDescriptor(string databaseKey, AdiBasePrimaryKey adiKey)
        {
            if (_adiConnection.IsConnected())
            {
                AdiRecord.OpenMode openMode =
                    AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DescriptorMode;
                using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, openMode, true, true, true))
                {
                    AdiBasePrimaryKey adiSourcePriKey = GetPrimaryKeyFromDescriptor(ds);
                    Dictionary<string, int> variableList = new Dictionary<string, int>();
                    if (adiKey != null)
                    {
                        using (AdiDataSet adiSourceDataset =
                            new AdiDataSet(_adiConnection, adiSourcePriKey, AdiRecord.OpenMode.Read))
                        {
                            variableList = GetVariableIndexes(adiSourceDataset);
                            ds.VariableList.AddRange(adiSourceDataset.VariableList);
                        }
                    }
                    return ReadRows(databaseKey, adiSourcePriKey, ds, variableList);
                }
            }
            return new List<DataPacket>();
        }
        private AdiBasePrimaryKey GetPrimaryKeyFromDescriptor(AdiDataSet ds)
        {
            if (ds.RecordName.Equals("Desc Survey"))
            {
                return new AdiBasePrimaryKey
                {
                    Well = WellID,
                    Run = RunNumber,
                    RecordName = "Survey",
                    Description = "Realtime"
                };
            }
            return null;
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
        private List<DataPacket> GetRowsFromDataset(string databaseKey, AdiBasePrimaryKey adiKey)
        {
            if (_adiConnection.IsConnected())
            {
                AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
                using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, openMode, true, false, true))
                {
                    Dictionary<string, int> variableList = GetVariableIndexes(ds);
                    return ReadRows(databaseKey, adiKey, ds, variableList);
                }
            }
            return new List<DataPacket>();
        }
        private List<DataPacket> ReadRows(string databaseKey, AdiBasePrimaryKey adiKey, AdiDataSet ds, Dictionary<string, int> variableList)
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
                            rows.Add(GetDataPacket(databaseKey, ds, variableList, i));
                        }
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                    break;
                }
                else
                {
                    int recordCount = _adiConnection.QueryPKMatchCount(adiKey);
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
        private DataPacket GetDataPacket(string databaseKey, AdiDataSet ds, Dictionary<string, int> variableList,
           int bufferIndex)
        {
            DataPacket packet = new DataPacket();
            packet.ServerName = ServerName;
            packet.WellID = WellID;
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
        private void UpdateProjectionGridSystem(Well well)
        {
            try
            {
                string coordSys = well.ProjectionGridSystem;
                if (!string.IsNullOrWhiteSpace(coordSys) && coordSys.StartsWith("UD:"))
                {
                    string[] sa = coordSys.Split(":".ToCharArray());
                    if (sa.Count() < 3)
                    {
                        double meri = 0.0;
                        if (!double.IsNaN(well.ProjectionCentralMeridian))
                        {
                            meri = well.ProjectionCentralMeridian;
                        }
                        if (meri < 0)
                        {
                            meri += 360.0;
                        }
                        coordSys += ":";
                        coordSys += meri.ToString("000.000");
                        well.ProjectionGridSystem = coordSys;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to update projection grid system: {ex.Message}");
            }
        }
        private string GetMagneticModelName(string fileName)
        {
            if (fileName == null)
            {
                return string.Empty;
            }
            int fileExtPos = fileName.LastIndexOf(".");
            if (fileExtPos >= 0)
            {
                fileName = fileName.Substring(0, fileExtPos);
            }
            if (fileName.IndexOf("HDGM", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                fileName = fileName.Replace("_", "");
            }

            return fileName.ToUpper();
        }
        public Well GetWellData()
        {
            lock (_adiConnectionLock)
            {
                Well well = new Well();
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        well.InsiteWellId = WellID;
                        well.UnitSystem = _adiConnection.UnitSetName.Equals("Metric") ? MxSUnitSystemEnum.Metric : MxSUnitSystemEnum.English;

                        UpdateTimeoffset(well);
                        UpdateQCLimits(well);

                        AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(WellID + "|Well Based|Well Info|");
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {

                                object value = null;
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Well Name", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.Name = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Well Type", AdiVariable.VariableType.VT_USHORT, ""))
                                    {
                                        int wellTypeValue = -1;
                                        if (int.TryParse(value.ToString(), out wellTypeValue))
                                        {
                                            well.WellType = (MxSWellType)(wellTypeValue + 1); // +1 is becuase the index in InSite and MaxSurvey is off by 1.
                                        }
                                        else
                                        {
                                            well.WellType = (MxSWellType)Enum.Parse(typeof(MxSWellType), Convert.ToString(value));
                                        }

                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Region", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.Region = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Rig Name", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.Rig = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Country Name", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.Country = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "District", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.District = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Customer Name", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.Customer = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Field Name", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.FieldName = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Job Number", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.JobNumber = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "API S/N", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.APINumber = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "TimeZone Label", AdiVariable.VariableType.VT_STRING, ""))
                                    {

                                        well.TimeZone = GetTimeZoneByDisplayName(Convert.ToString(value)).DisplayName;
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "TVDss Correctn", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.Elevation = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "North Reference", AdiVariable.VariableType.VT_UINT, ""))
                                    {
                                        int northReference = -1;
                                        if (int.TryParse(value.ToString(), out northReference))
                                        {
                                            if (northReference == 0)
                                            {
                                                well.NorthReference = MxSNorthReference.Magnetic;
                                            }
                                            else if (northReference == 1)
                                            {
                                                well.NorthReference = MxSNorthReference.True;
                                            }
                                            else if (northReference == 2)
                                            {
                                                well.NorthReference = MxSNorthReference.Grid;
                                            }
                                        }
                                        else
                                        {
                                            well.NorthReference = (MxSNorthReference)Enum.Parse(typeof(MxSNorthReference), Convert.ToString(value));
                                        }
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Latitude", AdiVariable.VariableType.VT_DOUBLE, ""))
                                    {
                                        well.Latitude = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Longitude", AdiVariable.VariableType.VT_DOUBLE, ""))
                                    {
                                        well.Longitude = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "UTM Y", AdiVariable.VariableType.VT_DOUBLE, ""))
                                    {
                                        well.Northing = Convert.ToDouble(value) * FEETTOMETRIC;
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "UTM X", AdiVariable.VariableType.VT_DOUBLE, ""))
                                    {
                                        well.Easting = Convert.ToDouble(value) * FEETTOMETRIC;
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Cart Proj Methd", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.ProjectionMethod = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Cart Reference", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.ProjectionReference = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Cart Grid Sys", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.ProjectionGridSystem = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "XYGroup", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.ProjectionGroup = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Cart Coord Desc", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.ProjectionDescription = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Well Head N/S", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.NSDeparture = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Well Head E/W", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.EWDeparture = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Magnetic Model", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.MagneticModel = GetMagneticModelName(Convert.ToString(value));
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Mag Data Date", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.MagneticCalcDate = DateTime.Parse(Convert.ToString(value));
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Magnetic Field", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.BTotal = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Magnetic Dip", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.Dip = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Magnetic Decl", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.Declination = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Mag Data Source", AdiVariable.VariableType.VT_STRING, ""))
                                    {
                                        well.MagDataSource = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Grid Correction", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.GridConvergence = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Centrl Meridian", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.ProjectionCentralMeridian = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                            }
                        }

                        AdiBasePrimaryKey surveyDescriptorKey = GetAdiPrimaryKey(WellID + "|Well Based|Desc Survey|Survey");
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, surveyDescriptorKey, AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                object value = null;
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Azimuth", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.Azimuth = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Depth", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.MeasuredDepth = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "E/W Departure", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.EWDeparture = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "N/S Departure", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.NSDeparture = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "Inclination", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.Inclination = Convert.ToString(value);
                                    }
                                }
                                catch { }
                                try
                                {
                                    if (ds.ReadBagData(ref value, "TVD", AdiVariable.VariableType.VT_FLOAT, ""))
                                    {
                                        well.TVD = Convert.ToDouble(value);
                                    }
                                }
                                catch { }
                            }
                        }

                        UpdateProjectionGridSystem(well);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to get well data: {ex.Message}");
                }
                return well;
            }
        }
        private void UpdateQCLimits(Well well)
        {
            well.IsEnableStaticQc = true;
            well.GtQcLimit = 0.003;
            well.BtQcLimit = 225;
            well.DipQcLimit = 0.25;
            well.BtDipQcLimit = 300;
            well.LowAzimuthQcLimit = 0.01;
            well.HighAzimuthQcLimit = 0.02;
        }

        private static readonly ReadOnlyCollection<TimeZoneInfo> TimeZoneInfos = TimeZoneInfo.GetSystemTimeZones();
        private TimeZoneInfo GetTimeZoneByDisplayName(string timeZone)
        {
            if (string.IsNullOrWhiteSpace(timeZone))
            {
                return TimeZoneInfo.Local;
            }
            var result = TimeZoneInfos.FirstOrDefault(item => item.DisplayName == timeZone);
            return result ?? TimeZoneInfo.Local;
        }
        private void UpdateTimeoffset(Well well)
        {
            try
            {
                DateTime defaultDateTime = DateTime.UtcNow;
                DateTime dateTimeOffset = defaultDateTime;

                DataPacket timePacket = GetLastRow(MxSConstants.TimeDepthRecordName + "|" + MxSConstants.TimeDepthRecordDescription);
                if (timePacket != null)
                {
                    dateTimeOffset = timePacket.RowDataTime ?? defaultDateTime;
                }

                well.TimeOffset = AdjustTimeSpanWithin12(defaultDateTime, dateTimeOffset);
                well.CalculatedTimeOffset = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to update time offset: {ex.Message}");
            }
        }
        public DataPacket GetLastRow(string databaseKey)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                    return GetLastRowFromDataset(databaseKey, adiKey);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to get last row for {databaseKey}: {ex.Message}");
                }
                return new DataPacket();
            }
        }
        private DataPacket GetLastRowFromDataset(string databaseKey, AdiBasePrimaryKey adiKey)
        {
            if (_adiConnection.IsConnected())
            {
                AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
                using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, openMode, true, false, true))
                {
                    Dictionary<string, int> variableList = GetVariableIndexes(ds);
                    return ReadLastRow(databaseKey, adiKey, ds, variableList);
                }
            }
            return null;
        }
        private DataPacket ReadLastRow(string databaseKey, AdiBasePrimaryKey adiKey, AdiDataSet ds, Dictionary<string, int> variableList)
        {
            DataPacket row = null;
            ds.BagDataMode = true;
            for (int r = 0; r < 3; r++) //re-try database reads 
            {
                if (ds.Open() || ds.ReOpen())
                {
                    ds.AllocateBitFieldsAndBuffers(1);
                    ds.SeekToEnd();
                    if (ds.ReadPrevious())
                    {
                        row = GetDataPacket(databaseKey, ds, variableList, 0);
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                    break;
                }
                else
                {
                    int recordCount = _adiConnection.QueryPKMatchCount(adiKey);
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
            return row;
        }
        private static TimeSpan AdjustTimeSpanWithin12(DateTime defaultDateTime, DateTime dateTime)
        {
            var offset = defaultDateTime.Subtract(dateTime);
            var isNegativeOffset = (offset.TotalMilliseconds < 0);
            if (isNegativeOffset)
            {
                offset = TimeSpan.FromMilliseconds(Math.Abs(offset.TotalMilliseconds));
            }
            offset = new TimeSpan(offset.Hours % 12, offset.Minutes, offset.Seconds);
            if (isNegativeOffset)
            {
                offset = TimeSpan.FromMilliseconds(-offset.TotalMilliseconds);
            }
            return offset;
        }
        public Run GetRunData(string runNumber)
        {
            try
            {
                List<MxSToolTypeOptions> surveyTools = GetSurveyToolsInRun(runNumber);
                MxSToolTypeOptions primarySurveyTool = GetPrimarySurveyTool(surveyTools);

                Run run = GetRunWithBasicInformation(runNumber, primarySurveyTool);
                run.RunNumber = runNumber;
                run.ToolType = primarySurveyTool;
                run.PrimaryOrSecondary = MxSPrimaryOrSecondary.Primary;
                UpdateRunFromToolParameters(primarySurveyTool, run);
                UpdateRunStartTime(run);
                UpdateToolfaceOffset(run);

                run.Well = new Well() { InsiteWellId = WellID };

                return run;
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to get run data: {ex.Message}");
            }
            return new Run();
        }
        private void UpdateRunStartTime(Run run)
        {
            string key = WellID + "|" + run.RunNumber + "|" + MxSConstants.TimeDepthRecordName + "|" + MxSConstants.TimeDepthRecordDescription;
            DataPacket timeRow = GetFirstRowFromDataset(key, GetAdiPrimaryKey(key));
            if (timeRow != null && timeRow.RowDataTime.HasValue)
            {
                run.StartTime = timeRow.RowDataTime.Value;
            }
        }
        private void UpdateToolfaceOffset(Run run)
        {
            object toolfaceOffset = GetKeyValue(WellID + "|" + run.RunNumber + "|" + MxSConstants.SurveyRecordName + "|" + MxSConstants.SurveyDescription, MxSConstants.ToolfaceOffsetVarName);
            if (toolfaceOffset != null)
                run.ToolfaceOffset = Limit360(Convert.ToDouble(toolfaceOffset));
        }
        private double? Limit360(double? value)
        {
            if (value.HasValue)
            {
                const double limit = 360;
                var remind = value.Value % limit;
                if (remind < 0)
                {
                    remind += limit;
                }
                return remind;
            }
            return value;
        }
        private DataPacket GetFirstRowFromDataset(string databaseKey, AdiBasePrimaryKey adiKey)
        {
            if (_adiConnection.IsConnected())
            {
                AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared;
                using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey, openMode, true, false, true))
                {
                    Dictionary<string, int> variableList = GetVariableIndexes(ds);
                    return ReadFirstRow(databaseKey, adiKey, ds, variableList);
                }
            }
            return null;
        }
        private DataPacket ReadFirstRow(string databaseKey, AdiBasePrimaryKey adiKey, AdiDataSet ds, Dictionary<string, int> variableList)
        {
            DataPacket row = null;
            ds.BagDataMode = true;
            for (int r = 0; r < 3; r++) //re-try database reads 
            {
                if (ds.Open() || ds.ReOpen())
                {
                    ds.AllocateBitFieldsAndBuffers(1);
                    if (ds.Read())
                    {
                        row = GetDataPacket(databaseKey, ds, variableList, 0);
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                    break;
                }
                else
                {
                    int recordCount = _adiConnection.QueryPKMatchCount(adiKey);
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
            return row;
        }
        private void UpdateRunFromToolParameters(MxSToolTypeOptions primarySurveyTool, Run run)
        {
            object distanceToBit = GetKeyValue(WellID + "|" + run.RunNumber + "|" + primarySurveyTool.GetDescription() + " Info|", "Dist From Bit");
            if (distanceToBit != null)
                run.DistanceToBit = Convert.ToDouble(distanceToBit);

            object serialNumber = GetKeyValue(WellID + "|" + run.RunNumber + "|" + primarySurveyTool.GetDescription() + " Info|", "SN Insert");
            if (serialNumber != null)
                run.SerialNumber = Convert.ToString(serialNumber);
        }
        public object GetKeyValue(string databaseKey, string key)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        object result = null;
                        AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey,
                            AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                AdiVariable adiVar = new AdiVariable();
                                if (_adiConnection.QueryVarInfo(key, adiVar))
                                {
                                    ds.ReadBagData(ref result, key, adiVar.VarType, "");
                                    ds.Close();
                                }
                            }
                        }
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to get bagdata from {databaseKey} for variable {key} : {ex.Message}");
                }
            }
            return null;
        }

        public double GetBagDataDouble(string databaseKey, string variableName)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection != null && _adiConnection.IsConnected())
                    {
                        AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey,
                            AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                object value = null;
                                if (ds.ReadBagData(ref value, variableName, AdiVariable.VariableType.VT_DOUBLE, ""))
                                {
                                    ds.Close();
                                    if (value != null)
                                        return Convert.ToDouble(value);
                                }
                                ds.Close();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to get bag double from {databaseKey} for variable {variableName} : {ex.Message}");
                }
            }
            return 0.0;
        }

        private Run GetRunWithBasicInformation(string run, MxSToolTypeOptions toolType)
        {
            Run runInfo = new Run() { RunNumber = run, StartDepth = 0, EndDepth = 0, SurveyDescription = "Realtime", IsPending = true };
            run = run.TrimStart('0');
            try
            {
                string key = WellID + "|Well Based|Desc Survey|Survey";
                List<DataPacket> rows = GetRowsFromDataset(key, GetAdiPrimaryKey(key));
                if (rows != null)
                {
                    DataPacket runRow = rows.FirstOrDefault(r => r.DataRow.ContainsKey("Run Number") && Convert.ToString(r.DataRow["Run Number"]).TrimStart('0').Equals(run));
                    if (runRow != null)
                    {
                        if (runRow.DataRow.ContainsKey("Start Depth"))
                        {
                            runInfo.StartDepth = Convert.ToDouble(runRow.DataRow["Start Depth"]);
                        }
                        if (runRow.DataRow.ContainsKey("End Depth"))
                        {
                            runInfo.EndDepth = Convert.ToDouble(runRow.DataRow["End Depth"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to get basic run information: {ex.Message}");
            }
            return runInfo;
        }
        private MxSToolTypeOptions GetPrimarySurveyTool(List<MxSToolTypeOptions> surveyTools)
        {
            MxSToolTypeOptions primarySurveyTool = MxSToolTypeOptions.DM;
            if (surveyTools.Count > 0)
            {
                foreach (var surveyTool in surveyTools)
                {
                    if (GetPrimaryOrSecondary(surveyTool, surveyTools) == MxSPrimaryOrSecondary.Primary)
                    {
                        primarySurveyTool = surveyTool;
                    }
                }
            }
            return primarySurveyTool;
        }
        private MxSPrimaryOrSecondary GetPrimaryOrSecondary(MxSToolTypeOptions toolType, List<MxSToolTypeOptions> relateTools)
        {
            if (relateTools == null || relateTools.Count == 0 || relateTools.Count == 1)
            {
                return MxSPrimaryOrSecondary.Primary;
            }
            if (relateTools.Count == 2)
            {
                if (relateTools.Contains(MxSToolTypeOptions.PCD) || toolType == MxSToolTypeOptions.PCD)
                {
                    return toolType == MxSToolTypeOptions.PCD ? MxSPrimaryOrSecondary.Secondary : MxSPrimaryOrSecondary.Primary;
                }
                var currentToolIndex = GetToolOrder(toolType);
                var firstToolIndex = GetToolOrder(relateTools[0]);
                var secondToolIndex = GetToolOrder(relateTools[1]);
                return currentToolIndex <= firstToolIndex && currentToolIndex <= secondToolIndex ? MxSPrimaryOrSecondary.Primary : MxSPrimaryOrSecondary.Secondary;
            }
            return MxSPrimaryOrSecondary.Primary;
        }
        private int GetToolOrder(MxSToolTypeOptions toolType)
        {
            var order = MxSToolTypeOptions.PCDC.GetDescription() + MxSToolTypeOptions.DM.GetDescription() + MxSToolTypeOptions.PM_III.GetDescription();
            return order.Contains(toolType.GetDescription()) ? order.IndexOf(toolType.GetDescription()) : int.MaxValue;
        }
        private List<MxSToolTypeOptions> GetSurveyToolsInRun(string run)
        {
            lock (_adiConnectionLock)
            {
                List<MxSToolTypeOptions> tools = new List<MxSToolTypeOptions>();
                foreach (object toolTypeOption in Enum.GetValues(typeof(MxSToolTypeOptions)))
                {
                    string toolName = ((Enum)toolTypeOption).GetDescription();
                    int count = _adiConnection.QueryPKMatchCount(GetAdiPrimaryKey(WellID + "|" + run + "|" + toolName + " Info|"));
                    if (count > 0)
                    {
                        tools.Add((MxSToolTypeOptions)toolTypeOption);
                    }
                }
                return tools;
            }
        }
        public double GetDisplayValue(double baseValue, string varName, ref string displayUnitName)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        AdiVariable adiVariable = new AdiVariable();
                        if (_adiConnection.QueryVarInfo(varName, adiVariable))
                        {
                            AdiUnitManager unitManager = _adiConnection.UnitManager;
                            AdiUnitClass unitClass = unitManager.GetUnitClass(adiVariable.UnitTypeName);
                            if (unitClass != null)
                            {
                                displayUnitName = unitClass.ShortName;
                                return unitClass.FromBase(baseValue);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to get display unit for {varName} variable: {ex.Message}");
                }
            }
            return baseValue;
        }
        public bool StopMonitoring()
        {
            bool returnValue = true;
            try
            {
                CleanupRtRecords();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to stop monitoring: {ex.Message}");
                returnValue = false;
            }

            try
            {
                CleanupDatabseConnection();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to stop monitoring: {ex.Message}");
                returnValue = false;
            }
            return returnValue;
        }
        private void CleanupRtRecords()
        {
            try
            {
                foreach (AdiRtRecord rtRecord in _datasetsForRtDataMonitored.Values)
                {
                    try
                    {
                        if (rtRecord != null)
                        {
                            _logger.LogCritical(rtRecord.Name + " Closing");
                            rtRecord.Close();
                            rtRecord.Dispose();
                            _logger.LogCritical(rtRecord.Name + " Closed");
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.LogCritical(e.Message);
                        _logger.LogCritical(e.StackTrace);
                    }
                }
                _logger.LogCritical("Realtime records monitor cleared");
                _datasetsForRtDataMonitored.Clear();
                _datasetsForChangeMonitored.Clear();
                _recordsToMonitor.Clear();
                _monitoredKeys.Clear();
            }
            catch (Exception e)
            {
                _logger.LogCritical(e.Message);
            }
        }
        public void AddNewRecordsForMonitoring(List<string> newRecordKeys)
        {
            try
            {
                _recordsToMonitor.AddRange(newRecordKeys);
                _recordsToMonitor = _recordsToMonitor.Distinct().ToList();
                RegisterDatasetForNotification(ServerName, WellID, _recordsToMonitor, false);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Failed to add new record for monitoring: {ex.Message}");
            }
        }
        public void SetIfsRecordKey(string recordName, string description)
        {
            _ifsRecordName = recordName ?? string.Empty;
            _ifsDescription = description ?? string.Empty;
        }
        private bool IsIfsRecord(string record, string description)
        {
            if (record == IfsConstants.IfsDataRecordName)
                return true;
            if (!string.IsNullOrEmpty(_ifsRecordName) && !string.IsNullOrEmpty(_ifsDescription))
                return string.Equals(record, _ifsRecordName, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(description, _ifsDescription, StringComparison.OrdinalIgnoreCase);
            return false;
        }
        private void CleanupDatabseConnection()
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection != null)
                    {
                        _adiConnection.Dispose();
                    }
                }
                catch (Exception e)
                {
                    _logger.LogCritical(e.Message);
                }
            }
        }
        public bool StartMonitor(WellConnectionInfo serverInfo, List<string> recordsToMonitor, ref string errorMessage)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    _recordsToMonitor = recordsToMonitor;
                    if (!CreateAdiConnection(serverInfo.ServerName))
                    {
                        errorMessage += "Failed to create database connection\n";
                        Dispose();
                        return false;
                    }

                    if (!_adiConnection.QueryWellList().Contains(serverInfo.WellID))
                    {
                        errorMessage += "Failed to retrieve the requested well from database\n";
                        Dispose();
                        return false;
                    }

                    SetMonitoredWell(serverInfo);
                    SetMonitoredRun(serverInfo);

                    RegisterDatasetForNotification(serverInfo.ServerName, WellID, recordsToMonitor, false);
                    AdiDataSetNotification.NotificationDelegate del = AdiDatasetNotification;
                    RegisterDatasetAddRemoveNotification(serverInfo.ServerName, WellID, del);

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to start monitoring: {ex.Message}");
                }
                return false;
            }
        }
        private void RegisterDatasetAddRemoveNotification(string servername, string well,
            AdiDataSetNotification.NotificationDelegate del)
        {
            _adiConnection.RegisterDataSetNotificationDelegate(del, servername + "|" + well);
            _adiConnection
                .RequestDataSetNotification(
                    new AdiBasePrimaryKey
                    {
                        Well = well
                    }, AdiDataSetNotification.NotifyType.Create, (int)DataChangeEnum.NewDatasetCreated);

            _adiConnection
                .RequestDataSetNotification(
                    new AdiBasePrimaryKey
                    {
                        Well = well
                    }, AdiDataSetNotification.NotifyType.Delete, (int)DataChangeEnum.DatasetDeleted);
        }
        private object _datasetChangeDataLock = new object();
        private void AdiDatasetNotification(AdiDataSetNotification.NotifyType notifyType, int id, object param)
        {
            lock (_datasetChangeDataLock)
            {
                if (param is string)
                {
                    string[] splitValues = ((string)param).Split('|');
                    switch (id)
                    {
                        case (int)DataChangeEnum.NewDatasetCreated:
                            if (splitValues.Count() == 2)
                            {
                                RegisterDatasetForNotification(splitValues[0], splitValues[1], _recordsToMonitor, false);
                            }
                            break;
                        case (int)DataChangeEnum.DatasetDeleted:
                            if (splitValues.Count() == 2)
                            {
                                RegisterDatasetForNotification(splitValues[0], splitValues[1], _recordsToMonitor, false);
                            }
                            break;
                        default:
                            if (id >= ADI_CHANGE_START_VALUE)
                            {
                                System.Threading.Thread.Sleep(2000);
                                NewChangeDataReceived(param, id);
                            }
                            break;
                    }
                }
            }
        }

        private object _registerDatasetNotificationLock = new object();
        private void RegisterDatasetForNotification(string server, string well, List<string> recordsToMonitor, bool raiseNotification)
        {
            lock (_registerDatasetNotificationLock)
            {
                try
                {
                    List<AdiBasePrimaryKey> keys = new List<AdiBasePrimaryKey>();
                    lock (_adiConnectionLock)
                    {
                        if (_adiConnection.IsConnected())
                        {
                            keys = _adiConnection.QueryPKMatches(new AdiBasePrimaryKey
                            {
                                Well = well
                            });
                        }
                    }
                    if (keys != null && keys.Count > 0)
                    {
                        // Include all configured survey keys AND all IFS data records
                        // (IFS descriptions are user-defined, so we match by record name alone or user-selected record+description)
                        List<AdiBasePrimaryKey> keysSelectedForMonitoring =
                            keys.Where(k => recordsToMonitor.Contains(k.RecordName + "|" + k.Description)
                                         || k.RecordName == IfsConstants.IfsDataRecordName
                                         || IsIfsRecord(k.RecordName, k.Description)).ToList();

                        if (keysSelectedForMonitoring != null)
                        {
                            List<string> currentKeys =
                                keysSelectedForMonitoring.ConvertAll(k =>
                                    k.Well + "|" + k.Run + "|" + k.RecordName + "|" + k.Description);
                            RegisterDatasetNotificationForKeys(server, currentKeys, raiseNotification);
                        }
                    }
                }
                catch (Exception e)
                {
                    _logger.LogCritical(e.Message);
                }
            }
        }
        private void RegisterForRtDataNotification(string server, string key, string well, string run, string record,
           string description)
        {
            if (!_datasetsForRtDataMonitored.ContainsKey(key))
            {
                AdiRtRecord realtimeRecord = new AdiRtRecord(_adiConnection, record,
                    AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared, description, false, false, true);
                realtimeRecord.Well = well;
                realtimeRecord.Run = run;
                realtimeRecord.RegisterOnRecordFunction(
                    args =>
                        OnRealtimeData(server, well, run, record, description, args), realtimeRecord);
                realtimeRecord.Open();

                _datasetsForRtDataMonitored.Add(key, realtimeRecord);
            }
        }

        private object _realtimeDataLock = new object();
        private void OnRealtimeData(string server, string well, string run, string record, string description,
           object adiRtRecord)
        {
            lock (_realtimeDataLock)
            {
                // IFS realtime rows — extract actual row data and publish as IfsRealtimeDataEvent
                if (IsIfsRecord(record, description))
                {
                    if (adiRtRecord is AdiRtRecord)
                    {
                        AdiRtRecord rtRecord = (AdiRtRecord)adiRtRecord;
                        for (int i = 0; i < rtRecord.BufferArraySize; i++)
                        {
                            DataPacket data = new DataPacket
                            {
                                ServerName = server,
                                WellID = WellID,
                                Key = well + "|" + run + "|" + record + "|" + description,
                                DataRow = new Dictionary<string, object>()
                            };
                            foreach (AdiVariable adiVar in rtRecord.VariableList)
                            {
                                object value = null;
                                if (rtRecord.GetVariantValue(ref value, (int)adiVar.BitFieldIndex, i))
                                    data.DataRow.Add(adiVar.Name, value);
                            }
                            _eventAggregator.GetEvent<IfsRealtimeDataEvent>().Publish(data);
                        }
                    }
                    if (!string.Equals(record, MxSConstants.SurveyRecordName, StringComparison.OrdinalIgnoreCase)
                        || !string.Equals(description, MxSConstants.SurveyDescription, StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                if (adiRtRecord is AdiRtRecord)
                {
                    AdiRtRecord rtRecord = (AdiRtRecord)adiRtRecord;
                    for (int i = 0; i < rtRecord.BufferArraySize; i++)
                    {
                        DataPacket data = new DataPacket
                        {
                            ServerName = server,
                            WellID = WellID,
                            Key = well + "|" + run + "|" + record + "|" + description,
                            DataRow = new Dictionary<string, object>()
                        };
                        foreach (AdiVariable adiVar in rtRecord.VariableList)
                        {
                            object value = null;
                            if (rtRecord.GetVariantValue(ref value, (int)adiVar.BitFieldIndex, i))
                                data.DataRow.Add(adiVar.Name, value);
                        }

                        _eventAggregator.GetEvent<RealtimeDataEvent>().Publish(data);
                    }
                }
            }
        }
        private void RegisterDatasetNotificationForKeys(string server, List<string> currentKeys, bool raiseNotification)
        {
            List<string> newlyAddedDatasets = currentKeys.Except(_monitoredKeys).ToList();
            foreach (string key in newlyAddedDatasets)
            {
                string[] splitKeys = key.Split('|');
                RegisterForRtDataNotification(server, key, splitKeys[0], splitKeys[1], splitKeys[2], splitKeys[3]);
                RegisterForChangeDataNotification(server, key, splitKeys[0], splitKeys[1], splitKeys[2], splitKeys[3]);
                _monitoredKeys.Add(key);
                if (_datasetsForChangeMonitored.ContainsKey(key) && raiseNotification)
                    NewChangeDataReceived(null, _datasetsForChangeMonitored[key]);
            }

            List<string> deletedDatasets = _monitoredKeys.Except(currentKeys).ToList();
            foreach (string key in deletedDatasets)
            {
                if (_datasetsForChangeMonitored.ContainsKey(key) && raiseNotification)
                    NewChangeDataReceived(null, _datasetsForChangeMonitored[key]);
                RemoveRtDataNotification(server, key);
                RemoveChangeDataNotification(server, key);
                _monitoredKeys.Remove(key);
            }
        }
        private void NewChangeDataReceived(object param, int id)
        {
            string key = _datasetsForChangeMonitored.FirstOrDefault(x => x.Value == id).Key;

            // Route IFS data changes to the dedicated IFS event so that IfsService
            // can process them independently from the normal survey pipeline.
            string recordName = GetRecordNameFromKey(key);
            string descName = GetDescriptionFromKeyParts(key);
            if (IsIfsRecord(recordName, descName))
            {
                _eventAggregator.GetEvent<IfsRecordChangeEvent>().Publish(key);
                return;
            }

            List<DataPacket> rows = new List<DataPacket>();
            lock (_adiConnectionLock)
            {
                rows = GetRows(key);
            }
            if (rows != null)
            {
                _eventAggregator.GetEvent<RecordChangeEvent>().Publish(rows);
            }
        }

        private string GetRecordNameFromKey(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 3 ? parts[2] : string.Empty;
        }
        private string GetDescriptionFromKeyParts(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 4 ? parts[3] : string.Empty;
        }
        private void RemoveChangeDataNotification(string server, string key)
        {
            if (_datasetsForChangeMonitored.ContainsKey(key))
            {
                _adiConnection.CancelDataSetNotification(_datasetsForChangeMonitored[key]);
                _datasetsForChangeMonitored.Remove(key);
            }
        }
        public bool WriteRows(List<WriteDataPacket> rows, bool deleteExistingRows, ref string errMsg)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        bool returnValue = true;
                        List<string> keys = rows.Select(r => r.Key).ToList().Distinct().ToList();
                        foreach (string key in keys)
                        {
                            List<WriteDataPacket> rowsWithCurrentKey = rows.Where(r => r.Key.Equals(key)).ToList();
                            AdiBasePrimaryKey adiBasePrimaryKey = GetAdiPrimaryKey(key);
                            AdiRecord.OpenMode openMode = AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create;
                            if (!deleteExistingRows)
                            {
                                openMode |= AdiRecord.OpenMode.NoTruncate;
                            }
                            else
                            {
                                if (adiBasePrimaryKey.RecordName.Equals("Survey") && adiBasePrimaryKey.Description.Equals("MaxSurvey"))
                                {
                                    AdiBasePrimaryKey surveyDisabledKey = new AdiBasePrimaryKey(adiBasePrimaryKey);
                                    surveyDisabledKey.RecordName = "Survey Disabled";
                                    int disabledCount = _adiConnection.QueryPKMatchCount(surveyDisabledKey);
                                    if (disabledCount > 0)
                                    {
                                        _adiConnection.DeleteDataSet(surveyDisabledKey);
                                    }
                                }
                            }
                            for(int i = 0; i < RETRY_COUNT; i++)
                            {
                                returnValue &= UpdateRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);
                                if (returnValue) break;
                            }
                            for (int i = 0; i < RETRY_COUNT; i++)
                            {
                                returnValue &= DeleteRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);
                                if (returnValue) break;
                            }
                            for (int i = 0; i < RETRY_COUNT; i++)
                            {
                                returnValue &= AddRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);
                                if (returnValue) break;
                            }
                            //returnValue &= UpdateRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);
                            //returnValue &= DeleteRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);
                            //returnValue &= AddRows(rowsWithCurrentKey, adiBasePrimaryKey, key, deleteExistingRows, openMode, ref errMsg);

                        }
                        return returnValue;
                    }
                    else
                    {
                        _logger.LogCritical("The database connection is not open");
                        _serverRealtimeservice.BroadcastAgentMessage("The database connection is not open", MxSSaveCallerEnum.Agent);

                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to write rows to database: {ex.Message}");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to write rows to database: {ex.Message}", MxSSaveCallerEnum.Agent);
                    _logger.LogCritical(ex.StackTrace);
                }
                return false;
            }
        }
        private bool AddRows(List<WriteDataPacket> rowsWithCurrentKey, AdiBasePrimaryKey adiBasePrimaryKey, string key, bool deleteExistingRows, AdiRecord.OpenMode openMode, ref string errMsg)
        {
            bool returnValue = true;
            using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiBasePrimaryKey, openMode, false, false, false))
            {
                ds.AllocateBitFieldsAndBuffers(1);
                if (ds.Open() || ds.ReOpen())
                {
                    Dictionary<string, int> indexes = new Dictionary<string, int>();
                    foreach (string columnName in rowsWithCurrentKey[0].DataRow.Keys)
                    {
                        indexes.Add(columnName, ds.GetVariableIndex(columnName));
                    }

                    foreach (WriteDataPacket data in rowsWithCurrentKey)
                    {
                        if (data.WriteOption == WriteOptionEnum.Add)
                        {
                            foreach (string columnName in data.DataRow.Keys)
                            {
                                if (!indexes.ContainsKey(columnName))
                                {
                                    indexes.Add(columnName, ds.GetVariableIndex(columnName));
                                }

                                if (indexes[columnName] >= 0)
                                {
                                    ds.PutVariantValue(data.DataRow[columnName], indexes[columnName], 0);
                                }
                                else
                                {
                                    _logger.LogCritical($"Failed to write value for the {columnName} column");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to write value for the {columnName} column", MxSSaveCallerEnum.Agent);
                                }
                            }
                            if (deleteExistingRows)
                            {
                                ds.WriteMode = AdiDataSet.DataSetWriteMode.Insert;
                                returnValue &= ds.Write();
                                if (!returnValue)
                                {
                                    _logger.LogCritical($"Failed to add rows in record {key} in database");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to add rows in record {key} in database", MxSSaveCallerEnum.Agent);
                                }
                            }
                            else
                            {
                                ds.WriteMode = AdiDataSet.DataSetWriteMode.Insert;
                                returnValue &= ds.Write();
                                if (!returnValue)
                                {
                                    _logger.LogCritical($"Failed to add rows in record {key} in database");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to add rows in record {key} in database", MxSSaveCallerEnum.Agent);
                                }
                            }
                        }
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                }
                else
                {
                    errMsg += $"Failed to open record {key} in database";
                    _logger.LogCritical($"Failed to open record {key} in database");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to open record {key} in database", MxSSaveCallerEnum.Agent);
                    returnValue = false;
                }
            }

            return returnValue;
        }
        public bool WriteKeyValue(string databaseKey, string key, object value)
        {
            lock (_adiConnectionLock)
            {
                bool returnValue = false;
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey,
                            AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.NoTruncate))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                AdiVariable adiVar = new AdiVariable();
                                if (_adiConnection.QueryVarInfo(key, adiVar))
                                {
                                    returnValue = ds.WriteBagData(value, key, adiVar.VarType, "");
                                    ds.Close();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to write bagdata from {databaseKey} for variable {key} : {ex.Message}");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to write bagdata from {databaseKey} for variable {key} : {ex.Message}", MxSSaveCallerEnum.Agent);
                    _logger.LogCritical(ex.StackTrace);
                }
                return returnValue;
            }
        }
        /// <summary>
        /// Writes multiple BagData key-value pairs in a single record open session.
        /// Opens WITHOUT NoTruncate so existing values are cleared first, then writes all pairs.
        /// Use this when updating existing BagData records (NoTruncate prevents overwrite of existing keys).
        /// </summary>
        public bool WriteBagDataAll(string databaseKey, Dictionary<string, object> keyValues)
        {
            lock (_adiConnectionLock)
            {
                bool returnValue = false;
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        AdiBasePrimaryKey adiKey = GetAdiPrimaryKey(databaseKey);
                        using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiKey,
                            AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                returnValue = true;
                                foreach (var kvp in keyValues)
                                {
                                    AdiVariable adiVar = new AdiVariable();
                                    if (_adiConnection.QueryVarInfo(kvp.Key, adiVar))
                                    {
                                        if (!ds.WriteBagData(kvp.Value, kvp.Key, adiVar.VarType, ""))
                                        {
                                            returnValue = false;
                                        }
                                    }
                                    else
                                    {
                                        returnValue = false;
                                    }
                                }
                                ds.Close();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to write bagdata to {databaseKey}: {ex.Message}");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to write bagdata to {databaseKey}: {ex.Message}", MxSSaveCallerEnum.Agent);
                    _logger.LogCritical(ex.StackTrace);
                    returnValue = false;
                }
                return returnValue;
            }
        }
        private bool DeleteRows(List<WriteDataPacket> rowsWithCurrentKey, AdiBasePrimaryKey adiBasePrimaryKey, string key, bool deleteExistingRows, AdiRecord.OpenMode openMode, ref string errMsg)
        {
            bool returnValue = true;
            using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiBasePrimaryKey, openMode, false, false, false))
            {
                ds.AllocateBitFieldsAndBuffers(1);
                if (ds.Open() || ds.ReOpen())
                {
                    Dictionary<string, int> indexes = new Dictionary<string, int>();
                    foreach (string columnName in rowsWithCurrentKey[0].DataRow.Keys)
                    {
                        indexes.Add(columnName, ds.GetVariableIndex(columnName));
                    }

                    foreach (WriteDataPacket data in rowsWithCurrentKey)
                    {
                        if (data.WriteOption == WriteOptionEnum.Delete)
                        {
                            returnValue &= ds.Delete((uint)data.RowPosition, 1);
                            if (!returnValue)
                            {
                                _logger.LogCritical($"Failed to delete record {key} in database");
                            }
                            else
                            {
                                foreach (WriteDataPacket row in rowsWithCurrentKey)
                                {
                                    if (row.RowPosition > data.RowPosition)
                                        row.RowPosition--;
                                }
                            }
                        }
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                }
                else
                {
                    errMsg += $"Failed to open record {key} in database";
                    _logger.LogCritical($"Failed to open record {key} in database");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to open record {key} in database", MxSSaveCallerEnum.Agent);
                    returnValue = false;
                }
            }

            return returnValue;
        }
        private bool UpdateRows(List<WriteDataPacket> rowsWithCurrentKey, AdiBasePrimaryKey adiBasePrimaryKey, string key, bool deleteExistingRows, AdiRecord.OpenMode openMode, ref string errMsg)
        {
            bool returnValue = true;
            using (AdiDataSet ds = new AdiDataSet(_adiConnection, adiBasePrimaryKey, openMode, false, false, false))
            {
                ds.AllocateBitFieldsAndBuffers(1);
                if (ds.Open() || ds.ReOpen())
                {
                    Dictionary<string, int> indexes = new Dictionary<string, int>();
                    foreach (string columnName in rowsWithCurrentKey[0].DataRow.Keys)
                    {
                        indexes.Add(columnName, ds.GetVariableIndex(columnName));
                    }

                    foreach (WriteDataPacket data in rowsWithCurrentKey)
                    {
                        if (data.WriteOption == WriteOptionEnum.Update)
                        {
                            foreach (string columnName in data.DataRow.Keys)
                            {
                                if (!indexes.ContainsKey(columnName))
                                {
                                    indexes.Add(columnName, ds.GetVariableIndex(columnName));
                                }

                                if (indexes[columnName] >= 0)
                                {
                                    ds.PutVariantValue(data.DataRow[columnName], indexes[columnName], 0);
                                }
                                else
                                {
                                    _logger.LogCritical($"Failed to write value for the {columnName} column");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to write value for the {columnName} column", MxSSaveCallerEnum.Agent);
                                }
                            }
                            if (deleteExistingRows)
                            {
                                ds.WriteMode = AdiDataSet.DataSetWriteMode.Insert;
                                returnValue &= ds.Write();
                                if (!returnValue)
                                {
                                    _logger.LogCritical($"Failed to add rows in record {key} in database");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to add rows in record {key} in database", MxSSaveCallerEnum.Agent);
                                }
                            }
                            else
                            {
                                ds.WriteMode = AdiDataSet.DataSetWriteMode.Overwrite;
                                returnValue &= ds.WriteByPosition(data.RowPosition, 0, 1);
                                if (!returnValue)
                                {
                                    _logger.LogCritical($"Failed to update rows in record {key} in database");
                                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to update rows in record {key} in database", MxSSaveCallerEnum.Agent);
                                }
                            }
                        }
                    }
                    ds.DeallocateBitFieldsAndBuffers();
                    ds.Close();
                }
                else
                {
                    errMsg += $"Failed to open record {key} in database";
                    _logger.LogCritical($"Failed to open record {key} in database");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to open record {key} in database", MxSSaveCallerEnum.Agent);
                    returnValue = false;
                }
            }

            return returnValue;
        }
        private void RemoveRtDataNotification(string server, string key)
        {
            if (_datasetsForRtDataMonitored.ContainsKey(key))
            {
                _datasetsForRtDataMonitored[key].Close();
                _datasetsForRtDataMonitored[key].Dispose();
                _datasetsForRtDataMonitored.Remove(key);
            }
        }
        private void RegisterForChangeDataNotification(string server, string key, string well, string run,
           string record, string description)
        {
            if (!_datasetsForChangeMonitored.ContainsKey(key))
            {
                int id = GetNextId(_datasetsForChangeMonitored, ADI_CHANGE_START_VALUE, int.MaxValue);
                _datasetsForChangeMonitored.Add(key, id);
                _adiConnection
                    .RequestDataSetNotification(
                        new AdiBasePrimaryKey
                        {
                            Well = well,
                            Run = run,
                            RecordName = record,
                            Description = description
                        }, AdiDataSetNotification.NotifyType.Change, id);
            }
        }
        private int GetNextId(Dictionary<string, int> moniteredDatasets, int startValue, int endValue)
        {
            for (int i = startValue; i < endValue; i++)
            {
                if (!moniteredDatasets.Values.Contains(i))
                    return i;
            }
            return -1;
        }
        public void SetMonitoredRun(WellConnectionInfo serverInfo)
        {
            lock (_adiConnectionLock)
            {
                try
                {
                    if (_adiConnection.IsConnected())
                    {
                        if (_adiConnection.CurrentWell.Equals(serverInfo.WellID))
                        {
                            _runNumber = _adiConnection.CurrentRun;
                        }
                        else
                        {
                            List<string> runs = _adiConnection.QueryRunList(serverInfo.WellID, false);
                            if (runs != null && runs.Count > 0)
                            {
                                int index = runs.Count - 1;
                                while (index >= 0)
                                {
                                    int runNumber = 0;
                                    if (int.TryParse(runs[index], out runNumber))
                                    {
                                        _runNumber = runs[index];
                                        break;
                                    }
                                    else
                                    {
                                        index--;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"Failed to set run for monitoring: {ex.Message}");
                    _serverRealtimeservice.BroadcastAgentMessage($"Failed to set run for monitoring: {ex.Message}", MxSSaveCallerEnum.Agent);
                }
            }
        }
        private void SetMonitoredWell(WellConnectionInfo serverInfo)
        {
            _wellID = serverInfo.WellID;
        }
        public void Dispose()
        {
            StopMonitoring();
        }
        private bool CreateAdiConnection(string servername)
        {
            if (string.IsNullOrEmpty(servername))
            {
                servername = RegistryHelper.GetDefaultADIServer();
            }
            _adiConnection = new AdiDB(true);
            _adiConnection.SilentMode = true;
            if (!_adiConnection.Initialize(servername))
                return false;
            return true;
        }
    }
}
