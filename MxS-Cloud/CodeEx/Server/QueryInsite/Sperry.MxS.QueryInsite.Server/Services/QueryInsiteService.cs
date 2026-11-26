using Halliburton.INSITE.ClassAdi;
using Sperry.MxS.CoordSys.Common.Constants;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Extensions;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.QueryInsite.Server.Domain.Constants;
using Sperry.MxS.QueryInsite.Server.Domain.Enums;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;

namespace Sperry.MxS.QueryInsite.Server.Services
{
    public class QueryInsiteService:IQueryInsiteService
    {
        private string _selectedInsiteServer = "-LOCAL-";
        private string _wellName= "2_8-C-2";
        public string WellName;
        private string _serverUnitSet;
        private bool Connected { get; set; }
        public QueryInsiteService()
        {

        }

        public List<string> QueryADI()
        {
            IEnumerable<string> WellList = null;
            try
            {
                var adi = new AdiDB();
                if (adi.Initialize(_selectedInsiteServer))
                {
                    WellList = GetWellNames(adi);
                    if (WellList != null && !WellList.Contains(_wellName))
                        WellName = adi.CurrentWell;
                }
                else
                {
                    WellList = null;
                }
            }
            catch (Exception)
            {

            }
            return WellList.ToList();
        }

        //todo should move to other class. not here
        public Well GetWellSummary( string wellname, string ipAddress, Well well,  string importADIServer)
        {
            bool needCompare = well.State != MxSState.Added;
            if (wellname == null)
            {
                wellname = string.Empty;
            }
            if (ipAddress == null)
            {
                ipAddress = string.Empty;
            }

            //var dialog = ServiceLocator.Current.GetInstance<WellSelectorView>();
            //var vm = dialog.DataContext as WellSelectorViewModel;
            //vm.WellName = wellname;
            //vm.SelectedInsiteServer = string.IsNullOrEmpty(ipAddress) ? InsiteServerCache.GetTopFrequentlyServer() : ipAddress;
            //if (dialog.ShowDialogWithParent() == false)
            //{
            //    return null;
            //}
            //wellname = vm.WellName;
            //ipAddress = vm.SelectedInsiteServer;
            //importADIServer = vm.SelectedInsiteServer;
            var importWell = GetWellInfo(wellname, ipAddress);

            if (!needCompare)
            {
                return importWell;
            }
            return importWell;
        }


