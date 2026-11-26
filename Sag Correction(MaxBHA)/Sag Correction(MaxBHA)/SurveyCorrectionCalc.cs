using System;
using System.Drawing;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using GenericBHAModel;
using C1.Win.C1FlexGrid;
using Halliburton.INSITE.ClassAdi;
using Sag_Correction_MaxBHA.Services;

namespace Sag_Correction_MaxBHA
{
    /// <summary>
    /// Summary description for SurveyFrm.
    /// </summary>
    /// 
    public struct SvyCorrArg
    {
        public string well;
        public int run;
        public string descInput;
        public string descOutput;
        public bool RSS;
        public ToolType maxBhaToolType;
        public bool mUtg;
        public double startDepth;
        public double endDepth;
        public double surveytobit;
        public double ut_depth;
        public double ut_DLS;
        public bool CalcHoleSize;
        public SvyCorrArg(string w, int r, bool geopilot, bool mUtg, string inputstr, string outputstr, ToolType tool, double start, double end, double svytobit, double utDepth, double utDLS, bool hole)
        {
            this.well = w;
            this.run = r;
            this.descInput = inputstr;
            this.descOutput = outputstr;
            this.RSS = geopilot;
            this.maxBhaToolType = tool;
            this.mUtg = mUtg;
            this.startDepth = start;
            this.endDepth = end;
            this.surveytobit = svytobit;
            this.ut_depth = utDepth;
            this.ut_DLS = utDLS;
            this.CalcHoleSize = hole;
        }
    }
    public struct SurveyCorrectionDlsType
    {
        public double DistBitSS;
        public double SSIncl;
        public double SSMD;
        public double StbMD;
        public double BitMD;
        public double StbIncl1;
        public double StbMD1;
        public double StbIncl2;
        public double StbMD2;
        public double BitIncl1;
        public double BitMD1;
        public double BitIncl2;
        public double BitMD2;
        public double TF;
        public double DF;  // deflection for Geo-Pilot
    }

    public struct SurveyDlsInput
    {
        public double Depth;
        public double RawInclination;
    }

    public struct SurveyCorrectionData
    {
        public double Time;
        public double Depth;
        public double HoleSize;
        public double RawInclination;
        public double Azimuth;
        public double CorrectedInclination;
        public double DeltaInclination;
        public double Toolface;  //Motor
        public double GPToolface;  //Geo-Pilot
        public double GPDeflection;  //Geo-Pilot
        public double DLS;
        public double TVD1;
        public double TVD2;
        public int SuveySource;
        public int SagResult;

        public SurveyCorrectionData DeepCopy()
        {
            SurveyCorrectionData copy = new SurveyCorrectionData();
            copy.Time = Time;
            copy.Depth = Depth;
            copy.HoleSize = HoleSize;
            copy.RawInclination = RawInclination;
            copy.Azimuth = Azimuth;
            copy.CorrectedInclination = CorrectedInclination;
            copy.DeltaInclination = DeltaInclination;
            copy.Toolface = Toolface;  //Motor
            copy.GPToolface = GPToolface;  //Geo-Pilot
            copy.GPDeflection = GPDeflection;  //Geo-Pilot
            copy.DLS = DLS;
            copy.TVD1 = TVD1;
            copy.TVD2 = TVD2;
            copy.SuveySource = SuveySource;
            copy.SagResult = SagResult;

            return copy;
        }
    }

    public class SurveyCorrectionCalc
    {
        public GetOrigBHA getOriginalBHA;
        //TODO replace private Connection adiConnection;
        //TODO replace private IDataset dsSurvey;
        private AdiDB _adiDB;
        private ComplexModel bhaModel;
        public List<SurveyCorrectionData> origList;
        public List<SurveyCorrectionData> surveyList;
        public bool processAll = true;
        public int numToReprocess = 1;

        //SurveyDlsInput[] SurveyDls;
        int calcFailCount = 1;
        public string HoleSizeDesc;
        private string deflectionDesc;

        public string DeflectionDesc
        {
            get { return deflectionDesc; }
            set { deflectionDesc = value; }
        }
        private string deflectionRec;
        public string DeflectionRec
        {
            get { return deflectionRec; }
            set { deflectionRec = value; }
        }
        private string toolfaceDesc;
        public string ToolfaceDesc
        {
            get { return toolfaceDesc; }
            set { toolfaceDesc = value; }
        }
        private string toolfaceRec;
        public string ToolfaceRec
        {
            get { return toolfaceRec; }
            set { toolfaceRec = value; }
        }
        private string surveyDesc;
        public string SurveyDesc
        {
            get { return surveyDesc; }
            set { surveyDesc = value; }
        }
        public SvyCorrArg arg;
        public int surveynumber;
        public double timeLimit;
        private ArrayList CorrSurveys = new ArrayList();	// Contains the corrected surveys after a survey correction calculation
        public UpdateCalcResults updateResults;

        private Thread survThread = null;
        private bool aborting = false;

        private string OldAuditTrail = "";

        // TODO: only used for vpilot, hardcoded for now...
        private double maxPadForce = 8000;
        private double maxPadExt = 0.74;

