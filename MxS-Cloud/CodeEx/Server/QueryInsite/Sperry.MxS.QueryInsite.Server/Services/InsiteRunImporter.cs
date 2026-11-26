using Halliburton.INSITE.ClassAdi;
using Sperry.MxS.CoordSys.Common.Constants;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Extensions;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;

namespace Sperry.MxS.QueryInsite.Server.Services
{
    public class InsiteRunImporter :IInsiteRunImporter
    {
        private string _selectedInsiteServer = "-LOCAL-";
        private AdiDB _db;
        public AdiDB Db
        {
            get { return _db; }
            set { this._db = value; }
        }

        public InsiteRunImporter()
        {
        }

        public void InitializeAdiDB(string _selectedInsiteServer)
        {
            _db = new AdiDB(0, false, true, null);
            _db.SilentMode = true;
            if (string.IsNullOrEmpty(_selectedInsiteServer))
            {
                _db = null;
            }

            if (_db.Initialize(_selectedInsiteServer))
            {
                if (_db.UnitSetName.ToUpper() != "ENGLISH")
                {
                    _db.LoadUnitSet("English");
                }
            }
            else
            {
                _db = null;
            }
        }




        public Run GetRun(AdiDB db, string wellId, string run, MxSToolTypeOptions toolType)
        {
            Run runInfo;
            if (!TryGetBaseRunInfo(db, wellId, run, out runInfo))
                return null;

            runInfo.RunNumber = run;

            var relateTools = GetRelateTools(db, wellId, run);
            if (relateTools.Count > 0)
            {
                if (relateTools.Contains(toolType))
                {
                    runInfo.ToolType = toolType;
                }
                else
                {
                    runInfo.ToolType = PickSurveyTool(relateTools);
                }
            }
            else
            {
                runInfo.ToolType = toolType;
            }

            runInfo.PrimaryOrSecondary = GetPrimaryOrSecondary(runInfo.ToolType, relateTools);

            double distanceToBit;
            string serialNumber;
            double toolfaceOffset;

            if (TryGetToolParameters(db, wellId, run, runInfo.ToolType.GetDescription(), out distanceToBit, out serialNumber, out toolfaceOffset))
            {
                runInfo.DistanceToBit = distanceToBit;
                runInfo.SerialNumber = serialNumber;
                runInfo.ToolfaceOffset = Math.Round(toolfaceOffset, 2);
            }

            return runInfo;
        }

        private MxSToolTypeOptions PickSurveyTool(List<MxSToolTypeOptions> surveyToolsInRun)
        {
            if (surveyToolsInRun.Count > 0)
            {
                if (surveyToolsInRun.Contains(MxSToolTypeOptions.DM))
                    return MxSToolTypeOptions.DM;
                else if (surveyToolsInRun.Contains(MxSToolTypeOptions.PCDC))
                    return MxSToolTypeOptions.PCDC;
                else if (surveyToolsInRun.Contains(MxSToolTypeOptions.PCD))
                    return MxSToolTypeOptions.PCD;
                else if (surveyToolsInRun.Contains(MxSToolTypeOptions.PCD_P4M))
                    return MxSToolTypeOptions.PCD_P4M;
                else if (surveyToolsInRun.Contains(MxSToolTypeOptions.PM_III))
                    return MxSToolTypeOptions.PM_III;

                return surveyToolsInRun[0];
            }
            else
            {
                return MxSToolTypeOptions.DM;
            }
        }