        private T GetWellData<T>(AdiDB conn, string wellID, Dictionary<string, string> variblesMapping, AdiUnitInfo unitInfo)
        {
            if (conn == null)
            {
                return default(T);
            }
            if (wellID == null)
            {
                return default(T);
            }

            var ds = new AdiDataSet(conn, "Well Info", "", AdiRecord.OpenMode.Read, false) { Well = wellID, Run = "Well Based", BagDataMode = true };

            var bagDataSet = new AdiBagData(ds, "Well Info", AdiRecord.OpenMode.Read);

            var listVarInfo = new List<AdiVarInfo>();
            foreach (string key in variblesMapping.Keys)
            {
                try
                {
                    //TODO: these variable infos should be cached or hard coded.
                    int nUnitType = conn.QueryUnitType(key);
                    string strVarUnit = conn.QueryUnitOptionShortName(nUnitType);

                    var varInfo = new AdiVarInfo(key, strVarUnit, ds.GetVarType(key));
                    listVarInfo.Add(varInfo);
                    if (key.Contains("UTM"))
                    {
                        QueryUTMUnitInfo(conn, unitInfo, nUnitType);
                    }
                }
                catch (Exception ex)
                {
                    // Log warning for debugging - especially for Magnetic Field and Magnetic Dip
                    System.Diagnostics.Debug.WriteLine($"Warning: Could not add variable '{key}' to bag data: {ex.Message}");
                }
            }
            bagDataSet.RemoveAllVariables();
            bagDataSet.AddVariables(listVarInfo);

            // TODO 4: read!
            var objectToReturn = Activator.CreateInstance<T>();

            lock (conn.Server)
            {
                #region Well Info

                if (ds.Open() && bagDataSet.Open())
                {
                    if (bagDataSet.Read())
                    {
                        object data = null;
                        for (int nVarInfoIndex = 0; nVarInfoIndex < listVarInfo.Count; nVarInfoIndex++)
                        {
                            try
                            {
                                if (bagDataSet.GetVariantValue(ref data, nVarInfoIndex, 0))
                                {
                                    // TODO 5: parse to type WellInfo
                                    //Type typeInfo = objectToReturn.GetType();
                                    //PropertyInfo propInfo = typeInfo.GetProperty(variblesMapping[listVarInfo[nVarInfoIndex].VarName]);
                                    //MethodInfo methodInfo = propInfo.GetSetMethod();
                                    //if (data != null && data.ToString() != "")
                                    //{
                                    //    data = Convert.ChangeType(data,
                                    //        Type.GetType(propInfo.PropertyType.AssemblyQualifiedName));
                                    //    methodInfo.Invoke(objectToReturn, new object[] { data });
                                    //}
                                    AssignValue(objectToReturn, variblesMapping[listVarInfo[nVarInfoIndex].VarName], data);
                                }
                                else
                                {
                                    // Log when value retrieval fails
                                    string varName = listVarInfo[nVarInfoIndex].VarName;
                                    System.Diagnostics.Debug.WriteLine($"Warning: Could not get value for variable '{varName}'");
                                }
                            }
                            catch (Exception ex)
                            {
                                string varName = listVarInfo[nVarInfoIndex].VarName;
                                System.Diagnostics.Debug.WriteLine($"Error processing variable '{varName}': {ex.Message}");
                            }
                        }
                    }
                }
                bagDataSet.Close();
                ds.Close();

                #endregion

                #region TieIn

                var dsTieIn = new AdiDataSet(conn, "Desc Survey", "Survey", AdiRecord.OpenMode.Read, false) { Well = wellID, Run = "Well Based", BagDataMode = true };
                if (dsTieIn.Open())
                {
                    StringCollection ar = new StringCollection();
                    ar.Add("Azimuth");
                    ar.Add("Depth");
                    //ar.Add("Desc End Flag");
                    ar.Add("E/W Departure");
                    ar.Add("Inclination");
                    ar.Add("N/S Departure");
                    ar.Add("TVD");
                    //ar.Add("Updata on Chng");
                    AdiBagData bd = new AdiBagData(dsTieIn, AdiRecord.OpenMode.Read);
                    bd.AddVariables(ar);
                    string[] bag = new string[6];
                    if (bd.Open())
                    {
                        if (bd.Read())
                        {
                            for (int i = 0; i < 6; i++)
                            {
                                bd.GetTextValue(ref bag[i], i, 0);
                            }
                            //MeasuredDepth = bag[1];
                            //Inclination = bag[3];
                            //Azimuth = bag[0];
                            //TVD = bag[5];
                            //NSDeparture = bag[4];
                            //EWDeparture = bag[2];
                            AssignValue(objectToReturn, "Azimuth", bag[0]);
                            AssignValue(objectToReturn, "MeasuredDepth", bag[1]);
                            AssignValue(objectToReturn, "EWDeparture", bag[2]);
                            AssignValue(objectToReturn, "Inclination", bag[3]);
                            AssignValue(objectToReturn, "NSDeparture", bag[4]);
                            AssignValue(objectToReturn, "TVD", bag[5]);
                        }
                        bd.Close();
                        bd.Dispose();
                    }
                    dsTieIn.Close();
                }
                dsTieIn.Dispose();

                #endregion
            }
            return objectToReturn;
        }


        private void QueryUTMUnitInfo(AdiDB conn, AdiUnitInfo unitInfo, int nUnitType)
        {
            string strUnitType = conn.QueryUnitTypeName(nUnitType);
            unitInfo.UnitTypeName = strUnitType;
            conn.QueryUnitInfo(unitInfo);
        }