        public SurveyCorrectionCalc(AdiDB db, ComplexModel bm, int surveynumber)
        {
            this.surveynumber = surveynumber;
            //TODO replace adiConnection = adiConn;
            _adiDB = db;
            bhaModel = bm;
            if (!_adiDB.IsConnected())
            {
                MessageBox.Show("No database connection!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //TODO temp InitializeBHAModel(holeSize, wob, formIdx, mud, toolFace, deflection);
        }

        ////TODO xiaobin No method call it
        //public string GetSurveyInfo( string well, int run, ref float startDep, ref float endDep )
        //{
        //    if(well == "") return null;

        //    Dataset ds = new DatasetClass();
        //    string command = well + "|0|Desc Survey|Survey";

        //    try
        //    {
        //        ds.Open(command, adiConnection);
        //        ds.MoveFirst();

        //        bool descFound = false;

        //        while(!ds.EOR && !descFound)
        //        {
        //            int n = ds.Fields.Count;
        //            string desc = "";
        //            for (int i = 0; i < n; i ++)
        //            {
        //                Field fld = ds.Fields[i];

        //                if (fld.Variable == "Run Number")
        //                {
        //                    short r = (short)fld.Base;
        //                    if (r == run)
        //                        descFound = true;
        //                }

        //                if (fld.Variable == "Description")
        //                {
        //                    desc = fld.Base.ToString();
        //                }
        //                if (fld.Variable == "Start Depth")
        //                {
        //                    startDep = (float)fld.Option;
        //                }
        //                if (fld.Variable == "End Depth")
        //                    endDep = (float)fld.Option;
        //            }

        //            if (descFound) surveyDesc = desc;
        //            ds.MoveNext();
        //        }
        //    }
        //    catch(Exception)
        //    {}
        //    finally
        //    {
        //        if(ds.IsOpen)
        //            ds.Close();
        //    }
        //    return surveyDesc;
        //}

        //TODO xiaobin No method call it
        //private string GetSurveyDescription( string well, int run )
        //{
        //    float startDepth = 0;
        //    float endDepth = 0;
        //    return GetSurveyInfo(well, run, ref startDepth, ref endDepth);
        //}

        public void GetDepthInfoFromSurvey(int surveynumber, string well, int run, string desc, string tfDesc, ref double minDepth, ref double maxDepth)
        {
            GetDepthInfoFromSurvey(surveynumber, well, run, desc, tfDesc, true, ref minDepth, ref maxDepth);
        }

        public void GetDepthInfoFromSurvey(int surveynumber, string well, int run, string desc, string tfDesc, Boolean NeedUpdateGrid, ref double minDepth, ref double maxDepth)
        {
            surveyList = new List<SurveyCorrectionData>();
            //IDataset ds = new DatasetClass();
            double depth = 0.0;
            int count = 0;
            SurveyCorrectionData surveyDataWrap = new SurveyCorrectionData();
            surveyDataWrap.SagResult = -1;

            //if (toolfaceDesc != null)
            //    if (toolfaceRec.CompareTo("GP Bit Toolface") == 0)
            //        ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPBitToolface, toolfaceDesc, ref tfValues);
            //    else
            //        ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPToolFace, toolfaceDesc, ref tfValues);

            //if (deflectionDesc != null)
            //    if (deflectionRec.CompareTo("GP RT") == 0)
            //        ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPRT, deflectionDesc, ref dfValues);
            //    else
            //        ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPDeflection, deflectionDesc, ref dfValues);

            if (toolfaceDesc != null)
                ReadCache(well, Convert.ToString(run), toolfaceRec, toolfaceDesc, ref tfValues, true);

            if (deflectionDesc != null)
                ReadCache(well, Convert.ToString(run), deflectionRec, deflectionDesc, ref dfValues, false);


            if (HoleSizeDesc != null)
                ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.ACALTool, HoleSizeDesc, ref hsValues);

            AdiDataSet ds = null;
            try
            {

                ds = CreateSurveyDataSet(well, run, desc, true, true);
                //ds = new AdiDataSet(_adiDB, "Survey", desc,
                //                           AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared,
                //                           true,
                //                           true);
                //ds.Well = well;
                //ds.Run = Convert.ToString(run);
                //AdiVarInfo[] variables = new AdiVarInfo[7];
                //variables[0] = new AdiVarInfo("Depth", Constants.GetShortOpntionUnit("Depth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                //variables[1] = new AdiVarInfo("Inclination", Constants.GetShortOpntionUnit("Inclination", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                //variables[2] = new AdiVarInfo("Azimuth", Constants.GetShortOpntionUnit("Azimuth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                //variables[3] = new AdiVarInfo("Toolface Grav", Constants.GetShortOpntionUnit("Toolface Grav", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                //variables[4] = new AdiVarInfo("Toolface Offset", Constants.GetShortOpntionUnit("Toolface Offset", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                //variables[5] = new AdiVarInfo("Survey Source", "", AdiVariable.VariableType.VT_INT);
                //variables[6] = new AdiVarInfo("Time & Date", "", AdiVariable.VariableType.VT_DOUBLE);
                //ds.AddVariables(variables);

                List<SurveyCorrectionData> svToolFaceData = null;
                if (!string.IsNullOrEmpty(tfDesc))
                {
                    AdiDataSet dsSvTF = CreateSurveyDataSet(well, run, tfDesc, true, true);
                    svToolFaceData = LoadSurveyToolFaceData(dsSvTF);
                }

                surveyDesc = desc;

                if (ds.Open())
                {
                    int recordcount = 0;
                    //read first survey as mininum depth
                    ds.SeekToBeginning();
                    if (ds.Read(1, ref recordcount) && recordcount > 0)
                    {
                        ds.GetValue(0, 0, ref minDepth);
                    }
                    ////read last survey as maximum depth
                    //ds.SeekToEnd(); 
                    //if (ds.Read(1, ref recordcount) && recordcount > 0)
                    //{
                    //    ds.GetValue(0, 0, ref maxDepth);
                    //}
                    recordcount = 0;
                    ds.SeekToBeginning();
                    while (ds.Read(10, ref recordcount) && recordcount > 0)
                    {
                        for (int i = 0; i < recordcount; i++)
                        {
                            ds.GetValue(0, i, ref depth);
                            if (GetDataInput(well, run, i, svToolFaceData, ds, ref surveyDataWrap))
                            {
                                surveyList.Add(surveyDataWrap);
                                CalcParams param;
                                param = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, count, surveynumber, false);
                                if (NeedUpdateGrid)
                                {
                                    param.showSurveyData = true;
                                }
                                updateResults(param);  //update survey grid before calculation
                            }
                            maxDepth = depth;
                            count++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (ds != null)
                {
                    ds.Dispose();
                }
            }
        }


        /// <summary>
        /// Create Survey DataSet for Read/Write
        /// </summary>
        /// <param name="well"></param>
        /// <param name="run"></param>
        /// <param name="desc"></param>
        /// <param name="isRead"></param>
        /// <param name="addVariables"></param>
        /// <returns></returns>
        private AdiDataSet CreateSurveyDataSet(string well, int run, string desc, bool isRead, bool addVariables)
        {
            AdiDataSet ds;


            if (isRead)
            {
                ds = new AdiDataSet(_adiDB, Constants.SurveyRecord.Survey, desc,
                           AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DepthIndex, true, false);

                if (addVariables)
                {
                    AdiVarInfo[] variables = new AdiVarInfo[7];

                    variables[0] = new AdiVarInfo("Depth", Constants.GetShortOpntionUnit("Depth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[1] = new AdiVarInfo("Inclination", Constants.GetShortOpntionUnit("Inclination", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[2] = new AdiVarInfo("Azimuth", Constants.GetShortOpntionUnit("Azimuth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[3] = new AdiVarInfo("Toolface Grav", Constants.GetShortOpntionUnit("Toolface Grav", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[4] = new AdiVarInfo("Toolface Offset", Constants.GetShortOpntionUnit("Toolface Offset", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[5] = new AdiVarInfo("Survey Source", "", AdiVariable.VariableType.VT_INT);
                    variables[6] = new AdiVarInfo("Time & Date", Constants.GetShortOpntionUnit("Toolface Offset", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    ds.SetVariables(variables);
                }
                else
                {
                    List<AdiVarInfo> vars = _adiDB.QueryRecordVariablesInfo("Survey", false);
                    ds.SetVariables(vars);
                }
            }
            else
            {
                ds = new AdiDataSet(_adiDB, Constants.SurveyRecord.Survey, desc,
                    AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.Shared | AdiRecord.OpenMode.DepthIndex,
                    true, false);

                if (addVariables)
                {
                    AdiVarInfo[] variables = new AdiVarInfo[9];

                    variables[0] = new AdiVarInfo("Depth", Constants.GetShortOpntionUnit("Depth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[1] = new AdiVarInfo("Azimuth", Constants.GetShortOpntionUnit("Azimuth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[2] = new AdiVarInfo("Inclination", Constants.GetShortOpntionUnit("Inclination", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[3] = new AdiVarInfo("Toolface Grav", Constants.GetShortOpntionUnit("Toolface Grav", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    variables[4] = new AdiVarInfo("Survey Enabled", Constants.GetShortOpntionUnit("Survey Enabled", _adiDB), AdiVariable.VariableType.VT_STRING);
                    variables[5] = new AdiVarInfo("Survey Source", "", AdiVariable.VariableType.VT_INT);
                    variables[6] = new AdiVarInfo("Time & Date", "", AdiVariable.VariableType.VT_DOUBLE);
                    variables[7] = new AdiVarInfo("Sag", "", AdiVariable.VariableType.VT_INT);
                    variables[8] = new AdiVarInfo("SagDeltaInc", Constants.GetShortOpntionUnit("Inclination", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    ds.SetVariables(variables);
                }
                else
                {
                    List<AdiVarInfo> vars = _adiDB.QueryRecordVariablesInfo("Survey", false);
                    ds.SetVariables(vars);
                }
            }

            ds.Well = well;
            ds.Run = Convert.ToString(run);

            return ds;
        }


        private List<SurveyCorrectionData> LoadSurveyToolFaceData(AdiDataSet ds)
        {
            List<SurveyCorrectionData> svToolFaceData = new List<SurveyCorrectionData>();

            if (ds.Open())
            {
                while (ds.Read())
                {
                    SurveyCorrectionData sv = new SurveyCorrectionData();
                    double dep = 0, tfGrav = 0, tfOffset = 0;
                    if (ds.GetValue(0, 0, ref dep) && ds.GetValue(3, 0, ref tfGrav) && ds.GetValue(4, 0, ref tfOffset))
                    {
                        sv.Depth = dep;

                        //sv.Toolface = tfGrav + tfOffset;

                        //if (sv.Toolface > 360.0)
                        //    sv.Toolface -= 360;
                        
                        ds.GetValue(5, 0, ref sv.SuveySource);
                        
                        var internalOffset = InternalOffsetToolsServiceHelper.Instance.GetInternalOffsetForSelectedTool(ds.Well, _adiDB.ConvertToRunNumber(ds.Run), sv.SuveySource);
                        //if (index < 5)
                        //    MessageBox.Show($"Internal Offset {internalOffset}");

                        sv.Toolface = (((360 - internalOffset) + tfOffset) % 360) + tfGrav;
                        //if (sv.Toolface > 360.0)
                        //sv.Toolface -= 360;

                        if (sv.Toolface >= 360.0)
                        {
                            sv.Toolface = sv.Toolface - 360;
                        }

                        svToolFaceData.Add(sv);
                    }
                }
                ds.Close();
            }
            ds.Dispose();

            return svToolFaceData;

        }

        public void UpdateSurveyInfo(string well, int run, string desc, string tfDesc, double minDepth, double maxDepth)
        {
            surveyList = new List<SurveyCorrectionData>();
            double depth = 0.0;
            int count = 0;
            SurveyCorrectionData surveyDataWrap = new SurveyCorrectionData();
            surveyDataWrap.SagResult = -1;

            try
            {
                AdiDataSet ds = CreateSurveyDataSet(well, run, desc, true, true);

                List<SurveyCorrectionData> svToolFaceData = null;
                if (!string.IsNullOrEmpty(tfDesc))
                {
                    AdiDataSet dsSvTF = CreateSurveyDataSet(well, run, tfDesc, true, true);
                    svToolFaceData = LoadSurveyToolFaceData(dsSvTF);
                }

                surveyDesc = desc;

                if (ds.Open())
                {
                    int recordcount = 0;
                    while (ds.Read(10, ref recordcount) && recordcount > 0)
                    {
                        for (int i = 0; i < recordcount; i++)
                        {
                            ds.GetValue(0, i, ref depth);
                            if ((depth - minDepth) < -0.005)
                            {
                                continue;
                            }

                            if ((depth - maxDepth) > 0.005) break;
                            if (GetDataInput(well, run, i, svToolFaceData, ds, ref surveyDataWrap))
                            {
                                surveyList.Add(surveyDataWrap);
                                updateResults(new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, count, surveynumber, true));  //update survey grid before calculation
                            }
                            count++;
                        }
                    }
                    ds.Close();
                }
                ds.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Get survey data
        /// </summary>
        /// <param name="well"></param>
        /// <param name="run"></param>
        /// <param name="index">index for dataset</param>
        /// <param name="dataset">dataset which include survey data</param>
        /// <param name="survey"></param>
        /// <returns></returns>
        private bool GetDataInput(string well, int run, int index, List<SurveyCorrectionData> svToolFaceData, AdiDataSet dataset, ref SurveyCorrectionData survey)
        {
            bool bFlag = true;
            double internalOffset = 0.0;
            double value;
            double ToolfaceGrav = double.NaN;
            double ToolfaceOffset = 0;
            try
            {
                survey.SagResult = -1;
                dataset.GetValue(0, index, ref survey.Depth);
                dataset.GetValue(1, index, ref survey.RawInclination);
                dataset.GetValue(2, index, ref survey.Azimuth);
                survey.RawInclination = survey.RawInclination * UnitConv.CONV_DR; // Raw Inclination  //DataInput[i]
                dataset.GetValue(3, index, ref ToolfaceGrav);
                dataset.GetValue(4, index, ref ToolfaceOffset);
                dataset.GetValue(5, index, ref survey.SuveySource);
                dataset.GetValue(6, index, ref survey.Time);
                arg.mUtg = true;


                if (!Double.IsNaN(ToolfaceGrav))
                {
                    // Below condition can be used if formula changes
                    // For now, we will comment this
                    // if (InternalOffsetToolsServiceHelper.Instance.IsToolExists(survey.SuveySource))
                    
                    internalOffset = InternalOffsetToolsServiceHelper.Instance.GetInternalOffsetForSelectedTool(well, run, survey.SuveySource);
                    //if (index < 5)
                    //    MessageBox.Show($"Internal Offset {internalOffset}");

                    survey.Toolface = (((360 - internalOffset) + ToolfaceOffset) % 360) + ToolfaceGrav;
                    //if (survey.Toolface < 0)
                    //    survey.Toolface += 360;

                    if (survey.Toolface >= 360.0)
                    {
                        survey.Toolface = survey.Toolface - 360;
                    }

                    // survey.Toolface = survey.Toolface + ;
                }
                else
                    survey.Toolface = 0.0;

                value = double.NaN;
                if (arg.RSS)  //Geo-Pilot  
                {
                    #region GeoPilot
                    //double tolerance = 1.0;
                    //string startRange = null;
                    //string endRange = null;

                    //startRange = ((double)(depth - tolerance)).ToString();
                    //endRange = ((double)(depth + tolerance)).ToString();
                    //GetSurveyDescription(well, adiConnection.CurrentRun);
                    if (toolfaceDesc != null)
                    {
                        //string toolfaceComm = "SELECT Depth, T/D Activity, Toolface FROM " + well + "|" + run + "|GP Toolface|" + toolfaceDesc;
                        //if (toolfaceRec.CompareTo("GP Bit Toolface") == 0)
                        //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPBitToolface, toolfaceDesc, survey.Depth, ref value, true);
                        //else
                        //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPToolFace, toolfaceDesc, survey.Depth, ref value, true);
                        GetGPDeflectionOrToolface(well, Convert.ToString(run), toolfaceRec, toolfaceDesc, survey.Depth, ref value, true);

                        if (!Double.IsNaN(value))
                            survey.GPToolface = value;  // GP Toolface  //DataInput[i]
                        else
                            survey.GPToolface = DATA.INVALID;
                    }
                    if (deflectionDesc != null)
                    {
                        //if (deflectionRec.CompareTo("GP RT") == 0)
                        //    //deflectionComm = "SELECT Depth, T/D Activity, Bit Deflection FROM " + well + "|" + run + "|GP RT|" + deflectionDesc;
                        //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPRT, deflectionDesc, survey.Depth, ref value, false);
                        //else
                        //    //deflectionComm = "SELECT Depth, T/D Activity, GP Deflection FROM " + well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;
                        //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPDeflection, deflectionDesc, survey.Depth, ref value, false);
                        ////string deflectionComm = well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange; 
                        GetGPDeflectionOrToolface(well, Convert.ToString(run), deflectionRec, deflectionDesc, survey.Depth, ref value, false);

                        if (!Double.IsNaN(value))
                            survey.GPDeflection = value;  // GP Deflection	 //DataInput[i]		
                        else
                            survey.GPDeflection = DATA.INVALID;
                    }
                    #endregion
                }
                else
                {
                    #region Non-GeoPilot
                    double dep = survey.Depth;

                    if (svToolFaceData != null)
                    {
                        SurveyCorrectionData sv = svToolFaceData.Find(s => Math.Abs(s.Depth - dep) < 0.01);

                        if (sv.Toolface != 0)
                            survey.Toolface = sv.Toolface;
                    }
                    #endregion
                }


                if (HoleSizeDesc != null)
                {
                    GetValueFromClosestDepth(well, Convert.ToString(run), Constants.SurveyRecord.ACALTool, HoleSizeDesc, survey.Depth, ref value);
                    if (!Double.IsNaN(value))
                        survey.HoleSize = value;  // GP Deflection	 //DataInput[i]	
                    else
                        survey.HoleSize = DATA.INVALID;
                }
            }
            catch (Exception)
            {
                bFlag = false;
                MessageBox.Show("Did not get Survey Correction data correctly!", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return bFlag;

            //bool bFlag = true;

            //object obj = null;	
            //object obj1 = null;
            //try 
            //{
            //    obj = flds["Depth"].Option;
            //    if(obj != DBNull.Value && obj != null )
            //        survey.Depth =  Convert.ToDouble(obj);  //DataInput[i]// depth
            //    obj = flds["Azimuth"].Option;
            //    if(obj != DBNull.Value && obj != null )
            //        survey.Azimuth =  Convert.ToDouble(obj);  //DataInput[i]
            //    obj = flds["Inclination"].Option;
            //    if (obj != DBNull.Value && obj != null )
            //        survey.RawInclination = Convert.ToDouble(obj) * UnitConv.CONV_DR; // Raw Inclination  //DataInput[i]

            //    arg.mUtg = true;
            //    obj = flds["Toolface Grav"].Option;
            //    obj1 = flds["Toolface Offset"].Option;
            //    double TLOffset = 0.0;
            //    if (obj1 != DBNull.Value && obj1 != null)
            //        TLOffset = Convert.ToDouble(obj1);

            //    if (obj != DBNull.Value && obj != null)
            //        survey.Toolface = Convert.ToDouble(obj) + TLOffset;// Tool Face  //DataInput[i]
            //    else
            //        survey.Toolface = 0.0;

            //    if (arg.GeoPilot)  //Geo-Pilot  
            //    {
            //        obj = null;
            //        //double tolerance = 1.0;
            //        //string startRange = null;
            //        //string endRange = null;

            //        //startRange = ((double)(depth - tolerance)).ToString();
            //        //endRange = ((double)(depth + tolerance)).ToString();
            //        //GetSurveyDescription(well, adiConnection.CurrentRun);
            //        if (toolfaceDesc != null)
            //        {
            //            string toolfaceComm = "SELECT Depth, T/D Activity, Toolface FROM " + well + "|" + run + "|GP Toolface|" + toolfaceDesc;
            //            GetGPDeflectionOrToolface(toolfaceComm, depth, ref obj);
            //            if (obj != null)
            //                survey.GPToolface = Convert.ToDouble(obj);  // GP Toolface  //DataInput[i]
            //            else
            //                survey.GPToolface = DATA.INVALID;
            //        }
            //        if (deflectionDesc != null)
            //        {
            //            string deflectionComm = null;
            //            if (deflectionRec.CompareTo("GP RT") == 0)
            //                deflectionComm = "SELECT Depth, T/D Activity, Bit Deflection FROM " + well + "|" + run + "|GP RT|" + deflectionDesc;
            //            else
            //                deflectionComm = "SELECT Depth, T/D Activity, GP Deflection FROM " + well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;

            //            //string deflectionComm = well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;
            //            GetGPDeflectionOrToolface(deflectionComm, depth, ref obj);
            //            if (obj != null)
            //                survey.GPDeflection = Convert.ToDouble(obj);  // GP Deflection	 //DataInput[i]		
            //            else
            //                survey.GPDeflection = DATA.INVALID;
            //        }
            //    }
            //}
            //catch(Exception)
            //{
            //    bFlag = false;
            //    MessageBox.Show("Did not get Survey Correction data correctly!");
            //}

            //return bFlag;
        }

        public void UpdateGPToolface(string well, int run)
        {
            if (surveyList == null || surveyList.Count == 0) return;
            //string toolfaceComm = null;
            double value = double.NaN;
            if (toolfaceDesc != null)
            {
                //if (toolfaceRec.CompareTo("GP Bit Toolface") == 0)
                //    ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPBitToolface, toolfaceDesc, ref tfValues);
                //else
                //    ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPToolFace, toolfaceDesc, ref tfValues);
                ReadCache(well, Convert.ToString(run), toolfaceRec, toolfaceDesc, ref tfValues, true);

                //toolfaceComm = "SELECT Depth, T/D Activity, Toolface FROM " + well + "|" + run + "|GP Toolface|" + toolfaceDesc; 
                for (int i = 0; i < surveyList.Count; i++)
                {
                    SurveyCorrectionData svydata = surveyList[i];
                    //if (toolfaceRec.CompareTo("GP Bit Toolface") == 0)
                    //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPBitToolface, toolfaceDesc, svydata.Depth, ref value);
                    //else
                    //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPToolFace, toolfaceDesc, svydata.Depth, ref value);
                    GetGPDeflectionOrToolface(well, Convert.ToString(run), toolfaceRec, toolfaceDesc, svydata.Depth, ref value, true);

                    if (!Double.IsNaN(value))
                        svydata.GPToolface = value;  // GP Toolface  //DataInput[i]
                    else
                        svydata.GPToolface = DATA.INVALID;  // GP Toolface  //DataInput[i]
                    svydata.CorrectedInclination = svydata.DeltaInclination = svydata.DLS = DATA.INVALID;
                    surveyList[i] = svydata;
                    updateResults(new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true));
                }
            }
            else
            {
                Debug.Assert(false, "toolface descriptor is null!");
                return;
            }
        }
        public void UpdateGPDeflection(string well, int run)
        {
            if (surveyList == null || surveyList.Count == 0) return;
            double value = double.NaN;
            if (deflectionDesc != null && deflectionRec != null)
            {
                if (deflectionDesc != null)
                    //if (deflectionRec.CompareTo("GP RT") == 0)
                    //    ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPRT, deflectionDesc, ref dfValues);
                    //else
                    //    ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.GPDeflection, deflectionDesc, ref dfValues);
                    ReadCache(well, Convert.ToString(run), deflectionRec, deflectionDesc, ref dfValues, false);

                //if (deflectionRec.CompareTo("GP RT") == 0)
                //    deflectionComm = "SELECT Depth, T/D Activity, Bit Deflection FROM " + well + "|" + run + "|GP RT|" + deflectionDesc;
                //else
                //    deflectionComm = "SELECT Depth, T/D Activity, GP Deflection FROM " + well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;

                //deflectionComm = "SELECT Depth, T/D Activity, GP Deflection FROM " + well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;
                //deflectionComm = well + "|" + run + "|GP Deflection|" + deflectionDesc; // + " WHERE Depth BETWEEN " + startRange + " AND " + endRange;
                for (int i = 0; i < surveyList.Count; i++)
                {
                    SurveyCorrectionData svydata = surveyList[i];
                    //if (deflectionRec.CompareTo("GP RT") == 0)
                    //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPRT, deflectionDesc, svydata.Depth, ref value);
                    //else
                    //    GetGPDeflectionOrToolface(well, Convert.ToString(run), Constants.SurveyRecord.GPDeflection, deflectionDesc, svydata.Depth, ref value);

                    GetGPDeflectionOrToolface(well, Convert.ToString(run), deflectionRec, deflectionDesc, svydata.Depth, ref value, false);

                    if (!Double.IsNaN(value))
                        svydata.GPDeflection = value;  // GP Deflection	 //DataInput[i]	
                    else
                        svydata.GPDeflection = DATA.INVALID;
                    svydata.CorrectedInclination = svydata.DeltaInclination = svydata.DLS = DATA.INVALID;
                    surveyList[i] = svydata;
                    updateResults(new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true));

                }
            }
            else
            {
                Debug.Assert(false, "GP Deflection descriptor is null!");
                return;
            }
        }
        public void UpdateHoleSizeForACAL(string well, int run)
        {
            if (HoleSizeDesc != null)
                ReadCache(well, Convert.ToString(run), Constants.SurveyRecord.ACALTool, HoleSizeDesc, ref hsValues);

            if (surveyList == null || surveyList.Count == 0) return;
            double value = double.NaN;
            if (HoleSizeDesc != null)
            {
                for (int i = 0; i < surveyList.Count; i++)
                {
                    SurveyCorrectionData svydata = surveyList[i];
                    GetValueFromClosestDepth(well, Convert.ToString(run), Constants.SurveyRecord.ACALTool, HoleSizeDesc, svydata.Depth, ref value);
                    if (!Double.IsNaN(value))
                        svydata.HoleSize = value;  // GP Deflection	 //DataInput[i]	
                    else
                        svydata.HoleSize = DATA.INVALID;

                    svydata.CorrectedInclination = svydata.DeltaInclination = svydata.DLS = DATA.INVALID;
                    surveyList[i] = svydata;
                    updateResults(new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true));
                }
            }
            else
            {
                Debug.Assert(false, "Hole Size descriptor is null!");
                return;
            }
        }

        private void GetTVDfromSag(string well, int run, string desc, double dep, ref SurveyCorrectionData survey, int index, ref bool InclCalcFlag)
        {
            double depth = 0.0;
            double value = double.NaN;
            AdiDataSet ds = new AdiDataSet(_adiDB, Constants.SurveyRecord.Survey, desc,
                           AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared,
                           true,
                           true);
            try
            {
                //ds.Open(well + "|" + run + "|Survey|" + desc, adiConnection); 
                ds.Well = well;
                ds.Run = Convert.ToString(run);
                AdiVarInfo[] variables = new AdiVarInfo[2];
                variables[0] = new AdiVarInfo("Depth", Constants.GetShortOpntionUnit("Depth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                variables[1] = new AdiVarInfo("TVD", Constants.GetShortOpntionUnit("TVD", _adiDB), AdiVariable.VariableType.VT_DOUBLE);

                ds.AddVariables(variables);
                surveyDesc = desc;

                if (ds.Open())
                {
                    int recordcount = 0;
                    while (ds.Read(10, ref recordcount) && recordcount > 0)
                    {
                        for (int i = 0; i < recordcount; i++)
                        {
                            ds.GetValue(0, i, ref depth);
                            if (depth == dep)
                            {
                                value = double.NaN;
                                ds.GetValue(1, i, ref value);
                                if (!Double.IsNaN(value))
                                {
                                    //update survey list with new TVD 
                                    survey = surveyList[index];
                                    if (InclCalcFlag == false)
                                    {
                                        survey.TVD1 = value;  //Uncorrected TVD
                                        InclCalcFlag = true;
                                    }
                                    else
                                        survey.TVD2 = value;  //Corrected TVD

                                    surveyList[index] = survey;
                                }

                                if (InclCalcFlag == false)
                                {
                                    InclCalcFlag = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            { }
            finally
            {
                if (ds.IsOpen)
                    ds.Close();
                ds.Dispose();
            }
        }

        private void GetGPDeflectionOrToolface(string well, string run, string record, string description, double depth, ref double value, bool rgConfigTF = true)
        {
            if (arg.RSS)
            {
                GetValueFromClosestDepth(well, run, record, description, depth, ref value, rgConfigTF); //Get value of GPDeflection or GPToolface
            }
        }

        private void GetValueFromClosestDepth(string well, string run, string record, string description, double depth, ref double value, bool rgConfigTF = true)
        {
            value = double.NaN;
            double dep = 0.0;
            double initialOffset = 15;
            double offset = 15.0;

            List<double[]> list = new List<double[]>();

            switch (record)
            {
                case Constants.SurveyRecord.GPRT:
                case Constants.SurveyRecord.GPDeflection:
                case Constants.SurveyRecord.RTRG:
                    list = dfValues;
                    break;
                case Constants.SurveyRecord.GPToolFace:
                case Constants.SurveyRecord.GPBitToolface:
                case Constants.SurveyRecord.RGToolFace:
                    list = tfValues;
                    break;
                case Constants.SurveyRecord.ACALTool:
                    list = hsValues;
                    break;
                case Constants.SurveyRecord.RGConfig:
                    list = rgConfigTF ? tfValues : dfValues;
                    break;
            }

            for (int i = 0; i < list.Count; i++)
            {
                dep = list[i][0];
                //if ((dep - depth) > initialOffset) break;
                if (Math.Abs(dep - depth) < offset)
                {
                    offset = Math.Abs(depth - dep);
                    value = list[i][1];
                }
            }

            //IDataset ds = new DatasetClass();
            //object obj = new object();
            //result = null;
            //double dep = 0.0;
            //double initialOffset = 15, offset = 15.0;
            //try
            //{
            //    ds.Open(commd, adiConnection);
            //    while (!ds.EOR)
            //    {
            //        Fields flds = ds.Fields;
            //        //if(flds["T/D Activity"].Option.ToString() == "Drilling")  //screen out data where T/D Activity != Drilling
            //        //{
            //        obj = flds["Depth"].Option;
            //        if (obj != null)
            //        {
            //            dep = Convert.ToDouble(obj);
            //            if ((dep - depth) > initialOffset) break;
            //            if (Math.Abs(dep - depth) < offset)
            //            {
            //                offset = Math.Abs(depth - dep);
            //                //if(flds.Count == 3)// GPDeflection or GPToolface
            //                if (commd.Contains("GP Toolface")) result = flds["Toolface"].Option;
            //                else if (commd.Contains("GP Deflection")) result = flds["GP Deflection"].Option;
            //                else if (commd.Contains("GP RT")) result = flds["Bit Deflection"].Option;
            //                else if (commd.Contains("ACAL Tool")) result = flds["Raw Caliper"].Option;
            //            }
            //        }
            //        //}
            //        ds.MoveNext();
            //    }
            //}
            //catch (Exception)
            //{
            //    //int p = 0;
            //    //MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    if (ds.IsOpen)
            //        ds.Close();
            //}
        }

        List<double[]> tfValues = new List<double[]>();
        List<double[]> dfValues = new List<double[]>();
        List<double[]> hsValues = new List<double[]>();
        private void ReadCache(string well, string run, string record, string description, ref List<double[]> list, bool rgConfigrecTF = true)
        {
            list = new List<double[]>();

            AdiDataSet ds = new AdiDataSet(_adiDB, record, description,
                                           AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared,
                                           true,
                                           true);
            try
            {
                ds.Well = well;
                ds.Run = run;
                AdiVarInfo[] variables = new AdiVarInfo[2];
                variables[0] = new AdiVarInfo("Depth", Constants.GetShortOpntionUnit("Depth", _adiDB), AdiVariable.VariableType.VT_DOUBLE);

                if (record == Constants.SurveyRecord.GPRT)
                    variables[1] = new AdiVarInfo("Bit Deflection", Constants.GetShortOpntionUnit("Bit Deflection", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.GPDeflection)
                    variables[1] = new AdiVarInfo("GP Deflection", Constants.GetShortOpntionUnit("GP Deflection", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.GPToolFace)
                    variables[1] = new AdiVarInfo("Toolface", Constants.GetShortOpntionUnit("Toolface", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.ACALTool)
                    variables[1] = new AdiVarInfo("Raw Caliper", Constants.GetShortOpntionUnit("Raw Caliper", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.GPBitToolface)
                    variables[1] = new AdiVarInfo("Bit Toolface", Constants.GetShortOpntionUnit("Bit Toolface", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.RGToolFace)
                    variables[1] = new AdiVarInfo("Toolface", Constants.GetShortOpntionUnit("Toolface", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.RTRG)
                    variables[1] = new AdiVarInfo("Bit Deflection", Constants.GetShortOpntionUnit("Bit Deflection", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                else if (record == Constants.SurveyRecord.RGConfig)
                {
                    if (rgConfigrecTF)
                        variables[1] = new AdiVarInfo("TF Setting", Constants.GetShortOpntionUnit("TF Setting", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                    else
                        variables[1] = new AdiVarInfo("Bit Deflection", Constants.GetShortOpntionUnit("Bit Deflection", _adiDB), AdiVariable.VariableType.VT_DOUBLE);
                }



                ds.AddVariables(variables);
                int count = 0;
                if (ds.Open())
                {
                    while (ds.Read(1000, ref count) && count > 0)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            double dep = DATA.INVALID;
                            double value = DATA.INVALID;
                            ds.GetValue(0, i, ref dep);
                            ds.GetValue(1, i, ref value);
                            list.Add(new double[2] { dep, value });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //int p = 0;
                //MessageBox.Show(ex.Message);
            }
            finally
            {
                if (ds.IsOpen)
                    ds.Close();
            }
        }

        public void CalcSurveyCorrect()
        {
            //TODO xiaobin remove the calculation of tvd
            //TVDCalc tvd = null;
            //if (calcuateTVD)
            //{
            //    tvd = new TVDCalc(arg.well, Convert.ToString(arg.run), arg.DescSurvey, adiConnection.Server);
            //    tvd.Calculate(ref surveyList, false);
            //}
            AdiDataSet ds = new AdiDataSet(_adiDB, "Survey", arg.descInput, AdiRecord.OpenMode.Read | AdiRecord.OpenMode.Shared, true, true);
            ds.Well = arg.well;
            ds.Run = Convert.ToString(arg.run);
            if (ds.Open())
            {
                ds.ReadComments(ref OldAuditTrail);
                ds.Close();
            }
            ds.Dispose();

            if (processAll)
            {
                for (int i = 0; i < surveyList.Count; i++)
                    CalculateSurveyPoint(i);
            }
            else
            {
                if (origList == null)
                    origList = new List<SurveyCorrectionData>();

                List<int> todoList = new List<int>();

                for (int i = 0, j = 0; i < surveyList.Count && j < origList.Count;)
                {
                    SurveyCorrectionData curr = surveyList[i];
                    SurveyCorrectionData orig = origList[j];

                    if (curr.Time.Equals(orig.Time))
                    {
                        surveyList[i] = orig.DeepCopy();
                        i++;
                        j++;
                    }
                    else if (curr.Time > orig.Time)// current list is missing a point
                    {
                        for (int k = i; k > i - numToReprocess; k--)
                            if (k >= 0 && !todoList.Contains(k))
                                todoList.Add(k);

                        j++;
                    }
                    else if (curr.Time < orig.Time)// is a new point
                    {
                        for (int k = i + 1; k > i - numToReprocess; k--)
                            if (k < surveyList.Count && k >= 0 && !todoList.Contains(k))
                                todoList.Add(k);

                        i++;
                    }
                }

                for (int i = surveyList.Count - 1; i >= 0; i--)
                    if (origList.Count == 0 || surveyList[i].Time > origList[origList.Count - 1].Time)
                        //numNew++;
                        for (int k = i; k > i - numToReprocess; k--)
                            if (k >= 0 && !todoList.Contains(k))
                                todoList.Add(k);

                for (int i = surveyList.Count - 1; i > surveyList.Count - 2; i--)
                    if (origList.Count == 0 || surveyList[i].Time < origList[origList.Count - 1].Time)
                        //numNew++;
                        for (int k = i; k > i - numToReprocess; k--)
                            if (k >= 0 && !todoList.Contains(k))
                                todoList.Add(k);

                //int st = surveyList.Count - numNew - numToReprocess + 1;
                //if (st < 0)
                //    st = 0;
                //if (st >= surveyList.Count)
                //    st = surveyList.Count - 1;

                //for (int i = 0; i < st; i++)
                //{
                //    CalcParams results = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true);
                //    results.progressBarVal = 100 * (i + 1) / surveyList.Count;
                //    updateResults(results);
                //}

                //for (int i = st; i < surveyList.Count; i++)
                //    CalculateSurveyPoint(i);

                for (int i = 0; i < surveyList.Count; i++)
                {
                    if (todoList.Contains(i))
                    {
                        Console.WriteLine("   calc " + i.ToString());
                        CalculateSurveyPoint(i);
                    }
                    else
                    {
                        Console.WriteLine("   skip " + i.ToString());
                        CalcParams results = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true);
                        results.progressBarVal = 100 * (i + 1) / surveyList.Count;
                        updateResults(results);
                    }
                }
            }

            origList = new List<SurveyCorrectionData>();
            foreach (SurveyCorrectionData data in surveyList)
                origList.Add(data.DeepCopy());
        }

        private void CalculateSurveyPoint(int i)
        {
            getOriginalBHA(ref bhaModel);

            surveyData = surveyList[i];

            lock (this)
            {
                if (aborting)
                    return;

                calcNotDone = true;
                survThread = new Thread(new ParameterizedThreadStart(DoCalculation));
                survThread.Start(i);
                DateTime startTime = DateTime.Now;
                while (calcNotDone)
                {
                    Console.WriteLine("CHECKING...");
                    Thread.Sleep(100);
                    if (DateTime.Now.Subtract(startTime).TotalMinutes > timeLimit)
                    {
                        Console.WriteLine("ABORTING");
                        survThread.Abort();
                        st = CalculationResult.Error;
                        surveyData.SagResult = 0;
                        break;
                    }
                }
                survThread = null;
            }

            string msg;

            if (st != CalculationResult.Success)
            {
                surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                surveyData.DeltaInclination = -999.25;
            }
            surveyList[i] = surveyData;
            CalcParams results = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true);
            results.progressBarVal = 100 * (i + 1) / surveyList.Count;
            updateResults(results);
            SaveSurvey(out msg);
            //if (st == CalculationResult.Success)
            //{
            //    surveyList[i] = surveyData;
            //    CalcParams results = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true);
            //    results.progressBarVal = 100 * (i + 1) / surveyList.Count;
            //    updateResults(results);
            //    SaveSurvey(out msg);
            //}
            //else
            //{
            //    surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
            //    surveyData.DeltaInclination = -999.25;
            //    surveyList[i] = surveyData;
            //    CalcParams results = new CalcParams(CalculationOption.CALC_OPT_SURVEYCORRECT, surveyList, i, surveynumber, true);
            //    results.progressBarVal = 100 * (i + 1) / surveyList.Count;
            //    updateResults(results);
            //    SaveSurvey(out msg);
            //}
            bool CalcFlag = true;
            GetTVDfromSag(arg.well, arg.run, arg.descOutput, surveyData.Depth, ref surveyData, i, ref CalcFlag);  //Corrected TVD
            // Calculate the TVD use new method 
        }

        CalculationResult st = CalculationResult.NoSolution;
        bool calcNotDone = false;
        SurveyCorrectionData surveyData = new SurveyCorrectionData();
        private void DoCalculation(object data)
        {
            try
            {
                calcNotDone = true;

                int index = (int)data;

                //double del = (double)(i + 1) / p * 100;
                bool CalcFlag = false;
                calcFailCount = 1;	//reset
                arg.mUtg = true;
                HoleConfigData holeConfig = bhaModel.HoleSizes[0];
                if (arg.CalcHoleSize)
                {
                    if (surveyData.HoleSize != DATA.INVALID)
                    {
                        holeConfig.gauge = surveyData.HoleSize * UnitConv.CONV_IF;
                        bhaModel.HoleSizes[0] = holeConfig;
                    }
                    else
                    {
                        surveyData.HoleSize = holeConfig.gauge / UnitConv.CONV_IF;
                    }
                }
                adjustTangent = false;
                st = CalculationResult.Error;
                while (st == CalculationResult.Error)
                {
                    st = CalcCorrIncl(bhaModel.UsePseudoStab, arg.mUtg, arg.surveytobit, ref surveyData, index, ref CalcFlag);
                }

                surveyList[index] = surveyData;
                string msg;
                SaveSurvey(out msg);

                GetTVDfromSag(arg.well, arg.run, arg.descInput, surveyData.Depth, ref surveyData, index, ref CalcFlag);  //Uncorrected TVD
                CalcFlag = true;
                st = CalculationResult.Error;
                while (st == CalculationResult.Error)
                {
                    st = CalcCorrIncl(bhaModel.UsePseudoStab, arg.mUtg, arg.surveytobit, ref surveyData, index, ref CalcFlag);
                }
            }
            catch (Exception ex)
            {
                surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                surveyData.DeltaInclination = -999.25;
                surveyData.SagResult = 0;

                st = CalculationResult.Error;
            }
            finally
            {
                calcNotDone = false;
            }
        }

        bool adjustTangent = false;
        public CalculationResult CalcCorrIncl(bool psuedo, bool utg, double sTob, ref SurveyCorrectionData surveyData, int index, ref bool InclCalcFlag)
        {
            List<BaseItem> origComps = bhaModel.OrigBHAComponents;
            var padForce = bhaModel.Regulus.ModelConfig.Actuator;
            try
            {
                double newStabPos = sTob;

                SurveyCorrectionDlsType SurveyClacInfo = new SurveyCorrectionDlsType();
                SurveyCorrectionDlsType Empty = new SurveyCorrectionDlsType();
                double Dls = 0.0;
                bool badCalcFlag = false;

                CalculationResult st = CalculationResult.Success;  //status of Force Analysis calculation
                bhaModel.UsePseudoStab = psuedo;

                bhaModel.RestoreBHAConfig();
                bhaModel.Regulus.ModelConfig.Actuator = padForce;
                SurveyClacInfo = GatherSurveyDlsInfo(index, ref surveyData, sTob);
                if (InclCalcFlag == false)
                {
                    bhaModel.Regulus.ModelConfig.Actuator = padForce;
                    SurveyClacInfo = GatherSurveyDlsInfo(index, ref surveyData, sTob);
                    Dls = CalcSurveyDls(SurveyClacInfo);

                    //SetToZero = false;

                    //if ((Math.Abs(SurveyClacInfo.SSIncl * (180 / Math.PI)) < .00099999) && (Math.Abs(Dls * (180 / Math.PI)) < .001))
                    //	SetToZero = true;
                    //if (i == 0)
                    //{
                    //	Dls = 0;
                    //	SetToZero = true;
                    //}


                    SetCalcVariables(SurveyClacInfo.DistBitSS, Dls, SurveyClacInfo.SSIncl, 500.0 * calcFailCount);  //get Inclination, DLS, WOB
                    surveyData.DLS = bhaModel.DoglegSeverity * arg.ut_DLS;
                }

                if (bhaModel.NumBend > 0) //&& SetToZero == false)
                {
                    if (utg)  //UTGFile
                    {
                        bhaModel.RestoreBHAConfig();

                        if (adjustTangent)
                        {
                            double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.ut_depth).OD + 0.002 / 12;
                            bhaModel.AddStablizer(newStabPos / arg.ut_depth, gauge, 0, StbType.STAB_Stabilizer);
                            bhaModel.SaveBHAConfig();
                        }

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;	//reset fail count

                            if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.ut_depth)
                            {
                                adjustTangent = true;
                                return CalculationResult.Error;
                            }
                        }

                        if (st == CalculationResult.Success)
                        {
                            if (InclCalcFlag == false)
                            {
                                surveyData.CorrectedInclination = surveyData.RawInclination;
                            }
                            else
                            {
                                surveyData.CorrectedInclination = CorrectedInclination(surveyData.RawInclination, sTob);
                            }
                        }
                    }
                    else
                    {
                        double misalignmentHS = 0.0;
                        double misalignmentLS = 0.0;
                        bhaModel.RestoreBHAConfig();

                        if (adjustTangent)
                        {
                            double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.ut_depth).OD + 0.002 / 12;
                            bhaModel.AddStablizer(newStabPos / arg.ut_depth, gauge, 0, StbType.STAB_Stabilizer);
                            bhaModel.SaveBHAConfig();
                        }

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;
                        }

                        if (st == CalculationResult.Success)
                            misalignmentHS = bhaModel.GetSlope(sTob / arg.ut_depth);

                        bhaModel.RestoreBHAConfig();

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;

                            if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.ut_depth)
                            {
                                adjustTangent = true;
                                return CalculationResult.Error;
                            }
                        }

                        if (st == CalculationResult.Success)
                        {
                            if (InclCalcFlag == false)
                            {
                                surveyData.CorrectedInclination = surveyData.RawInclination;
                            }
                            else
                            {
                                misalignmentLS = bhaModel.GetSlope(sTob / arg.ut_depth);
                                surveyData.CorrectedInclination = surveyData.RawInclination - ((misalignmentHS + misalignmentLS) / 2.0);
                            }
                        }
                    }
                }
                else if (bhaModel.NumBend == 0) //&& SetToZero == false)
                {
                    bhaModel.RestoreBHAConfig();

                    if (adjustTangent)
                    {
                        double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.ut_depth).OD + 0.002 / 12;
                        bhaModel.AddStablizer(newStabPos / arg.ut_depth, gauge, 0, StbType.STAB_Stabilizer);
                        bhaModel.SaveBHAConfig();
                    }

                    st = bhaModel.CalcForce();

                    if (st != CalculationResult.Success)
                    {
                        badCalcFlag = true;
                        calcFailCount += 2;
                        if (calcFailCount < 4) return CalculationResult.Error;
                    }
                    else
                    {
                        calcFailCount = 1;

                        if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.ut_depth)
                        {
                            adjustTangent = true;
                            return CalculationResult.Error;
                        }
                    }
                    if (st == CalculationResult.Success)
                    {
                        if (InclCalcFlag == false)
                        {
                            surveyData.CorrectedInclination = surveyData.RawInclination;
                        }
                        else
                        {
                            surveyData.CorrectedInclination = CorrectedInclination(surveyData.RawInclination, sTob);
                        }
                    }
                }
                //else if (SetToZero == true)
                //{
                //	surveyData.CorrectedInclination = surveyData.RawInclination;
                //}
                //surveyData.Depth = surveyData.Depth;
                //surveyData.Toolface = surveyData.Toolface;

                SurveyClacInfo = Empty;

                if (!badCalcFlag)
                {
                    surveyData.CorrectedInclination = surveyData.CorrectedInclination * UnitConv.CONV_RD;
                    if (InclCalcFlag == false)
                    {
                        surveyData.DeltaInclination = 0;
                    }
                    else
                    {
                        surveyData.DeltaInclination = (-1) * bhaModel.GetSlope(sTob / arg.ut_depth);
                    }
                    surveyData.SagResult = 4;

                    return CalculationResult.Success;
                }
                else
                {
                    surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                    surveyData.DeltaInclination = -999.25;
                    surveyData.SagResult = 0;

                    return CalculationResult.NoSolution;
                }
            }
            finally
            {
                bhaModel.BHAComponents = origComps;
                bhaModel.Regulus.ModelConfig.Actuator = padForce;
                bhaModel.SaveBHAConfig();
            }
        }

        private SurveyCorrectionDlsType GatherSurveyDlsInfo(int index, ref SurveyCorrectionData survey, double distBitSS)
        {
            SurveyCorrectionDlsType SurveyCalcInfo = new SurveyCorrectionDlsType();
            int i = 0;
            int UpperBound = 0;
            int StbFarIndex = 0;
            int BitFarIndex = 0;
            if (arg.RSS)
            {
                if (bhaModel.ToolType == BHAToolType.GeoPilot)
                {
                    if (survey.GPToolface == DATA.INVALID)
                        SurveyCalcInfo.TF = bhaModel.Toolface = 0;
                    else
                        SurveyCalcInfo.TF = bhaModel.Toolface = survey.GPToolface;

                    if (bhaModel.GeoPilot.IsEDL)
                        bhaModel.Toolface = Math.Abs(bhaModel.Toolface % 360) < 90 || Math.Abs(bhaModel.Toolface % 360) > 270 ? 0 : 180;

                    if (survey.GPDeflection == DATA.INVALID)
                        SurveyCalcInfo.DF = bhaModel.GeoPilot.Deflection = 0;
                    else
                        bhaModel.GeoPilot.Deflection = SurveyCalcInfo.DF = survey.GPDeflection;
                }
                else if (bhaModel.ToolType == BHAToolType.Regulus)
                {
                    if (survey.GPToolface == DATA.INVALID)
                        SurveyCalcInfo.TF = bhaModel.Toolface = 0;
                    else
                        SurveyCalcInfo.TF = bhaModel.Toolface = survey.GPToolface;

                    var df = survey.GPDeflection == DATA.INVALID ? 0 : survey.GPDeflection;
                    SurveyCalcInfo.DF = df;

                    var padforce = bhaModel.Regulus.ModelConfig.Actuator;
                    bhaModel.Regulus.ModelConfig.Actuator = padforce * Math.Cos(bhaModel.Toolface * Math.PI / 180) * SurveyCalcInfo.DF / 100.0;
                }
            }
            else if (arg.maxBhaToolType != ToolType.MOTOR_ROT)
            {
                SurveyCalcInfo.TF = survey.Toolface;

                if (arg.maxBhaToolType == ToolType.VPILOT)
                    bhaModel.Toolface = 0;
                else
                    bhaModel.Toolface = survey.Toolface;

                bhaModel.GeoPilot.Deflection = 100;
            }
            SurveyCalcInfo.SSIncl = survey.RawInclination;
            SurveyCalcInfo.SSMD = survey.Depth;
            SurveyCalcInfo.DistBitSS = distBitSS;
            SurveyCalcInfo.BitMD = survey.Depth + SurveyCalcInfo.DistBitSS;
            SurveyCalcInfo.StbMD = GetFirstStbDepth(survey.Depth, SurveyCalcInfo.BitMD);

            //find far stablizer survey stations

            if (SurveyCalcInfo.StbMD < surveyList[0].Depth)
            {
                SurveyCalcInfo.StbMD1 = surveyList[1].Depth;
                SurveyCalcInfo.StbIncl1 = surveyList[1].RawInclination;
            }
            else
            {
                for (i = index; i >= 0; i--)
                {
                    if (SurveyCalcInfo.StbMD >= surveyList[i].Depth)
                    {
                        StbFarIndex = i;
                        SurveyCalcInfo.StbIncl2 = surveyList[i].RawInclination;
                        SurveyCalcInfo.StbMD2 = surveyList[i].Depth;
                        break;
                    }
                }
            }																												// 'find close Stablizer Survey Station

            //find close stablizer survey stations

            if (SurveyCalcInfo.StbMD < surveyList[0].Depth)
            {
                SurveyCalcInfo.StbMD2 = surveyList[0].Depth;
                SurveyCalcInfo.StbIncl2 = surveyList[0].RawInclination;
            }
            else
            {
                for (i = StbFarIndex; i <= index; i++)
                {
                    if (surveyList[i].Depth > SurveyCalcInfo.StbMD)
                    {
                        SurveyCalcInfo.StbMD1 = surveyList[i].Depth;
                        SurveyCalcInfo.StbIncl1 = surveyList[i].RawInclination;
                        break;
                    }
                }
            }

            //find far bit Survey Stations
            UpperBound = surveyList.Count - 1;

            if (SurveyCalcInfo.BitMD > surveyList[UpperBound].Depth)
            {
                if (UpperBound - 1 > 0)
                {
                    SurveyCalcInfo.BitMD1 = surveyList[UpperBound - 1].Depth;
                    SurveyCalcInfo.BitIncl1 = surveyList[UpperBound - 1].RawInclination;
                }
                else
                {
                    SurveyCalcInfo.BitMD1 = surveyList[UpperBound].Depth;
                    SurveyCalcInfo.BitIncl1 = surveyList[UpperBound].RawInclination;
                }
            }
            else
            {
                for (i = index; i <= UpperBound; i++)
                {
                    if (SurveyCalcInfo.BitMD <= surveyList[i].Depth)
                    {
                        SurveyCalcInfo.BitIncl2 = surveyList[i].RawInclination;
                        SurveyCalcInfo.BitMD2 = surveyList[i].Depth;
                        BitFarIndex = i;
                        break;
                    }
                }
            }

            //find close bit Survey Stations
            if (SurveyCalcInfo.BitMD > surveyList[UpperBound].Depth)
            {
                SurveyCalcInfo.BitMD2 = surveyList[UpperBound].Depth;
                SurveyCalcInfo.BitIncl2 = surveyList[UpperBound].RawInclination;
            }
            else
            {
                for (i = BitFarIndex; i >= index; i--)
                {
                    if (SurveyCalcInfo.BitMD > surveyList[i].Depth)
                    {
                        SurveyCalcInfo.BitIncl1 = surveyList[i].RawInclination;
                        SurveyCalcInfo.BitMD1 = surveyList[i].Depth;
                        break;
                    }
                }
            }
            return SurveyCalcInfo;
        }

        private double GetFirstStbDepth(double SurveySensorDepth, double BitDepth)
        {
            int i = 0;
            int UBound = bhaModel.NumStab - 1;  // UBound(gStb)
            try
            {
                for (i = 1; i <= UBound; i++)
                {
                    if ((BitDepth - bhaModel.GetStablizer(i).bitDistance * arg.ut_depth) < SurveySensorDepth)
                    {
                        return (BitDepth - bhaModel.GetStablizer(i).bitDistance * arg.ut_depth);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Check!");
            }

            //default if there is no stabilizer below the sensor

            return SurveySensorDepth - 50 * arg.ut_depth;
        }

        private double CalcSurveyDls(SurveyCorrectionDlsType SurveyCalcInfo)
        {
            double BitInterpIncl = 0.0;
            double StbInterpIncl = 0.0;
            double DLS = 0.0;
            StbInterpIncl = CalculateInclination(SurveyCalcInfo.StbIncl1, SurveyCalcInfo.StbIncl2, SurveyCalcInfo.StbMD1, SurveyCalcInfo.StbMD2, SurveyCalcInfo.StbMD);

            BitInterpIncl = CalculateInclination(SurveyCalcInfo.BitIncl1, SurveyCalcInfo.BitIncl2, SurveyCalcInfo.BitMD1, SurveyCalcInfo.BitMD2, SurveyCalcInfo.BitMD);

            DLS = ((BitInterpIncl - StbInterpIncl) / ((SurveyCalcInfo.BitMD - SurveyCalcInfo.StbMD) / arg.ut_depth)) * 100; //'Radians / per 100 ft   /// 
            return DLS;
        }

        private double CalculateInclination(double Iclose, double Ifar, double Dclose, double Dfar, double Dnot)
        {
            double depthInterp = (Dfar - Dnot) / (Dfar - Dclose);
            if (double.IsInfinity(depthInterp))
                depthInterp = 0;

            return (Ifar + (depthInterp) * (Iclose - Ifar));
        }

        private void SetCalcVariables(double DistBitSS, double DLS, double SSIncl, double wob)
        {
            bhaModel.DoglegSeverity = DLS * UnitConv.CONV_RD; // * mainWnd.m_utDogleg
            if (SSIncl == 0) SSIncl = 0.001;						//Specify a small value
            bhaModel.Inclination = SSIncl * UnitConv.CONV_RD;
            //bhaModel.WOB = wob;
            HoleConfigData hd = bhaModel.HoleSizes[0];
            hd.wob = wob;
            bhaModel.HoleSizes[0] = hd;
        }

        private double CorrectedInclination(double inclination, double distSS)
        {
            return inclination - (bhaModel.GetSlope(distSS / arg.ut_depth) * UnitConv.CONV_DR);
        }

        /// <summary>
        /// Write Survey Point combine with original attribute
        /// </summary>
        /// <param name="dsInput"></param>
        /// <param name="dsOutput"></param>
        /// <param name="sv"></param>
        public void WriteSurveyPoint(AdiDataSet dsInput, AdiDataSet dsOutput, SurveyCorrectionData sv, int index)
        {
            bool srcExist = dsInput.ReadAtDepth(sv.Depth / arg.ut_depth - 0.1);

            int numVar = dsInput.NumberOfVariables;

            int indexDepth = dsInput.GetVariableIndex("Depth");
            int indexInc = dsInput.GetVariableIndex("Inclination");
            int indexAzim = dsInput.GetVariableIndex("Azimuth");
            int indexTFGrav = dsInput.GetVariableIndex("Toolface Grav");
            int indexSvEnable = dsInput.GetVariableIndex("Survey Enabled");
            int indexSvSrc = dsInput.GetVariableIndex("Survey Source");
            int indexTime = dsInput.GetVariableIndex("Time & Date");
            int indexSag = dsInput.GetVariableIndex("Sag");
            int indexDeltaInc = dsInput.GetVariableIndex("SagDeltaInc");


            for (int i = 0; i < numVar; i++)
            {
                object o = new object();
                bool b = srcExist;
                if (srcExist)
                {
                    b = dsInput.GetVariantValue(ref o, i, 0);
                }

                if (i == indexDepth)
                {
                    dsOutput.PutVariantValue(sv.Depth / arg.ut_depth, i, index);
                }
                else if (i == indexInc)
                {
                    dsOutput.PutVariantValue(sv.CorrectedInclination, i, index);
                }
                else if (i == indexAzim)
                {
                    dsOutput.PutVariantValue(sv.Azimuth, i, index);
                }
                else if (i == indexTFGrav)
                {
                    dsOutput.PutVariantValue(sv.Toolface, i, index);
                }
                else if (i == indexSvEnable)
                {
                    dsOutput.PutVariantValue("Yes", i, index);
                }
                else if (i == indexSvSrc)
                {
                    dsOutput.PutVariantValue(sv.SuveySource, i, index);
                }
                else if (i == indexTime)
                {
                    dsOutput.PutVariantValue(sv.Time, i, index);
                }
                else if (i == indexSag)
                {
                    dsOutput.PutVariantValue(sv.SagResult, i, index);
                }
                else if (i == indexDeltaInc)
                {
                    dsOutput.PutVariantValue(sv.DeltaInclination, i, index);
                }
                else
                {
                    if (b) dsOutput.PutVariantValue(o, i, index);
                }
            }
        }

        public bool SaveSurvey(out string errMsg)
        {
            errMsg = string.Empty;
            bool success = true;

            string desc = arg.descOutput;

            AdiDataSet ds = CreateSurveyDataSet(arg.well, arg.run, desc, false, false);
            ds.RealTimeMode = false;

            AdiDataSet dsInput = CreateSurveyDataSet(arg.well, arg.run, arg.descInput, true, false);
            dsInput.Open();

            //int numVar = ds.NumberOfVariables;

            try
            {
                if (ds.Open())
                {
                    ds.WriteMode = AdiDataSet.DataSetWriteMode.Insert | AdiDataSet.DataSetWriteMode.StoreData | AdiDataSet.DataSetWriteMode.Overwrite;

                    int nUncorrectable = 0;

                    ds.DeallocateBitFieldsAndBuffers();
                    ds.AllocateBitFieldsAndBuffers(surveyList.Count);

                    for (int i = 0; i < surveyList.Count; i++)
                    {
                        WriteSurveyPoint(dsInput, ds, surveyList[i], i);

                        if (surveyList[i].SagResult == 0)
                            nUncorrectable++;
                    }

                    ds.Write(surveyList.Count, false);
                    string tmpHS = "";
                    for (int j = 0; j < bhaModel.HoleSizes.Count; j++)
                    {
                        if (j > 0)
                            tmpHS += ", ";
                        tmpHS += String.Format("{0:F3} in at {1:F2} ft", bhaModel.HoleSizes[j].gauge * 12, bhaModel.HoleSizes[j].distance);
                    }
                    string strUncorrectable = nUncorrectable.ToString() + " survey";
                    if (nUncorrectable != 1)
                        strUncorrectable += "s";

                    string tmpStr = String.Format(
                        "Sag Correction(MaxBHA)\nWell: {0}\nRun: {1}\nRecord: {2}\nInput Description: {3}\nOutput Description: {4}\n{5} uncorrectable\nHole Size: {6}\nMud Weight: {7:F2} ppg\nDistance To Bit: {8:F2} ft",
                        ds.Well, ds.Run, Constants.SurveyRecord.Survey, arg.descInput, arg.descOutput, strUncorrectable, tmpHS, bhaModel.MudWeight / 7.48f, arg.surveytobit);

                    ds.AppendComments(OldAuditTrail + tmpStr);
                }
                else
                {
                    throw new Exception("Fail to open ADI dataset");
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errMsg = ex.Message;
                success = false;
            }
            finally
            {
                if (ds.IsOpen)
                    ds.Close();
                ds.Dispose();

                if (dsInput.IsOpen)
                    dsInput.Close();
                dsInput.Dispose();

            }

            return success;
        }

        public void modifyDeflection(int index, double value)
        {
            SurveyCorrectionData svydata = surveyList[index - 1];
            svydata.GPDeflection = value;
            surveyList[index - 1] = svydata;
        }

        public void ShutdownThreads()
        {
            if (survThread != null)
            {
                survThread.Abort();
            }
            lock (this)
            {
                aborting = true;
            }
        }
    }


}


