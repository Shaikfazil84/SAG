using Halliburton.INSITE.ClassAdi;
using Sperry.MxS.CoordSys.Common.Constants;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using Sperry.MxS.CoordSys.Common.Extensions;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using Sperry.MxS.QueryInsite.Server.Domain.Models.DTOs;
using Sperry.MxS.QueryInsite.Server.Domain.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Sperry.MxS.QueryInsite.Server.Services
{
    public class InsiteUtil : IInsiteUtil
    {
        #region Private

        private static readonly object _dbLock = new object();
        private static AdiDB _db;

        private static bool GetAdiDB(string user, string password, string insiteServer)
        {
            lock (_dbLock)
            {
                if (_db == null || _db.Server != insiteServer)
                {
                    _db = InitializeAdiDB(insiteServer);
                }

                if (_db != null && !_db.Connect(user, password, insiteServer))
                    return false;

                if (_db != null && _db.UnitSetName.ToUpper() != "ENGLISH")
                {
                    _db.LoadUnitSet("English");
                }
                return _db == null;
            }
        }

        private static bool GetAdiDB(string insiteServer)
        {
            return GetAdiDB("", "", insiteServer);
        }

        private static AdiDB InitializeAdiDB(string insiteServer)
        {
            if (string.IsNullOrWhiteSpace(insiteServer))
                return null;

            AdiDB adidb = new AdiDB(0, false, true, null);
            adidb.SilentMode = true;
            if (adidb.Initialize(insiteServer))
            {
                if (adidb.UnitSetName.ToUpper() != "ENGLISH")
                {
                    adidb.LoadUnitSet("English");
                }
                return adidb;
            }
            return null;
        }

        private static Dictionary<string, string> GetSurveyMappingDictionary()
        {
            Dictionary<string, string> dictMappingDDToProperty = new Dictionary<string, string>();
            dictMappingDDToProperty.Add("Time & Date", "DateTime");
            dictMappingDDToProperty.Add("Depth", "Depth");
            dictMappingDDToProperty.Add("Azimuth", "Azimuth");
            dictMappingDDToProperty.Add("Gx", "Gx");
            dictMappingDDToProperty.Add("Gy", "Gy");
            dictMappingDDToProperty.Add("Gz", "Gz");
            dictMappingDDToProperty.Add("Gtotal", "GTotal");
            dictMappingDDToProperty.Add("Bx", "Bx");
            dictMappingDDToProperty.Add("By", "By");
            dictMappingDDToProperty.Add("Bz", "Bz");
            dictMappingDDToProperty.Add("Btotal", "BTotal");
            dictMappingDDToProperty.Add("Temperature", "Temperature");
            dictMappingDDToProperty.Add("Pump Status", "PumpStatus");
            dictMappingDDToProperty.Add("Survey Type", "InsiteAzimType");
            dictMappingDDToProperty.Add("Survey Amb Stat", "InsiteAzimStat");
            dictMappingDDToProperty.Add("Azimuth/Amb1", "InsiteAzimAmb1");
            dictMappingDDToProperty.Add("Azimuth/Amb2", "InsiteAzimAmb2");
            dictMappingDDToProperty.Add("Azimuth/Raw", "MWDLongCollar");
            dictMappingDDToProperty.Add("Azimuth/Abs", "MWDShortCollar");
            dictMappingDDToProperty.Add("Inclination", "MWDInclination");

            return dictMappingDDToProperty;
        }

        private static RawSurvey ProcessAzimuth(RawSurvey survey)
        {
            try
            {
                survey.AzimuthType = MxSAzimuthTypeEnum.NA;
                if (survey.InsiteAzimType == "Short Collar")
                    survey.AzimuthType = MxSAzimuthTypeEnum.ShortCollar;
                else if (survey.InsiteAzimType == "Long Collar")
                    survey.AzimuthType = MxSAzimuthTypeEnum.LongCollar;
                survey.Inclination = survey.MWDInclination;
                var mwShortCollar = survey.InsiteAzimAmb1;
                if (!string.IsNullOrEmpty(survey.InsiteAzimStat) && string.Equals(survey.InsiteAzimStat, "Second"))
                {
                    mwShortCollar = survey.InsiteAzimAmb2;
                }
                if (mwShortCollar != null)
                    survey.MWDShortCollar = mwShortCollar;
                CorrectAzimuth(survey);
            }
            catch (Exception exception)
            {
                System.Diagnostics.Trace.WriteLine(exception.Message);
            }

            return survey;
        }

        private static MxSSurveyPumpStatus ToPumpStatus(string insitePumpStatus)
        {
            // Insite has Up, Down, Off, On
            // if see Up/Down set MS status to NA
            MxSSurveyPumpStatus ps = MxSSurveyPumpStatus.NA;
            if (!string.IsNullOrWhiteSpace(insitePumpStatus))
            {
                if (insitePumpStatus.ToUpper() == "OFF" || insitePumpStatus.ToUpper() == "DOWN")
                    ps = MxSSurveyPumpStatus.Off;
                if (insitePumpStatus.ToUpper() == "ON" || insitePumpStatus.ToUpper() == "UP")
                    ps = MxSSurveyPumpStatus.On;
            }
            return ps;
        }

        private static void CorrectAzimuth(RawSurvey rawSurvey)
        {
            if (rawSurvey.Azimuth != null)
                rawSurvey.Azimuth = rawSurvey.Azimuth.Limit360();
            if (rawSurvey.MWDLongCollar != null)
                rawSurvey.MWDLongCollar = rawSurvey.MWDLongCollar.Limit360();
            if (rawSurvey.MWDShortCollar != null)
                rawSurvey.MWDShortCollar = rawSurvey.MWDShortCollar.Limit360();
        }

      

        public string BrowseInsiteServer()
        {
            if (_db == null)
            {
                _db = new AdiDB();
            }
            if (!_db.SelectServer())
            {
                return null;
            }
            _db.Initialize(_db.Server);
            return _db.Server;
        }

        
        public ServerBrowseResult BrowseInsiteServerWithDomain()
        {
            var result = new ServerBrowseResult
            {
                Cancelled = true
            };

            try
            {
                var serverAddress = BrowseInsiteServer();

                if (string.IsNullOrEmpty(serverAddress))
                {
                    result.Cancelled = true;
                    return result;
                }

                result.ServerAddress = serverAddress;
                result.Cancelled = false;

                var cachedDomain = InsiteDomainCache.GetDomainForServer(serverAddress);
                if (!string.IsNullOrEmpty(cachedDomain) && cachedDomain != "Unknown")
                {
                    result.DomainName = cachedDomain;
                    return result;
                }

                result.DomainName = PromptForDomainName(serverAddress);

                if (!string.IsNullOrEmpty(result.DomainName))
                {
                    InsiteDomainCache.AddOrUpdateMapping(result.ServerAddress, result.DomainName);
                }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"Error browsing with domain: {ex.Message}");
                result.Cancelled = true;
                return result;
            }
        }

        private string PromptForDomainName(string serverAddress)
        {
            try
            {
                return "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

       
        public List<string> GetWellListAsync(string insiteServer)
        {
            return GetWellListAsync(insiteServer, "", "");
        }

        public List<string> GetWellListAsync(string insiteServer, string username, string password)
        {
            return InsiteUtil.GetWellList(insiteServer, username, password);
        }

        public string GetCurrentWellName(string insiteServer)
        {
            return GetCurrentWellName(insiteServer, "", "");
        }

      
        public string GetCurrentWellName(string insiteServer, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                return _db.CurrentWell;
            }
        }

     
        public List<RawSurvey> GetSurveysOfDescriptionAsync(string insiteServer, string wellName, string run,
            string record, string description)
        {
            return GetSurveysOfDescriptionAsync(insiteServer, wellName, run, record, description, "", "");
        }

   
        public List<RawSurvey> GetSurveysOfDescriptionAsync(string insiteServer, string wellName, string run,
            string record, string description, string username, string password)
        {
            return InsiteUtil.GetSurveysOfDescription(insiteServer, wellName, run, record, description, username, password);
        }

        public List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWellAsync(string insiteServer, string well)
        {
            return GetInsiteSurveyDescriptionOfWellAsync(insiteServer, well, "", "");
        }

 
        public List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWellAsync(string insiteServer, string well, string username, string password)
        {
            return InsiteUtil.GetInsiteSurveyDescriptionOfWell(insiteServer, well, username, password);
        }

    
        public bool ValidateConnection(string insiteServer, string username, string password)
        {
            lock (_dbLock)
            {
                return !GetAdiDB(username, password, insiteServer);
            }
        }

    

        internal static List<string> GetWellList(string insiteServer, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                return _db.QueryWellList();
            }
        }

        internal static List<string> GetWellList(string insiteServer)
        {
            return GetWellList(insiteServer, "", "");
        }

        internal static List<string> GetRunList(string insiteServer, string wellName, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                return _db.QueryRunList(wellName, false);
            }
        }

        internal static List<string> GetRunList(string insiteServer, string wellName)
        {
            return GetRunList(insiteServer, wellName, "", "");
        }

        internal static List<string> GetRecordOfRun(string insiteServer, string wellName, string run, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                return _db.QueryRecordList(wellName, run);
            }
        }

        internal static List<string> GetRecordOfRun(string insiteServer, string wellName, string run)
        {
            return GetRecordOfRun(insiteServer, wellName, run, "", "");
        }

        internal static List<string> GetDesciptionsOfRecord(string insiteServer, string wellName, string run,
            string record, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                return _db.QueryRecDesc(wellName, run, record);
            }
        }

        internal static List<string> GetDesciptionsOfRecord(string insiteServer, string wellName, string run,
            string record)
        {
            return GetDesciptionsOfRecord(insiteServer, wellName, run, record, "", "");
        }

        internal static List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWell(string insiteServer, string well, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;
                List<string> runs = new List<string>();
                List<InsiteHierarchy> insiteSurveyDescriptions = null;
                insiteSurveyDescriptions = new List<InsiteHierarchy>();
                var rs = InsiteUtil.GetRunList(insiteServer, well, username, password);
                if (rs != null)
                {
                    foreach (string r in rs)
                    {
                        var recs = InsiteUtil.GetRecordOfRun(insiteServer, well, r, username, password);
                        if (recs != null)
                        {
                            foreach (var rec in recs)
                            {
                                if (rec == "Survey" || rec == "Survey Disabled")
                                {
                                    var ds = InsiteUtil.GetDesciptionsOfRecord(insiteServer, well, r, rec, username, password);
                                    if (ds != null)
                                    {
                                        foreach (var d in ds)
                                        {
                                            insiteSurveyDescriptions.Add(new InsiteHierarchy(well, r, rec, d));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return insiteSurveyDescriptions;
            }
        }

        internal static List<InsiteHierarchy> GetInsiteSurveyDescriptionOfWell(string insiteServer, string well)
        {
            return GetInsiteSurveyDescriptionOfWell(insiteServer, well, "", "");
        }

        internal static List<RawSurvey> GetSurveysOfDescription(string insiteServer, string wellName, string run,
            string record, string description, string username, string password)
        {
            lock (_dbLock)
            {
                if (GetAdiDB(username, password, insiteServer))
                    return null;

                Dictionary<string, string> dict = GetSurveyMappingDictionary();
                AdiDataSet adiDataset = null;
                object data = null;
                List<RawSurvey> rawSurveys = new List<RawSurvey>();
                try
                {
                    adiDataset = new AdiDataSet(_db, record, description, AdiRecord.OpenMode.Read, false);
                    adiDataset.Well = wellName;
                    adiDataset.Run = run;

                    List<AdiVarInfo> listVarInfo = adiDataset.GetVariableInfoList();
                    foreach (AdiVarInfo varInfo in listVarInfo)
                    {
                        int nUnitType = _db.QueryUnitType(varInfo.VarName);
                        varInfo.VarUnit = _db.QueryUnitOptionShortName(nUnitType);
                    }
                    adiDataset.SetVariables(listVarInfo.ToArray());

                    lock (_db.Server)
                    {
                        if (adiDataset.Open())
                        {
                            int nCountRead = 0;
                            while (adiDataset.Read(100, ref nCountRead))
                            {
                                for (int nIndex = 0; nIndex < nCountRead; nIndex++)
                                {
                                    RawSurvey newElement = new RawSurvey();
                                    newElement.Enabled = record.Contains("Disabled") ? false : true;
                                    newElement.PumpStatus = MxSSurveyPumpStatus.NA;
                                    Type typeInfo = newElement.GetType();
                                    foreach (string key in dict.Keys)
                                    {
                                        try
                                        {
                                            PropertyInfo propInfo = typeInfo.GetProperty(dict[key]);
                                            if (propInfo != null)
                                            {
                                                if (adiDataset.GetVariantValue(ref data,
                                                    adiDataset.GetVariableIndex(key), nIndex))
                                                {
                                                    if (dict[key] == "PumpStatus")
                                                    {
                                                        if (data != null)
                                                            newElement.PumpStatus = ToPumpStatus(data as string);
                                                        continue;
                                                    }

                                                    if (propInfo.PropertyType.AssemblyQualifiedName.ToLower()
                                                            .Contains("boolean"))
                                                    {
                                                        string strData = data.ToString().ToLower();
                                                        if (strData.Equals("yes") || strData.Equals("no"))
                                                        {
                                                            data = strData.Equals("yes");
                                                        }
                                                    }

                                                    Type type = Type.GetType(propInfo.PropertyType.AssemblyQualifiedName);
                                                    bool nullable = type.IsGenericType &&
                                                                    type.GetGenericTypeDefinition() ==
                                                                    typeof(Nullable<>);
                                                    data = nullable
                                                        ? Convert.ChangeType(data, Nullable.GetUnderlyingType(type))
                                                        : Convert.ChangeType(data, type);
                                                    if (data == null)
                                                    {
                                                        data = "";
                                                    }
                                                    MethodInfo methodInfo = propInfo.GetSetMethod();
                                                    methodInfo.Invoke(newElement, new object[] {data});
                                                }
                                            }
                                            else
                                            {
                                                System.Diagnostics.Trace.WriteLine(string.Format("{0}.{1} is Null!", key,
                                                    dict[key]));
                                            }
                                        }
                                        catch
                                        {
                                        } //if the data is bogus, skip setting that property
                                    }
                                    newElement.ImportSource = MxSImportFileType.ADI;
                                    rawSurveys.Add(newElement);
                                }
                            }
                        }
                        adiDataset.Close();
                    }
                }
                catch (Exception e)
                {
                    System.Diagnostics.Trace.WriteLine(e.Message);
                }
                finally
                {
                    if (adiDataset != null)
                    {
                        adiDataset.Close();
                        adiDataset.Dispose();
                    }
                }

                return rawSurveys.Select(o => ProcessAzimuth(o)).ToList();
            }
        }

        internal static List<RawSurvey> GetSurveysOfDescription(string insiteServer, string wellName, string run,
            string record, string description)
        {
            return GetSurveysOfDescription(insiteServer, wellName, run, record, description, "", "");
        }

        #endregion

        public void Dispose()
        {
            _db = null;
        }

        public List<InsiteDomain> GetAvailableDomains()
        {
            
            return new List<InsiteDomain>();
        }

        public List<string> GetServersInDomain(string domainName)
        {
       
            return new List<string>();
        }

        public InsiteServerInfo GetServerInfo(string serverAddress)
        {
         
            return new InsiteServerInfo();
        }

        public bool ValidateServerConnection(string serverAddress)
        {

            return true;
        }

        public ServerConnection BrowseForServerWithDomain()
        {
           
            return new ServerConnection();
        }
    }
}