        private AdiDB Setup(params string[] connectionParameters)
        {
            if (connectionParameters == null || !connectionParameters.Any())
            {
                return null;
            }

            // TODO: handle insite username and password
            //var conn = new AdiDB();
            var conn = new AdiDB(0, false, true, null);
            conn.SilentMode = true;
            Connected = conn.Initialize(connectionParameters[0]);
            if (Connected)
            {
                _serverUnitSet = conn.UnitSetName;
                if (_serverUnitSet.ToUpper() != "ENGLISH")
                {
                    conn.LoadUnitSet("English");
                }
            }
            return conn;
        }


        private Well GetWellInfo(string wellID, params string[] connectionParameters)
        {
            // TODO 0: check parameters
            // TODO 1: setup insite connection
            var conn = Setup(connectionParameters);
            // TODO, NOTIFY: consider about the user and passwrord for INSITE
            if (conn == null)
            {
                return null;
            }
            // TODO 3: setup variables
            Dictionary<string, string> dictMappingDDToProperty = new Dictionary<string, string>();
            dictMappingDDToProperty.Add("Well Name", "Name");
            dictMappingDDToProperty.Add("Well Type", "WellType");
            dictMappingDDToProperty.Add("Region", "Region");
            dictMappingDDToProperty.Add("Rig Name", "Rig");
            dictMappingDDToProperty.Add("Country Name", "Country");
            dictMappingDDToProperty.Add("District", "District");
            dictMappingDDToProperty.Add("Customer Name", "Customer");
            //dictMappingDDToProperty.Add("Contractor", "Company");
            dictMappingDDToProperty.Add("Field Name", "FieldName");
            dictMappingDDToProperty.Add("Job Number", "JobNumber");
            dictMappingDDToProperty.Add("API S/N", "APINumber");
            //?dictMappingDDToProperty.Add("Unit Set", "Unit Set");
            dictMappingDDToProperty.Add(InsiteConstant.TimeZoneLable, "TimeZone");
            //dictMappingDDToProperty.Add("Elevation", "Elevation");

            //clsMaxSurveyUtilGeneric.AddBagData(aData, "TVDss Correctn", "", oWell.Elevation.ToString());
            //?dictMappingDDToProperty.Add("Cart Reference", "CartReference");
            //?dictMappingDDToProperty.Add("Geo Reference", "GeoReference");
            //?dictMappingDDToProperty.Add("LLGroup", "Group");


            dictMappingDDToProperty.Add("TVDss Correctn", "Elevation");
            dictMappingDDToProperty.Add("North Reference", "NorthReference");

            //Location
            dictMappingDDToProperty.Add("Latitude", "Latitude");
            dictMappingDDToProperty.Add("Longitude", "Longitude");
            dictMappingDDToProperty.Add("UTM Y", "Northing");
            dictMappingDDToProperty.Add("UTM X", "Easting");

            dictMappingDDToProperty.Add("Cart Proj Methd", "ProjectionMethod");
            dictMappingDDToProperty.Add("Cart Reference", "ProjectionReference");
            dictMappingDDToProperty.Add("Cart Grid Sys", "ProjectionGridSystem");
            dictMappingDDToProperty.Add("XYGroup", "ProjectionGroup");
            dictMappingDDToProperty.Add("Cart Coord Desc", "ProjectionDescription");
            dictMappingDDToProperty.Add("Well Head N/S", "WellheadOffsetNS");
            dictMappingDDToProperty.Add("Well Head E/W", "WellheadOffsetEW");

            //Magnet Settings
            dictMappingDDToProperty.Add("Magnetic Model", "MagneticModel");
            dictMappingDDToProperty.Add("Mag Data Date", "MagneticCalcDate");
            //dictMappingDDToProperty.Add("Magnetic Field", "MagFieldStrength");            
            //dictMappingDDToProperty.Add("Magnetic Dip", "MagDip");
            dictMappingDDToProperty.Add("Magnetic Field", "BTotal");
            dictMappingDDToProperty.Add("Magnetic Dip", "Dip");
            dictMappingDDToProperty.Add("Magnetic Decl", "Declination");
            dictMappingDDToProperty.Add("Mag Data Source", "MagDataSource");
            //dictMappingDDToProperty.Add("Azm Total Corr", "TotalCorrection");
            dictMappingDDToProperty.Add("Grid Correction", "GridConvergence");
            //dictMappingDDToProperty.Add("Grid Correction", "Convergence");
            //dictMappingDDToProperty.Add("Projection Type", "ProjectionDescription");
            dictMappingDDToProperty.Add("Centrl Meridian", "ProjectionCentralMeridian");

            var unitInfo = new AdiUnitInfo();
            var well = GetWellData<Well>(conn, wellID, dictMappingDDToProperty, unitInfo);
            if (well != null)
            {
                well.InsiteWellId = wellID;
                if (connectionParameters != null && connectionParameters.Length > 0)
                {
                    well.IpAddress = connectionParameters[0];
                    well.ImportADIServer = connectionParameters[0];
                }

                // change the northing and easting to english
                UpdateUTMValuesByUTMLength(unitInfo, well);

                if (_serverUnitSet == "Metric")
                {
                    well.UnitSystem = MxSUnitSystemEnum.Metric;
                }
                else
                {
                    well.UnitSystem = MxSUnitSystemEnum.English;
                }
                well.MagneticModel = GetMagneticModelName(well.MagneticModel);
                well.Locked = true;
                VerifyUserDefinedGridSystem(ref well);
                
                //well.Dip = DegToRad(well.Dip);
                //well.Declination = DegToRad(well.Declination);
                //well.GridConvergence = DegToRad(well.GridConvergence);
                well.Dip = well.Dip;
                well.Declination = well.Declination;
                well.GridConvergence = well.GridConvergence;
                // well.Status = WellStatus.PreSpud;

                ensureWellTimeZone(well);
                
                // Debug logging for magnetic values
                System.Diagnostics.Debug.WriteLine($"Well '{wellID}' - BTotal: {well.BTotal}, Dip: {well.Dip}, Declination: {well.Declination}");
            }
            
            return well;
        }


