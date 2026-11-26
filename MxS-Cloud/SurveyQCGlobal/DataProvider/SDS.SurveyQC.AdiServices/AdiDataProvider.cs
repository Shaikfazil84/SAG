using Halliburton.Core.Units.Interfaces;
using Halliburton.Core.Units.Models;
using Halliburton.INSITE.ClassAdi;
using Halliburton.User.Units.Interfaces;
using Halliburton.User.Units.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SDS.SurveyQC.Common.Helpers;
using SDS.SurveyQC.Common.Interfaces;
using SDS.SurveyQC.Common.Models;
using SDS.SurveyQC.Common.Models.Configuration;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Common.Models.Database;

namespace SDS.SurveyQC.AdiServices
{
    public class AdiDataProvider : IDataProvider
    {
        private readonly object _lock = new object();
        private readonly ILogger<AdiDataProvider> _logger;
        private readonly IUserUnitsManager _userUnitsManager;
        private readonly IUnitManager _unitManager;
        private readonly IConfigurationUnitsHelper _configurationUnitsHelper;

        public AdiDataProvider(ILogger<AdiDataProvider> logger, IUserUnitsManager userUnitsManager, IUnitManager unitManager, IConfigurationUnitsHelper configurationUnitsHelper)
        {
            _logger = logger;
            _userUnitsManager = userUnitsManager;
            _unitManager = unitManager;
            _configurationUnitsHelper = configurationUnitsHelper;
            _logger.LogInformation("AdiDataProvider initialized");
        }

        public bool IsConnected(WellIdentifier? wellIdentifier)
        {
            lock (_lock)
            {
                if (wellIdentifier != null)
                {
                    _logger.LogDebug("IsConnected called");
                    AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
                    try
                    {
                        return adiDB != null && adiDB.IsConnected();
                    }
                    finally
                    {
                        adiDB?.Dispose();
                    }
                }
                return false;
            }
        }

        public string GetActiveServer()
        {
            lock (_lock)
            {
                _logger.LogDebug("GetActiveServer called");
                using (AdiDB adiDB = new AdiDB())
                {
                    adiDB.SilentMode = true;
                    if (adiDB.Initialize())
                    {
                        _logger.LogInformation("Active server retrieved: {Server}", adiDB.Server);
                        return adiDB.Server;
                    }
                }
                _logger.LogWarning("Failed to retrieve active server");
                return "";
            }
        }