        public bool TryGetTimeRange(AdiDB db, string wellId, string run, out DateTime startDate, out DateTime endDate)
        {
            bool bSuccess = false;
            startDate = new DateTime();
            endDate = new DateTime();
            if (db == null)
                return false;
            try
            {
                using (var dsLocal = new AdiDataSet(db, MxSConstant.RunInfoRecord, string.Empty, AdiRecord.OpenMode.Read, false))
                {
                    dsLocal.Well = wellId;
                    dsLocal.Run = run;
                    lock (db.Server)
                    {
                        dsLocal.BagDataMode = true;
                        if (dsLocal.Open() || dsLocal.ReOpen())
                        {
                            object startTimeValue = null;
                            dsLocal.ReadBagData(ref startTimeValue, "Start Time", AdiVariable.VariableType.VT_DOUBLE, "");
                            object endTimeValue = null;
                            dsLocal.ReadBagData(ref endTimeValue, "End Time", AdiVariable.VariableType.VT_DOUBLE, "");

                            startDate = Convert.ToDateTime(startTimeValue);
                            endDate = Convert.ToDateTime(endTimeValue);
                            dsLocal.Close();
                            bSuccess = true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //TODO: handle exceptions
            }

            return bSuccess;

        }


        internal MxSPrimaryOrSecondary GetPrimaryOrSecondary(MxSToolTypeOptions toolType, List<MxSToolTypeOptions> relateTools)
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
                else
                {
                    var currentToolIndex = GetToolOrder(toolType);
                    var firstToolIndex = GetToolOrder(relateTools[0]);
                    var secondToolIndex = GetToolOrder(relateTools[1]);
                    return currentToolIndex <= firstToolIndex && currentToolIndex <= secondToolIndex
                        ? MxSPrimaryOrSecondary.Primary
                        : MxSPrimaryOrSecondary.Secondary;
                }
            }
            return MxSPrimaryOrSecondary.Primary;
        }

        private int GetToolOrder(MxSToolTypeOptions toolType)
        {
            var order = MxSToolTypeOptions.PCDC.GetDescription() + MxSToolTypeOptions.DM.GetDescription() +
                        MxSToolTypeOptions.PM_III.GetDescription();
            if (order.Contains(toolType.GetDescription()))
            {
                return order.IndexOf(toolType.GetDescription());
            }
            return int.MaxValue;
        }


        private List<MxSToolTypeOptions> GetRelateTools(AdiDB db, string wellId, string run)
        {
            List<MxSToolTypeOptions> tools = new List<MxSToolTypeOptions>();
            foreach (object toolTypeOption in Enum.GetValues(typeof(MxSToolTypeOptions)))
            {
                string toolTypeName = ((Enum)toolTypeOption).GetDescription();
                var dsTool = new AdiDataSet(db, toolTypeName + " Info", string.Empty, AdiRecord.OpenMode.Read, false)
                {
                    Well = wellId,
                    Run = run,
                    BagDataMode = true
                };
                if (dsTool.Open())
                {
                    tools.Add((MxSToolTypeOptions)toolTypeOption);
                }
                dsTool.Dispose();
            }
            return tools;
        }


        public Run GetRun(string serverIp, string wellId, string runNumber, MxSToolTypeOptions toolType, bool showDialog = true)
        {
            if (showDialog == false)
            {
                InitializeAdiDB(serverIp);
                return GetRun(Db, wellId, runNumber, toolType);
            }
            var run = string.Empty;
            //  ImportRunViewModel vm = null;
            if (!string.IsNullOrEmpty(runNumber))
                run = runNumber.TrimStart('0');

            //var importerView = ServiceLocator.Current.GetInstance<ImportRunView>();
            //if (importerView != null)
            //{
            //   // vm = importerView.DataContext as ImportRunViewModel;
            //    if (vm != null)
            //    {
            //        vm.SetDefaultValues(serverIp, wellId, run);
            //    }
            //}
            SetDefaultValues(serverIp, wellId, run);
            //var result = importerView.ShowDialogWithParent();
            //if (result == null || result.Value == false)
            //    return null;

            return null;
        }


        public List<Run> GetRuns(string serverIp, string wellId, string runId)
        {
            InitializeAdiDB(serverIp);
            if (Db == null || string.IsNullOrEmpty(wellId))
                return null;
            var runs = GetRuns(wellId);
            if (runs == null || runs.Count <= 0)
                return null;
            return runs.Where(run => run.RunNumber == runId).ToList();
        }

        public String GetADIServer()
        {
            return Db?.Server;
        }



        #region tool paramter

        /// <summary>
        /// get tool info from ADI db, tool info include distance to bit, serial number and toolface Offset
        /// </summary>
        /// <param name="db">target db db</param>
        /// <param name="wellId">well id of insite</param>
        /// <param name="run">run number</param>
        /// <param name="toolType">tool type in string format</param>
        /// <param name="distanceToBit">the distance from the tool to bit</param>
        /// <param name="serialNumber">serial number of the tool we using</param>
        /// <param name="toolfaceOffset">toolface Offset of the tool </param>
        /// <returns>the operation result</returns>

        private bool TryGetToolParameters(AdiDB db, string wellId, string run, string toolType, out double distanceToBit,
            out string serialNumber, out double toolfaceOffset)
        {
            distanceToBit = 0;
            toolfaceOffset = 0;
            serialNumber = string.Empty;
            if (db == null || string.IsNullOrEmpty(wellId) || string.IsNullOrEmpty(run) ||
                string.IsNullOrEmpty(toolType))
            {
                return false;
            }
            bool success = false;
            object data = null;
            string recordName = toolType + " " + "Info";
            try
            {
                using (var dataSet = new AdiDataSet(db, recordName, "", AdiRecord.OpenMode.Read, false))
                {
                    dataSet.Well = wellId;
                    dataSet.Run = run;
                    dataSet.BagDataMode = true;
                    using (var bagData = new AdiBagData(dataSet, recordName, AdiRecord.OpenMode.Read))
                    {
                        var listVarInfo = new List<AdiVarInfo>();
                        int nUnitType = db.QueryUnitType("SN Insert");
                        string strVarUnit = db.QueryUnitOptionShortName(nUnitType);
                        var varInfo = new AdiVarInfo("SN Insert", strVarUnit, dataSet.GetVarType("SN Insert"));
                        listVarInfo.Add(varInfo);

                        nUnitType = db.QueryUnitType("Dist From Bit");
                        strVarUnit = db.QueryUnitOptionShortName(nUnitType);
                        varInfo = new AdiVarInfo("Dist From Bit", strVarUnit, dataSet.GetVarType("Dist From Bit"));
                        listVarInfo.Add(varInfo);

                        nUnitType = db.QueryUnitType("Toolface Offset");
                        strVarUnit = db.QueryUnitOptionShortName(nUnitType);
                        varInfo = new AdiVarInfo("Toolface Offset", strVarUnit, dataSet.GetVarType("Toolface Offset"));
                        listVarInfo.Add(varInfo);

                        bagData.RemoveAllVariables();
                        bagData.AddVariables(listVarInfo);

                        lock (db.Server)
                        {
                            if (dataSet.Open() && bagData.Open())
                            {
                                if (bagData.Read())
                                {
                                    var index = bagData.GetVariableIndex("SN Insert");
                                    if (index != -1)
                                    {
                                        if (bagData.GetVariantValue(ref data, index, 0))
                                        {
                                            serialNumber = data.ToString();
                                            success = true;
                                        }
                                    }

                                    index = bagData.GetVariableIndex("Dist From Bit");
                                    if (index != -1)
                                    {
                                        if (bagData.GetVariantValue(ref data, index, 0))
                                        {
                                            distanceToBit = (double)data;
                                            success = true;
                                        }
                                    }

                                    index = bagData.GetVariableIndex("Toolface Offset");
                                    if (index != -1)
                                    {
                                        if (bagData.GetVariantValue(ref data, index, 0))
                                        {
                                            toolfaceOffset = (double)data;
                                            success = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //TODO: Report error to the processing application
            }
            return success;
        }

        #endregion

        #region basic run info

        /// <summary>
        /// get the base run info from a speicfic well / run, base run info include survey source, start depth and end depth.
        /// </summary>
        /// <param name="db">target db db</param>
        /// <param name="wellId">well id of insite</param> 
        /// <param name="run">run number</param>
        /// <param name="runInfo">output run info, it will be null, if the operation fault</param>
        /// <returns>the operation result</returns>

        private bool TryGetBaseRunInfo(AdiDB db, string wellId, string run, out Run runInfo)
        {
            bool success = false;
            bool hasDescriptor = true;
            runInfo = new Run { RunNumber = run, StartDepth = 0, EndDepth = 0, IsPending = false };
            //the run.RunName setter will format the value correctly.
            //runInfo.FormatRunNumber();
            run = run.TrimStart('0');
            if (db == null || string.IsNullOrEmpty(wellId) || string.IsNullOrEmpty(run))
            {
                return false;
            }
            string surveyDescription = string.Empty;
            success = GetDescSourceFromSag(db, wellId, run, ref surveyDescription);

            if (!success)
            {
                success = GetDescSourceFromDescriptor(db, wellId, run, ref surveyDescription);
            }

            if (!success)
            {
                // could not get survey source from descriptor, mark has descriptor false, do not try to retrieve depth anymore
                hasDescriptor = false;

                // give a default survey description
                surveyDescription = "Realtime";

                // valide the default survey
                success = IsDescriptionValide(db, wellId, run, MxSConstant.SurveyRecord, surveyDescription);
            }
            runInfo.SurveyDescription = surveyDescription;

            if (hasDescriptor)
            {
                //get start depth & end depth
                double startDepth;
                double endDepth;
                if (TryGetRunDepth(db, wellId, run, out startDepth, out endDepth))
                {
                    runInfo.StartDepth = startDepth;
                    runInfo.EndDepth = endDepth;
                }
            }
            DateTime startTime;
            DateTime endTime;
            if (TryGetTimeRange(db, wellId, run, out startTime, out endTime))
            {
                runInfo.StartTime = startTime;
                runInfo.EndTime = endTime;
            }

            return success;
        }

        /// <summary>
        /// try get run start and end depth
        /// </summary>
        /// <param name="db"></param>
        /// <param name="wellId"></param>
        /// <param name="run"></param>
        /// <param name="startDepth"></param>
        /// <param name="endDepth"></param>
        /// <returns></returns>

        private bool TryGetRunDepth(AdiDB db, string wellId, string run, out double startDepth, out double endDepth)
        {
            bool bSuccess = false;
            startDepth = 0;
            endDepth = 0;
            object data = null;

            //Stopwatch watch = new Stopwatch();
            //watch.Start();
            if (db == null)
                return false;

            //Query current survey descriptor's description
            string description = db.QueryCurrentStringValue(AdiDB.QueryValueType.SurveyDescriptor);
            if (string.IsNullOrEmpty(description))
                return false;

            try
            {
                using (var dsLocal = new AdiDataSet(db, MxSConstant.DescSurveyRecord, description, AdiRecord.OpenMode.Read, false))
                {
                    dsLocal.Well = wellId;
                    dsLocal.Run = MxSConstant.WellBased; //we disregard the run parameter, since the info is in run 0

                    List<AdiVarInfo> listVarInfo = dsLocal.GetVariableInfoList();
                    foreach (AdiVarInfo varInfo in listVarInfo)
                    {
                        //we want these units to be in our MaxSurvey unit set,
                        //not with the unit set in m_adiRTOInfo.ADIDB
                        //(which currently uses local because ServerUnitSet
                        //doesn't work)
                        int nUnitType = db.QueryUnitType(varInfo.VarName);
                        varInfo.VarUnit = db.QueryUnitOptionShortName(nUnitType);
                    }
                    dsLocal.SetVariables(listVarInfo.ToArray());

                    lock (db.Server)
                    {
                        if (dsLocal.Open())
                        {
                            int RowCount = 0;
                            while (bSuccess == false && dsLocal.Read(100, ref RowCount))
                            {
                                for (int i = 0; i < RowCount; i++)
                                {
                                    if (dsLocal.GetVariantValue(ref data, dsLocal.GetVariableIndex("Run Number"), i))
                                    {
                                        if (data != null && data.ToString().Equals(run))
                                        {
                                            if (dsLocal.GetVariantValue(ref data,
                                                dsLocal.GetVariableIndex("Start Depth"), i))
                                            {
                                                startDepth = (double)data;
                                                if (dsLocal.GetVariantValue(ref data,
                                                    dsLocal.GetVariableIndex("End Depth"),
                                                    i))
                                                {
                                                    endDepth = (double)data;
                                                    bSuccess = true;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //TODO: handle exceptions
            }

            return bSuccess;
        }

        /// <summary>
        /// Get SAG Description Source 
        /// </summary>
        /// <param name="db"></param>
        /// <param name="strSagDescSource"></param>
        /// <param name="strError"></param>
        /// <param name="wellId"></param>
        /// <returns></returns>

        public static bool GetDescSourceFromSag(AdiDB db, string wellId, string run, ref string strSagDescSource)
        {
            if (db == null)
                return false;
            bool bSuccess = false;
            object data = null;
            try
            {
                lock (db.Server)
                {
                    using (
                        var dsLocal = new AdiDataSet(db, MxSConstant.SagInfoRecord, MxSConstant.SagInfoDescription,
                            AdiRecord.OpenMode.Read, false))
                    {
                        dsLocal.Well = wellId;
                        dsLocal.Run = run;
                        dsLocal.BagDataMode = true;
                        using (var bagLocal = new AdiBagData(dsLocal, MxSConstant.SagInfoRecord, AdiRecord.OpenMode.Read))
                        {
                            var listVarInfo = new List<AdiVarInfo>();
                            //TODO: read more and refactor
                            int nUnitType = db.QueryUnitType("SAG Source Desc");
                            string strVarUnit = db.QueryUnitOptionShortName(nUnitType);
                            //TODO: end
                            var varInfo = new AdiVarInfo("SAG Source Desc", strVarUnit,
                                dsLocal.GetVarType("SAG Source Desc"));
                            listVarInfo.Add(varInfo);
                            bagLocal.RemoveAllVariables();
                            bagLocal.AddVariables(listVarInfo);

                            if (dsLocal.Open() && bagLocal.Open())
                            {
                                if (bagLocal.Read())
                                {
                                    if (bagLocal.GetVariantValue(ref data, 0, 0))
                                    {
                                        strSagDescSource = data.ToString();
                                        bSuccess = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //TODO: record and process the exception!
            }
            return bSuccess;
        }


        private static bool GetDescSourceFromDescriptor(AdiDB db, string wellId, string run,
            ref string strCurSurveyDescDescription)
        {
            if (db == null)
                return false;

            string strCurSurveyDesc = db.QueryCurrentStringValue(AdiDB.QueryValueType.SurveyDescriptor);
            if (strCurSurveyDesc == null)
                return false;
            bool success = false;

            try
            {
                lock (db.Server)
                {
                    using (
                        var dsLocal = new AdiDataSet(db, MxSConstant.DescSurveyRecord, strCurSurveyDesc,
                            AdiRecord.OpenMode.Read, false))
                    {
                        dsLocal.Well = wellId;
                        dsLocal.Run = "Well Based";


                        if (dsLocal.Open())
                        {
                            int rowCount = 0;
                            object data = null;
                            while (success == false && dsLocal.Read(100, ref rowCount))
                            {
                                for (int i = 0; i < rowCount; i++)
                                {
                                    if (dsLocal.GetVariantValue(ref data, dsLocal.GetVariableIndex("Run Number"), i))
                                    {
                                        if (data != null && data.ToString().Equals(run))
                                        {
                                            if (dsLocal.GetVariantValue(ref data,
                                                dsLocal.GetVariableIndex("Description"), i))
                                            {
                                                strCurSurveyDescDescription = (string)data;
                                                success = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //TODO: record and process the exception!
            }
            return success;
        }


        private static bool IsDescriptionValide(AdiDB db, string well, string run, string record, string desc)
        {
            if (db == null || string.IsNullOrEmpty(desc) || string.IsNullOrEmpty(well) || string.IsNullOrEmpty(run) ||
                string.IsNullOrEmpty(record))
                return false;
            var descCollection = db.QueryRecDesc(well, run, record);
            return (descCollection != null && descCollection.Contains(desc));
        }

        #endregion

        #region utilities


        public List<string> GetWells()
        {
            if (Db == null)
                return null;
            return Db.QueryWellList();
        }


        public string GetCurrentWellName()
        {
            if (Db == null)
                return null;
            return Db.CurrentWell;
        }


        public List<Run> GetRuns(string wellId)
        {
            if (Db == null || string.IsNullOrEmpty(wellId))
                return null;
            var runs = Db.QueryRunList(wellId, false);
            if (runs == null || runs.Count == 0)
                return null;
            var response = new List<Run>();
            foreach (var run in runs)
            {
                var relateTools = GetRelateTools(Db, wellId, run);
                if (relateTools == null || relateTools.Count == 0)
                {
                    var runInfo = GetRun(Db, wellId, run, MxSToolTypeOptions.DM);
                    if (runInfo != null)
                        response.Add(runInfo);
                }
                else
                {
                    foreach (var tool in relateTools)
                    {
                        var runInfo = GetRun(Db, wellId, run, tool);
                        if (runInfo != null)
                            response.Add(runInfo);
                    }
                }
            }
            return response;
        }

        public void UpdateRunFromImportedRun(Run importedRun, Run existingRun)
        {
            if (importedRun == null)
            {
                return;
            }

            existingRun.RunNumber = importedRun.RunNumber;
            existingRun.SurveyDescription = importedRun.SurveyDescription;
            existingRun.StartDepth = importedRun.StartDepth;
            existingRun.StartTime = importedRun.StartTime;
            existingRun.ToolType = importedRun.ToolType;
            existingRun.DistanceToBit = importedRun.DistanceToBit;
            existingRun.SerialNumber = importedRun.SerialNumber;
            existingRun.EndDepth = importedRun.EndDepth;
            existingRun.EndTime = importedRun.EndTime;
            existingRun.PrimaryOrSecondary = importedRun.PrimaryOrSecondary;
            existingRun.ToolfaceOffset = importedRun.ToolfaceOffset;
            existingRun.InclinationTolerance = importedRun.InclinationTolerance;
            existingRun.AzimuthLongCollarTolerance = importedRun.AzimuthLongCollarTolerance;
        }


        //public void SetDefaultValues(string serverIp, string wellId, string run)
        //{
        //    if (string.IsNullOrEmpty(serverIp) && InsiteServerCache.GetTopFrequentlyServer() == null)
        //        return;
        //    var server = string.IsNullOrEmpty(serverIp) ? InsiteServerCache.GetTopFrequentlyServer() : serverIp;
        //    _selectedInsiteServer = server;
        //    _importer.Db = null;
        //    _busyIndicatorService.Show("Loading from Insite...\nPress Esc key to cancel", VisualHelper.GetTopMostWindow(), true);
        //    _importer.InitializeAdiDB(_selectedInsiteServer);
        //    WellList = _importer.GetWells();
        //    InsiteServerCache.AddNewServer(_selectedInsiteServer);
        //    if (WellList != null && WellList.Count > 0)
        //    {
        //        if (WellList.Contains(wellId))
        //            InitializeSelectedItem(wellId, run);
        //        else
        //            InitializeSelectedItem(_importer.GetCurrentWellName(), run);
        //    }
        //    _busyIndicatorService.Close();
        //    RaisePropertyChanged("");
        //}

        public void SetDefaultValues(string serverIp, string wellId, string run)
        {
            _selectedInsiteServer = _selectedInsiteServer;
            InitializeAdiDB(_selectedInsiteServer);
            var WellList = GetWells();
            if (WellList != null && WellList.Count > 0)
            {
                if (WellList.Contains(wellId))
                    InitializeSelectedItem(wellId, run);
                else
                    InitializeSelectedItem(GetCurrentWellName(), run);
            }
        }

        private void InitializeSelectedItem(string wellId, string run)
        {
            var _selectedRun = new Run();
            var _selectedWell = wellId;
            var _runs = GetRuns(wellId);
            if (_runs != null)
            {
                var selectedRun = _runs.Find(x => x.RunNumber.TrimStart('0') == run);
                if (selectedRun != null)
                    _selectedRun = selectedRun;
            }
        }

        #endregion

        #region Survey Operations

        /// <summary>
        /// Gets surveys for a specific run from INSITE
        /// Uses InsiteUtil with WPF pattern
        /// </summary>
       

        #endregion
    }
}