        private void ensureWellTimeZone(Well well)
        {
            var timeZoneInfo = well.TimeZone.GetTimeZoneByDisplayName();
            well.TimeZone = timeZoneInfo.DisplayName;
        }


        private void UpdateUTMValuesByUTMLength(AdiUnitInfo unitInfo, Well well)
        {
            if (string.Equals(unitInfo.ShortName, CartCordsUnitSets.English.GetDescription()))
            {
                well.Northing = well.Northing * MxSConstant.FEETTOMETRIC;
                well.Easting = well.Easting * MxSConstant.FEETTOMETRIC;
            }
            else if (string.Equals(unitInfo.ShortName, CartCordsUnitSets.USFeet.GetDescription()))
            {
                well.Northing = well.Northing * MxSConstant.USFEETTOMETRIC;
                well.Easting = well.Easting * MxSConstant.USFEETTOMETRIC;
            }
        }


        //private double DegToRad(double src)
        //{
        //    return src / AppConstants.Rad2Deg;
        //}


        private void VerifyUserDefinedGridSystem(ref Well well)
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

        private void AssignValue(object objectToReturn, string propName, object data)
        {
            Type typeInfo = objectToReturn.GetType();
            PropertyInfo propInfo = typeInfo.GetProperty(propName);
            if (propInfo == null)
            {
                return;
            }

            MethodInfo methodInfo = propInfo.GetSetMethod();
            if (data != null && data.ToString() != "")
            {
                Type fieldtype = Type.GetType(propInfo.PropertyType.AssemblyQualifiedName);
                if (fieldtype.IsEnum)
                {
                    data = Enum.Parse(fieldtype, data.ToString().Replace(" ", ""));
                }
                else if (fieldtype.ToString().Contains("System.DateTime"))
                {
                    data = DateTime.Parse(data.ToString());
                }
                else
                {
                    data = Convert.ChangeType(data, Type.GetType(propInfo.PropertyType.AssemblyQualifiedName));
                }

                methodInfo.Invoke(objectToReturn, new[] { data });
            }
        }
        private IEnumerable<string> GetWellNames(AdiDB adi)
        {
            var wellNames = adi.QueryWellList();
            if (wellNames != null && wellNames.Count > 0)
                wellNames = wellNames.OrderBy(name => name).ToList();
            return wellNames;
        }
    }
}