        public DatabaseWellList GetDatabaseWellList(DatabaseServerInfo databaseServerInfo)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetDatabaseWellList called for server: {ServerName}", databaseServerInfo.ServerName);
                DatabaseWellList databaseWellList = new DatabaseWellList();
                AdiDB? adiDB = CreateAdiConnection(new WellIdentifier()
                {
                    ServerName = databaseServerInfo.ServerName,
                    Username = databaseServerInfo.Username,
                    Password = databaseServerInfo.Password
                });
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        List<string> wellList = adiDB.QueryWellList();
                        if (wellList != null)
                        {
                            wellList.Sort();
                            databaseWellList.ActiveWell = adiDB.CurrentWell;
                            databaseWellList.ActiveRun = adiDB.CurrentRun;
                            _logger.LogInformation("Retrieved {WellCount} wells from database", wellList.Count);
                            foreach (string well in wellList)
                            {
                                WellListInformation wellListInformation = new WellListInformation()
                                {
                                    WellId = well
                                };
                                List<string> runList = adiDB.QueryRunList(well, false);
                                if (runList != null)
                                {
                                    foreach (string run in runList)
                                    {
                                        RunListInformation runListInformation = new RunListInformation()
                                        {
                                            RunNumber = run
                                        };
                                        wellListInformation.RunListInformation.Add(runListInformation);
                                    }
                                }
                                databaseWellList.WellList.Add(wellListInformation);
                            }
                        }
                        else
                        {
                            _logger.LogWarning("QueryWellList returned null");
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to connect to ADI database for server: {ServerName}", databaseServerInfo.ServerName);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving database well list for server: {ServerName}", databaseServerInfo.ServerName);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return databaseWellList;
            }
        }

        public WellIdentifier? GetActiveWellIdentifier(DatabaseServerInfo databaseServerInfo)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetActiveWellIdentifier called for server: {ServerName}", databaseServerInfo.ServerName);
                AdiDB? adiDB = CreateAdiConnection(new WellIdentifier()
                {
                    ServerName = databaseServerInfo.ServerName,
                    Username = databaseServerInfo.Username,
                    Password = databaseServerInfo.Password
                });
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        WellIdentifier wellIdentifier = new WellIdentifier()
                        {
                            ServerName = databaseServerInfo.ServerName,
                            Username = databaseServerInfo.Username,
                            Password = databaseServerInfo.Password,
                            WellId = adiDB.CurrentWell,
                            RunNumber = adiDB.CurrentRun
                        };
                        UpdateCurrentUnitset(wellIdentifier);
                        wellIdentifier.DepthUnit = _userUnitsManager.GetDisplayUnit("Depth", _userUnitsManager.GetActiveViewOption);
                        wellIdentifier.GTotalUnit = _userUnitsManager.GetDisplayUnit("Gravity Field", _userUnitsManager.GetActiveViewOption);
                        _logger.LogInformation("Active well identifier retrieved: WellId={WellId}, RunNumber={RunNumber}",
                            wellIdentifier.WellId, wellIdentifier.RunNumber);
                        return wellIdentifier;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to connect to ADI database for server: {ServerName}", databaseServerInfo.ServerName);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving active well identifier for server: {ServerName}", databaseServerInfo.ServerName);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return null;
            }
        }

        public bool UpdateCurrentUnitset(WellIdentifier? wellIdentifier)
        {
            string unitTypeName = "";
            List<UnitTypeInfo> unitTypeInfos = GetUnitsetInformation(wellIdentifier, ref unitTypeName);
            if (!string.IsNullOrEmpty(unitTypeName))
            {
                _userUnitsManager.UpdateNewUnitset(unitTypeName, unitTypeInfos);
                _userUnitsManager.SetActiveViewOption(unitTypeName);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Gets survey data points for QC processing from the specified well.
        /// </summary>
        /// <param name="wellIdentifier">The well identifier.</param>
        /// <returns>A list of survey data points.</returns>
        public List<SurveyDataPoint> GetSurveyData(WellIdentifier wellIdentifier)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetSurveyData called for well: {WellId}, run: {RunNumber}",
                    wellIdentifier.WellId, wellIdentifier.RunNumber);

                var surveyDataPoints = new List<SurveyDataPoint>();

                AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        // Query survey records from ADI database using available QueryRecDesc method
                        // Look for survey-type records containing inclination and azimuth data
                        var surveyRecordNames = new[] { "SURVEY", "MWD", "DIRECTIONAL", "INC_AZI" };

                        foreach (var recordName in surveyRecordNames)
                        {
                            try
                            {
                                var descriptions = adiDB.QueryRecDesc(wellIdentifier.WellId, wellIdentifier.RunNumber, recordName);
                                if (descriptions != null && descriptions.Count > 0)
                                {
                                    _logger.LogDebug("Found {DescCount} descriptions for record {RecordName}", 
                                        descriptions.Count, recordName);

                                    // Note: Actual data extraction would require additional ADI API calls
                                    // This is a placeholder - implement based on actual ADI schema
                                    _logger.LogInformation("Survey record {RecordName} found with {Count} descriptions",
                                        recordName, descriptions.Count);
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogDebug(ex, "Record {RecordName} not found or error querying", recordName);
                            }
                        }

                        // Sort by depth
                        surveyDataPoints = surveyDataPoints.OrderBy(p => p.Depth).ToList();
                        _logger.LogInformation("Retrieved {DataPointCount} survey data points for well: {WellId}",
                            surveyDataPoints.Count, wellIdentifier.WellId);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to connect to ADI database for survey data retrieval");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving survey data for well: {WellId}", wellIdentifier.WellId);
                }
                finally
                {
                    adiDB?.Dispose();
                }

                return surveyDataPoints;
            }
        }

        public List<string> GetDescriptionList(DescriptionListRequest descriptionListRequest)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetDescriptionList called for well: {WellId}, run: {RunNumber}, record: {RecordName}",
                    descriptionListRequest.WellIdentifier?.WellId,
                    descriptionListRequest.WellIdentifier?.RunNumber,
                    descriptionListRequest.RecordName);

                List<string> descriptionList = new List<string>();

                AdiDB? adiDB = CreateAdiConnection(descriptionListRequest.WellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        if (!string.IsNullOrEmpty(descriptionListRequest.RecordName) && descriptionListRequest.WellIdentifier != null)
                        {
                            descriptionList = adiDB.QueryRecDesc(descriptionListRequest.WellIdentifier.WellId, descriptionListRequest.WellIdentifier.RunNumber, descriptionListRequest.RecordName);
                            if (descriptionList == null)
                            {
                                descriptionList = new List<string>();
                                _logger.LogWarning("QueryRecDesc returned null for record: {RecordName}", descriptionListRequest.RecordName);
                            }
                            else
                            {
                                _logger.LogInformation("Retrieved {DescriptionCount} descriptions for record: {RecordName}",
                                    descriptionList.Count, descriptionListRequest.RecordName);
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to connect to ADI database");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving description list for record: {RecordName}", descriptionListRequest.RecordName);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return descriptionList;
            }
        }

        public List<UnitTypeInfo> GetUnitsetInformation(WellIdentifier? wellIdentifier, ref string unitTypeName)
        {
            lock (_lock)
            {
                unitTypeName = "";
                List<UnitTypeInfo> unitTypeInfos = new List<UnitTypeInfo>();
                if (wellIdentifier != null)
                {
                    _logger.LogDebug("GetUnitsetInformation called");
                    AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
                    try
                    {
                        if (adiDB != null && adiDB.IsConnected())
                        {
                            unitTypeName = adiDB.QueryDefaultUnitSet() ?? string.Empty;
                            if (!string.IsNullOrEmpty(unitTypeName))
                            {
                                List<MeasurementClassInformation>? measurementClassInformations = _unitManager?.GetMeasurementClasses();
                                if (measurementClassInformations != null && measurementClassInformations.Count > 0)
                                {
                                    Dictionary<string, MeasurementClassInformation> unitTypeToMeasurementClass = new Dictionary<string, MeasurementClassInformation>();
                                    foreach (MeasurementClassInformation measurementClass in measurementClassInformations)
                                    {
                                        measurementClass.UnitTypes.ForEach(u => unitTypeToMeasurementClass.Add(u, measurementClass));
                                    }
                                    adiDB.ReadUnitsDefault();
                                    foreach (string unitType in unitTypeToMeasurementClass.Keys)
                                    {
                                        AdiUnitInfo unitInfo = new AdiUnitInfo(unitType);
                                        if (adiDB.QueryUnitInfo(unitInfo))
                                        {
                                            unitTypeInfos.Add(new UnitTypeInfo()
                                            {
                                                Name = unitType,
                                                MeasurementClass = unitTypeToMeasurementClass[unitType].UomClassName,
                                                BaseUnitShortName = unitTypeToMeasurementClass[unitType].UnitItems.FirstOrDefault(u => u.ConversionType == 0)?.ShortName ?? "",
                                                DisplayUnitShortName = unitInfo.ShortName
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        adiDB?.Dispose();
                    }
                }
                return unitTypeInfos;
            }
        }

        public List<string> GetVariableList(VariableListRequest variableListRequest)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetVariableList called for well: {WellId}, run: {RunNumber}, record: {RecordName}, description: {RecordDescription}",
                    variableListRequest.WellIdentifier?.WellId,
                    variableListRequest.WellIdentifier?.RunNumber,
                    variableListRequest.RecordName,
                    variableListRequest.RecordDescription);

                List<string> variableList = new List<string>();

                AdiDB? adiDB = CreateAdiConnection(variableListRequest.WellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        if (!string.IsNullOrEmpty(variableListRequest.RecordName) && variableListRequest.WellIdentifier != null)
                        {
                            AdiBasePrimaryKey adiBasePrimaryKey = new AdiBasePrimaryKey()
                            {
                                Well = variableListRequest.WellIdentifier.WellId,
                                Run = variableListRequest.WellIdentifier.RunNumber,
                                RecordName = variableListRequest.RecordName,
                                Description = variableListRequest.RecordDescription ?? ""
                            };
                            List<AdiVariable> varInfos = new List<AdiVariable>();
                            if (adiDB.QueryPKMatchCount(adiBasePrimaryKey) > 0)
                            {
                                varInfos = adiDB.QueryRecordVariablesInfoEx(adiBasePrimaryKey);
                            }
                            else
                            {
                                List<string> variables = adiDB.QueryRecordVariableNames(variableListRequest.RecordName) ?? new List<string>();
                                foreach(string variable in variables)
                                {
                                    AdiVariable adiVariable = new AdiVariable();
                                    if(adiDB.QueryVarInfo(variable, adiVariable))
                                    {
                                        varInfos.Add(adiVariable);
                                    }
                                }
                            }
                            if (varInfos == null || varInfos.Count == 0)
                            {
                                variableList = new List<string>();
                                _logger.LogWarning("QueryRecordVariableNames returned null for record: {RecordName}, description: {RecordDescription}",
                                    variableListRequest.RecordName, variableListRequest.RecordDescription);
                            }
                            else
                            {
                                if(variableListRequest.FilterUnitTypes != null && variableListRequest.FilterUnitTypes.Count > 0)
                                {
                                    foreach (AdiVariable adiVarInfo in varInfos)
                                    {
                                        if (variableListRequest.FilterUnitTypes.Contains(adiVarInfo.UnitTypeName, StringComparer.OrdinalIgnoreCase))
                                        {
                                            variableList.Add(adiVarInfo.Name);
                                        }
                                    }
                                }
                                _logger.LogInformation("Retrieved {VariableCount} variables for record: {RecordName}, description: {RecordDescription}",
                                    variableList.Count, variableListRequest.RecordName, variableListRequest.RecordDescription);
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to connect to ADI database");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving variable list for record: {RecordName}, description: {RecordDescription}",
                        variableListRequest.RecordName, variableListRequest.RecordDescription);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return variableList;
            }
        }

        public WellInformation GetWellInformation(WellIdentifier wellIdentifier)
        {
            lock (_lock)
            {
                _logger.LogInformation("GetWellInformation called for well: {WellId}", wellIdentifier.WellId);

                WellInformation wellInformation = new WellInformation()
                {
                    WellID = wellIdentifier.WellId
                };

                AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        AdiBasePrimaryKey adiBasePrimaryKey = new AdiBasePrimaryKey()
                        {
                            Well = wellIdentifier.WellId,
                            Run = "Well Based",
                            RecordName = "Well Info",
                            Description = ""
                        };
                        wellInformation.UnitSystem = adiDB.UnitSetName;
                        using (AdiDataSet ds = new AdiDataSet(adiDB, adiBasePrimaryKey, AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                _logger.LogDebug("Reading well information bag data for well: {WellId}", wellIdentifier.WellId);

                                object bagDataValue = "";
                                if (ds.ReadBagData(ref bagDataValue, "Customer Name", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.CustomerName = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Rig Name", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.RigName = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Field Name", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.FieldName = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Country Name", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.CountryName = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Job Number", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.JobNumber = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Latitude", AdiVariable.VariableType.VT_DOUBLE, ""))
                                {
                                    wellInformation.Latitude = Convert.ToDouble(bagDataValue);
                                    wellInformation.LatitudeStr = ToGeoLatitudeString(wellInformation.Latitude);
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Longitude", AdiVariable.VariableType.VT_DOUBLE, ""))
                                {
                                    wellInformation.Longitude = Convert.ToDouble(bagDataValue);
                                    wellInformation.LongitudeStr = ToGeoLongitudeString(wellInformation.Longitude);
                                }

                                if (ds.ReadBagData(ref bagDataValue, "North Reference", AdiVariable.VariableType.VT_USHORT, ""))
                                {
                                    wellInformation.NorthReference = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "TimeZone Label", AdiVariable.VariableType.VT_STRING, ""))
                                {
                                    wellInformation.TimeZoneLabel = Convert.ToString(bagDataValue) ?? string.Empty;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "Grid Correction", AdiVariable.VariableType.VT_FLOAT, ""))
                                {
                                    wellInformation.GridConvergence = Convert.ToSingle(bagDataValue);
                                }

                                if (ds.ReadBagData(ref bagDataValue, "UTM X", AdiVariable.VariableType.VT_DOUBLE, ""))
                                {
                                    wellInformation.Easting = Convert.ToDouble(bagDataValue) * 0.3048000;
                                }

                                if (ds.ReadBagData(ref bagDataValue, "UTM Y", AdiVariable.VariableType.VT_DOUBLE, ""))
                                {
                                    wellInformation.Northing = Convert.ToDouble(bagDataValue) * 0.3048000;
                                }

                                _logger.LogInformation("Successfully retrieved well information for well: {WellId}, Customer: {CustomerName}, Rig: {RigName}",
                                    wellIdentifier.WellId, wellInformation.CustomerName, wellInformation.RigName);
                            }
                            else
                            {
                                _logger.LogWarning("Failed to open/reopen ADI dataset for well info");
                            }
                        }
                    }
                    else
                    {
                        _logger.LogError("Failed to connect to ADI database for well: {WellId}", wellIdentifier.WellId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving well information for well: {WellId}", wellIdentifier.WellId);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return wellInformation;
            }
        }

        public bool WriteMonitorConfiguration(SurveyQCConfiguration? SurveyQCConfiguration)
        {
            lock (_lock)
            {
                _logger.LogInformation("WriteMonitorConfiguration called for well: {WellId}, run: {RunNumber}",
                    SurveyQCConfiguration?.WellIdentifier?.WellId,
                    SurveyQCConfiguration?.WellIdentifier?.RunNumber);

                if (SurveyQCConfiguration == null || SurveyQCConfiguration.WellIdentifier == null)
                {
                    _logger.LogWarning("Cannot write configuration - configuration or well identifier is null");
                    return false;
                }

                AdiDB? adiDB = CreateAdiConnection(SurveyQCConfiguration.WellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        AdiBasePrimaryKey adiBasePrimaryKey = new AdiBasePrimaryKey()
                        {
                            Well = SurveyQCConfiguration.WellIdentifier.WellId,
                            Run = SurveyQCConfiguration.WellIdentifier.RunNumber,
                            RecordName = "SurveyQCConfig",
                            Description = ""
                        };

                        using (AdiDataSet ds = new AdiDataSet(adiDB, adiBasePrimaryKey,
                            AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.NoTruncate))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                _logger.LogDebug("Writing monitor configuration bag data for well: {WellId}", SurveyQCConfiguration.WellIdentifier.WellId);

                                string configJson = JsonConvert.SerializeObject(SurveyQCConfiguration);
                                bool writeSuccess = ds.WritePrivateDataString("SurveyQCConfiguration", configJson);

                                if (writeSuccess)
                                {
                                    _logger.LogInformation("Successfully wrote monitor configuration for well: {WellId}, run: {RunNumber}",
                                        SurveyQCConfiguration.WellIdentifier.WellId,
                                        SurveyQCConfiguration.WellIdentifier.RunNumber);
                                }
                                else
                                {
                                    _logger.LogError("Failed to write monitor configuration bag data for well: {WellId}",
                                        SurveyQCConfiguration.WellIdentifier.WellId);
                                }

                                return writeSuccess;
                            }
                            else
                            {
                                _logger.LogError("Failed to open/reopen ADI dataset for writing monitor configuration");
                            }
                        }
                    }
                    else
                    {
                        _logger.LogError("Failed to connect to ADI database for well: {WellId}",
                            SurveyQCConfiguration.WellIdentifier?.WellId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error writing monitor configuration for well: {WellId}, run: {RunNumber}",
                        SurveyQCConfiguration.WellIdentifier?.WellId,
                        SurveyQCConfiguration.WellIdentifier?.RunNumber);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return false;
            }
        }

        public SurveyQCConfiguration? ReadMonitorConfiguration(WellIdentifier wellIdentifier)
        {
            lock (_lock)
            {
                _logger.LogInformation("ReadMonitorConfiguration called for well: {WellId}, run: {RunNumber}",
                    wellIdentifier?.WellId,
                    wellIdentifier?.RunNumber);

                if (wellIdentifier == null || string.IsNullOrEmpty(wellIdentifier.WellId))
                {
                    _logger.LogWarning("Cannot read configuration - well identifier is null or invalid");
                    return null;
                }

                AdiDB? adiDB = CreateAdiConnection(wellIdentifier);
                try
                {
                    if (adiDB != null && adiDB.IsConnected())
                    {
                        AdiBasePrimaryKey adiBasePrimaryKey = new AdiBasePrimaryKey()
                        {
                            Well = wellIdentifier.WellId,
                            Run = wellIdentifier.RunNumber,
                            RecordName = "SurveyQCConfig",
                            Description = ""
                        };

                        using (AdiDataSet ds = new AdiDataSet(adiDB, adiBasePrimaryKey, AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared))
                        {
                            ds.BagDataMode = true;
                            if (ds.Open() || ds.ReOpen())
                            {
                                _logger.LogDebug("Reading monitor configuration bag data for well: {WellId}", wellIdentifier.WellId);

                                string configJson = "";
                                bool readSuccess = ds.ReadPrivateDataString("SurveyQCConfiguration", ref configJson);

                                if (readSuccess && !string.IsNullOrEmpty(configJson))
                                {
                                    _logger.LogInformation("Successfully read monitor configuration for well: {WellId}, run: {RunNumber}",
                                        wellIdentifier.WellId,
                                        wellIdentifier.RunNumber);

                                    var configuration = JsonConvert.DeserializeObject<SurveyQCConfiguration>(configJson);
                                    if (configuration != null)
                                    {
                                        configuration = _configurationUnitsHelper.ConvertConfigurationToDisplayUnit(configuration);
                                    }
                                    return configuration;
                                }
                                else
                                {
                                    _logger.LogWarning("No monitor configuration found for well: {WellId}, run: {RunNumber}",
                                        wellIdentifier.WellId,
                                        wellIdentifier.RunNumber);
                                }
                            }
                            else
                            {
                                _logger.LogWarning("Failed to open/reopen ADI dataset for reading monitor configuration - record may not exist");
                            }
                        }
                    }
                    else
                    {
                        _logger.LogError("Failed to connect to ADI database for well: {WellId}",
                            wellIdentifier?.WellId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error reading monitor configuration for well: {WellId}, run: {RunNumber}",
                        wellIdentifier?.WellId,
                        wellIdentifier?.RunNumber);
                }
                finally
                {
                    adiDB?.Dispose();
                }
                return null;
            }
        }

        public List<string>? GetRecordList()
        {
            _logger.LogInformation("GetRecordList called - reading from JSON file");

            List<string> recordList = new List<string>();

            try
            {
                string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "recordlist.json");

                if (!File.Exists(jsonFilePath))
                {
                    _logger.LogWarning("Record list JSON file not found at path: {FilePath}", jsonFilePath);
                    return recordList;
                }

                return JsonConvert.DeserializeObject<List<string>>(File.ReadAllText(jsonFilePath));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading record list from JSON file");
            }

            return recordList;
        }
        
        #region SupportMethods

        private string ToGeoLongitudeString(double longitude)
        {
            if (double.IsInfinity(longitude) || double.IsNaN(longitude) || longitude < -180 || longitude > 360)
                return string.Empty;
            if (longitude > 180)
            {
                longitude -= 360;
            }
            return ToDegMinSec(longitude) + (Math.Sign(longitude) < 0 ? "W" : "E");
        }

        private string ToGeoLatitudeString(double latitude)
        {
            if (double.IsInfinity(latitude) || double.IsNaN(latitude))
                return string.Empty;
            if (Math.Abs(latitude) > 90)
            {
                latitude = 0;
            }
            return ToDegMinSec(latitude) + (Math.Sign(latitude) < 0 ? "S" : "N");
        }

        private string ToDegMinSec(double value)
        {
            return ToDegMinSec(value, 4);
        }

        private string ToDegMinSec(double value, int digits)
        {
            double s = value * 3600;
            double abs = Math.Abs(s);
            int ns = (int)Math.Round(abs, digits);
            int d = ns / 3600;
            int se = ns % 60;
            double fr = abs - ns;
            double m = ns % 3600 / 60;
            return String.Format("{0:#0}° {1:#0}\' {2:#0}{3:.0000}\" ", d, m, se, fr);
        }

        private AdiDB? CreateAdiConnection(WellIdentifier? wellIdentifier)
        {
            _logger.LogDebug("CreateAdiConnection called for server: {ServerName}, well: {WellId}",
                wellIdentifier?.ServerName, wellIdentifier?.WellId);

            AdiDB adiDB = new AdiDB();
            adiDB.SilentMode = true;
            bool returnValue = false;
            if (!string.IsNullOrEmpty(wellIdentifier?.Username))
            {
                returnValue = adiDB.Initialize(wellIdentifier.ServerName, wellIdentifier.Username, wellIdentifier.Password, "", false);
            }
            else
            {
                returnValue = adiDB.Initialize(wellIdentifier?.ServerName);
                if (!returnValue && string.IsNullOrEmpty(wellIdentifier?.ServerName))
                {
                    returnValue = adiDB.Initialize();
                }
            }
            if (returnValue)
            {
                _logger.LogDebug("ADI connection established successfully");
                return adiDB;
            }
            _logger.LogWarning("Failed to establish ADI connection");
            return null;
        }

        #endregion SupportMethods
    }
}
