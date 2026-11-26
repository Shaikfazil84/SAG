using C1.Win.C1FlexGrid;
using FlexGraphControl;
using GenericBHAModel;
using GeometryControl;
using Halliburton.INSITE.ClassAdi;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sag_Correction_MaxBHA.Services;
using Sperry.Drilling;
using Sperry.FE.ToolConversion;
using Sperry.Geometry.Common;
using Sperry.Geometry.Interfaces;
using Sperry.Geometry.Models;
using Sperry.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    /// <summary>
    /// Summary description for Sag Correction MaxBHA.
    /// </summary>
    public partial class SagCorrection : System.Windows.Forms.Form
    {
        private const double LOW_DENSITY = 0.05;
        private const double HIGH_DENSITY = 1.5;
     //   string _displayunit = "";
      //  AdiUnitInfo _unitInfo;
        const string baseUri = "http://localhost:52130/";
        private HttpClient _dde = new HttpClient() { BaseAddress = new Uri(baseUri), Timeout= TimeSpan.FromMinutes(5) };
        public Dictionary<string, ToolDataiTom> lstiTomTools = new Dictionary<string, ToolDataiTom>();
        private string iTomAPIURL = "http://localhost:51500/api/v1/ToolStringBuilder/GetDistFromBitFromRunRoute?unitSystem=";
        private string DEBUG_FLAG_FILE = SperryUtils.GetInsitePath() + @"\Bin\Debug.txt";
        public SagCorrection()
        { 
            InitializeComponent();
            //Connect to ADI
            m_sServer = Sperry.Utilities.SperryUtils.GetDefaultInsiteServer();
            if (Connect(m_sServer))
            {
                IControlProcess.IControlDelegate del = new IControlProcess.IControlDelegate(this.TerminateRoutine);
                m_icp.ExitProc = del;
                if (!m_icp.IsRegistered)
                {
                    m_icp.Register(IControlProcess.ProcessOptions.Restart | IControlProcess.ProcessOptions.StartOrder_3);
                }

              //  _unitInfo = GetAdiUnitInfo("Length", ref _displayunit);
            }
            else
            {
                //MessageBox.Show("Could not connect to the INSITE database!", "Connect to INSITE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                Environment.Exit(0);
                return;
            }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = false;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            //////System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
            Application.Run(new SagCorrection());
        }

        #region Member Variable
        internal IControlProcess m_icp = new IControlProcess("IxoServer");
        private RSTToolParam rstToolParam = new RSTToolParam();
        private bool mUtg = false;
        private SurveyCorrectionCalc SurveyCalc1;
        private SurveyCorrectionCalc SurveyCalc2;
        private List<SurveyCorrectionData> origList1;
        private List<SurveyCorrectionData> origList2;
        private List<SurveyCorrectionData> surveyList1;
        private List<SurveyCorrectionData> surveyList2;
        private bool firstSurvey = true;
        private ComplexModel bm;
        private CalculationOption calcOption = CalculationOption.CALC_OPT_SURVEYCORRECT;
        private int _configPanelHeight = 282;
        private bool _needLoadFromADI = true;
        private bool resultReady = false;
        private bool Connected { get { return m_adiDB.IsConnected(); } }
        private bool saveToDatabase = true;
        private bool _needSetRTParameters = false;
        private bool _ignoreDistanceRefresh = false;   // don't refresh distance from bit when user change deflect and toolface

        private string dataIncorrectError = "";
        private string dataIncorrectWarning = "";

        private int origEndingComponentID = -1;
        private double totalBhaLength = double.MaxValue;


        #region adiParam
        private Dictionary<string, AdiUnitInfo> m_units = new Dictionary<string, AdiUnitInfo>();

        internal AdiDB m_adiDB = new AdiDB();

        private double m_utAngle = 1.0;			// Inclination
        private double m_utDepth = 1.0;			// Distince from bit
        private double m_utDiameter = 12.0;		// OD and ID
        private double m_utDogleg = 1.0;		// DLS per 100ft / 100m
        private double m_utForce = 1.0;					// Force
        private double m_utHoleSize = 12.0;		// Hole Size
        private double m_utMudDensity = 1.0 / 7.48;		// Mud weight
        private double m_utRotarySpeed = 1.0;				// RPM
        private double m_utWeight = 1 / 1000.0;	// Weight on Bit (WOB) klb
        private double m_utBendMmt = 1.0;					// Bending Moment
        private double m_ftToInch = 12.0;
        private double m_utPercent = 1.0;

        internal string m_sServer = "-LOCAL-";
        internal string m_sWell = "";
        internal short m_Run = 100;
        internal string m_sDescription = Constants.DrillStringDesc;
        internal string m_sBoreHoleDescription = Constants.BoreholeDesc;
        #endregion

        #region fgResultChart Y-Scale
        private double DefaultYMax;
        private double DefaultYMin;

        private double SlopeYMax;
        private double SlopeYMin;
        private double DeflectionYMax;
        private double DeflectionYMin;

        private bool UseDefaultYAxisSlope = true;
        private bool UseDefaultYAxisDeflection = true;
        private ArrayList SpotList = new ArrayList();
        #endregion

        public bool SaveToDatabase
        {
            get { return saveToDatabase; }
            set { saveToDatabase = value; }
        }

        private bool ReportReady
        {
            get { return resultReady; }
            set
            {
                tsbReport.Enabled = resultReady = value;
            }
        }

        private bool IsGeoPilot { get { return plGeo.Visible; } }
        private bool IsEZPilot { get { return plEZ.Visible; } }
        private bool IsMotor { get { return plMotor.Visible; } }
        private bool IsRotary { get { return plRotary.Visible; } }
        private bool IsVPilot { get { return plV.Visible; } }
        private bool IsRegulus { get { return plRegulus.Visible; } }

        private double HoleSize { get { return double.Parse(tbSingleHz.Text) / m_utHoleSize; } }//8.75 / 12.0; 
        private double Mud { get { return double.Parse(tbMud.Text) / m_utMudDensity; } }

        public ToolType MaxBHAToolType
        {
            get
            {
                if (IsEZPilot) return ToolType.EZPILOT;
                else if (IsRotary) return ToolType.ROTARY;
                else if (IsMotor) return ToolType.MOTOR;
                else if (IsGeoPilot) return ToolType.GEOPILOT;
                else if (IsVPilot) return ToolType.VPILOT;
                else if (IsRegulus) return ToolType.REGULUS;
                else return ToolType.ROTARY;
            }
        }


        bool skipClosingPrompt = false;
        #endregion

        #region General Operation

        private void UpdateVPilotBHA(string compGUID)
        {
            this.lbMPF.Text = "Max Pad Force (" + GetUnitName("Force") + ")";
            this.lbMPE.Text = "Max Pad Extent (" + GetUnitName("Pipe diameter") + ")";
            this.lbAPE.Text = "Actual Pad Ext. (" + GetUnitName("Pipe diameter") + ")";

            double force = 8000;
            double maxExtention = 0.74;

            if (compGUID == VertiSteer_SPEC.VST718_GUID)
            {
                force = VertiSteer_SPEC.VST718_MaxPadForce;
                maxExtention = VertiSteer_SPEC.VST718_MaxExtension;
            }
            else if (compGUID == VertiSteer_SPEC.VST958_GUID)
            {
                force = VertiSteer_SPEC.VST958_MaxPadForce;
                maxExtention = VertiSteer_SPEC.VST958_MaxExtension;

            }
            else if (compGUID == VertiSteer_SPEC.VST14_GUID)
            {
                force = HoleSize < 20 / m_utDiameter ? VertiSteer_SPEC.VST14_MaxPadForce : VertiSteer_SPEC.VST14_20IN_MaxPadForce;
                maxExtention = VertiSteer_SPEC.VST14_MaxExtension;
            }
            
            
            this.tbMPF.Text = (force * m_utForce).ToString("0");
            this.tbMPE.Text = (maxExtention / 12 * m_utDiameter).ToString("0.00");
        }

        public void UpdateCalcResultsOnFlexGrids(CalcParams results)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    UpdateCalcResults updateDel = new UpdateCalcResults(UpdateCalcResultsOnFlexGrids);
                    this.Invoke(updateDel, new object[] { results });
                }
                else
                {
                    int i = results.counter;
                    UpdateSurveyGrid(results);
                    pbProgress.Value = results.progressBarVal;
                }
            }
            catch (Exception)
            { }
        }

        public void UpdateHoleInformation(ref ComplexModel model)
        {
            List<HoleConfigData> HS = new List<HoleConfigData>();
            if (rbSingleHole.Checked)
            {
                HoleConfigData hd = new HoleConfigData(); 
                hd.distance = 0;
                hd.gauge = double.Parse(tbSingleHz.Text) / m_utHoleSize;
                hd.wob = 0;// double.Parse(tbWOB.Text) / m_utWeight;
                hd.overgauge = _tbHoleOvg.Text == "" ? 0 : double.Parse(_tbHoleOvg.Text) / m_utHoleSize;
                HS.Add(hd);
                //sxb
                //if (hd.wob <= 0)
                //{
                //    throw new Exception("Error! WOB must be posistive!");
                //}
            }
            else
            {
                for (int i = 1; i < fgHole.Rows.Count; i++)
                {
                    if (fgHole[i, "Depth"] != null && fgHole[i, "Gauge"] != null)
                    {
                        HoleConfigData hd = new HoleConfigData();
                        hd.distance = (double)fgHole[i, "Depth"] / m_utDepth;
                        hd.gauge = (double)fgHole[i, "Gauge"] / m_utHoleSize;
                        hd.wob = 500;// (double)fgHole[i, "WOB"] / m_utWeight;
                        hd.Length = (double)fgHole[i, "Length"] / m_utDepth;
                        hd.overgauge = (double)fgHole[i, "Overgauge"] / m_utHoleSize;
                        HS.Add(hd);
                    }
                }
            }
            model.HoleSizes = HS;
            model.SaveBHAConfig();
        }

        public void UpdateSchematic()
        {
            //todo bhaConfig.IsShowForce = false;
            UpdateSchematic(ref bhaConfig);
        }
        public void UpdateSchematic(ref FlexGraphControl.SchematicControl schem)
        {
            if (loading || holeLoading) return;

            Console.WriteLine("UpdateSchematic...");

            schem.ClearAll();
            schem.ResultIn = false;
            schem.WellboreContact = false;
            schem.MinimumLengthToDisplay = 60 * m_utDepth;
            schem.ContactUnit = m_units["Depth"].ShortName;
            schem.DogLegUnit = m_units["Dogleg severity"].ShortName;
            schem.BitAngleUnit = m_units["Hole angle"].ShortName;
            schem.HeaderStringFirstLine = "";
            schem.HeaderStringSecondLine = "";

            if (rbtnStandard.Checked)
            {
                double equivalentOD = 0.00;
                double equivalentID = 0.00;

                if (bm.NumDC > 0)
                {
                    equivalentOD = bm.GetDrillCollar(0).OD * m_utDiameter;
                    equivalentID = bm.GetDrillCollar(0).ID * m_utDiameter;
                }
                schem.HeaderStringFirstLine = "1st Section Dist: 0.0000   OD: " + equivalentOD.ToString("0.0000") + "   ID: " + equivalentID.ToString("0.0000");

                equivalentOD = 0.00;
                equivalentID = 0.00;

                if (bm.NumDC > 1)
                {
                    equivalentOD = bm.GetDrillCollar(bm.NumDC - 1).OD * m_utDiameter;
                    equivalentID = bm.GetDrillCollar(bm.NumDC - 1).ID * m_utDiameter;
                    schem.HeaderStringSecondLine = "2nd Section Dist: " + _simplifiedPosition.ToString("0.0000") + "   OD: " + equivalentOD.ToString("0.0000") + "   ID: " + equivalentID.ToString("0.0000");
                }
            }

            schem.rstStartDCIndex = schem.rstEndDCIndex = schem.rstStbIndex = -999;
            if (IsEZPilot)	//rst
            {
                var config = bm.EZPilot.GetPadConfiguration();
                if (config == EZPilotModel.PadConfiguration.None)
                {
                    schem.rstStbIndex = 0;
                }
                else if (config == EZPilotModel.PadConfiguration.Point)// point enum are even
                {
                    schem.rstStbIndex = 2;
                }
                else if (config == EZPilotModel.PadConfiguration.Push)// push enum are odd
                {
                    schem.rstStbIndex = 1;
                }

                if (schem.rstStbIndex > 0)
                {
                    double d = bm.GetStablizer(schem.rstStbIndex).bitDistance;
                    schem.rstStartDCIndex = bm.GetDrillCollarIndexAt(d);
                    d = bm.GetStablizer(schem.rstStbIndex + 1).bitDistance;
                    schem.rstEndDCIndex = bm.GetDrillCollarIndexAt(d) + 2;

                    if (bm.EZPilot.EZPilotType == EZPilotModel.Type.EZP1225Mk3)
                        schem.rstHousingStbDist = 3.96 * m_utDepth;	//  TBD
                    else
                        schem.rstHousingStbDist = 2.78 * m_utDepth;	//  TBD
                }
            }

            double length = 0;
            double total = 0;
            string componentName = "";
            string className = "";
            if (rbtnStandard.Checked)
            {
                GetParentComponent(ref total, out length, out componentName, out className);
                schem.AddCollar(0, 1, componentName, className, length, length);

                foreach (GeometryControl.Component comp in geoControl)
                {
                    if (comp.Class == "Motor" || comp.Class == "Turbine" || comp.Class == "Rotary Steerable" || comp.Class == "Vertical Drilling")
                    {
                        schem.AddCollar(length, 1, comp.Name, comp.Class, _simplifiedPosition * m_utDepth - length, _simplifiedPosition * m_utDepth);
                        break;
                    }
                }

                schem.AddCollar(_simplifiedPosition * m_utDepth, 1, "Simplified Drill Collar", "Collar", 1, _simplifiedPosition + 1);
            }
            else
            {
                for (int i = 0; i < bm.NumDC; i++)
                {
                    DrillCollar dc = bm.GetDrillCollar(i);
                    total = dc.bitDistance;
                    GetParentComponent(ref total, out length, out componentName, out className);
                    schem.AddCollar(dc.bitDistance * m_utDepth, dc.OD, componentName, className, length, total);
                }
            }
            for (int i = 0; i < bm.NumStab; i++)
            {
                Stabilizer stb = bm.GetStablizer(i);
                Stabilizer newStb = (Stabilizer)stb.Duplicate();
                total = newStb.bitDistance;
                GetParentComponent(ref total, out length, out componentName, out className);
                schem.AddStab(newStb.bitDistance * m_utDepth, 0, GetUnitName("Depth"), GetUnitName("Force"), (int)newStb.stbType,
                              componentName, className, length, total);
            }
            for (int i = 0; i < bm.NumBend; i++)
            {
                Bend b = bm.GetBend(i);
                total = b.bitDistance;
                GetParentComponent(ref total, out length, out componentName, out className);
                schem.AddBend(b.bitDistance * m_utDepth, 0, componentName, className, length, total);
            }
            for (int i = 0; i < bm.HoleSizes.Count; i++)
            {
                HoleConfigData hd = bm.HoleSizes[i];
                schem.AddHoleSize(hd.distance * m_utDepth, hd.gauge * m_utDiameter);
            }
            schem.Refresh();
            fgResultChart.ClearAll();
            schem.Refresh();
        }

        public bool SaveBHAConfigToModel(ref ComplexModel model, bool showErr)
        {
            try
            {
                if (dataIncorrectError.Length > 0)             // when distance from bottom is larger than length
                    throw new Exception(dataIncorrectError);

                if (showErr && dataIncorrectWarning.Length > 0)
                    MessageBox.Show(dataIncorrectWarning, "Warning:");

                fgHole.FinishEditing(false);

                //model.Reset(); 

                List<HoleConfigData> HS = new List<HoleConfigData>();
                if (rbSingleHole.Checked)
                {
                    HoleConfigData hd = new HoleConfigData();
                    hd.distance = 0;
                    hd.gauge = double.Parse(tbSingleHz.Text) / m_utHoleSize;
                    //hd.wob = double.Parse(tbWOB.Text) / m_utWeight;
                    HS.Add(hd);

                    if (hd.gauge <= 0)
                    {
                        throw new Exception("Error! Hole Size must be positive!");
                    }

                    //if (hd.wob <= 0)
                    //{
                    //    throw new Exception("Error! WOB must be posistive!");
                    //}

                }
                else
                {
                    for (int i = 1; i < fgHole.Rows.Count; i++)
                    {
                        if (fgHole[i, "Depth"] != null && fgHole[i, "Gauge"] != null)
                        {
                            //double d = (double)fgHole[i, "Distance"];
                            //double angle = (double)fgHole[i, "Gauge"];
                            HoleConfigData hd = new HoleConfigData();
                            hd.distance = (double)fgHole[i, "Depth"] / m_utDepth;
                            hd.gauge = (double)fgHole[i, "Gauge"] / m_utHoleSize;
                            hd.wob = 500;//(double)fgHole[i, "WOB"] / m_utWeight;// 500;
                            hd.Length = (double)fgHole[i, "Length"] / m_utDepth;
                            hd.overgauge = (double)fgHole[i, "Overgauge"] / m_utHoleSize;
                            HS.Add(hd);
                            if (hd.gauge <= 0)
                            {
                                throw new Exception("Error! Hole Size must be posistive!");
                            }
                        }
                    }
                }
                model.HoleSizes = HS;
                model.GetStablizer(0).gauge = model.GetHoleSize(0);
                model.SaveBHAConfig();

                if (IsVPilot)
                {
                    for (int i = 1; i < model.NumStab; i++)
                    {
                        Stabilizer stb = model.GetStablizer(i);
                        if (stb.IsPad())
                        {
                            model.VPilot.PadPosition = stb.bitDistance;
                            break;
                        }
                    }

                    if (model.VPilot.GetVPilotPad() == null)
                    {
                        throw new Exception("Error! V-Pilot BHAs must have a pad component!");
                    }
                }

                //int bitBlade = (int)fgStb[1, 4];
                //model.SetBitBlade(bitBlade);
                //model.GetStablizer(0).gauge = (double)fgStb[1, 3] / m_utDiameter;
                model.SaveBHAConfig();
                //bool updateInRSTCalculation = false;
                //if (rst)
                //{
                //    if (rm == null)
                //        updateInRSTCalculation = false;
                //    else
                //        updateInRSTCalculation = rm.in_calculation;
                //}

                //if (!bSaveToFile && !updateInRSTCalculation) UpdateSchematic();
                //if (!bSaveToFile ) changed this so that it will reset when you save
                //xiaobin UpdateSchematic();
                UpdateModelString();
                if (IsEZPilot) UpdateEZPilotToolface();

                resultReady = false;

                this.tbAPE.Text = "";
                return true;
            }
            catch (Exception ex)
            {
                if (showErr) MessageBox.Show(ex.Message, "BHA Model Config", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool UpdateBHAConfig()
        {
            if (!SaveBHAConfigToModel(ref bm, true)) return false;

            try
            {
                bm.MudWeight = Mud;

                if (Mud < 0)
                {
                    MessageBox.Show("Error! Mud weight can't be negative!", "MaxBHA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public void FillOptions()
        {
            double hs = bm.HoleSize * m_utHoleSize;
            tbSingleHz.Text = hs.ToString("0.000");
            double incl = bm.Inclination * m_utAngle;
            //tbIncl.Text = incl.ToString("0.00");
            double dls = bm.DoglegSeverity * m_utDogleg;
            //tbDLS.Text = dls.ToString("0.00");
            double wob = bm.WOB * m_utWeight;
            //if (bm.HoleSizes != null && bm.HoleSizes.Count > 0) tbWOB.Text = (bm.GetWOB(0) * m_utWeight).ToString("0.00");
            //else tbWOB.Text = wob.ToString("0.000");
            double mud = bm.MudWeight * m_utMudDensity;
            tbMud.Text = mud.ToString("0.00");
            //tbFormIndex.Text = bm.FormationIndex.ToString("0.0");
        }
        public void SetCalcResult(bool good)
        {
            if (good)
            {
                bhaConfig.L = bm.WellboreTangentDistance * m_utDepth;
                bhaConfig.bitAngle = bm.BitAngle * m_utAngle;

                bhaConfig.calcOption = (short)calcOption;
                if (calcOption == CalculationOption.CALC_OPT_RATE)
                {
                    bhaConfig.rate = -999.25;
                    bhaConfig.buildRate = -999.25;
                    bhaConfig.turnRate = -999.25;
                    if (IsRotary)
                    {
                        bhaConfig.buildRate = bm.BuildRate * m_utDogleg;
                    }
                    else
                    {
                        if (bm.UseOuijaBoard)
                        {
                            bhaConfig.rate = EQrates[0] * m_utDogleg;
                            bhaConfig.turnRate = EQrates[2] * m_utDogleg;
                        }
                        bhaConfig.buildRate = EQrates[1] * m_utDogleg;
                    }
                }
                else if (calcOption == CalculationOption.CALC_OPT_FORMATIONINDEX)
                    bhaConfig.rate = bm.FormationIndex;
            }
            // xiaobin   bhaConfig.ResultIn = true;
        }
        public void UpdateResult()
        {
            //xiaobin
            //for (int i = 0; i < bm.NumStab; i++)
            //{
            //    Stabilizer stb = bm.GetStablizer(i);
            //    Stabilizer newStb = (Stabilizer)stb.Duplicate();
            //    newStb.bitDistance *= m_utDepth;

            //    double stbForce = newStb.force * m_utForce;
            //    if (IsRotary && bm.NumBend > 0) stbForce = 0;

            //    bhaConfig.AddStab(newStb.bitDistance, stbForce, GetUnitName("Depth"), GetUnitName("Force"), (int)newStb.stbType);
            //}

            if (IsEZPilot)
            {
                bhaConfig.rstHousingForce = -bm.EZPilot.HousingForce * m_utForce;
                bhaConfig.rstWallForce = -bm.EZPilot.WallForce * m_utForce;
            }
            SetCalcResult(true);
            UpdateChartResult(fgResultChart);

            if (calcOption == CalculationOption.CALC_OPT_RATE)
            {
                double dls = EQrates[0] * m_utDogleg;
                double build = EQrates[1] * m_utDogleg;
                double turn = EQrates[2] * m_utDogleg;
                //if (bm.UseOuijaBoard)
                //{
                //    tbDLS.Text = dls.ToString("0.00");
                //}
                //else if (IsRotary)
                //{
                //    tbDLS.Text = bm.BuildRate.ToString("0.00");
                //}
                //else
                //{
                //    tbDLS.Text = build.ToString("0.00");
                //}
            }
            else if (calcOption == CalculationOption.CALC_OPT_FORMATIONINDEX)
            {
                //tbFormIndex.Text = bm.FormationIndex.ToString("0.0");
            }

            UpdateModelString();
        }

        public void UpdateModelString()
        {
            string rstModelString = bm.EZPilot.EZPilotType.ToString() + " " + bm.EZPilot.GetPadConfiguration();
            stpOrigModel.Text = "EZ-Pilot Model: " + rstModelString;
            if (MaxBHAToolType != ToolType.EZPILOT)  //!rst
                stpOrigModel.Text = "BHA Model: " + bm.GetBHAModel(true);
        }

        private int pbProgressCount = 0;
        public void Model_CalcEvent(BHAModelEventArgs e)
        {
            if (pbProgress.InvokeRequired)
            {
                GenericBHAModel.ComplexModel.CalcEventHandler del = new GenericBHAModel.ComplexModel.CalcEventHandler(Model_CalcEvent);
                this.Invoke(del, new object[] { e });
            }
            else // UI Thread
            {

                if (calcOption != e.option)
                {
                    pbProgressCount++;
                    if (pbProgressCount > 1000)
                        pbProgressCount = 0;
                    else
                        return;
                }

                int valPB = pbProgress.Value;
                int del = 10;
                if (calcOption != CalculationOption.CALC_OPT_FORCE)
                    del = 5;
                valPB += del;
                if (valPB >= 100 || e.calcFinish) valPB = 0;

                pbProgress.Value = valPB;

            }
        }

        //protected override void WndProc(ref Message msg)
        //{
        //    const int WM_HOTKEY = 0x0312;

        //    if (msg.Msg != WM_HOTKEY)
        //    {
        //        base.WndProc(ref msg);
        //    }
        //    else
        //    {
        //        ProcessHotkey(msg);
        //    }
        //}
        private void SagCorrection_FormClosed(object sender, FormClosedEventArgs e)
        {
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.Run);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.Realtime);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.Report);

            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.Server);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.SetRealTime);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.RefreshWell);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.ReloadDrillstring);
            //WinHotKey.UnregisterHotKey(Handle, Constants.HotKeyID.ShowSurveyParameter); 
        }

        private void SagCorrection_Load(object sender, System.EventArgs e)
        {
            //set hotkey 
            //SetHotKey(false, false, false, false, Keys.F2, Constants.HotKeyID.Run);
            //SetHotKey(false, false, false, false, Keys.F3, Constants.HotKeyID.Realtime);
            //SetHotKey(false, false, false, false, Keys.F4, Constants.HotKeyID.Report);

            //SetHotKey(false, false, false, false, Keys.F5, Constants.HotKeyID.Server);
            //SetHotKey(false, false, false, false, Keys.F6, Constants.HotKeyID.SetRealTime);
            //SetHotKey(false, false, false, false, Keys.F7, Constants.HotKeyID.RefreshWell);
            //SetHotKey(false, false, false, false, Keys.F8, Constants.HotKeyID.ReloadDrillstring);
            //SetHotKey(false, false, false, false, Keys.F9, Constants.HotKeyID.ShowSurveyParameter); 
            //lbStatus1.AutoSize = lbStatus2.AutoSize = true;
            string errMsg = "";

            Halliburton.INSITE.License.FlexLM lam = new Halliburton.INSITE.License.FlexLM();
            Constants.IsLicensed = lam.CheckOutLicense("SAG_CORRECTION_80", "8.0", ref errMsg);
            
#if DEBUG
            Constants.IsLicensed = true;
#endif

            if (!Constants.IsLicensed)
            {
                if (MessageBox.Show("License expected to run advanced calculation can't be detected. Do you want to run basic calculation?", "SAG Correction(MaxBHA) License", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    // standard mode
                    rbtnStandard.Enabled = false;
                    rbtnAdvance.Enabled = false;
                    rbtnAdvance.Checked = false;
                    rbSingleSurvey.Enabled = false;
                    rbDualSurvey.Enabled = false;
                    cbHoleSize.Enabled = false;
                    cbHoleSize.Checked = false;
                }
                else
                {
                    skipClosingPrompt = true;
                    this.Close();
                    return;
                }
            }
            else
            {
                // advance mode
                rbtnStandard.Enabled = true;
                rbtnAdvance.Enabled = true;
                rbtnAdvance.Checked = true;
                rbSingleSurvey.Enabled = true;
                rbDualSurvey.Enabled = true;
                cbHoleSize.Enabled = true;

                int errorCode = 0;
                bool perpetual = false;
                int days = lam.GetDaysToExpiration("SAG_CORRECTION_80", false, "", false, "", ref perpetual, ref errorCode);
                if (days < 14)
                {
                    lblLicense.Visible = true;

                    string daysString = "Your license is expiring in " + days + " days!";
                    lblLicense.Interval = 750;
                    if (days == 1)
                    {
                        daysString = "Your license is expiring tomorrow!";
                        lblLicense.Interval = 500;
                    }
                    else if (days == 0)
                    {
                        daysString = "Your license is expiring today!";
                        lblLicense.Interval = 250;
                    }
                    else if (days < 0)
                    {
                        daysString = "You have an expired license!";
                        lblLicense.Interval = 1000;
                    }
                    lblLicense.Text = daysString;
                    lblLicense.Start();
                }
            }

            bm = new ComplexModel(_dde);
            bm.CalcEvent += new GenericBHAModel.ComplexModel.CalcEventHandler(Model_CalcEvent);

            m_sServer = Sperry.Utilities.SperryUtils.GetDefaultInsiteServer();
            if (Connect(m_sServer))
            {
                // connected the database
                stpServer.Text = m_sServer;
                stpUnit.Text = m_adiDB.UnitSetName;//TODO xiaobin m_Connection.UnitSet;
                SetDefaultBHA();
                bm.SaveBHAConfig();

                if (Connected)
                {
                    #region init flexgrid columns
                    foreach (C1.Win.C1FlexGrid.Column col in fgSurvey1.Cols)
                    {
                        col.AllowSorting = false;
                    }
                    fgSurvey1.Cols["Depth"].Caption = "MD (" + m_units[Constants.Units.Depth].ShortName + ")";
                    fgSurvey1.Cols["HoleSize"].Caption = "Hole Size (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                    fgSurvey1.Cols["Inclination"].Caption = "Raw Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["Azimuth"].Caption = "Azimuth (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["CorrctedInclination"].Caption = "Corr Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["DeltaInclination"].Caption = "Delta Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["Toolface"].Caption = "Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["GPDeflection"].Caption = "GP Deflec (%)";
                    fgSurvey1.Cols["GPToolface"].Caption = "GP Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey1.Cols["DLS"].Caption = "DLS (" + m_units[Constants.Units.DoglegSeverity].ShortName + ")";
                    foreach (C1.Win.C1FlexGrid.Column col in fgSurvey2.Cols)
                    {
                        col.AllowSorting = false;
                    }
                    fgSurvey2.Cols["Depth"].Caption = "MD (" + m_units[Constants.Units.Depth].ShortName + ")";
                    fgSurvey2.Cols["HoleSize"].Caption = "Hole Size (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                    fgSurvey2.Cols["Inclination"].Caption = "Raw Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["Azimuth"].Caption = "Azimuth (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["CorrctedInclination"].Caption = "Corr Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["DeltaInclination"].Caption = "Delta Incl (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["Toolface"].Caption = "Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["GPDeflection"].Caption = "GP Deflec (%)";
                    fgSurvey2.Cols["GPToolface"].Caption = "GP Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                    fgSurvey2.Cols["DLS"].Caption = "DLS (" + m_units[Constants.Units.DoglegSeverity].ShortName + ")";
                    gbSurvey_Resize(this, new EventArgs());


                    lblSingleHoleSize.Text = "Hole Size (" + GetUnitName("Bit diameter") + ")";
                    lbMudWeight.Text = "Mud Wt. (" + GetUnitName("Mud density") + ")";
                    /*TODO xiaobin need to test* */
                    //lblSingleHoleSize.Text = "Hole Size (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                    //lbMudWeight.Text = "Mud Wt. (" + m_units[Constants.Units.MudDensity].ShortName + ")";

                    fgHole.Cols["Depth"].Caption = "Dist (" + m_units[Constants.Units.Length].ShortName + ")";
                    fgHole.Cols["Gauge"].Caption = "Hole (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                    //        fgHole.Cols["WOB"].Caption = "WOB (" + m_units[Constants.Units.HookWeights].ShortName + ")";
                    fgHole.Cols["Length"].Caption = "Length (" + m_units[Constants.Units.Length].ShortName + ")";
                    fgHole.Cols["Overgauge"].Caption = "Hole Ovg (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                    geoControl.Columns = "{{Class|Edit=False}{Component}{OD|DataType=double|Format=0.000}{ID|DataType=double|Format=0.000}{Stiffness ID|DataType=double|Format=0.000}{Gauge|DataType=double|Format=0.000}{Weight|DataType=double|Format=0.00}{Length|DataType=double|Format=0.00}{Total|Edit=False|DataType=double|Format=0.00|Units=" + m_units[Constants.Units.Length].ShortName + "}{E_B_Stress|DataType=double|Format=0}}";
                    #endregion
                }

                FillOptions();
                InitTabOptions();

                if (Connected)
                {
                    //xiaobin temp - need to test
                    //xiaobin temp ReloadADIData();

                    cbWell.SelectedIndexChanged -= cbWell_SelectedIndexChanged;
                    List<string> wellList = m_adiDB.QueryWellList();
                    if (wellList != null)
                    {
                        // order the well, put the current well on the top
                        ArrayList wellstemp = new ArrayList(wellList);
                        wellstemp.Sort();
                        //cbWell.Items.Clear();
                        cbWell.DataSource = wellstemp;
                    }

                    ////TODO replace Array runs = m_Connection.ListOfRunsGiven(cbWell.Text, "Drillstring", null) as Array;
                    //List<string> runList = m_adiDB.QueryRunList(cbWell.Text, "Drillstring", false);
                    //if (runList != null) cbRun.DataSource = runList; 

                    ////Array descs = m_Connection.ListOfDescriptionsGiven(m_sWell, r, "DrillString") as Array;
                    //List<string> descList = m_adiDB.QueryRecDesc(cbWell.Text, cbRun.Text, "Drillstring");
                    //if (descList != null) cbDesc.DataSource = descList;
                    cbWell.SelectedIndexChanged += new EventHandler(cbWell_SelectedIndexChanged);

                    string well = m_adiDB.CurrentWell;
                    string run = m_adiDB.CurrentRun;
                    string desc = Constants.DrillStringDesc;
                    string boreholedesc = Constants.BoreholeDesc;
                    cbWell.SelectedIndex = cbWell.Items.IndexOf(well);
                    cbRun.SelectedIndex = cbRun.Items.IndexOf(run);
                    cbDesc.SelectedIndex = cbDesc.Items.IndexOf(desc);
                    cbBorehole.SelectedIndex = cbBorehole.Items.IndexOf(boreholedesc);
                    cbDDEMode.SelectedIndex = cbDDEMode.Items.IndexOf("Linear v3");
                    cbDDEMode.Enabled = chkUseDDE.Checked;
                    
                }
            }
            else
            {
                // can not connect the local ADI database, then close the application 
                stpServer.Text = "NONE";
                stpUnit.Text = "NONE";
                EnableControlForServer(false);
            }
            tabSurveys.TabPages.Remove(tabSurvey2);

            _configPanelHeight = plConfig.Size.Height;

            //SperryUtils.StartProcess(iCruiseUtility.DDE_SERVER);
            DDEServerLauncher.Instance.EnsureDDEServerIsRunning();
        }

        private string[] SurveyLabels = new string[] { "Inclination", "TVD" };
        private string[] SurveyLabelsRealtime = new string[] { "Inclination", "TVD", "Deflection", "Slope" };
        private string[] SurveyLabels2 = new string[] { "Inclination", "TVD", "Inclination2", "TVD2" };
        private string[] SurveyLabelsRealtime2 = new string[] { "Inclination", "TVD", "Inclination2", "TVD2", "Deflection", "Slope" };

        private string[] SurveyLabelsNoTVD = new string[] { "Inclination" };
        private string[] SurveyLabelsRealtimeNoTVD = new string[] { "Inclination", "Deflection", "Slope" };
        private string[] SurveyLabels2NoTVD = new string[] { "Inclination", "Inclination2" };
        private string[] SurveyLabelsRealtime2NoTVD = new string[] { "Inclination", "Inclination2", "Deflection", "Slope" };

        bool loading = false;
        bool holeLoading = false;
        public void InitTabOptions()
        {
            loading = true;
            int n = tabResultChart.TabPages.Count;
            string[] labels;
            // if (false)
            // {
            //    if (realTimeRunToolStripMenuItem.Checked)
            //    {
            //        // real time
            //        if (rbSingleSurvey.Checked)
            //        {
            //            labels = SurveyLabelsRealtime;
            //        }
            //        else
            //        {
            //            labels = SurveyLabelsRealtime2;
            //        }
            //    }
            //    else
            //    {
            //        if (rbSingleSurvey.Checked)
            //        {
            //            labels = SurveyLabels;
            //        }
            //        else
            //        {
            //            labels = SurveyLabels2;
            //        }
            //    }
            // }
            // else
            // {
            if (menuRealtimeRun.Checked)
            {
                // real time
                if (rbSingleSurvey.Checked)
                {
                    labels = SurveyLabelsRealtimeNoTVD;
                }
                else
                {
                    labels = SurveyLabelsRealtime2NoTVD;
                }
            }
            else
            {
                if (rbSingleSurvey.Checked)
                {
                    labels = SurveyLabelsNoTVD;
                }
                else
                {
                    labels = SurveyLabels2NoTVD;
                }
            }
            //}

            tabResultChart.TabPages.Clear();
            AddResultChartPages(labels);
            fgResultChart.HLabel = "Measured Depth (" + GetUnitName("Depth") + ")";
            fgResultChart.VLabel = "Inclination (" + GetUnitName("Hole angle") + ")";

            tabResultChart.SelectedIndex = 0;
            fgResultChart.Refresh();

            loading = false;
        }
        public delegate void AddResultPages(string[] Labels);
        private void AddResultChartPages(string[] Labels)
        {
            if (!tabResultChart.InvokeRequired)
            {
                int n = Labels.GetLength(0);
                for (int i = 0; i < n; i++)
                {
                    TabPage tp = new TabPage(Labels[i]);
                    tabResultChart.TabPages.Add(tp);
                }
            }
            else
            {
                tabResultChart.Invoke(new AddResultPages(AddResultChartPagesMain), new object[] { (object)Labels });
            }
        }

        private void AddResultChartPagesMain(string[] Labels)
        {
            int n = Labels.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                TabPage tp = new TabPage(Labels[i]);
                tabResultChart.TabPages.Add(tp);
            }
        }

        private void UpdateOptionControls()
        {
            if (loading)
            {
                //tbDLS.ReadOnly = false;
                //ckMotorOuija.Visible = ckGeoOuija.Visible = false;
                //tbDLS.Text = "0.00";
                return;
            }

            bm.RestoreBHAConfig();
            UpdateSchematic();
            InitTabOptions();
            tbSingleHz.ReadOnly = false;

            UpdateModelString();

            if (calcOption == CalculationOption.CALC_OPT_SURVEYCORRECT)
            {
                //rbWhirl.Checked = rbWhirlSens.Checked = false;
                //tabMode.Enabled = false;

                lblStoB.Text = "Svy to Bit (" + GetUnitName("Depth") + ")";
                lblStoB2.Text = "Svy to Bit (" + GetUnitName("Depth") + ")";
                lblSartDepth.Text = "Start (" + GetUnitName("Depth") + ")";
                lblEndDepth.Text = "End (" + GetUnitName("Depth") + ")";

                if (m_sWell == "") return;
                else
                {
                    if (SurveyCalc1 == null)
                    {
                        SurveyCalc1 = new SurveyCorrectionCalc(m_adiDB, bm, 1);
                        SurveyCalc1.getOriginalBHA += new GetOrigBHA(GetOriginalBHA);
                        SurveyCalc1.arg = new SvyCorrArg();
                        SurveyCalc1.arg.well = m_sWell;
                        SurveyCalc1.arg.run = m_Run;
                    }
                    if (SurveyCalc2 == null)
                    {
                        SurveyCalc2 = new SurveyCorrectionCalc(m_adiDB, bm, 2);
                        SurveyCalc2.getOriginalBHA += new GetOrigBHA(GetOriginalBHA);
                        SurveyCalc2.arg = new SvyCorrArg();
                        SurveyCalc2.arg.well = m_sWell;
                        SurveyCalc2.arg.run = m_Run;
                    }
                    if (SurveyCalc1.arg.well != m_sWell || SurveyCalc1.arg.run != m_Run)
                    {
                        SurveyCalc1.arg.well = m_sWell;
                        SurveyCalc1.arg.run = m_Run;

                        cbSvyInput1.SelectedIndexChanged -= cbSvyInput1_SelectedIndexChanged;
                        tbSvyDeflecRec.SelectedIndexChanged -= tbSvyDeflecRec_SelectedIndexChanged;
                        cbSvyDeflec.SelectedIndexChanged -= cbSvyDeflec_SelectedIndexChanged;
                        cbSvyToolface.SelectedIndexChanged -= cbSvyToolface_SelectedIndexChanged;

                        cbSvyInput1.SelectedIndex = tbSvyDeflecRec.SelectedIndex = cbSvyDeflec.SelectedIndex = cbSvyToolface.SelectedIndex = -1;

                        cbSvyInput1.SelectedIndexChanged += cbSvyInput1_SelectedIndexChanged;
                        tbSvyDeflecRec.SelectedIndexChanged += tbSvyDeflecRec_SelectedIndexChanged;
                        cbSvyDeflec.SelectedIndexChanged += cbSvyDeflec_SelectedIndexChanged;
                        cbSvyToolface.SelectedIndexChanged += cbSvyToolface_SelectedIndexChanged;

                        SurveyCalc1.arg.run = m_Run;
                    }
                    if (SurveyCalc2.arg.well != m_sWell || SurveyCalc2.arg.run != m_Run)
                    {
                        SurveyCalc2.arg.well = m_sWell;
                        SurveyCalc2.arg.run = m_Run;

                        cbSvyInput2.SelectedIndexChanged -= cbSvyInput2_SelectedIndexChanged;
                        tbSvyDeflecRec.SelectedIndexChanged -= tbSvyDeflecRec_SelectedIndexChanged;
                        cbSvyDeflec.SelectedIndexChanged -= cbSvyDeflec_SelectedIndexChanged;
                        cbSvyToolface.SelectedIndexChanged -= cbSvyToolface_SelectedIndexChanged;

                        cbSvyInput2.SelectedIndex = tbSvyDeflecRec.SelectedIndex = cbSvyDeflec.SelectedIndex = cbSvyToolface.SelectedIndex = -1;

                        cbSvyInput2.SelectedIndexChanged += cbSvyInput2_SelectedIndexChanged;
                        tbSvyDeflecRec.SelectedIndexChanged += tbSvyDeflecRec_SelectedIndexChanged;
                        cbSvyDeflec.SelectedIndexChanged += cbSvyDeflec_SelectedIndexChanged;
                        cbSvyToolface.SelectedIndexChanged += cbSvyToolface_SelectedIndexChanged;
                    }
                    SurveyCalc1.surveyList = this.surveyList1;
                    SurveyCalc1.origList = this.origList1;
                    SurveyCalc2.surveyList = this.surveyList2;
                    SurveyCalc2.origList = this.origList2;
                    //SurveyCalc.arg = new SvyCorrArg(m_sWell, m_Run, GeoPilotBHA, mUtg, cbInput.Text, cbOutput.Text, MaxBHAToolType, startDep, endDep, surveytobit, m_utDepth, m_utDogleg);
                    SurveyCalc1.arg.RSS = SurveyCalc2.arg.RSS = IsGeoPilot || IsRegulus;
                    SurveyCalc1.updateResults += new UpdateCalcResults(this.UpdateCalcResultsOnFlexGrids);
                    SurveyCalc2.updateResults += new UpdateCalcResults(this.UpdateCalcResultsOnFlexGrids);
                    //SurveyCalc.GetSurveyInfo(m_sWell, m_Run, ref startDep, ref endDep);

                    LoadSurveyDescriptions(true);
                }

            }
        }

        private void tabResultChart_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (loading) return;
            try
            {
                UpdateChartResult(fgResultChart);
            }
            catch { }
        }

        private double depthStep = 0.01;  //ft

        public void UpdateChartResult(FlexGraph ResultChart)
        {
            string typeName = tabResultChart.SelectedTab.Text;
            UpdateChartResult(ResultChart, typeName);
        }

        public void UpdateChartResult(FlexGraph ResultChart, string TypeName)
        {
            ResultChart.ClearAll();

            ResultChart.XMax = bm.WellboreTangentDistance * m_utDepth;
            ResultChart.XMin = 0;

            int n = 1;

            string option = TypeName; //= ResultChart.VLabel;

            try
            {
                //if (calcOption != CalculationOption.CALC_OPT_WHIRL && calcOption != CalculationOption.CALC_OPT_SENSITIVITY)
                // in the case of whirl and sens, the last calculation might be error
                if (bhaCalcThread.calcResults.CalcStatus != CalculationResult.Success
                    && (option.CompareTo("Sensitivity Analysis") != 0)
                    && (option.CompareTo("RPM") != 0)
                    && (option.CompareTo("Mode Shape") != 0))
                    return;
            }
            catch
            {
                //MessageBox.Show("Y axis can only be rescaled when there is a plot"); 
                UseDefaultYAxisDeflection = true;
                UseDefaultYAxisSlope = true;
                return;
            }

            ResultChart.VLabel = option;

            if (Connected)// && rbRate.Checked == true || rbForce.Checked == true || rbFormIndex.Checked == true)
                ResultChart.HLabel = "Distance From Bit (" + m_units[Constants.Units.Depth].ShortName + ")";

            int num = bm.NumStab;
            bool drawStab = true;


            if (option.CompareTo("Inclination") == 0)
            {
                drawStab = false;
                ResultChart.Reverse = false;
                ResultChart.ClearAll();
                ResultChart.VLabel = "Inclination (" + GetUnitName("Hole angle") + ")";

                if (surveyList1 != null)
                {
                    ResultChart.HLabel = "Measured Depth (" + GetUnitName("Depth") + ")";
                    double yMin = 0.0;
                    double yMax = 0.0;
                    double temp;
                    if (surveyList1.Count > 0)
                    {
                        num = surveyList1.Count;
                        bool flag = true;
                        foreach (SurveyCorrectionData surveyData in surveyList1)
                        {
                            if (surveyData.CorrectedInclination != -999.25)
                            {
                                if (flag)
                                {
                                    ResultChart.XMax = ResultChart.XMin = surveyData.Depth;
                                    ResultChart.YMax = ResultChart.YMin = surveyData.CorrectedInclination;
                                    flag = false;
                                }
                                if (surveyData.Depth >= ResultChart.XMax) ResultChart.XMax = surveyData.Depth;
                                if (surveyData.Depth <= ResultChart.XMin) ResultChart.XMin = surveyData.Depth;

                                temp = Math.Max(surveyData.CorrectedInclination, surveyData.RawInclination * UnitConv.CONV_RD) + 5;
                                if (temp >= ResultChart.YMax) ResultChart.YMax = temp;
                                temp = Math.Min(surveyData.CorrectedInclination, surveyData.RawInclination * UnitConv.CONV_RD) - 5;
                                if (temp <= ResultChart.YMin) ResultChart.YMin = temp;


                                ResultChart.Plot(surveyData.Depth, surveyData.CorrectedInclination, 0);
                                ResultChart.Plot(surveyData.Depth, surveyData.RawInclination * UnitConv.CONV_RD, 1);  // * UnitConv.CONV_RD

                                if (yMin >= surveyData.CorrectedInclination) yMin = surveyData.CorrectedInclination;
                                if (yMax <= surveyData.CorrectedInclination) yMax = surveyData.CorrectedInclination;
                            }
                        }
                    }
                    ResultChart.SetTraceStyle(0, DashStyle.Solid, 2, Color.Red);
                    ResultChart.SetTraceStyle(1, DashStyle.Dot, 2, Color.Black);
                }

            }
            else if (option.CompareTo("TVD") == 0)
            {
                drawStab = false;
                ResultChart.ClearAll();
                ResultChart.Reverse = true;
                ResultChart.HLabel = "Measured Depth (" + GetUnitName("Depth") + ")";
                ResultChart.VLabel = "TVD (" + GetUnitName("Depth") + ")";

                double yMin = 0.0;
                double yMax = 0.0;
                double temp;
                if (surveyList1 != null && surveyList1.Count != 0)
                {
                    num = surveyList1.Count;
                    bool flag = true;
                    foreach (SurveyCorrectionData surveyData in surveyList1)
                    {
                        if (flag)
                        {
                            ResultChart.XMax = ResultChart.XMin = surveyData.Depth;
                            ResultChart.YMax = ResultChart.YMin = surveyData.TVD2;
                            flag = false;
                        }
                        if (surveyData.Depth >= ResultChart.XMax) ResultChart.XMax = surveyData.Depth;
                        if (surveyData.Depth <= ResultChart.XMin) ResultChart.XMin = surveyData.Depth;

                        temp = Math.Max(surveyData.TVD1, surveyData.TVD2);
                        if (temp >= ResultChart.YMax) ResultChart.YMax = temp;
                        temp = Math.Min(surveyData.TVD1, surveyData.TVD2);
                        if (temp <= ResultChart.YMin) ResultChart.YMin = temp;

                        ResultChart.Plot(surveyData.Depth, surveyData.TVD2, 0);
                        ResultChart.Plot(surveyData.Depth, surveyData.TVD1, 1);
                        if (yMin >= surveyData.TVD2) yMin = surveyData.TVD2;
                        if (yMax <= surveyData.TVD2) yMax = surveyData.TVD2;
                    }
                }
                ResultChart.SetTraceStyle(0, DashStyle.Solid, 2, Color.Red);
                ResultChart.SetTraceStyle(1, DashStyle.Dot, 2, Color.Black);
            }
            else if (option.CompareTo("Inclination2") == 0)
            {
                drawStab = false;
                ResultChart.Reverse = false;
                ResultChart.ClearAll();
                ResultChart.VLabel = "Inclination (" + GetUnitName("Hole angle") + ")";

                if (surveyList2 != null)
                {
                    ResultChart.HLabel = "Measured Depth (" + GetUnitName("Depth") + ")";
                    double yMin = 0.0;
                    double yMax = 0.0;
                    double temp;
                    if (surveyList2.Count > 0)
                    {
                        num = surveyList2.Count;
                        bool flag = true;
                        foreach (SurveyCorrectionData surveyData in surveyList2)
                        {
                            if (surveyData.CorrectedInclination != -999.25)
                            {
                                if (flag)
                                {
                                    ResultChart.XMax = ResultChart.XMin = surveyData.Depth;
                                    ResultChart.YMax = ResultChart.YMin = surveyData.CorrectedInclination;
                                    flag = false;
                                }
                                if (surveyData.Depth >= ResultChart.XMax) ResultChart.XMax = surveyData.Depth;
                                if (surveyData.Depth <= ResultChart.XMin) ResultChart.XMin = surveyData.Depth;

                                temp = Math.Max(surveyData.CorrectedInclination, surveyData.RawInclination * UnitConv.CONV_RD) + 5;
                                if (temp >= ResultChart.YMax) ResultChart.YMax = temp;
                                temp = Math.Min(surveyData.CorrectedInclination, surveyData.RawInclination * UnitConv.CONV_RD) - 5;
                                if (temp <= ResultChart.YMin) ResultChart.YMin = temp;


                                ResultChart.Plot(surveyData.Depth, surveyData.CorrectedInclination, 0);
                                ResultChart.Plot(surveyData.Depth, surveyData.RawInclination * UnitConv.CONV_RD, 1);  // * UnitConv.CONV_RD

                                if (yMin >= surveyData.CorrectedInclination) yMin = surveyData.CorrectedInclination;
                                if (yMax <= surveyData.CorrectedInclination) yMax = surveyData.CorrectedInclination;
                            }
                        }
                    }
                    ResultChart.SetTraceStyle(0, DashStyle.Solid, 2, Color.Red);
                    ResultChart.SetTraceStyle(1, DashStyle.Dot, 2, Color.Black);
                }

            }
            else if (option.CompareTo("TVD2") == 0)
            {
                drawStab = false;
                ResultChart.ClearAll();
                ResultChart.Reverse = true;
                ResultChart.HLabel = "Measured Depth (" + GetUnitName("Depth") + ")";
                ResultChart.VLabel = "TVD (" + GetUnitName("Depth") + ")";

                double yMin = 0.0;
                double yMax = 0.0;
                double temp;
                if (surveyList2 != null && surveyList2.Count != 0)
                {
                    num = surveyList2.Count;
                    bool flag = true;
                    foreach (SurveyCorrectionData surveyData in surveyList2)
                    {
                        if (flag)
                        {
                            ResultChart.XMax = ResultChart.XMin = surveyData.Depth;
                            ResultChart.YMax = ResultChart.YMin = surveyData.TVD2;
                            flag = false;
                        }
                        if (surveyData.Depth >= ResultChart.XMax) ResultChart.XMax = surveyData.Depth;
                        if (surveyData.Depth <= ResultChart.XMin) ResultChart.XMin = surveyData.Depth;

                        temp = Math.Max(surveyData.TVD1, surveyData.TVD2);
                        if (temp >= ResultChart.YMax) ResultChart.YMax = temp;
                        temp = Math.Min(surveyData.TVD1, surveyData.TVD2);
                        if (temp <= ResultChart.YMin) ResultChart.YMin = temp;

                        ResultChart.Plot(surveyData.Depth, surveyData.TVD2, 0);
                        ResultChart.Plot(surveyData.Depth, surveyData.TVD1, 1);
                        if (yMin >= surveyData.TVD2) yMin = surveyData.TVD2;
                        if (yMax <= surveyData.TVD2) yMax = surveyData.TVD2;
                    }
                }
                ResultChart.SetTraceStyle(0, DashStyle.Solid, 2, Color.Red);
                ResultChart.SetTraceStyle(1, DashStyle.Dot, 2, Color.Black);
            }
            else if (option.CompareTo("Deflection") == 0) //profile
            {
                ResultChart.ClearAll();
                
                ResultChart.VLabel = option + " (" + GetUnitName("Bit diameter") + ")";

                ResultChart.Reverse = true;

                ChartType type = ChartType.E_DISP;
                double[] prof;
                bm.GetOptionalProfileArray(type, out prof);

                num = prof.GetLength(0);
                for (int i = 0; i < num; i++)
                {
                    ResultChart.Plot(i * bm.DepthStep * m_utDepth, prof[i] * m_utDiameter, 0);
                }
                ResultChart.SetTraceStyle(0, DashStyle.Solid, 1, Color.Blue);

                if (UseDefaultYAxisDeflection)
                {
                    ResultChart.YMax = ResultChart.dataHigh;
                    ResultChart.YMin = ResultChart.dataLow;
                }
                else
                {
                    ResultChart.YMax = DeflectionYMax;
                    ResultChart.YMin = DeflectionYMin;
                }
            }
            else if (option.CompareTo("Slope") == 0) //profile
            {
                ResultChart.VLabel = option + " (" + GetUnitName("Hole angle") + ")";

                ResultChart.Reverse = false;

                ChartType type = ChartType.E_SLOPE;
                double[] prof;
                bm.GetOptionalProfileArray(type, out prof);

                ResultChart.SetTraceStyle(0, DashStyle.Solid, 1, Color.Blue);
                num = prof.GetLength(0);
                for (int i = 0; i < num; i++)
                {
                    ResultChart.Plot(i * bm.DepthStep * m_utDepth, prof[i] * UnitConv.CONV_RD, 0);
                }

                if (UseDefaultYAxisSlope)
                {
                    ResultChart.YMax = ResultChart.dataHigh;
                    ResultChart.YMin = ResultChart.dataLow;
                }
                else
                {
                    ResultChart.YMax = SlopeYMax;
                    ResultChart.YMin = SlopeYMin;
                }
            }

            double minY = ResultChart.YMin;
            double maxY = ResultChart.YMax;

            DefaultYMax = ResultChart.dataHigh + (ResultChart.dataHigh - ResultChart.dataLow) / 20;
            DefaultYMin = ResultChart.dataLow - (ResultChart.dataHigh - ResultChart.dataLow) / 20;

            ResultChart.YMin = minY - (maxY - minY) / 20;
            ResultChart.YMax = maxY + (maxY - minY) / 20;

            if (drawStab)
            {
                for (int i = 0; i < bm.NumStab; i++)
                {
                    Stabilizer stb = bm.GetStablizer(i);
                    if (stb.bitDistance > 0)
                    {
                        if (stb.stbType == StbType.STAB_Stabilizer)
                            ResultChart.SetTraceStyle(n, DashStyle.Dash, 2, Color.Red);
                        else if (stb.IsPad())
                            ResultChart.SetTraceStyle(n, DashStyle.Dash, 2, Color.Black);
                        else
                            ResultChart.SetTraceStyle(n, DashStyle.Dot, 2, Color.Red);

                        ResultChart.Plot(stb.bitDistance * m_utDepth, 2 * maxY - minY, n);
                        ResultChart.Plot(stb.bitDistance * m_utDepth, 2 * minY - maxY, n);

                        n++;
                    }
                }
            }
            ResultChart.Refresh();
        }

        public string GetUnitName(string utType)
        {
            string unit = "";
            if (utType.CompareTo("Pipe diameter") == 0) unit = "in";
            else if (utType.CompareTo("Bit diameter") == 0) unit = "in";
            else if (utType.CompareTo("Depth") == 0) unit = "ft";
            else if (utType.CompareTo("Length") == 0) unit = "ft";
            else if (utType.CompareTo("Hole angle") == 0) unit = "deg";
            else if (utType.CompareTo("Dogleg severity") == 0) unit = "deg/100'";
            else if (utType.CompareTo("Force") == 0) unit = "lb";
            else if (utType.CompareTo("Mud density") == 0) unit = "ppg";
            else if (utType.CompareTo("Hook weights") == 0) unit = "klb";
            else if (utType.CompareTo("Bend Moment") == 0) unit = "";
            else if (utType.CompareTo("Nom pipe weight") == 0) unit = "";
            else if (utType.CompareTo("Percent") == 0) unit = "%";
            else if (utType.CompareTo("Pressure") == 0) unit = "lbs/in2";  // unit of bending stress   -- add by xiaobin, 04/07/2009

            if (Connected)
            {
                unit = m_units[utType].ShortName;
            }

            if (utType.CompareTo("Density") == 0) unit = "pci"; //force density to be "pci"

            return unit;
        }


        #endregion

        #region Default BHAs

        private void SetDefaultBHA()
        {
            bm.AddDrillCollar(0.0, 8.0 / 12, 2.25 / 12, 0.284, "Steel", 5760037);
            bm.AddStablizer(1.111, 8.469 / 12, 1, StbType.STAB_Stabilizer);
            bm.AddDrillCollar(1.411, 6.75 / 12, 1.625 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(3.311, 2.773 / 12, 1.625 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(3.728, 7.375 / 12, 5.91 / 12, 0.284, "Steel", 5760037);
            bm.AddBend(3.73, 0.4);
            bm.AddStablizer(15.289, 8.375 / 12, 1, StbType.STAB_Stabilizer);
            bm.AddDrillCollar(16.452, 4.0 / 12, 3.035 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(17.235, 6.75 / 12, 4.5 / 12, 0.284, "Steel", 5760037);
            //bm.AddStablizer(20.338, 6.76 / 12, 1, StbType.STAB_Stabilizer);
            bm.AddDrillCollar(21.588, 6.75 / 12, 2.86 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(22.711, 5.06 / 12, 2.86 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(29.58, 6.75 / 12, 2.86 / 12, 0.284, "Steel", 5760037);
            bm.AddStablizer(33.104, 8.405 / 12, 1, StbType.STAB_Stabilizer);
            bm.AddDrillCollar(36.05, 6.75 / 12, 3.98 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(48.123, 6.75 / 12, 4.43 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(57.047, 6.75 / 12, 3.93 / 12, 0.284, "Steel", 5760037);
            bm.AddStablizer(61.122, 8.25 / 12, 1, StbType.STAB_Stabilizer);
            bm.AddDrillCollar(76.962, 6.75 / 12, 3.67 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(81.85, 6.75 / 12, 3.206 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(92.515, 6.75 / 12, 4.614 / 12, 0.284, "Steel", 5760037);
            bm.AddDrillCollar(101.897, 6.75 / 12, 3.0 / 12, 0.284, "Steel", 5760037);
            bm.AddStablizer(108.399, 8.0 / 12, 1, StbType.STAB_Stabilizer);

            if (rbSingleHole.Checked)
            {
                bm.HoleSizes = new List<HoleConfigData>();
                HoleConfigData data = new HoleConfigData();
                data.distance = 0;
                data.gauge = 8.5 / 12;
                data.wob = 10000.0;
                bm.HoleSizes.Add(data);
            }
            bm.MudWeight = 10.0 * 7.48;
            bm.DoglegSeverity = 0;
            bm.Inclination = 5;
            bm.FormationIndex = 0.0;

        }

        #endregion

        #region Major Calculations

        private BHACalcThread bhaCalcThread;
        private bool SetParamsForCalc()
        {
            pbProgress.Value = 0;

            bm.GeoPilot.IsEDL = false;
            if (MaxBHAToolType == ToolType.REGULUS)
            {
                bm.Regulus.ModelConfig.Actuator = double.Parse(_tbRssForce.Text);
                bm.Regulus.ModelConfig.ActuatorPos  = double.Parse(_tbPadPos.Text);
                bm.Regulus.ModelConfig.HoleSectionOvergauge = new double[] { double.Parse(_tbHoleOvg.Text) / 12.0 };
                bm.Regulus.ModelConfig.G1 = double.Parse(_tbWobLoss.Text) / 100;
            }

            if (MaxBHAToolType == ToolType.GEOPILOT && ckEDL.Checked)
            {
                bm.GeoPilot.IsEDL = true;
                string msg = "";
                if (!bm.GeoPilot.ValidateEDLConfig(out msg))
                {
                    MessageBox.Show(msg, "Invalid EDL Configuration", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            bm.UseOuijaBoard = false;

            if (MaxBHAToolType != ToolType.EZPILOT)	//!rst
            {
                if (IsRotary)
                {

                }
                else if (IsVPilot)
                {
                    bm.VPilot.MaxPadForce = double.Parse(tbMPF.Text) / m_utForce;
                    bm.VPilot.MaxPadExtension = double.Parse(tbMPE.Text) / m_utDiameter * 12;
                }
            }
            else
            {
                UpdateModelString();
                if (bm.EZPilot.GetPadConfiguration() == EZPilotModel.PadConfiguration.None)
                {

                }
                else
                {
                    InitializeEZPilotToolParam();
                }
            }

            //bm.UsePseudoStab = true;   //disable wb contact
            double startDepth = 0.0;
            double endDepth = 0.0;
            double surveytobit1 = 0.0;
            double surveytobit2 = 0.0;

            bool flag = false;
            try
            {
                double limit = double.MaxValue;
                if (ckTimeLimit.Checked)
                    double.TryParse(tbTimeLimit.Text, out limit);

                bool dual = rbDualSurvey.Checked;
                flag = true;
                if (firstSurvey)
                {
                    SurveyCalc1 = new SurveyCorrectionCalc(m_adiDB, bm, 1);

                    if (m_sWell == null || m_sWell == "")
                        MessageBox.Show("Please select the well and run in the detail mode", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                    {
                        surveytobit1 = System.Double.Parse(tbSvyBit1.Text);
                        startDepth = System.Double.Parse(tbSvyStart.Text);
                        endDepth = System.Double.Parse(tbSvyEnd.Text);
                        SaveBHAConfigToModel(ref bm, false);
                        SurveyCalc1.getOriginalBHA += new GetOrigBHA(GetOriginalBHA);
                        SurveyCalc1.updateResults += new UpdateCalcResults(this.UpdateCalcResultsOnFlexGrids);
                        //Trim survey for specified depth range 
                        SurveyCalc1.arg = new SvyCorrArg(m_sWell, m_Run, IsGeoPilot || IsRegulus, mUtg, cbSvyInput1.Text, cbSvyOutput1.Text, MaxBHAToolType, startDepth, endDepth, surveytobit1, m_utDepth, m_utDogleg, cbHoleSize.Checked);
                        SurveyCalc1.ToolfaceDesc = cbSvyToolface.SelectedItem == null ? "" : (string)cbSvyToolface.SelectedItem;
                        SurveyCalc1.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                        SurveyCalc1.DeflectionDesc = cbSvyDeflec.SelectedItem == null ? "" : (string)cbSvyDeflec.SelectedItem;
                        SurveyCalc1.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                        SurveyCalc1.surveyList = this.surveyList1;
                        SurveyCalc1.origList = this.origList1;
                        SurveyCalc1.timeLimit = limit;
                        if (MaxBHAToolType == ToolType.GEOPILOT || MaxBHAToolType == ToolType.REGULUS)
                        {
                            SurveyCalc1.UpdateGPToolface(m_sWell, m_Run);
                            SurveyCalc1.UpdateGPDeflection(m_sWell, m_Run);
                        }
                    }
                }
                else if (dual)
                {
                    SurveyCalc2 = new SurveyCorrectionCalc(m_adiDB, bm, 2);

                    if (m_sWell == null || m_sWell == "")
                        MessageBox.Show("Please select the well and run in the detail mode", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                    {
                        surveytobit2 = System.Double.Parse(tbSvyBit2.Text);
                        startDepth = System.Double.Parse(tbSvyStart2.Text);
                        endDepth = System.Double.Parse(tbSvyEnd2.Text);
                        SaveBHAConfigToModel(ref bm, false);
                        SurveyCalc2.getOriginalBHA += new GetOrigBHA(GetOriginalBHA);
                        SurveyCalc2.updateResults += new UpdateCalcResults(this.UpdateCalcResultsOnFlexGrids);
                        //Trim survey for specified depth range 
                        SurveyCalc2.arg = new SvyCorrArg(m_sWell, m_Run, IsGeoPilot || IsRegulus, mUtg, cbSvyInput2.Text, cbSvyOutput2.Text, MaxBHAToolType, startDepth, endDepth, surveytobit2, m_utDepth, m_utDogleg, cbHoleSize.Checked);
                        SurveyCalc2.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
                        SurveyCalc2.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                        SurveyCalc2.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
                        SurveyCalc2.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                        SurveyCalc2.surveyList = this.surveyList2;
                        SurveyCalc2.origList = this.origList2;
                        SurveyCalc2.timeLimit = limit;
                        if (MaxBHAToolType == ToolType.GEOPILOT)
                        {
                            SurveyCalc2.UpdateGPToolface(m_sWell, m_Run);
                            SurveyCalc2.UpdateGPDeflection(m_sWell, m_Run);
                        }
                    }
                }

                if (firstSurvey)
                {
                    if (surveyList1.Count > 0)
                    {
                        if (Math.Abs(((SurveyCorrectionData)surveyList1[0]).Depth - startDepth) > 0.005 ||
                                                                Math.Abs(((SurveyCorrectionData)surveyList1[surveyList1.Count - 1]).Depth - endDepth) > 0.005)  // used to be 0.01 and 0
                            tbSvyStart_KeyDown(null, new KeyEventArgs(Keys.Enter));
                    }
                    else
                    {
                        MessageBox.Show("No survey data!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    fgSurvey1.Clear(ClearFlags.Content, 1, 1, fgSurvey1.Rows.Count - 1, fgSurvey1.Cols.Count - 1);
                    tabSurveys.SelectedTab = tabSurvey1;
                    bhaCalcThread.SurveyCalc = this.SurveyCalc1;
                }
                else if (dual)
                {
                    if (surveyList2.Count > 0)
                    {
                        if (Math.Abs(((SurveyCorrectionData)surveyList2[0]).Depth - startDepth) > 0.005 ||
                                        Math.Abs(((SurveyCorrectionData)surveyList2[surveyList2.Count - 1]).Depth - endDepth) > 0.005)  // used to be 0.01 and 0
                            tbSvyStart2_KeyDown(null, new KeyEventArgs(Keys.Enter));
                    }
                    else
                    {
                        MessageBox.Show("No survey data!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    fgSurvey2.Clear(ClearFlags.Content, 1, 1, fgSurvey2.Rows.Count - 1, fgSurvey2.Cols.Count - 1);
                    tabSurveys.SelectedTab = tabSurvey2;
                    bhaCalcThread.SurveyCalc = this.SurveyCalc2;
                }
            }
            catch (Exception ex)
            {
                if (!flag) MessageBox.Show("Please enter the correct format of parameters!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void CalcFinishNotify(CalcParams calcResults)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    UpdateCalcResults updateDel = new UpdateCalcResults(CalcFinishNotify);
                    this.Invoke(updateDel, new object[] { calcResults });
                }
                else //UI
                {
                    lbStatus1.Text = "";
                    lbStatus2.Text = "";

                    if (calcResults.CalcStatus == CalculationResult.Success)
                    {
                        EQrates[0] = calcResults.EQrates[0] * m_utDogleg;
                        EQrates[1] = calcResults.EQrates[1] * m_utDogleg;
                        EQrates[2] = calcResults.EQrates[2] * m_utDogleg;
                        if (calcResults.UpdateEqRate && IsRotary)
                        {
                            bhaConfig.AddMemo("H Side", EQrates[0]);
                            bhaConfig.AddMemo("L Side", EQrates[1]);
                            bhaConfig.AddMemo("R Side", EQrates[2]);
                        }

                        UpdateResult();

                        lbStatus1.ForeColor = Color.Green;
                        lbStatus1.Text = "Success!";

                        if (IsEZPilot)
                        {
                            if (bm.EZPilot.MandrelContact) lbStatus1.Text = "EZ-Pilot Internal Contact!";
                            if (bm.EZPilot.GetPadConfiguration() == EZPilotModel.PadConfiguration.Point)// point tool enum is even
                            {
                                if (bm.GetStablizer(1).stbType != StbType.STAB_Stabilizer)
                                    lbStatus1.Text += "   NBS No Contact.";
                            }
                        }
                        else if (IsVPilot)
                        {
                            Stabilizer pad = bm.VPilot.GetVPilotPad();

                            if (pad == null)
                            {
                                lbStatus1.Text = "Pad No Contact!";
                            }
                            else if (pad != null &&
                                Math.Abs(pad.force) > bm.VPilot.MaxPadForce)
                            {
                                lbStatus1.ForeColor = Color.Red;
                                lbStatus1.Text = "Warning: Force out of bound with min pad!";
                            }
                            if (bm.VPilot.ActualPadExtension < 0)
                            {
                                this.tbAPE.Text = "";
                            }
                            else
                                this.tbAPE.Text = (bm.VPilot.ActualPadExtension / 12 * m_utDiameter).ToString("0.0000");
                        }

                        for (int i = 0; i < bm.NumStab; i++)
                        {
                            Stabilizer stab = bm.GetStablizer(i);
                            if (stab != null && stab.stbType == StbType.STAB_Pseudo)
                            {
                                lbStatus2.Location = new Point(lbStatus1.Location.X + lbStatus1.Size.Width + 20, lbStatus1.Location.Y);
                                lbStatus2.ForeColor = Color.Red;
                                lbStatus2.Text = "Wellbore Contact!";
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (IsEZPilot && bm.EZPilot.HousingContact)
                        {
                            UpdateResult();
                            lbStatus1.ForeColor = Color.Red;
                            lbStatus1.Text = "Housing Contact!";
                            if (bm.EZPilot.GetPadConfiguration() == EZPilotModel.PadConfiguration.Point)// point tool enum is even
                            {
                                if (bm.GetStablizer(1).stbType != StbType.STAB_Stabilizer)
                                    lbStatus1.Text += "   NBS No Contact!";
                            }
                        }
                        else //if (calcResults.CalcStatus == CalculationResult.CALC_ERR)
                        {
                            lbStatus2.Location = lbStatus1.Location;
                            lbStatus2.ForeColor = Color.Red;
                            lbStatus2.Text = "No Solution !";
                            error1.SetError(lbStatus2, "No Solution!");
                            ReportReady = false;
                            return;
                        }
                    }

                    error1.SetError(lbStatus2, "");
                    bhaConfig.WellboreContact = bm.WellboreContact;
                    if (calcResults.CalcStatus == CalculationResult.Success)
                    {
                        if (bm.WellboreContact) // && wbcWarning)
                        {
                            lbStatus2.Location = lbStatus1.Location;
                            lbStatus2.ForeColor = Color.Red;
                            lbStatus2.Text = "Wellbore exceeded!";
                            error1.SetError(lbStatus2, "Wellbore exceeded!");
                        }
                    }

                    ReportReady = true;
                    menuReport.Enabled = true;
                    tsbReport.Enabled = true;
                    //if (RSTBHA && (calcOption == CalculationOption.CALC_OPT_FORCE || calcOption == CalculationOption.CALC_OPT_RATE))
                    //{
                    //    this.tbbEZLog.Enabled = true;
                    //    this.tbbEZMomentLog.Enabled = true;
                    //}

                    //bm.RestoreBHAConfig();
                    this.saveToDatabase = true;

                    SaveResultsToDatabase(CalculationOption.CALC_OPT_SURVEYCORRECT);
                }
            }
            catch (Exception ex)
            {
                ReportReady = false;
                menuReport.Enabled = false;
                tsbReport.Enabled = false;
                MessageBox.Show(ex.Message, "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.InvokeRequired)
                {
                    pbProgress.Value = 0;
                    tsbRun.Image = global::Sag_Correction_MaxBHA.Properties.Resources.Run_Button;
                    Cursor = Cursors.Default;
                    calcInProcess = false;

                    if (rbDualSurvey.Checked)
                    {
                        if (menuRealtimeRun.Checked)  //real time
                        {
                            Console.WriteLine(_survey1IsCalculating ? "1: end" : "2: end");

                            firstSurvey = true;
                            SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);

                            if (_survey1IsCalculating == true)
                            {
                                origList1 = new List<SurveyCorrectionData>();
                                foreach (SurveyCorrectionData data in surveyList1)
                                    origList1.Add(data.DeepCopy());

                                _survey1IsCalculating = false; 
                            }
                            else if (_survey2IsCalculating == true)
                            {
                                origList2 = new List<SurveyCorrectionData>();
                                foreach (SurveyCorrectionData data in surveyList2)
                                    origList2.Add(data.DeepCopy());

                                _survey2IsCalculating = false;
                            }
                        }
                        else
                        {
                            if (firstSurvey)
                            {
                                origList1 = new List<SurveyCorrectionData>();
                                foreach (SurveyCorrectionData data in surveyList1)
                                    origList1.Add(data.DeepCopy());

                                firstSurvey = false;
                                tsbRun_Click(this, new EventArgs());
                            }
                            else
                            {
                                origList2 = new List<SurveyCorrectionData>();
                                foreach (SurveyCorrectionData data in surveyList2)
                                    origList2.Add(data.DeepCopy());

                                firstSurvey = true;
                                // Enable control after calculation
                                EnableConfigPanel(true);
                            }
                        }
                    }
                    else
                    {
                        if (menuRealtimeRun.Checked)  //real time
                        {
                            SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);

                            if (_survey1IsCalculating == true)
                            {
                                origList1 = new List<SurveyCorrectionData>();
                                foreach (SurveyCorrectionData data in surveyList1)
                                    origList1.Add(data.DeepCopy());

                                _survey1IsCalculating = false;
                            }
                        }
                        else
                        {
                            EnableConfigPanel(true);

                            origList1 = new List<SurveyCorrectionData>();
                            foreach (SurveyCorrectionData data in surveyList1)
                                origList1.Add(data.DeepCopy());
                        }
                    }
                }
            }
        }

        private bool InitializeEZPilotToolParam()
        {
            try
            {
                if (rstToolParam.gauge <= 0 || rstToolParam.HPadDisToBtm <= 0)
                {
                    MessageBox.Show(string.Format("Invalid {0} tool parameter!", ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.EZPILOT_ID)),
                                    ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.EZPILOT_ID), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                bm.EZPilot.UpperCamSize = rstToolParam.camSize;
                bm.EZPilot.MomentTolerance = rstToolParam.CONV_LIMIT;
                bm.EZPilot.HousPadGauge = rstToolParam.gauge;
                bm.EZPilot.HousPadDist = rstToolParam.HPadDisToBtm;
                bm.EZPilot.LengthChange = rstToolParam.LengthChange;
                bm.EZPilot.LwallToBtm = rstToolParam.LwallToBtm;
                bm.EZPilot.LowerCamSize = rstToolParam.optCam;
                bm.EZPilot.Rhous_Maj = rstToolParam.Rhous_Maj;

                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(string.Format("Invalid {0} tool parameter!", ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.EZPILOT_ID)),
                                ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.EZPILOT_ID), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        #endregion

        #region Dongle Operation

        private void SagCorrection_HelpRequested(object sender, System.Windows.Forms.HelpEventArgs hlpevent)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "maxbha_main_window.htm");
        }

        private void SagCorrection_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //if (geoControl.IsOpen) geoControl.Close();

            if (calcInProcess)
            {
                bhaCalcThread.ShutdownThreads();
                calcThread.Abort();
                while (calcThread.IsAlive) Thread.Sleep(200);
            }

            if (adi_Connection != null)
            {
                adi_Connection.CancelDataSetNotification(FirstNotifyID);
                adi_Connection.Disconnect();
                adi_Connection.Dispose();
            }

            if (adi_Connection2 != null)
            {
                adi_Connection2.CancelDataSetNotification(SecondNotifyID);
                adi_Connection2.Disconnect();
                adi_Connection2.Dispose();
            }

            if (m_adiDB.IsConnected())
                m_adiDB.Disconnect();

            _dde.Dispose();

        }
        #endregion

        #region Control Event

        private void tsbRun_Click(object sender, EventArgs e)
        {
            Run();
        }
        private void tsbRealtime_Click(object sender, EventArgs e)
        {
            RunRealTime();
        }
        private void tsbReport_Click(object sender, EventArgs e)
        {
            PrintReport();
        }
        private void tsbZoominMain_Click(object sender, EventArgs e)
        {
            ZoomInResultChart();
        }
        private void tsbZoomAllMain_Click(object sender, EventArgs e)
        {
            ZoomAllResultChart();
        }
        private void tsbPanMain_Click(object sender, EventArgs e)
        {
            PanResultChart();
        }
        private void tsbServer_Click(object sender, EventArgs e)
        {
            SelectServer();
        }
        private void tsbHelp_Click(object sender, EventArgs e)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "maxbha_main_window.htm");
        }
        private void fgResultChart_DoubleClick(object sender, EventArgs e)
        {
            DlgYAxisRescale yar = new DlgYAxisRescale();
            yar.defaultYMax = DefaultYMax;
            yar.defaultYMin = DefaultYMin;
            yar.GetData();
            yar.setData += new SetData(setYScale);
            yar.ShowDialog();
        }
        private void setYScale(double max, double min, bool ifDefault)
        {
            string option = tabResultChart.SelectedTab.Text;

            if (option.CompareTo("Deflection") == 0)
            {
                DeflectionYMax = max;
                DeflectionYMin = min;
                UseDefaultYAxisDeflection = ifDefault;
            }
            else if (option.CompareTo("Slope") == 0)
            {
                SlopeYMax = max;
                SlopeYMin = min;
                UseDefaultYAxisSlope = ifDefault;
            }
            UpdateChartResult(fgResultChart);
        }
        private void SagCorrection_Resize(object sender, System.EventArgs e)
        {
            Point pt = stbMain.Location;
            pbProgress.Location = new Point(0, pt.Y + 2);

            int w = stbMain.Width - stpOrigModel.Width - stpServer.Width
                - stpUnit.Width - stpCalcStatus.Width;

            if (w > 10)
            {
                stpProgress.Width = w;
                pbProgress.Width = stpProgress.Width - 2;
            }

            lbStatus1.Location = new Point(stpProgress.Width + stpOrigModel.Width + 5, pt.Y + 5);
            lbStatus2.Location = lbStatus1.Location;
            if (lbStatus1.Size.Width > 0) { lbStatus2.Location = new Point(lbStatus1.Location.X + lbStatus1.Size.Width + 20, lbStatus1.Location.Y); }
            bhaConfig.Refresh();
        }
        private void btServer_Click(object sender, System.EventArgs e)
        {
            SelectServer();
        }
        private void gbSurvey_Resize(object sender, System.EventArgs e)
        {
            int colcnt = 0;
            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey1.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) colcnt++;
            }
            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey1.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) col.Width = (fgSurvey2.Width - 15) / colcnt;
            }

            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey2.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) col.Width = (fgSurvey2.Width - 15) / colcnt;
            }
        }
        private void bhaConfig_Resize(object sender, EventArgs e)
        {
            // change the position of the progress bar
            pictureCircle.Left = plSchematic.Width / 2 - pictureCircle.Width / 2;
            pictureCircle.Top = plSchematic.Height / 2 - pictureCircle.Height / 2;
        }
        private void tsbZoomIn_Click(object sender, EventArgs e)
        {
            ZoomInResultChart();
        }
        private void tsbPan_Click(object sender, EventArgs e)
        {
            PanResultChart();
        }
        private void tsbZoolAll_Click(object sender, EventArgs e)
        {
            ZoomAllResultChart();
        }
        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void menuHelp_Click(object sender, EventArgs e)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "maxbha_main_window.htm");
        }
        private void menuAbout_Click(object sender, EventArgs e)
        {
            DlgAbout dialog = new DlgAbout();
            dialog.ShowDialog();
        }
        private void menuRun_Click(object sender, EventArgs e)
        {
            Run();
        }
        private void menuRealtimeRun_Click(object sender, EventArgs e)
        {
            RunRealTime();
        }
        private void menuReport_Click(object sender, EventArgs e)
        {
            PrintReport();
        }
        private void menuServer_Click(object sender, EventArgs e)
        {
            SelectServer();
        }
        private void menuSave_Click(object sender, EventArgs e)
        {
            List<InputParameters> parList = InputParameters.GetParameterList(m_adiDB, cbDesc.Text);

            SaveParameterDialog dlg = new SaveParameterDialog();
            dlg.FileName = "";
            dlg.DrillstringDescription = cbDesc.Text;
            dlg.ParameterList = parList;

            DialogResult res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                try
                {
                    InputParameters par = SaveInputParameters();
                    par.Name = dlg.FileName;

                    bool isNew = true;
                    for (int i = 0; i < parList.Count; i++)
                    {
                        if (parList[i].Name.Equals(dlg.FileName))
                        {
                            parList[i] = par;
                            isNew = false;
                            break;
                        }
                    }
                    if (isNew)
                    {
                        parList.Add(par);
                    }
                    InputParameters.SerializeParameterList(m_adiDB, cbDesc.Text, parList);
                }
                catch (Exception ex)
                {

                }
            }
        }
        private void menuLoad_Click(object sender, EventArgs e)
        {
            List<InputParameters> parList = InputParameters.GetParameterList(m_adiDB, cbDesc.Text);

            LoadParameterDialog dlg = new LoadParameterDialog();
            dlg.DrillstringDescription = cbDesc.Text;
            dlg.ParametersList = parList;

            DialogResult res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                InputParameters par = null;
                for (int i = 0; i < parList.Count; i++)
                {
                    if (parList[i].Name.Equals(dlg.FileName))
                    {
                        par = parList[i];
                        break;
                    }
                }
                if (par != null)
                {
                    LoadInputParameters(par);
                }
            }
        }
        private InputParameters SaveInputParameters()
        {
            InputParameters par = new InputParameters();

            try { par.MudWeight = Double.Parse(tbMud.Text) / m_utMudDensity; }
            catch { }

            UpdateHoleInformation(ref bm);
            foreach (HoleConfigData Hd in bm.HoleSizes)
            {
                par.HoleConfig.Add(Hd);
            }

            if (this.MaxBHAToolType == ToolType.GEOPILOT)
            {
                par.GPToolfaceRec = tbSvyToolfaceRec.Text;
                par.GPDeflectionRec = tbSvyDeflecRec.Text;
                par.GPToolfaceDesc = cbSvyToolface.Text;
                par.GPDeflectionDesc = cbSvyDeflec.Text;
            }
            else if (this.MaxBHAToolType == ToolType.EZPILOT)
            {
                par.RSTParameters = saveRSTToolParam();
            }

            par.SingleSurvey = rbSingleSurvey.Checked;
            par.InputDesc1 = cbSvyInput1.Text;
            par.OutputDesc1 = cbSvyOutput1.Text;
            par.SensorDesc1 = cbSvySensor1.Text;
            try { par.SvyToBit1 = Double.Parse(tbSvyBit1.Text); }
            catch { }
            try { par.StartDepth1 = Double.Parse(tbSvyStart.Text); }
            catch { }
            try { par.EndDepth1 = Double.Parse(tbSvyEnd.Text); }
            catch { }
            par.InputDesc2 = cbSvyInput2.Text;
            par.OutputDesc2 = cbSvyOutput2.Text;
            par.SensorDesc2 = cbSvySensor2.Text;
            try { par.SvyToBit2 = Double.Parse(tbSvyBit2.Text); }
            catch { }
            try { par.StartDepth2 = Double.Parse(tbSvyStart2.Text); }
            catch { }
            try { par.EndDepth2 = Double.Parse(tbSvyEnd2.Text); }
            catch { }

            par.UseACAL = cbHoleSize.Checked;
            par.ACALDesc = comboBoxHoleSize.Text;

            par.UseTimeLimit = ckTimeLimit.Checked;
            try { par.TimeLimit = Double.Parse(tbTimeLimit.Text); }
            catch { }

            par.ReprocessAll = chkReprocessAll.Checked;
            try { par.NumToReprocess = Double.Parse(tbxNum.Text); }
            catch { }

            return par;
        }
        private void LoadInputParameters(InputParameters par)
        {
            tbMud.Text = (par.MudWeight * m_utMudDensity).ToString();

            bm.HoleSizes.Clear();
            foreach (HoleConfigData Hd in par.HoleConfig)
            {
                bm.HoleSizes.Add(Hd);
            }

            for (int i = 0; i < bm.HoleSizes.Count; i++)
            {
                fgHole[i + 1, "Depth"] = bm.HoleSizes[i].distance * m_utDepth;
                fgHole[i + 1, "Gauge"] = bm.HoleSizes[i].gauge * m_utHoleSize;
            }
            tbSingleHz.Text = ((double)fgHole[1, "Gauge"]).ToString();
            if (bm.HoleSizes.Count == 1)
                rbSingleHole.Checked = true;
            else
                rbMultiHole.Checked = true;

            if (this.MaxBHAToolType == ToolType.GEOPILOT)
            {
                tbSvyToolfaceRec.SelectedIndex = tbSvyToolfaceRec.Items.IndexOf(par.GPToolfaceRec);
                tbSvyDeflecRec.SelectedIndex = tbSvyDeflecRec.Items.IndexOf(par.GPDeflectionRec);
                cbSvyToolface.SelectedIndex = cbSvyToolface.Items.IndexOf(par.GPToolfaceDesc);
                cbSvyDeflec.SelectedIndex = cbSvyDeflec.Items.IndexOf(par.GPDeflectionDesc);
            }
            else if (this.MaxBHAToolType == ToolType.EZPILOT)
            {
                loadRSTToolParam(par.RSTParameters);
            }

            cbHoleSize.Checked = par.UseACAL;
            comboBoxHoleSize.SelectedIndex = comboBoxHoleSize.Items.IndexOf(par.ACALDesc);

            rbSingleSurvey.Checked = par.SingleSurvey;
            rbDualSurvey.Checked = !par.SingleSurvey;
            cbSvyInput1.SelectedIndex = cbSvyInput1.Items.IndexOf(par.InputDesc1);
            cbSvyOutput1.SelectedIndex = cbSvyOutput1.Items.IndexOf(par.OutputDesc1);
            cbSvySensor1.SelectedIndex = cbSvySensor1.Items.IndexOf(par.SensorDesc1);
            tbSvyBit1.Text = par.SvyToBit1.ToString();

            cbSvyInput1_SelectionChangeCommitted(this, null);

            tbSvyStart.Text = par.StartDepth1.ToString();
            tbSvyEnd.Text = par.EndDepth1.ToString();
            tbSvyEnd_KeyDown(this, new KeyEventArgs(Keys.Enter));

            if (rbtnAdvance.Checked && rbDualSurvey.Checked)
            {
                cbSvyInput2.SelectedIndex = cbSvyInput2.Items.IndexOf(par.InputDesc2);
                cbSvyOutput2.SelectedIndex = cbSvyOutput2.Items.IndexOf(par.OutputDesc2);
                cbSvySensor2.SelectedIndex = cbSvySensor2.Items.IndexOf(par.SensorDesc2);
                tbSvyBit2.Text = par.SvyToBit2.ToString();

                cbSvyInput2_SelectionChangeCommitted(this, null);

                tbSvyStart2.Text = par.StartDepth2.ToString();
                tbSvyEnd2.Text = par.EndDepth2.ToString();
                tbSvyEnd2_KeyDown(this, new KeyEventArgs(Keys.Enter));
            }

            ckTimeLimit.Checked = par.UseTimeLimit;
            tbTimeLimit.Text = par.TimeLimit.ToString();

            chkReprocessAll.Checked = par.ReprocessAll;
            tbxNum.Text = par.NumToReprocess.ToString();
        }
        private RSTToolParam saveRSTToolParam()
        {
            RSTToolParam rstParam = new RSTToolParam(rstToolParam);

            return rstParam;
        }
        private void loadRSTToolParam(RSTToolParam rstParam)
        {
            rstToolParam = new RSTToolParam(rstParam);
        }
        private void cbSvyInput2_EnabledChanged(object sender, EventArgs e)
        {
            if (cbSvyInput2.Enabled == false)
            {
                SetError_ErrorProvider(cbSvyInput2, "");
            }
        }
        private void cbSvyOutput2_EnabledChanged(object sender, EventArgs e)
        {
            if (cbSvyOutput2.Enabled == false)
            {
                SetError_ErrorProvider(cbSvyOutput2, "");
            }
        }
        private void tbSvyBit2_EnabledChanged(object sender, EventArgs e)
        {
            if (tbSvyBit2.Enabled == false)
            {
                SetError_ErrorProvider(tbSvyBit2, "");
            }
        }
        private void cbWell_DrawItem(object sender, DrawItemEventArgs e)
        {
            DrawItemForComboBox(cbWell, m_adiDB.CurrentWell, e);
        }
        private void DrawItemForComboBox(ComboBox combo, string HighLithString, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = e.Bounds;
            Font fontCurrent = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            Font fontOthers = new Font("Microsoft Sans Serif", 8, FontStyle.Regular);
            if (e.Index >= 0)
            {
                string s = (string)combo.Items[e.Index];
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Near;

                if (s == HighLithString)
                {
                    e.Graphics.DrawString(s, fontCurrent, new SolidBrush(Color.Black), r, sf);
                    e.DrawFocusRectangle();
                }
                else
                {
                    e.Graphics.DrawString(s, fontOthers, new SolidBrush(Color.Black), r, sf);
                    e.DrawFocusRectangle();
                }
            }
        }
        private void cbRun_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (cbWell.Text == m_adiDB.CurrentWell)
            {
                DrawItemForComboBox(cbRun, m_adiDB.CurrentRun, e);
            }
            else
            {
                DrawItemForComboBox(cbRun, "", e);
            }
        }
        private void cbDesc_DrawItem(object sender, DrawItemEventArgs e)
        {
            DrawItemForComboBox(cbDesc, "Drillstring", e);
        }

        private void cbBorehole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBorehole.Text == m_sBoreHoleDescription) return;
            m_sBoreHoleDescription = cbBorehole.Text;
            try
            {
                holeLoading = true;

                var boreholereader = new InsiteBoreholeReader() { DB = m_adiDB };
                _borehole = boreholereader.GetBoreHole(m_sWell, m_Run, m_sBoreHoleDescription);

                UpdateBoreholeString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                holeLoading = false;
            }
        }

        private void UpdateBoreholeString()
        {
            if (chkUseDDE.Checked & _borehole != null && _borehole.HoleData != null)
            {
                UpdateBoreHole(_borehole.HoleData);
            }
            else
            {
                if (_drillstring != null)
                {
                    UpdateBoreHole(_drillstring.StringData.BoreHoleList);// redo so cut to wellbore size is updated for holesection length
                }
            }

            UpdateHoleInformation(ref bm);
        }

        private void cbDesc_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (loading) return;
            RestrainControlErrorFlag();

            if (cbDesc.Text == m_sDescription) return;

            loading = true;
            ClearSchematic();
            m_sDescription = cbDesc.Text;

            if (m_Run > 0 && m_sDescription.Length > 0)
            {
                SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);
                pictureCircle.Visible = true;
                pictureCircle.Left = plSchematic.Width / 2 - pictureCircle.Width / 2;
                pictureCircle.Top = plSchematic.Height / 2 - pictureCircle.Height / 2;

                if (geoControl.IsOpen) geoControl.Close();
                gbSurvey.Enabled = true;
                gbGeometry.Enabled = true;
                _needLoadFromADI = true;
                Thread threadLoad = new Thread(new ThreadStart(LoadDataEx));
                threadLoad.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
                threadLoad.Start();
            }       //this.tbAPE.Text = "";
            //this.lbStatus1.Text = "";

            ReportReady = false;

            //m_WellRunDes = m_sWell + " | " + m_Run + " | " + m_sDescription;
            //loading = false;
            //UpdateSchematic();
            //GetMaxBHAWellInfo();
            ////add by xiaobin song
            //UpdateOptionControls();    
            ValidateNull(cbDesc);
            //if (cbBorehole.SelectedIndex >= 0)
            //{
            //    cbBorehole_SelectedIndexChanged(this, e);
            //}
        }
        private void cbRun_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (loading) return;
            if (cbRun.Text.Length == 0)
            {
                return;
            }
            short r = Convert.ToInt16(cbRun.Text);
            if (m_Run == r)
            {
                return;		//no change
            }
            cbDesc.SelectedIndexChanged -= cbDesc_SelectedIndexChanged;
            gbSurvey.Enabled = false;
            gbGeometry.Enabled = false;
            ClearAll();

            m_Run = r;
            ClearSchematic();
            cbDesc.DataSource = null;
            List<string> descList = m_adiDB.QueryRecDesc(cbWell.Text, cbRun.Text, "Drillstring");

            if (descList != null)
            {
                cbDesc.DataSource = descList;
                m_sDescription = cbDesc.Text;
            }
            m_sDescription = "";
            cbDesc.SelectedIndex = -1;
            cbDesc.SelectedIndexChanged += new EventHandler(cbDesc_SelectedIndexChanged);


            cbBorehole.DataSource = null;
            List<string> bdescList = m_adiDB.QueryRecDesc(cbWell.Text, cbRun.Text, "Borehole");

            if (bdescList != null)
            {
                cbBorehole.DataSource = bdescList;
                m_sBoreHoleDescription = cbBorehole.Text;
            }
            m_sBoreHoleDescription = "";
            cbBorehole.SelectedIndex = -1;
            cbBorehole.SelectedIndexChanged += new EventHandler(cbBorehole_SelectedIndexChanged);
           
            ValidateNull(cbRun);
        }

       

        private void cbWell_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (loading) return;

            if (m_sWell == cbWell.Text)
            {
                return;
            }

            cbRun.SelectedIndexChanged -= cbRun_SelectedIndexChanged;
            cbDesc.SelectedIndexChanged -= cbDesc_SelectedIndexChanged;
            //gbSurvey.Enabled = false;
            //gbGeometry.Enabled = false;
            ClearAll();

            ClearSchematic();
            m_sWell = cbWell.Text;

            //Array runs = m_Connection.ListOfRunsGiven(cbWell.Text, "Drillstring", null) as Array;
            cbRun.DataSource = null;
            List<string> runList = m_adiDB.QueryRunList(cbWell.Text, "Drillstring", false);
            short r = m_Run;
            cbRun.Text = r.ToString();

            m_Run = -1;
            m_sDescription = "";

            if (runList != null)
            {
                cbRun.DataSource = runList;
                cbDesc.DataSource = null;
                if (runList.Count == 0)
                {
                    cbDesc.DataSource = null;
                    cbRun.SelectedIndexChanged += new EventHandler(cbRun_SelectedIndexChanged);
                    cbDesc.SelectedIndexChanged += new EventHandler(cbDesc_SelectedIndexChanged);
                    return;
                }
                //short r = Convert.ToInt16(cbRun.Text);
                //if (m_Run == r) return;
                //Array descs = m_Connection.ListOfDescriptionsGiven(m_sWell, m_Run, "DrillString") as Array;

                //cbDesc.DataSource = null;
                //if (descs != null)
                //{
                //    cbDesc.DataSource = descs;
                //    m_sDescription = cbDesc.Text;
                //}
            }
            m_Run = 0;
            cbRun.SelectedIndex = -1;
            cbRun.SelectedIndexChanged += new EventHandler(cbRun_SelectedIndexChanged);
            cbDesc.SelectedIndexChanged += new EventHandler(cbDesc_SelectedIndexChanged);
            ValidateNull(cbWell);
        }
        private void geoControl_FinishLoadingEvent(object sender, EventArgs e)
        {
            // temp ComponentToBase();
            origEndingComponentID = geoControl.EndingComponentID;
        }
        private void tbSvyToolfaceRec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;
            int inputIndex1 = cbSvyInput1.SelectedIndex;
            int inputIndex2 = cbSvyInput2.SelectedIndex;
            _ignoreDistanceRefresh = true;
            LoadSurveyDescriptions();
            if (inputIndex1 >= 0 && inputIndex1 < cbSvyInput1.Items.Count)
                cbSvyInput1.SelectedItem = cbSvyInput1.Items[inputIndex1];
            if (inputIndex2 >= 0 && inputIndex2 < cbSvyInput2.Items.Count)
                cbSvyInput2.SelectedItem = cbSvyInput2.Items[inputIndex2];
            _ignoreDistanceRefresh = false;
        }
        private void cbSvySensor1_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool found = false;
            if (cbSvyInput1.Text != "")
            {
                // iTomTools list
                if (lstiTomTools != null && lstiTomTools.Count > 0)
                {
                    foreach (var tool in lstiTomTools)
                    {
                        if (tool.Value.ToolName.Equals(cbSvySensor1.Text))
                        {
                            tbSvyBit1.Text = double.TryParse((tool.Value.DistFromBit), out double value) ? value.ToString("F4") : "0.00";
                            found = true;
                            break;
                        }
                    }
                }

                if(!found)
                    tbSvyBit1.Text = GetDistanceFromBit(m_sWell, m_Run, cbSvySensor1.Text).ToString("#0.00");
            }
          
        }
        private void cbSvySensor2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSvyInput2.Text != "")
            {
                tbSvyBit2.Text = GetDistanceFromBit(m_sWell, m_Run, cbSvySensor2.Text).ToString("#0.00");
            }
        }
        private void tsbRefreshWell_Click(object sender, EventArgs e)
        {
            RefreshWell();
        }
        private void tsbLoadDefaultDrillstring_Click(object sender, EventArgs e)
        {
            LoadDefaultDrillstring();
        }
        private void tsbSurveyParameters_Click(object sender, EventArgs e)
        {
            //if (tsbSurveyParameters.Checked)
            //{
            //    btnExtend_Click(sender, e);
            //}
            ShowSurveyParameters();
        }
        private void menuRefreshWell_Click(object sender, EventArgs e)
        {
            RefreshWell();
        }
        private void menuLoadDefaultDrillstring_Click(object sender, EventArgs e)
        {
            LoadDefaultDrillstring();
        }
        private void menuToolBar_Click(object sender, EventArgs e)
        {
            if (menuToolBar.Checked)
            {
                toolStrip.Visible = true;
            }
            else
            {
                toolStrip.Visible = false;
            }
        }
        private void menuStatusBar_Click(object sender, EventArgs e)
        {
            if (menuStatusBar.Checked)
            {
                stbMain.Visible = true;
            }
            else
            {
                stbMain.Visible = false;
            }
        }
        private void menuConfigPanel_Click(object sender, EventArgs e)
        {
            ShowSurveyParameters();
        }
        private void menuPan_Click(object sender, EventArgs e)
        {
            PanResultChart();
        }
        private void menuZoomAll_Click(object sender, EventArgs e)
        {
            ZoomAllResultChart();
        }
        private void menuZoomIn_Click(object sender, EventArgs e)
        {
            ZoomInResultChart();
        }
        private void cbDesc_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbWell_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbRun_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbSvyInput1_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbSvyInput2_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbSvyToolface_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void cbSvyDeflec_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void tbSvyToolfaceRec_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void tbSvyDeflecRec_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void comboBoxHoleSize_MouseWheel(object sender, MouseEventArgs e)
        {
            ((HandledMouseEventArgs)e).Handled = true;
        }
        private void SagCorrection_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (skipClosingPrompt == false && MessageBox.Show("Are you sure you wish to stop Sag Correction(MaxBHA) ?", "Sag Correction(MaxBHA)", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
        private void panelLeftTop_Resize(object sender, System.EventArgs e)
        {
            int colcnt = 0;
            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey1.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) colcnt++;
            }
            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey1.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) col.Width = (fgSurvey1.Width - 20) / colcnt;
            }

            foreach (C1.Win.C1FlexGrid.Column col in fgSurvey2.Cols)
            {
                if (col.DataIndex >= 0 && col.Visible) col.Width = (fgSurvey2.Width - 20) / colcnt;
            }
        }
        private void ckTimeLimit_CheckedChanged(object sender, EventArgs e)
        {
            tbTimeLimit.Enabled = ckTimeLimit.Checked;
        }
        private void fgHole_AfterDeleteRow(object sender, RowColEventArgs e)
        {
            fgHole.Rows.Count = 8;

            fgHole[1, 1] = 0;

            UpdateHoleInformation(ref bm);
        }
        private void fgHole_AfterEdit(object sender, RowColEventArgs e)
        {
            fgHole[1, 1] = 0;

            UpdateHoleInformation(ref bm);
            UpdateSchematic();
        }
        private void fgHole_BeforeEdit(object sender, RowColEventArgs e)
        {
            if (e.Row == 1 && e.Col == 1)
                e.Cancel = true;
        }
        #endregion

        #region Print & Report

        public int printCase = 5;
        public bool profileFlag = true;
        public bool deflectionFlag = true;
        public bool slopeFlag = true;
        public bool bendingFlag = true;
        public bool shearFlag = true;
        public bool stressFlag = true;          //add by xiaobin, 05/31/2009

        public string comment = "";

        double[] EQrates = new double[3];

        private string GetIDASPath(string sValue)
        {
            string str = "";
            Microsoft.Win32.RegistryKey regKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("Software\\IDAS");
            if (sValue == null || sValue == "")
                sValue = "IDASPATH";

            if (regKey != null)
            {
                object obj = regKey.GetValue(sValue);
                if (obj != null && obj is string)
                    str = obj as String;
            }

            return str;
        }

        private Bitmap GetSchematicsBitMapHorizontalPlain()
        {
            Bitmap returnImage = new Bitmap(114, 744);
            for (int i = 2; i < 112; i++)
                for (int j = 2; j < 742; j++)
                    returnImage.SetPixel(i, j, Color.Ivory);

            Graphics g = Graphics.FromImage(returnImage);
            Rectangle rect = new Rectangle(2, 2, 110, 740);
            double xmax = bm.WellboreTangentDistance * m_utDepth;
            FlexGraphControl.SchematicControl schem = new FlexGraphControl.SchematicControl();
            //bm.RestoreBHAConfig();
            //UpdateSchematic(ref schem);
            schem.DrawBHAImagePlain(ref g, rect, xmax);
            int h = rect.Height;
            rect.Height = rect.Width;
            rect.Width = h;
            returnImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
            return returnImage;
        }

        private Bitmap GetSchematicsBitMapHorizontal()
        {
            Bitmap returnImage = new Bitmap(224, 744);
            for (int i = 2; i < 222; i++)
                for (int j = 2; j < 742; j++)
                    returnImage.SetPixel(i, j, Color.Ivory);

            Graphics g = Graphics.FromImage(returnImage);
            Rectangle rect = new Rectangle(2, 2, 220, 740);
            bhaConfig.ShowBHAColor = true;
            bhaConfig.DrawBHAImage(ref g, rect, true);
            int h = rect.Height;
            rect.Height = rect.Width;
            rect.Width = h;
            returnImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
            //returnImage.Save(@"c:\horizontalschematic.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
            return returnImage;
        }

        private Bitmap GetSchematicsBitMap()
        {
            Bitmap returnImage = new Bitmap(224, 754);
            for (int i = 2; i < 222; i++)
                for (int j = 2; j < 752; j++)
                    returnImage.SetPixel(i, j, Color.Ivory);

            Graphics g = Graphics.FromImage(returnImage);
            Rectangle rect = new Rectangle(2, 2, 220, 750);
            bhaConfig.ShowBHAColor = true;
            bhaConfig.DrawBHAImage(ref g, rect);
            //returnImage.Save(@"c:\schematic.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
            return returnImage;
        }

        private Bitmap GetPlotBitMap(string str)
        {
            ////this.tabResultChart.SelectedTab.Text = str;
            //UpdateChartResult(fgResultChartMemo, str);
            //Bitmap returnImage = new Bitmap(1110, 218);  //1480 278  740, 139
            ////for (int i = 2; i < 1478; i++)
            ////    for (int j = 2; j < 276; j++)
            ////        returnImage.SetPixel(i, j, Color.Ivory);

            //Graphics g = Graphics.FromImage(returnImage);
            //Rectangle rect = new Rectangle(3, 3, 1104, 212);  //1472, 270  736, 135
            //g.DrawImage(fgResultChartMemo.offScreenBmp, rect);
            //g.DrawRectangle(new Pen(new SolidBrush(Color.Black), 1), rect);
            //returnImage.Save(@"c:\" + str + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);


            //this.tabResultChart.SelectedTab.Text = str;
            UpdateChartResult(fgResultChartMemo, str);
            Bitmap returnImage = new Bitmap(1110, 218);  //1480 278  740, 139
            //for (int i = 2; i < 1478; i++)
            //    for (int j = 2; j < 276; j++)
            //        returnImage.SetPixel(i, j, Color.Ivory);

            Graphics g = Graphics.FromImage(returnImage);
            Rectangle rect = new Rectangle(3, 3, 1104, 212);  //1472, 270  736, 135
            fgResultChartMemo.DrawFlexGraph(ref returnImage, ref g, rect);
            g.DrawImage(fgResultChartMemo.offScreenBmp, rect);
            g.DrawRectangle(new Pen(new SolidBrush(Color.Black), 1), rect);
            //returnImage.Save(@"c:\" + str + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

            return returnImage;
        }

        private void drawCommentOrDiscussion(string strCommOrDis, ref int position, ref Graphics g)
        {
            int counter = 0;
            int index = 0;
            int lineStart = 0;
            int lineLength = 90;
            int currentLineLength = 0;
            string firstLine = null;
            string[] eachString = strCommOrDis.Split('\n');

            position += 30;
            Font font = new Font("Arial", 12, FontStyle.Regular);
            SolidBrush br = new SolidBrush(Color.Black);
            StringFormat sfR = new StringFormat(StringFormatFlags.MeasureTrailingSpaces);

            for (int i = 0; i < eachString.Length; i++)
            {
                if (eachString[i].Length != 0)
                {
                    lineLength = 90;
                    lineStart = 0;
                    if (eachString[i].Length < lineLength)
                    {
                        firstLine = eachString[i].Substring(index, eachString[i].Length);
                        g.DrawString(firstLine, font, br, 60F, position, sfR);

                        position += 20;
                    }
                    else
                    {
                        for (counter = 0; counter < eachString[i].Length; counter++)
                        {

                            if (eachString[i][counter] == ' ' && counter != eachString[i].Length - 1)
                            {
                                if (counter <= lineLength)
                                    index = counter;
                                else
                                {
                                    if (lineStart == 0)
                                        currentLineLength = index - lineStart;
                                    else
                                        currentLineLength = index - lineStart + 1;
                                    counter = index;
                                    firstLine = eachString[i].Substring(lineStart, currentLineLength);
                                    g.DrawString(firstLine, font, br, 60F, position, sfR);
                                    position += 20;
                                    lineStart = index + 1;
                                    lineLength += 90;
                                    if (lineLength >= eachString[i].Length - 1)
                                        lineLength = eachString[i].Length - 1;
                                }
                            }
                            if (counter == eachString[i].Length - 1)
                            {
                                currentLineLength = eachString[i].Length - lineStart;
                                firstLine = eachString[i].Substring(lineStart, currentLineLength);
                                g.DrawString(firstLine, font, br, 60F, position, sfR);
                                position += 20;
                            }
                        }
                    }
                }
                else
                    position += 20;
            }
        }

        private int getNextLineStart(ref string lineString, int lineIndex)
        {
            for (int i = lineString.Length - 1; i >= 0; i--)
            {
                if (lineString[i] == ' ')
                {
                    lineString = lineString.Substring(0, 0 + i);
                    lineIndex += i + 1;
                    break;
                }
            }
            return lineIndex;
        }



        #endregion

        #region Connect
        private bool Connect(string Machine)
        {
            //bool Retry = false;

            if (m_adiDB == null)
                m_adiDB = new AdiDB();

            if (m_adiDB.IsConnected())
                m_adiDB.Disconnect();

            if (!m_adiDB.IsConnected() /*&& Retry*/)
            {
                try
                {
                    m_adiDB.Initialize(Machine, true);
                    if (m_adiDB.IsConnected())
                    {
                        //Retry = false;

                        //TODO xiaobin need to test
                        //if (m_uts == null) m_uts = new UnitTypesClass();
                        LoadUnitTypes();
                    }
                    Thread.Sleep(500);
                }
                catch (Exception e)
                {
                    DialogResult dr = MessageBox.Show(this, "The following connection error occurred:\n" + e.Message,
                        "Connection Error", MessageBoxButtons.RetryCancel);
                    //if (dr == DialogResult.Retry)
                    //    Retry = true;
                    //else
                    //    Retry = false;
                }
            }
            return m_adiDB.IsConnected();
        }

        private void AddUnits(string UnitTypeName)
        {
            m_units.Add(UnitTypeName, Constants.GetUnitInfo(UnitTypeName, m_adiDB));
        }

        private void LoadUnitTypes()
        {
            m_units.Clear();
            AddUnits(Constants.Units.HoleAngle);
            AddUnits(Constants.Units.Depth);
            AddUnits(Constants.Units.Length);
            AddUnits(Constants.Units.PipeDiameter);
            AddUnits(Constants.Units.DoglegSeverity);
            AddUnits(Constants.Units.Force);
            AddUnits(Constants.Units.BitDiameter);
            AddUnits(Constants.Units.MudDensity);
            AddUnits(Constants.Units.RotarySpeed);
            AddUnits(Constants.Units.HookWeights);
            AddUnits(Constants.Units.BendMoment);
            AddUnits(Constants.Units.Density);
            AddUnits(Constants.Units.NomPipeWeight);
            AddUnits(Constants.Units.Percent);
            AddUnits(Constants.Units.Pressure);

            m_utAngle = m_units[Constants.Units.HoleAngle].FromBase(1.0);
            m_utDepth = m_units[Constants.Units.Depth].FromBase(1.0);
            m_utDiameter = m_units[Constants.Units.PipeDiameter].FromBase(1.0);
            m_utDogleg = m_units[Constants.Units.DoglegSeverity].FromBase(1.0) / 100.0;
            m_utForce = m_units[Constants.Units.Force].FromBase(1.0);
            m_utHoleSize = m_units[Constants.Units.BitDiameter].FromBase(1.0);
            m_utMudDensity = m_units[Constants.Units.MudDensity].FromBase(1.0);
            m_utRotarySpeed = m_units[Constants.Units.RotarySpeed].FromBase(1.0);
            m_utWeight = m_units[Constants.Units.HookWeights].FromBase(1.0);
            m_utBendMmt = m_units[Constants.Units.BendMoment].FromBase(1.0);
            m_utPercent = m_units[Constants.Units.Percent].FromBase(1.0);
        }
        #endregion

        #region Component Interpret
        private List<BaseComp> comps = new List<BaseComp>();

        bool _containsBit = false;
        bool _containsMotor = false;
        bool _isTurbine = false;
        bool _containsEZPilot = false;
        //bool _containsVPilot = false;
        string _vPilotGUID = string.Empty;
        int _holeNumber = 0;
        private IDrillString _drillstring;
        private IBorehole _borehole;

        private bool ComponentToBase()
        {
            string drillstringType = "";
            ShowDrillstringType("");
            try
            {
                string compName = "";
                double prevPos = 0, pos = 0;

                try
                {
                    _containsBit = false;
                    _containsMotor = false;
                    _isTurbine = false;
                    _containsEZPilot = false;
                    _vPilotGUID = string.Empty;
                    _holeNumber = 0;

                    comps.Clear();
                    fgHole.Clear(ClearFlags.Content, 1, 1, fgHole.Rows.Count - 1, fgHole.Cols.Count - 1);
                    holeLoading = true;
                    dataIncorrectError = "";
                    dataIncorrectWarning = "";

                    totalBhaLength = double.MaxValue;

                    bool foundEdlOrHybrid = false;

                    var reader = new InsiteDrillStringReader(true) { DB = m_adiDB };
                    _drillstring = reader.GetDrillStrings(m_sWell, m_Run, m_sDescription);
                    
                    var boreholereader = new InsiteBoreholeReader() { DB = m_adiDB };
                    _borehole = boreholereader.GetBoreHole(m_sWell, m_Run, m_sBoreHoleDescription);

                    if (_drillstring != null)
                    {
                        dataIncorrectError = _drillstring.StringData.DataIncorrectError;
                        dataIncorrectWarning = _drillstring.StringData.DataIncorrectWarning;
                    }

                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n\n Target site: " + ex.TargetSite + "\n\n Source : " + ex.Source + "\n\n Inner Ex: " + ex.InnerException + "\n\nComponent: " + compName, "Model Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                finally
                {
                    if (_drillstring != null && _drillstring.StringData != null)
                    {
                        _containsBit = _drillstring.StringData.ContainsBit;
                    }
                    if (totalBhaLength == double.MaxValue)
                    {
                        totalBhaLength = pos;
                    }
                }
            }
            finally
            {
                if (drillstringType == "")
                {
                    ShowDrillstringType("Rotary");
                }
            }


            if (_drillstring is MotorString)
            {
                _containsMotor = true;
                var ms = _drillstring as MotorString;
                _isTurbine = ms.IsTurbine;

                ShowDrillstringType("Motor");
                //tbStatorLobes.Text = ms.MotorLobe;
                //tbMaxFlow.Text = Convert.ToString(ms.MotorMaxFlow);
                //_motorRev = ms.MotorRev;

            }
            else if (_drillstring is VPilotString)
            {
                var vs = _drillstring as VPilotString;
                _vPilotGUID = vs.VPilotGUID;

                ShowDrillstringType("V-Pilot");
            }
            else if (_drillstring is GeoPilotString)
            {
                var gs = _drillstring as GeoPilotString;
                ckEDL.Checked = gs.IsEDLOrHybrid;
                bm.GeoPilot.GeoPilotPosition = gs.GeoPilotPosition;

                ShowDrillstringType("Geo-Pilot");
            }
            else if (_drillstring is RegulusString)
            {
                var gs = _drillstring as RegulusString;
                //bm.Regulus.RegulusPosition = gs.RegulusPosition;

                var force = iCruiseUtility.GetiCruisePadForce(gs.RegulusGUID);
                _tbRssForce.Text = force.ToString();
                _tbPadPos.Text = gs.GetRegulusPadIndex().ToString();

                ShowDrillstringType("Regulus");
            }
            else if (_drillstring is EZPilotString)
            {
                _containsEZPilot = true;
                ShowDrillstringType("EZ-Pilot");
            }

            //UpdateBoreHole(_drillstring.StringData.BoreHoleList);
            //holeLoading = false;
            if (_drillstring == null)
            {
                holeLoading = false;
                return false;
            }

            if (rbtnStandard.Checked)
            {
                if (_drillstring.ToolStringType == BHAToolType.Regulus) //Modify Regulus to Standard avoid DDE call
                {
                    var data = _drillstring.StringData;
                    _drillstring = new OtherString() { StringData = data };
                }
                SimplifyModel();
            }
            UpdateConfigFromDrillString();
            if (chkUseDDE.Checked & _borehole!=null && _borehole.HoleData!=null)
            {
                UpdateBoreHole(_borehole.HoleData);
            }
            else
            {
                UpdateBoreHole(_drillstring.StringData.BoreHoleList);// redo so cut to wellbore size is updated for holesection length
            }
            holeLoading = false;
            UpdateFirstStabilizerWithBit(bm, _drillstring);
            //InsiteDrillStringReader.UpdateModelFromDrillString(bm, _drillstring);
            UpdateRegulusOption();
            UpdateTopComponent();
            UpdateSchematic();
            UpdateModelString();

            //double gaugeOption = gaugeBit * m_utDiameter;
            //tbSingleHz.Text = gaugeOption.ToString("F3");
            UpdateHoleInformation(ref bm);


            return true;
        }
        private void UpdateFirstStabilizerWithBit(ComplexModel complex, IDrillString drillString)
        {
            var bhaComps = UpdateFirstStabilizerWithBit(complex.BHAComponents, drillString);
            if (bhaComps != null)
            {
                complex.BHAComponents = bhaComps;
                complex.SaveBHAConfig();
            }
        }

        private List<BaseItem> UpdateFirstStabilizerWithBit(List<BaseItem> BHAComponents, IDrillString drillString)
        {
            if (BHAComponents != null)
            {
                var newItems = new List<BaseItem>();
                int i = BHAComponents.FindIndex(bi => bi.GetType() == typeof(Stabilizer));
                if (i >= 0 && Equals(BHAComponents[i].bitDistance, 0.0, 0.0001))
                {
                    var dup = ((Stabilizer)BHAComponents[i]).Duplicate() as Stabilizer;
                    dup.gauge = drillString.StringData.BitSize;
                    dup.numBlade = drillString.StringData.BitBladeCount;
                    for (int j = 0; j < BHAComponents.Count; j++)
                    {
                        var du = BHAComponents[j].Duplicate();
                        if (du.GetType() == typeof(DrillCollar))
                        {
                            if (((DrillCollar)du).E_B_Stress <= 0.00001)
                            {
                                ((DrillCollar)du).E_B_Stress = ((DrillCollar)du).material == "Steel" ? 5760037 : 4320028;
                            }
                        }
                        newItems.Add(j == i ? dup : du);
                    }
                    return newItems;
                }
            }
            return null;
        }

        private bool Equals(double d1, double d2, double dp)
        {
            return Math.Abs(d1 - d2) <= Math.Abs(dp);
        }

        private BaseComp BHABaseComponentToBaseComp(BHABaseComponent bbc, bool useForceType, BhaComponentBaseType forceType)
        {
            var bc = new BaseComp();
            bc.nonMag = bbc.NonMagnetic;

            System.Diagnostics.Debug.WriteLine(bbc.Name, bbc.ComponentClass.ToString());

            bc.ComponentName = IsBHABaseComponentComplex(bbc) ? "Complex" : "";
            bc.pad = bbc.Pad;
            bc.param1 = bbc.ComponentType == BhaComponentBaseType.Collar ? bbc.Param0 : bbc.Param0;
            bc.param2 = bbc.ComponentType == BhaComponentBaseType.Collar ? bbc.ID : bbc.Blade;
            bc.param3 = bbc.Density;
            bc.type = TransLateType(useForceType ? forceType : bbc.ComponentType);
            bc.position = bbc.Position;
            return bc;
        }
        private bool IsBHABaseComponentComplex(BHABaseComponent bbc)
        {
            if (bbc.IsComplex)
            {
                return true;
            }
            else
            {
                return bbc.Name != null &&
                    (bbc.Name.Contains("Mud Motor")
                    || bbc.Name.Contains("SperryDrill Lobe")
                    );
            }
        }

        private BHAItemType TransLateType(BhaComponentBaseType bbt)
        {
            switch (bbt)
            {
                case BhaComponentBaseType.Bend:
                    return BHAItemType.TYPE_Bend;
                case BhaComponentBaseType.Stabilizer:
                    return BHAItemType.TYPE_Stabilizer;
                case BhaComponentBaseType.StabilizeCollar:
                //return BHAItemType.TYPE_DrillCollar;
                case BhaComponentBaseType.Collar:
                //return BHAItemType.TYPE_DrillCollar;
                default:
                    return BHAItemType.TYPE_DrillCollar;
            }
        }

        void UpdateBoreHole(List<HoleConfigData> holes)
        {
            //fgHole.Clear(ClearFlags.UserData);
            fgHole.Clear(ClearFlags.Content, 1, 1, fgHole.Rows.Count - 1, fgHole.Cols.Count - 1);

            for (int i = 0; i < holes.Count; i++)
            {
                if(fgHole.Rows.Count<=i+1)
                    fgHole.Rows.Add();
                fgHole[i + 1, 1] = holes[i].distance * m_utDepth;
                fgHole[i + 1, 2] = holes[i].gauge * m_utDiameter;
                fgHole[i + 1, 3] = holes[i].Length * m_utDepth;
                fgHole[i + 1, 4] = holes[i].overgauge * m_utDiameter;
            }

            _holeNumber = holes.Count;
            if (chkUseDDE.Checked && rbtnAdvance.Checked) 
            {
                this.rbMultiHole.Checked = true;
            } else
            {
                this.rbSingleHole.Checked = true;
            }
                

            double gaugeOption = holes!=null& holes.Count>0? holes[0].gauge * m_utDiameter:0;
            tbSingleHz.Text = gaugeOption.ToString("F3");

        }

        void UpdateRegulusOption()
        {
            _tbPadPos.Text = bm.Regulus.ModelConfig.ActuatorPos.ToString();
        }
        private bool ComponentToBase_OLD()
        {
            string drillstringType = "";
            ShowDrillstringType("");
            try
            {
                string compName = "";
                double prevPos = 0, pos = 0;

                try
                {
                    _containsBit = false;
                    _containsMotor = false;
                    _isTurbine = false;
                    _containsEZPilot = false;
                    _vPilotGUID = string.Empty;
                    _holeNumber = 0;

                    comps.Clear();
                    fgHole.Clear(ClearFlags.Content, 1, 1, fgHole.Rows.Count - 1, fgHole.Cols.Count - 1);
                    holeLoading = true;
                    dataIncorrectError = "";
                    dataIncorrectWarning = "";

                    totalBhaLength = double.MaxValue;

                    bool foundEdlOrHybrid = false;

                    foreach (GeometryControl.Component comp in geoControl)
                    {
                        compName = comp.Name;
                        double length = 0.0, OD = 0.0, ID = 0.0, weight = 0.0;
                        double enduranceBendingStress = 0;  // add by xiaobin song, 05/31/2009
                        bool nonMagnetic = comp.NonMagnetic;
                        //  Console.WriteLine("Comp " + comp.Name);
                        Object obj = comp.Parameters["Length"].Base;
                        if (obj != null) length = (double)obj;

                        // depth cut off used for determining where last bha component is
                        if (comp.CompID == geoControl.EndingComponentID)
                        {
                            totalBhaLength = pos + length;
                        }

                        double distfrmbtm = 0;
                        obj = comp.Parameters["Dist From Btm"].Base;
                        if (obj != null) distfrmbtm = (double)obj;

                        if (distfrmbtm > length)
                        {
                            dataIncorrectError += comp.Name + " has incorrect data of distance from bottom.\n";
                        }

                        if (distfrmbtm <= 0.0)
                            distfrmbtm = length / 2;

                        obj = comp.Parameters["OD"].Base;
                        if (obj != null) OD = Convert.ToDouble(obj);

                        obj = comp.Parameters["ID"].Base;
                        if (obj != null) ID = Convert.ToDouble(obj);

                        if (comp.Class == "MWD" || comp.Class == "LWD")
                        {
                            double stiffOD = 0.0;
                            obj = comp.Parameters["Stiffness OD"].Base;
                            if (obj != null) stiffOD = Convert.ToDouble(obj);

                            if (stiffOD > 0.0)
                                OD = stiffOD;
                            else
                            {
                                dataIncorrectWarning += comp.Name + " does not have a Stiffness OD entered.  The nominal OD of " + OD * m_utDiameter + " " + m_units["Pipe diameter"].LongName + " will be used instead.\n";
                            }

                            double stiffID = 0.0;
                            obj = comp.Parameters["Stiffness ID"].Base;
                            if (obj != null) stiffID = Convert.ToDouble(obj);

                            if (stiffID > 0.0)
                                ID = stiffID;
                            else
                            {
                                dataIncorrectWarning += comp.Name + " does not have a Stiffness ID entered.  The nominal ID of " + ID * m_utDiameter + " " + m_units["Pipe diameter"].LongName + " will be used instead.\n";
                            }
                        }

                        obj = comp.Parameters["Weight"].Base;
                        if (obj != null) weight = Convert.ToDouble(obj);
                        // add endurance bending stress -- add by xiaobin song, 05/31/2009
                        obj = comp.Parameters["E_B_Stress"].Base;
                        if (obj != null)
                        {
                            if (Convert.ToDouble(obj) != 0)
                            {
                                enduranceBendingStress = Convert.ToDouble(obj);
                            }
                            else
                            {
                                if (nonMagnetic)
                                    enduranceBendingStress = 4320028;
                                else
                                    enduranceBendingStress = 5760037;
                            }
                        }
                        else
                        {
                            if (nonMagnetic)
                                enduranceBendingStress = 4320028;
                            else
                                enduranceBendingStress = 5760037;
                        }

                        CheckForBends(comp, pos);
                        CheckForStabilizers(comp, pos);

                        if (comp.Class == "Motor" || comp.Class == "Turbine")
                        {
                            //Count motor collar first

                            _containsMotor = true;

                            if (comp.Class == "Turbine")
                                _isTurbine = true;

                            if (MaxBHAToolType != ToolType.GEOPILOT)
                            {
                                ShowDrillstringType("Motor");
                                drillstringType = "Motor";
                            }

                            if (CheckForToolSections(comp, pos, length, enduranceBendingStress) == false)
                            {
                                BaseComp bhacomp = new BaseComp();
                                bhacomp.ComponentName = "Complex";
                                bhacomp.type = BHAItemType.TYPE_DrillCollar;
                                bhacomp.position = pos;

                                bhacomp.param1 = OD;	//OD
                                bhacomp.param2 = ID;	//ID
                                //bhacomp.param3 = 0.284;
                                bhacomp.param3 = weight / (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));

                                if (bhacomp.param3 < LOW_DENSITY || bhacomp.param3 > HIGH_DENSITY)
                                {
                                    bhacomp.param3 = 0.284;
                                    comp.Parameters["Weight"].Base = 0.284 * (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                }
                                bhacomp.nonMag = nonMagnetic;      //add magnetic material type
                                bhacomp.EnduranceBendingStress = enduranceBendingStress;  //add by xiaobin song, 05/26/2009
                                comps.Add(bhacomp);
                            }
                        }
                        else if (comp.Class == "Rotary Steerable")
                        {
                            //string compName = comp.Name;
                            double gauge = 8.5;
                            obj = comp.Parameters["Gauge"].Base;
                            if (obj != null) gauge = Convert.ToDouble(obj) * m_ftToInch;
                            rstToolParam.gauge = gauge;

                            double dcLow = 0, dcUp = 0;
                            if (comp.Category == "EZ-Pilot")		//RST
                            {
                                _containsEZPilot = true;

                                obj = comp.Parameters["RSTCollar Low"].Base;
                                if (obj != null) dcLow = Convert.ToDouble(obj);	//OD

                                obj = comp.Parameters["RSTCollar Up"].Base;
                                if (obj != null) dcUp = Convert.ToDouble(obj);	//OD

                                if (CheckForToolSections(comp, pos, length, enduranceBendingStress))
                                {
                                    int numOfPads = 0;
                                    foreach (GeometryControl.Component subcomp in comp.SubComponents)
                                        if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                                            numOfPads++;

                                    if (numOfPads < 2)
                                        HardcodeRSTPads(comp.CompGUID, pos, comps);
                                }
                                else
                                {
                                    length = HardcodeRSTConfig(comp.Name, comp.CompGUID, pos, gauge, dcLow, dcUp, enduranceBendingStress, comps);
                                    if (length == 0)
                                    {
                                        BaseComp bhacomp = new BaseComp();
                                        bhacomp.ComponentName = "Complex";
                                        bhacomp.type = BHAItemType.TYPE_DrillCollar;
                                        bhacomp.position = pos;

                                        bhacomp.param1 = OD;	//OD
                                        bhacomp.param2 = ID;	//ID
                                        //bhacomp.param3 = 0.284;
                                        bhacomp.param3 = weight / (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                        if (bhacomp.param3 < LOW_DENSITY || bhacomp.param3 > HIGH_DENSITY)
                                        {
                                            bhacomp.param3 = 0.284;
                                            comp.Parameters["Weight"].Base = 0.284 * (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                        }

                                        bhacomp.nonMag = nonMagnetic;      //add magnetic material type
                                        bhacomp.EnduranceBendingStress = enduranceBendingStress; //add by xiaobin, 05/31/2009
                                        comps.Add(bhacomp);
                                    }
                                }

                                obj = comp.Parameters["CAM Offset Up"].Option;
                                string strCamUp = null;
                                if (obj != null)
                                {
                                    strCamUp = obj.ToString();
                                    strCamUp = strCamUp.Substring(0, strCamUp.IndexOf(" mm"));
                                    double cam = double.Parse(strCamUp);	//CAM
                                    rstToolParam.camSize = cam;
                                }

                                obj = comp.Parameters["CAM Offset Low"].Option;
                                string strCamLow = null;
                                if (obj != null)
                                {
                                    strCamLow = obj.ToString();
                                    strCamLow = strCamLow.Substring(0, strCamLow.IndexOf(" mm"));
                                    double cam = double.Parse(strCamLow);	//CAM
                                    rstToolParam.optCam = cam;
                                }

                                obj = comp.Parameters["Dist From Btm"].Base;
                                if (obj != null) rstToolParam.HPadDisToBtm = Convert.ToDouble(obj) * m_ftToInch;

                                obj = comp.Parameters["LwallToBtm"].Base;
                                if (obj != null) rstToolParam.LwallToBtm = Convert.ToDouble(obj) * m_ftToInch;

                                obj = comp.Parameters["Conv_Limit"].Base;
                                if (obj != null) rstToolParam.CONV_LIMIT = Convert.ToDouble(obj);

                                obj = comp.Parameters["LengthChange"].Base;
                                if (obj != null) rstToolParam.LengthChange = Convert.ToDouble(obj) * m_ftToInch;

                                obj = comp.Parameters["Rhous_Maj"].Base;
                                if (obj != null) rstToolParam.Rhous_Maj = Convert.ToDouble(obj) * m_ftToInch;

                                if (comp.CompGUID == EZPilotGUID.EZ850MK3)
                                    bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP850Mk3;
                                else if (comp.CompGUID == EZPilotGUID.EZ850MK4)
                                    bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP850Mk3LE;
                                else if (comp.CompGUID == EZPilotGUID.EZ1225MK3)
                                    bm.EZPilot.EZPilotType = EZPilotModel.Type.EZP1225Mk3;

                                /////////////////////////////////////////////////////////////////////////////
                                ShowDrillstringType("EZ-Pilot");//tabMode.TabPages.Add(tpEZ);
                                drillstringType = "EZ-Pilot";
                            }
                            else if (comp.Category == "Geo-Pilot")		//Geo-Pilot
                            {
                                ShowDrillstringType("Geo-Pilot");//tabMode.TabPages.Add(tpGeo);
                                drillstringType = "Geo-Pilot";

                                if (!comp.Name.Contains("Flex Collar"))
                                    bm.GeoPilot.GeoPilotPosition = pos;

                                if (CheckForToolSections(comp, pos, length, enduranceBendingStress))
                                {
                                    bool foundBend = false;
                                    foreach (GeometryControl.Component subcomp in comp.SubComponents)
                                        if (subcomp.Class == "Bend" && subcomp.Category == "Bend")
                                            foundBend = true;

                                    if (foundBend == false)
                                        HardcodeGeoPilotBend(comp.CompGUID, pos, comps);
                                }

                                if (!foundEdlOrHybrid) foundEdlOrHybrid = GeoPilotGUID.IsEDL(comp.CompGUID);
                            }
                            else if (comp.Category == "GXT Motors")
                            {
                                if (CheckForToolSections(comp, pos, length, enduranceBendingStress))
                                {

                                }
                                else
                                {
                                    BaseComp bhacomp = new BaseComp();
                                    bhacomp.ComponentName = "Complex";
                                    bhacomp.type = BHAItemType.TYPE_DrillCollar;
                                    bhacomp.position = pos;

                                    bhacomp.param1 = OD;	//OD
                                    bhacomp.param2 = ID;	//ID
                                    //bhacomp.param3 = 0.284;
                                    bhacomp.param3 = weight / (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                    if (bhacomp.param3 < LOW_DENSITY || bhacomp.param3 > HIGH_DENSITY)
                                    {
                                        bhacomp.param3 = 0.284;
                                        comp.Parameters["Weight"].Base = 0.284 * (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                    }

                                    bhacomp.nonMag = nonMagnetic;      //add magnetic material type
                                    bhacomp.EnduranceBendingStress = enduranceBendingStress; //add by xiaobin, 05/31/2009
                                    comps.Add(bhacomp);
                                }
                            }
                        }
                        else if (comp.Class == "Vertical Drilling")
                        {
                            if (comp.Category == "V-Pilot" || comp.Category == "VertiSteer")
                            {
                                _vPilotGUID = comp.CompGUID;

                                //if (comp.Name == "9600 V-Pilot")
                                //{
                                //    _containsVPilot = true;
                                //}

                                ShowDrillstringType("V-Pilot"); //tabMode.TabPages.Add(tpV);
                                drillstringType = "V-Pilot";

                                if (CheckForToolSections(comp, pos, length, enduranceBendingStress))
                                {
                                    int numOfPads = 0;
                                    foreach (GeometryControl.Component subcomp in comp.SubComponents)
                                        if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                                            numOfPads++;

                                    if (numOfPads < 2)
                                        HardcodeVPilotPads(comp.CompGUID, pos, comps);
                                }
                                else
                                {
                                    length = HardcodeVPilotConfig(comp.Name, comp.CompGUID, pos, enduranceBendingStress, comps);
                                    if (length == 0)
                                    {
                                        BaseComp bhacomp = new BaseComp();
                                        bhacomp.ComponentName = "Complex";
                                        bhacomp.type = BHAItemType.TYPE_DrillCollar;
                                        bhacomp.position = pos;

                                        bhacomp.param1 = OD;	//OD
                                        bhacomp.param2 = ID;	//ID
                                        //bhacomp.param3 = 0.284;
                                        bhacomp.param3 = weight / (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                        if (bhacomp.param3 < LOW_DENSITY || bhacomp.param3 > HIGH_DENSITY)
                                        {
                                            bhacomp.param3 = 0.284;
                                            comp.Parameters["Weight"].Base = 0.284 * (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                                        }

                                        bhacomp.nonMag = nonMagnetic;      //add magnetic material type
                                        bhacomp.EnduranceBendingStress = enduranceBendingStress; //add by xiaobin, 05/31/2009
                                        comps.Add(bhacomp);
                                    }
                                }
                            }
                            Console.WriteLine("Vertical Drilling");
                        }
                        else if (comp.Class != "Bore Hole" &&
                            //comp.Class != "Drill Pipe" &&
                            comp.Class != "Coil Tubing")		//All Drill Collar
                        {
                            BaseComp bhacomp = new BaseComp();
                            bhacomp.type = BHAItemType.TYPE_DrillCollar;
                            bhacomp.position = pos;

                            bhacomp.param1 = OD;	//OD
                            bhacomp.param2 = ID;	//ID
                            //bhacomp.param3 = 0.284;
                            bhacomp.param3 = weight / (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                            if (bhacomp.param3 < 0.03 || bhacomp.param3 > 3)
                            {
                                bhacomp.param3 = 0.284;
                                comp.Parameters["Weight"].Base = 0.284 * (12 * 12 * 3 * Math.PI * (OD * OD - ID * ID));
                            }

                            bhacomp.nonMag = nonMagnetic;      //add magnetic material type
                            bhacomp.EnduranceBendingStress = enduranceBendingStress; //add by xiaobin, 05/31/2009

                            if (comp.Class == "Drill Pipe")
                            {
                                bhacomp.ComponentName = "Drill Pipe";
                            }

                            comps.Add(bhacomp);

                            if (comp.Class == "Bit" && comp.Category != "Hole Opener")						//Add Bit Blade
                            {
                                obj = comp.Parameters["Num of Blades"].Base;
                                int bitBlade = 0;
                                if (obj != null) bitBlade = Convert.ToInt32(obj);	//Blade

                                obj = comp.Parameters["Gauge"].Base;
                                double gaugeBit = 0;
                                if (obj != null) gaugeBit = Convert.ToDouble(obj);	//Gauge

                                double gaugeOption = gaugeBit * m_utDiameter;
                                tbSingleHz.Text = gaugeOption.ToString("F3");
                                UpdateHoleInformation(ref bm);
                                if (bm.GetStablizer(0) != null) bm.GetStablizer(0).gauge = gaugeBit;
                                bm.GetStablizer(0).numBlade = bitBlade;
                            }
                        }

                        foreach (GeometryControl.Component subcomp in comp.SubComponents)
                        {
                            if (subcomp.Class == "Stabilizer" && subcomp.Category == "Pad")
                            {
                                CreateStabilizer(subcomp, pos, length, "Pad Thickness", "Dist From Btm", "");
                            }
                            else if (subcomp.Class == "Stabilizer" || subcomp.Class == "Reamer")
                            {
                                CreateStabilizer(subcomp, pos, length, "Gauge", "Dist From Btm", "Num of Blades");
                            }
                            else if (subcomp.Class == "Bend")
                            {
                                CreateBend(subcomp, pos, "Bend Distance", "Bend Angle");
                            }
                        }

                        prevPos = pos;
                        pos += length;
                        _bhaLength = pos;
                    }

                    ckEDL.Checked = foundEdlOrHybrid;
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n\n Target site: " + ex.TargetSite + "\n\n Source : " + ex.Source + "\n\n Inner Ex: " + ex.InnerException + "\n\nComponent: " + compName, "Model Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                finally
                {
                    if (totalBhaLength == double.MaxValue)
                    {
                        totalBhaLength = pos;
                    }
                }
            }
            finally
            {
                if (drillstringType == "")
                {
                    ShowDrillstringType("Rotary");
                }
            }
            holeLoading = false;

            if (rbtnStandard.Checked)
            {
                SimplifyModel();
            }
            UpdateConfigFromDrillString();
            UpdateTopComponent();
            UpdateSchematic();
            UpdateModelString();

            return true;
        }
        private void CheckForBends(GeometryControl.Component comp, double pos)
        {
            if (comp.Class == "Motor" || comp.Class == "Turbine" || comp.Class == "Sub")
            {
                Object obj = comp.Parameters["Bend Distance"].Base;
                if (obj != null)
                {
                    double dfb = Convert.ToDouble(obj);

                    if (dfb > 0)
                    {
                        BaseComp bhacomp = new BaseComp();
                        bhacomp.type = BHAItemType.TYPE_Bend;
                        bhacomp.position = pos + dfb;	//Bend Distance

                        obj = comp.Parameters["Bend Angle"].Base;
                        bhacomp.param1 = 0.0;
                        if (obj != null) bhacomp.param1 = Convert.ToDouble(obj);	//Bend Angle

                        comps.Add(bhacomp);
                    }
                }

                if (comp.Class == "Motor" || comp.Class == "Turbine")
                {
                    obj = comp.Parameters["Bend Distance 2"].Base;
                    if (obj != null)
                    {
                        double dfb = Convert.ToDouble(obj);

                        if (dfb > 0)
                        {
                            BaseComp bhacomp = new BaseComp();
                            bhacomp.type = BHAItemType.TYPE_Bend;
                            bhacomp.position = pos + Convert.ToDouble(obj);	//Bend Distance

                            obj = comp.Parameters["Bend Angle 2"].Base;
                            bhacomp.param1 = 0.0;
                            if (obj != null) bhacomp.param1 = Convert.ToDouble(obj);	//Bend Angle

                            comps.Add(bhacomp);
                        }
                    }
                }
            }


        }
        private void CheckForStabilizers(GeometryControl.Component comp, double pos)
        {
            List<string[]> stabTypes = new List<string[]>();

            if (comp.Class == "Bit")
            {
                stabTypes.Add(new string[3] { "Gauge", "", "Num of Blades" });
                stabTypes.Add(new string[3] { "Gauge Stab", "Dist From Btm", "NumOfBladesStab" });
            }
            else if (comp.Class == "Motor")
            {
                stabTypes.Add(new string[3] { "Pad Thickness", "Dist From Btm", "" });
                stabTypes.Add(new string[3] { "SB - Gauge In", "SB-DistFmMtrBtm", "SB-Blade Count" });
                stabTypes.Add(new string[3] { "ST - Gauge In", "ST-DistFmMtrBtm", "ST-Blade Count" });
            }
            else if (comp.Class == "MWD")
            {
                Object obj = comp.Parameters["Gauge"].Base;
                if (obj != null && Convert.ToDouble(obj) > 0)
                    stabTypes.Add(new string[3] { "Gauge", "Dist From Btm", "Num of Blades" });
                else
                    stabTypes.Add(new string[3] { "SB - Gauge In", "Dist From Btm", "Num of Blades" });
                stabTypes.Add(new string[3] { "ST - Gauge In", "ST-DistFromBtm", "ST-Blade Count" });
                stabTypes.Add(new string[3] { "Wear Band Gauge", "WB-DistFromBtm", "WB-Blade Count" });
            }
            else if (comp.Class == "Reamer")
            {
                stabTypes.Add(new string[3] { "Gauge", "Dist From Btm", "Num of Blades" });
            }
            else if (comp.Class == "Rotary Steerable" && comp.Category == "Geo-Pilot")
            {
                stabTypes.Add(new string[3] { "Gauge", "Dist From Btm", "Num of Blades" });
                stabTypes.Add(new string[3] { "Gauge In 1", "Dist From Btm 1", "Num of Blades 1" });
                stabTypes.Add(new string[3] { "Gauge In 2", "Dist From Btm 2", "Num of Blades 2" });
            }
            else if (comp.Class == "Rotary Steerable" && comp.Category == "EZ-Pilot")
            {
                //stabTypes.Add(new string[3] { "Gauge", "Dist From Btm", "Num of Blades" });
                stabTypes.Add(new string[3] { "Wear Band Gauge", "WB-DistFromBtm", "WB-Blade Count" });
            }
            else if (comp.Class == "Stabilizer")
            {
                stabTypes.Add(new string[3] { "Gauge", "Dist From Btm", "Num of Blades" });
            }
            else if (comp.Class == "Vertical Drilling")
            {
                stabTypes.Add(new string[3] { "SB - Gauge In", "SB-DistFmMtrBtm", "SB-Blade Count" });
                stabTypes.Add(new string[3] { "ST - Gauge In", "ST-DistFmMtrBtm", "ST-Blade Count" });
            }
            else if (comp.Class == "Turbine")
            {
                stabTypes.Add(new string[3] { "SB - Gauge In", "SB-DistFmMtrBtm", "SB-Blade Count" });
                stabTypes.Add(new string[3] { "ST - Gauge In", "ST-DistFmMtrBtm", "ST-Blade Count" });
            }

            double length = 0.0;
            {
                Object obj = comp.Parameters["Length"].Base;
                if (obj != null)
                    length = Convert.ToDouble(obj);
            }

            foreach (string[] parameters in stabTypes)
            {
                CreateStabilizer(comp, pos, length, parameters[0], parameters[1], parameters[2]);
            }
        }
        private bool CheckForToolSections(GeometryControl.Component comp, double pos, double length, double ebstress)
        {
            ArrayList sections = comp.GetToolSections();

            if (sections.Count == 0)
                return false;

            int sectionsAdded = 0;
            double newLength = 0.0;

            foreach (ToolSection ts in sections)
            {
                try
                {
                    double od = 0.0;
                    try { od = double.Parse(ts.Parameters["Stiffness OD"] as string); }
                    catch { }

                    double id = 0.0;
                    try { id = double.Parse(ts.Parameters["Stiffness ID"] as string); }
                    catch { }

                    double l = 0.0;
                    try { l = double.Parse(ts.Parameters["Length"] as string); }
                    catch { }

                    double w = 0.0;
                    try { w = double.Parse(ts.Parameters["Material Weight"] as string); }
                    catch { }

                    string mat = ts.Parameters["Material Properties"] as string;

                    BaseComp c = new BaseComp();
                    c.ComponentName = "Complex";
                    c.type = BHAItemType.TYPE_DrillCollar;
                    c.position = pos;
                    c.param1 = od / 12;
                    c.param2 = id / 12;
                    c.param3 = w / (3 * Math.PI * (od * od - id * id));
                    c.nonMag = mat == "Steel" ? false : true;
                    c.EnduranceBendingStress = ebstress;
                    comps.Add(c);

                    pos += l / 12;
                    newLength += l / 12;

                    sectionsAdded++;
                }
                catch (Exception e)
                {

                }
            }

            // Commented out to match result from previous version
            /* if (length / newLength != 1)
             {
                 double scalingFactor = length / newLength;
                 double initPosition = comps[comps.Count - sectionsAdded].position;
                 for (int i = comps.Count - sectionsAdded; i < comps.Count; i++)
                 {
                     BaseComp c = comps[i];
                     c.position = initPosition + (c.position - initPosition) * scalingFactor;
                     comps[i] = c;
                 }
             }*/

            return true;
        }
        private void CreateBend(GeometryControl.Component comp, double pos, string distVar, string angleVar)
        {
            BaseComp c = new BaseComp();
            c.type = BHAItemType.TYPE_Bend;

            double bendDist = 0.0;
            Object obj = comp.Parameters[distVar].Base;
            if (obj != null) bendDist = Convert.ToDouble(obj);

            if (bendDist > 0.0)
            {
                c.position = pos + bendDist;

                obj = comp.Parameters[angleVar].Base;
                if (obj != null) c.param1 = Convert.ToDouble(obj);

                comps.Add(c);
            }
        }
        private void CreateStabilizer(GeometryControl.Component comp, double pos, double length, string gaugeVar, string distVar, string bladesVar)
        {
            try
            {
                Object obj = comp.Parameters[gaugeVar].Base;
                if (obj != null)
                {
                    double gauge = Convert.ToDouble(obj);

                    if (gauge <= 0) return;

                    BaseComp bhacomp = new BaseComp();
                    bhacomp.type = BHAItemType.TYPE_Stabilizer;
                    bhacomp.pad = gaugeVar == "Pad Thickness";
                    bhacomp.param1 = gauge;
                    bhacomp.position = pos;

                    if (comp.Class == "Bit" && comp.Category != "Hole Opener")
                    {
                        _containsBit = true;

                        bhacomp.position = 0.0;
                        _holeNumber++;
                        fgHole[_holeNumber, 1] = bhacomp.position * m_utDepth;
                        fgHole[_holeNumber, 2] = gauge * m_utDiameter;
                        this.rbSingleHole.Checked = true;
                        return;
                    }

                    double distfrmbtm = 0.0;
                    if (distVar.Length > 0)
                    {
                        obj = comp.Parameters[distVar].Base;
                        if (obj != null) distfrmbtm = Convert.ToDouble(obj);
                    }

                    if (distfrmbtm > 0.0)       // define the location of stabilizer
                        bhacomp.position = pos + distfrmbtm;
                    else if (comp.Class != "Bit")
                    {
                        dataIncorrectWarning += comp.Name + " does not have the \"distance from bottom\" entered and will default to the middle of the component.\n";

                        bhacomp.position = pos + length / 2;
                    }

                    if ((comp.Class == "Reamer" && comp.Category != "String Reamer") ||
                        (comp.Class == "Bit" && comp.Category == "Hole Opener"))
                    {
                        _holeNumber++;
                        if (_holeNumber < fgHole.Rows.Count)
                        {
                            fgHole[_holeNumber, 1] = bhacomp.position * m_utDepth;
                            fgHole[_holeNumber, 2] = bhacomp.param1 * m_utDiameter;
                        }
                        else
                        {
                            MessageBox.Show("Maximum # of hole sections reached.  Remove a reamer to correct this.");
                        }
                        this.rbMultiHole.Checked = true;
                    }

                    if (gaugeVar != "Pad Thickness")
                    {
                        obj = comp.Parameters[bladesVar].Base;
                        if (obj != null)
                            bhacomp.param2 = (double)Convert.ToInt32(obj); //Blade
                    }

                    if (distfrmbtm > length)
                    {
                        dataIncorrectError += comp.Name + " has incorrect data of distance from bottom.\n";
                    }

                    if (bhacomp.position > 0)
                        comps.Add(bhacomp);
                }
            }
            catch (Exception ex)
            {

            }
        }

        double _simplifiedPosition = 0.0;
        double _bhaLength = 0.0;

        /// <summary>
        /// Simplify BHA model of drill string for standard mode
        /// </summary>
        //private void SimplifyModel1(double simplifiedPosition, double lastPosition)
        //{
        //    List<BaseComp> firstSection = new List<BaseComp>();
        //    List<BaseComp> secondSection = new List<BaseComp>();
        //    List<BaseComp> otherSection = new List<BaseComp>();

        //    double equivalentOD = 0;   // Equiv OD
        //    double equivalentID = 0;   // Equiv ID

        //    for (int i = 0; i < comps.Count; i++)
        //    {
        //        BaseComp comp = (BaseComp)comps[i];
        //        if (comp.type == BHAItemType.TYPE_DrillCollar)
        //        {
        //            if (simplifiedPosition == 0 || comp.position < simplifiedPosition)
        //            {
        //                firstSection.Add(comp);
        //            }
        //            else
        //            {
        //                secondSection.Add(comp);
        //            }
        //        }
        //        else
        //        {
        //            otherSection.Add(comp);
        //        }
        //    }

        //    if (firstSection.Count == 0) return;

        //    comps.Clear();



        //    double E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
        //    double sumL = 0;      // sum(Li)
        //    double sumLEI = 0;    // sum(Li/EiIi)
        //    double youngsMod;
        //    double sumWeight = 0;
        //    double density;               //Equiv density

        //    if (secondSection.Count > 0)
        //    {
        //        sumL = secondSection[0].bitDistance;
        //    }
        //    else
        //    {
        //        sumL = lastPosition;
        //    }

        //    for (int i = 0; i < firstSection.Count; i++)
        //    {
        //        DrillCollar dc = firstSection[i];

        //        if (dc.bitDistance == 0) continue; // skip the bit

        //        double length = 0;
        //        // calculate the length of the drill collor 
        //        if (i == firstSection.Count - 1)
        //        {
        //            length = sumL - dc.bitDistance;
        //        }
        //        else
        //        {
        //            length = firstSection[i + 1].bitDistance - dc.bitDistance;
        //        }

        //        youngsMod = MMaterial.E_Steel;
        //        if (dc.material != "Steel")
        //        {
        //            youngsMod = MMaterial.E_NONMAG;
        //        }

        //        sumLEI = sumLEI + length / (youngsMod * Math.PI * (Math.Pow(dc.OD, 4) - Math.Pow(dc.ID, 4)) / 64);
        //        sumWeight = sumWeight + dc.Density * (Math.Pow(dc.OD, 2) - Math.Pow(dc.ID, 2)) * length;

        //        // get the largest OD as Equiv OD
        //        if (equivalentOD < dc.OD)   // get max OD for second section
        //        {
        //            equivalentOD = dc.OD;
        //        }
        //    }
        //    double I = sumL / MMaterial.E_Steel / sumLEI;
        //    equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
        //    // get Density
        //    density = sumWeight / sumL / (Math.Pow(equivalentOD, 2) - Math.Pow(equivalentID, 2));

        //    DrillCollar comp = new DrillCollar();
        //    comp.OD = equivalentOD;
        //    comp.ID = equivalentID;
        //    comp.Density = density;
        //    comp.bitDistance = 0;
        //    comp.material = "Steel";
        //    comp.StiffFactor = 1.0;
        //    //compSimple.ComponentName = "Simplified";
        //    _bhaComponents.Add(comp);


        //    if (secondSection.Count > 0)
        //    {
        //        equivalentOD = 0;   // Equiv OD
        //        equivalentID = 0;   // Equiv ID

        //        E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
        //        sumL = 0;      // sum(Li)
        //        sumLEI = 0;    // sum(Li/EiIi)
        //        youngsMod = 0;
        //        sumWeight = 0;
        //        density = 0;               //Equiv density
        //        double position = 0;

        //        sumL = lastPosition - secondSection[0].bitDistance;

        //        for (int i = 0; i < secondSection.Count; i++)
        //        {
        //            DrillCollar dc = secondSection[i];

        //            double length = 0;
        //            // get postion for simplified drill collor
        //            if (position == 0)
        //                position = dc.bitDistance;
        //            // calculate the length of the drill collor 
        //            if (i == secondSection.Count - 1)
        //            {
        //                length = lastPosition - dc.bitDistance;
        //            }
        //            else
        //            {
        //                length = secondSection[i + 1].bitDistance - dc.bitDistance;
        //            }

        //            youngsMod = MMaterial.E_Steel;
        //            if (dc.material != "Steel")
        //            {
        //                youngsMod = MMaterial.E_NONMAG;
        //            }

        //            sumLEI = sumLEI + length / (youngsMod * Math.PI * (Math.Pow(dc.OD, 4) - Math.Pow(dc.ID, 4)) / 64);
        //            sumWeight = sumWeight + dc.Density * (Math.Pow(dc.OD, 2) - Math.Pow(dc.ID, 2)) * length;

        //            //Console.WriteLine(i + "   " + comp.param1 + "  " + comp.param2 + "   " + length);
        //            // get the largest OD as Equiv OD
        //            if (equivalentOD < dc.OD)   // get max OD for second section
        //            {
        //                equivalentOD = dc.OD;
        //            }
        //        }
        //        I = sumL / MMaterial.E_Steel / sumLEI;
        //        equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
        //        // get Density
        //        density = sumWeight / sumL / (Math.Pow(equivalentOD, 2) - Math.Pow(equivalentID, 2));

        //        comp = new DrillCollar();
        //        comp.OD = equivalentOD;
        //        comp.ID = equivalentID;
        //        comp.Density = density;
        //        comp.bitDistance = position;
        //        comp.material = "Steel";
        //        comp.StiffFactor = 1.0;
        //        //compSimple.ComponentName = "Simplified";
        //        _bhaComponents.Add(comp);
        //    }


        //    for (int i = 0; i < otherSection.Count; i++)
        //    {
        //        _bhaComponents.Add(otherSection[i]);
        //    }

        //    SaveBHAConfig();
        //}
        //private void SimplifyModel()
        //{
        //    DumpArray(comps, "Initial");

        //    int numStabs = 0;
        //    foreach (BaseComp bc in comps)
        //    {
        //        if (bc.type == BHAItemType.TYPE_Stabilizer)
        //        {
        //            numStabs++;
        //        }
        //    }

        //    if (numStabs > 0)
        //    {
        //        double topStbDist = 0.0;
        //        foreach (BaseComp bc in comps)
        //        {
        //            if (bc.type == BHAItemType.TYPE_Stabilizer && bc.position > topStbDist)
        //            {
        //                topStbDist = bc.position;
        //            }
        //        }

        //        for (int i = 0; i < comps.Count; i++)
        //        {
        //            if (comps[i].type == BHAItemType.TYPE_DrillCollar && comps[i].position > topStbDist)
        //            {
        //                comps.RemoveAt(i);
        //                i--;
        //            }
        //        }

        //        _bhaLength = topStbDist;

        //        foreach (BaseComp bc in comps)
        //        {
        //            if (bc.type == BHAItemType.TYPE_DrillCollar)
        //            {
        //                if (bc.position > topStbDist)
        //                {
        //                    _bhaLength = topStbDist;
        //                }
        //            }
        //        }
        //    }

        //    List<BaseComp> firstSection = new List<BaseComp>();
        //    List<BaseComp> secondSection = new List<BaseComp>();
        //    List<BaseComp> otherSection = new List<BaseComp>();

        //    bool complexBegin = false;
        //    //get comp needed simplifying
        //    for (int i = comps.Count - 1; i > -1; i--)
        //    {
        //        BaseComp comp = comps[i];
        //        if (comp.type == BHAItemType.TYPE_DrillCollar)
        //        {
        //            if (comp.ComponentName == "Complex" || // complex items into first collar, exclude non-complex items
        //                (IsEZPilot && complexBegin)) // if EZP then include all items below EZP and keep detailed stiffness
        //            {
        //                firstSection.Insert(0, comp);
        //                complexBegin = true;
        //            }
        //            else if (complexBegin == false) // items above complex section into second collar
        //            {
        //                secondSection.Insert(0, comp);
        //            }
        //        }
        //        else // bends and stabs are preserved
        //        {
        //            otherSection.Insert(0, comp);
        //        }
        //    }

        //    comps.Clear();

        //    double equivalentOD = 0;   // Equiv OD
        //    double equivalentID = 0;   // Equiv ID
        //    double weightedTotalOD = 0;
        //    double E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
        //    double sumL = 0.0;      // sum(Li)
        //    double sumLEI = 0;    // sum(Li/EiIi)
        //    double youngsMod = 0;
        //    double weightedTotalDensity = 0;
        //    double density = 0;               //Equiv density
        //    double I = 0;


        //    if (firstSection.Count > 0)
        //    {
        //        if (IsEZPilot) // add complex items back into array, unsimplified
        //        {
        //            for (int i = 0; i < firstSection.Count; i++)
        //            {
        //                BaseComp comp = firstSection[i];

        //                comps.Add(comp);
        //            }
        //        }
        //        else
        //        {
        //            for (int i = 0; i < firstSection.Count; i++)
        //            {
        //                BaseComp comp = firstSection[i];

        //                double length = 0.0;
        //                if (i == firstSection.Count - 1)
        //                {
        //                    if (secondSection.Count > 0)
        //                    {
        //                        length = secondSection[0].position - comp.position;
        //                    }
        //                    else
        //                    {
        //                        length = _bhaLength - comp.position;
        //                    }
        //                }
        //                else
        //                {
        //                    length = firstSection[i + 1].position - comp.position;
        //                }

        //                sumL += length;

        //                youngsMod = MMaterial.E_Steel;
        //                if (comp.nonMag)
        //                {
        //                    youngsMod = MMaterial.E_NONMAG;
        //                }

        //                sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.param1, 4) - Math.Pow(comp.param2, 4)) / 64);

        //                weightedTotalDensity += comp.param3 * length;

        //                // get a weighted average
        //                weightedTotalOD += comp.param1 * length;
        //                // get the largest OD as Equiv OD
        //                //if (equivalentOD < comp.param1)   // get max OD for second section
        //                //{
        //                //    equivalentOD = comp.param1;
        //                //}
        //            }
        //            I = sumL / MMaterial.E_Steel / sumLEI;
        //            equivalentOD = weightedTotalOD / sumL;
        //            equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
        //            // get Density
        //            density = weightedTotalDensity / sumL;

        //            BaseComp compComplex = new BaseComp();
        //            compComplex.type = BHAItemType.TYPE_DrillCollar;
        //            compComplex.param1 = equivalentOD;
        //            compComplex.param2 = equivalentID;
        //            compComplex.param3 = density;
        //            compComplex.position = 0;
        //            compComplex.nonMag = false;
        //            compComplex.ComponentName = "Complex";
        //            comps.Add(compComplex);
        //        }
        //    }


        //    equivalentOD = 0;   // Equiv OD
        //    equivalentID = 0;   // Equiv ID
        //    weightedTotalOD = 0;
        //    E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
        //    sumL = 0.0;      // sum(Li)
        //    sumLEI = 0;    // sum(Li/EiIi)
        //    youngsMod = 0;
        //    weightedTotalDensity = 0;
        //    density = 0;               //Equiv density

        //    if (secondSection.Count > 0)
        //    {
        //        for (int i = 0; i < secondSection.Count; i++)
        //        {
        //            BaseComp comp = secondSection[i];

        //            if (comp.ComponentName == "Drill Pipe")
        //                continue;

        //            double length = 0.0;
        //            if (i == secondSection.Count - 1)
        //            {
        //                length = _bhaLength - comp.position;
        //            }
        //            else
        //            {
        //                length = secondSection[i + 1].position - comp.position;
        //            }

        //            sumL += length;

        //            youngsMod = MMaterial.E_Steel;
        //            if (comp.nonMag)
        //            {
        //                youngsMod = MMaterial.E_NONMAG;
        //            }

        //            sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.param1, 4) - Math.Pow(comp.param2, 4)) / 64);

        //            weightedTotalDensity += comp.param3 * length;

        //            // get a weighted average
        //            weightedTotalOD += comp.param1 * length;
        //            // get the largest OD as Equiv OD
        //            //if (equivalentOD < comp.param1)   // get max OD for second section
        //            //{
        //            //    equivalentOD = comp.param1;
        //            //}
        //        }
        //        I = sumL / MMaterial.E_Steel / sumLEI;
        //        equivalentOD = weightedTotalOD / sumL;
        //        equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
        //        // get Density
        //        density = weightedTotalDensity / sumL;

        //        BaseComp compSimple = new BaseComp();
        //        compSimple.type = BHAItemType.TYPE_DrillCollar;
        //        compSimple.param1 = equivalentOD;
        //        compSimple.param2 = equivalentID;
        //        compSimple.param3 = density;
        //        compSimple.position = _simplifiedPosition = secondSection[0].position;
        //        compSimple.nonMag = false;
        //        compSimple.ComponentName = "Simplified";
        //        comps.Add(compSimple);
        //        // remember the position, will be used by update schemetic
        //    }

        //    // add back in bends and stabilizers
        //    for (int i = 0; i < otherSection.Count; i++)
        //    {
        //        comps.Add(otherSection[i]);
        //    }


        //    DumpArray(comps, "Simplified");
        //}
        private void SimplifyModel()
        {
            DumpArray(comps, "Initial");

            var bhaComps = _drillstring.StringData.BaseComponents;

            int numStabs = 0;
            foreach (var bc in bhaComps)
            {
                if (bc.ComponentType == BhaComponentBaseType.Stabilizer)
                {
                    numStabs++;
                }
            }

            if (numStabs > 0)
            {
                double topStbDist = 0.0;
                foreach (var bc in bhaComps)
                {
                    if (bc.ComponentType == BhaComponentBaseType.Stabilizer && bc.Position > topStbDist)
                    {
                        topStbDist = bc.Position;
                    }
                }

                for (int i = 0; i < bhaComps.Count; i++)
                {
                    if (bhaComps[i].ComponentType == BhaComponentBaseType.Collar && bhaComps[i].Position > topStbDist)
                    {
                        bhaComps.RemoveAt(i);
                        i--;
                    }
                }

                _bhaLength = topStbDist;

                foreach (var bc in bhaComps)
                {
                    if (bc.ComponentType == BhaComponentBaseType.Collar)
                    {
                        if (bc.Position > topStbDist)
                        {
                            _bhaLength = topStbDist;
                        }
                    }
                }
            }

            List<BHABaseComponent> firstSection = new List<BHABaseComponent>();
            List<BHABaseComponent> secondSection = new List<BHABaseComponent>();
            List<BHABaseComponent> otherSection = new List<BHABaseComponent>();

            bool complexBegin = false;
            //get comp needed simplifying
            for (int i = bhaComps.Count - 1; i > -1; i--)
            {
                var comp = bhaComps[i];
                if (comp.ComponentType == BhaComponentBaseType.Collar)
                {
                    if (IsBHABaseComponentComplex(comp) ||                //comp.IsComplex || // complex items into first collar, exclude non-complex items
                        (IsEZPilot && complexBegin)) // if EZP then include all items below EZP and keep detailed stiffness
                    {
                        firstSection.Insert(0, comp);
                        complexBegin = true;
                    }
                    else if (complexBegin == false) // items above complex section into second collar
                    {
                        secondSection.Insert(0, comp);
                    }
                }
                else // bends and stabs are preserved
                {
                    otherSection.Insert(0, comp);
                }
            }

            bhaComps.Clear();

            double equivalentOD = 0;   // Equiv OD
            double equivalentID = 0;   // Equiv ID
            double weightedTotalOD = 0;
            double E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
            double sumL = 0.0;      // sum(Li)
            double sumLEI = 0;    // sum(Li/EiIi)
            double youngsMod = 0;
            double weightedTotalDensity = 0;
            double density = 0;               //Equiv density
            double I = 0;


            if (firstSection.Count > 0)
            {
                if (IsEZPilot) // add complex items back into array, unsimplified
                {
                    for (int i = 0; i < firstSection.Count; i++)
                    {
                        var comp = firstSection[i];

                        bhaComps.Add(comp);
                    }
                }
                else
                {
                    for (int i = 0; i < firstSection.Count; i++)
                    {
                        var comp = firstSection[i];

                        double length = 0.0;
                        if (i == firstSection.Count - 1)
                        {
                            if (secondSection.Count > 0)
                            {
                                length = secondSection[0].Position - comp.Position;
                            }
                            else
                            {
                                length = _bhaLength - comp.Position;
                            }
                        }
                        else
                        {
                            length = firstSection[i + 1].Position - comp.Position;
                        }

                        sumL += length;

                        youngsMod = MMaterial.E_Steel;
                        if (comp.NonMagnetic)
                        {
                            youngsMod = MMaterial.E_NONMAG;
                        }

                        sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.Param0, 4) - Math.Pow(comp.ID, 4)) / 64);

                        weightedTotalDensity += comp.Density * length;

                        // get a weighted average
                        weightedTotalOD += comp.Param0 * length;
                        // get the largest OD as Equiv OD
                        //if (equivalentOD < comp.param1)   // get max OD for second section
                        //{
                        //    equivalentOD = comp.param1;
                        //}
                    }
                    I = sumL / MMaterial.E_Steel / sumLEI;
                    equivalentOD = weightedTotalOD / sumL;
                    equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
                    // get Density
                    density = weightedTotalDensity / sumL;

                    var compComplex = new BHABaseComponent()
                    {
                        //    compComplex.type = BHAItemType.TYPE_DrillCollar;
                        //compComplex.param1 = equivalentOD;
                        //compComplex.param2 = equivalentID;
                        //compComplex.param3 = density;
                        //compComplex.position = 0;
                        //compComplex.nonMag = false;
                        //compComplex.ComponentName = "Complex";
                        //comps.Add(compComplex);
                        ComponentType = BhaComponentBaseType.Collar,
                        Param0 = equivalentOD,
                        ID = equivalentID,
                        Density = density,
                        Position = 0,
                        NonMagnetic = false,
                        YoungsModulus = youngsMod,
                        Name = "Complex",

                    };

                    bhaComps.Add(compComplex);
                }
            }


            equivalentOD = 0;   // Equiv OD
            equivalentID = 0;   // Equiv ID
            weightedTotalOD = 0;
            E = MMaterial.E_Steel; // 30000000 * 12 * 12;    // lbf / squre foot
            sumL = 0.0;      // sum(Li)
            sumLEI = 0;    // sum(Li/EiIi)
            youngsMod = 0;
            weightedTotalDensity = 0;
            density = 0;               //Equiv density

            if (secondSection.Count > 0)
            {
                for (int i = 0; i < secondSection.Count; i++)
                {
                    var comp = secondSection[i];

                    if (comp.Name == "Drill Pipe")
                        continue;

                    double length = 0.0;
                    if (i == secondSection.Count - 1)
                    {
                        length = _bhaLength - comp.Position;
                    }
                    else
                    {
                        length = secondSection[i + 1].Position - comp.Position;
                    }

                    sumL += length;

                    youngsMod = MMaterial.E_Steel;
                    if (comp.NonMagnetic)
                    {
                        youngsMod = MMaterial.E_NONMAG;
                    }

                    sumLEI += length / (youngsMod * Math.PI * (Math.Pow(comp.Param0, 4) - Math.Pow(comp.ID, 4)) / 64);

                    weightedTotalDensity += comp.Density * length;

                    // get a weighted average
                    weightedTotalOD += comp.Param0 * length;
                    // get the largest OD as Equiv OD
                    //if (equivalentOD < comp.param1)   // get max OD for second section
                    //{
                    //    equivalentOD = comp.param1;
                    //}
                }
                I = sumL / MMaterial.E_Steel / sumLEI;
                equivalentOD = weightedTotalOD / sumL;
                equivalentID = Math.Pow((Math.Pow(equivalentOD, 4) - 64 * I / Math.PI), 0.25);
                // get Density
                density = weightedTotalDensity / sumL;

                var compSimple = new BHABaseComponent
                {
                    ComponentType = BhaComponentBaseType.Collar,
                    Param0 = equivalentOD,
                    ID = equivalentID,
                    Density = density,
                    Position = _simplifiedPosition = secondSection[0].Position,
                    YoungsModulus = youngsMod,
                    NonMagnetic = false,
                    Name = "Simplified",
                };
                bhaComps.Add(compSimple);
                // remember the position, will be used by update schemetic
            }

            // add back in bends and stabilizers
            for (int i = 0; i < otherSection.Count; i++)
            {
                bhaComps.Add(otherSection[i]);
            }


            DumpArray(comps, "Simplified");
        }
        private void DumpArray(List<BaseComp> List, string Title)
        {
            Console.WriteLine("------ " + Title + " ------");
            for (int i = 0; i < List.Count; i++)
            {
                BaseComp comp = (BaseComp)List[i];
                Console.WriteLine("Line " + i + "  " + comp.param1 + " ;   " + comp.param2 + " ;   " + comp.position + " ;   " + comp.type + " ;   " + comp.ComponentName
                                  + " ;   " + comp.nonMag + " ;   " + comp.param3);
            }
        }
        private void UpdateConfigFromDrillString()
        {
            bm.Reset();
            #region Deprecated Code
            //for (int i = 0; i < comps.Count; i++)
            //{
            //    BaseComp comp = comps[i];

            //    if (comp.type == BHAItemType.TYPE_DrillCollar)	//Collar
            //    {
            //        string material = "Steel";
            //        if (comp.nonMag) material = "NonMagnetic";
            //        bm.AddDrillCollar(comp.position, comp.param1, comp.param2, comp.param3, material, comp.EnduranceBendingStress);
            //        //  Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   OD: " + comp.param1 * m_utDiameter + "   ID: " + comp.param2 * m_utDiameter + "dens: " + comp.param3 + " Type :" + comp.type.ToString() + " mat: " + material );
            //    }
            //    else if (comp.type == BHAItemType.TYPE_Stabilizer)	//Stab/Pad
            //    {
            //        if (comp.pad)
            //        {
            //            if (IsEZPilot)
            //                bm.AddStablizer(comp.position, comp.param1, (int)comp.param2, StbType.STAB_HSide, true);
            //            else if (IsVPilot)
            //                bm.AddStablizer(comp.position, comp.param1, (int)comp.param2, StbType.STAB_HSide, false);
            //            else
            //                bm.AddStablizer(comp.position, comp.param1, (int)comp.param2, StbType.STAB_LSide);
            //        }
            //        else
            //            bm.AddStablizer(comp.position, comp.param1, (int)comp.param2, StbType.STAB_Stabilizer);

            //        //Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   Gauge: " + comp.param1 * m_utDiameter + "   Blade: " + comp.param2 + " Type :" + comp.type.ToString());
            //    }
            //    else		//Bend
            //    {
            //        bm.AddBend(comp.position, comp.param1);
            //        //Debug.WriteLine("  Distance: " + comp.position * m_utDepth + "   Gauge: " + comp.param1 * m_utDiameter + comp.type.ToString());
            //    }
            //}
            #endregion
            if (_drillstring != null)
            {
                InsiteDrillStringReader.UpdateModelFromDrillString(bm, _drillstring, _drillstring.ToolStringType == BHAToolType.Regulus);
            }
            bm.EstimateTopComponent();
            bm.CutWellboreToCutoffDepth();
            if (IsRegulus)
            {
                bm.Regulus.ModelConfig.Actuator = double.Parse(_tbRssForce.Text);
                bm.Regulus.ModelConfig.ActuatorPos = double.Parse(_tbPadPos.Text);
                if (rbSingleHole.Checked)
                    bm.Regulus.ModelConfig.HoleSectionOvergauge = new double[] { double.Parse(_tbHoleOvg.Text) / 12.0 };
                else
                    bm.Regulus.ModelConfig.HoleSectionOvergauge = new double[] { double.Parse(_tbHoleOvg.Text) / 12.0 };

                bm.Regulus.ModelConfig.G1 = double.Parse(_tbWobLoss.Text) / 100;
            }

            bm.SaveBHAConfig();
        }
        private void UpdateTopComponent()
        {
            //if (menuEstimate.Checked)
            //{
                double svyDistance1 = 0.0;
                double.TryParse(tbSvyBit1.Text, out svyDistance1);
                double svyDistance2 = 0.0;
                double.TryParse(tbSvyBit2.Text, out svyDistance2);
                svyDistance1 /= m_utDepth;
                svyDistance2 /= m_utDepth;

                bm.EstimateTopComponent(svyDistance1 > svyDistance2 ? svyDistance1 : svyDistance2);
                double endDepth = 0.0;
                double.TryParse(tbSvyEnd.Text, out endDepth);
                double endDepth2 = 0.0;
                double.TryParse(tbSvyEnd2.Text, out endDepth2);
            //> tbSvyEnd2 ?

              //  bm.CutWellboreToDepth(endDepth>endDepth2?endDepth:endDepth2, _drillstring.StringData.RiserLength, BitDepth);
                if (bm.NumDC > 0)
                {
                    double topDistance = bm.GetDrillCollar(bm.NumDC - 1).bitDistance;
                    double bitDistance = 0;
                    geoControl.EndingComponentID = -1;
                    foreach (GeometryControl.Component comp in geoControl)
                    {
                        double length = 0;
                        Object obj = comp.Parameters["Length"].Base;
                        if (obj != null) length = (double)obj;

                        if (topDistance - bitDistance < .001)
                        {
                            geoControl.EndingComponentID = (int)comp.CompID;
                            totalBhaLength = bitDistance + length;
                            break;
                        }

                        bitDistance += length;
                    }
                }
            //}
            //else
            //{
            //    bm.SetTopComponent(totalBhaLength);
            //}
        }
        private void GetOriginalBHA(ref ComplexModel bhaModel)
        {
            bm = bhaModel;
                        
            UpdateConfigFromDrillString();
            SaveBHAConfigToModel(ref bm, false);
            UpdateTopComponent();
        }



        private void GetParentComponent(ref double Distance, out double Length, out string ComponentName, out string ClassName)
        {
            double total = 0;
            double length = 0;
            // get the component name
            foreach (GeometryControl.Component comp in geoControl)
            {
                //return comp;
                Object obj = comp.Parameters["Length"].Base;
                if (obj != null)
                {
                    length = (double)obj;
                    total = total + length;
                }
                else
                {
                    continue;
                }

                if (Distance < total)
                {
                    Distance = total;
                    Length = length;
                    ComponentName = comp.Name;
                    ClassName = comp.Class;
                    return;
                }
            }
            Distance = 0;
            Length = 0;
            ComponentName = "";
            ClassName = "";
        }
        private void ShowDrillstringType(string PageName)
        {
            plMotor.Visible
                = plGeo.Visible
                = plEZ.Visible
                = plV.Visible
                = plRotary.Visible
                = plRegulus.Visible = false;

            switch (PageName)
            {
                case "Motor":
                    plMotor.Visible = true;
                    gbDrillstringType.Text = "Motor";
                    break;
                case "Geo-Pilot":
                    plGeo.Visible = true;
                    gbDrillstringType.Text = "Geo-Pilot";
                    break;
                case "Regulus":
                    plRegulus.Visible = true;
                    gbDrillstringType.Text = "iCruise";
                    break;
                case "EZ-Pilot":
                    plEZ.Visible = true;
                    gbDrillstringType.Text = "EZ-Pilot";
                    break;
                case "V-Pilot":
                    plV.Visible = true;
                    gbDrillstringType.Text = "V-Pilot";
                    break;
                case "Rotary":
                    plRotary.Visible = true;
                    gbDrillstringType.Text = "Rotary";
                    break;
            }

            // Enable chkUseDDE only for specific tool types
            bool enableForToolType = //MaxBHAToolType == ToolType.GEOPILOT ||
                                    MaxBHAToolType == ToolType.MOTOR ||
                                    MaxBHAToolType == ToolType.REGULUS;

            chkUseDDE.Enabled = enableForToolType && rbtnAdvance.Checked;
            chkUseDDE.Checked = chkUseDDE.Enabled;
            // Update cbDDEMode accordingly
            cbDDEMode.Enabled = chkUseDDE.Enabled && chkUseDDE.Checked;
        }
        private void HardcodeGeoPilotBend(string guid, double initPos, List<BaseComp> list)
        {
            double pos, angle;
            if (GeoPilotGUID.GetHardcodeGeoPilotBend(guid, out pos, out angle))
            {
                var comp = new BaseComp()						//Bend
                {
                    type = BHAItemType.TYPE_Bend,
                    position = initPos + pos,
                    param1 = angle,
                };

                list.Add(comp);
            }
        }

        private double HardcodeRSTConfig(string compName, string guid, double initPos, double gauge, double dcLow, double dcUp, double E_B_Stress, List<BaseComp> list)
        {
            double totLen = 0;

            if (guid == EZPilotGUID.EZ850MK3 || guid == EZPilotGUID.EZ850MK4)//if (compName.CompareTo("EZ-Pilot 850 MK III") == 0 || compName.CompareTo("EZ-Pilot 850 MK IV") == 0)	//RST 850;
            {
                #region RST 850 Point
                BaseComp comp = new BaseComp();				//xover1
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos;
                comp.param1 = 6.5 / 12;
                comp.param2 = 2.0 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                comp.ComponentName = "Complex";
                list.Add(comp);

                comp = new BaseComp();						//xover2
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + dcLow;
                comp.param1 = 3.75 / 12;
                comp.param2 = 2.0 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                comp.ComponentName = "Complex";
                list.Add(comp);

                totLen += dcLow;

                comp = new BaseComp();						//xover3
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + dcLow + 117.401 / 12.0;
                comp.param1 = 6.5 / 12.0;
                comp.param2 = 2.0 / 12.0;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                comp.ComponentName = "Complex";
                list.Add(comp);

                totLen += 9.783;
                totLen += 1.234;

                comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + 16.864 / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                comp.ComponentName = "Complex";
                list.Add(comp);

                comp = new BaseComp();						//Pad 2
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + (16.864 + 110.922) / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                comp.ComponentName = "Complex";
                list.Add(comp);
                #endregion
            }
            else if (guid == EZPilotGUID.EZ1225MK3) //if (compName.CompareTo("EZ-Pilot 1225 MK III") == 0)	//RST 850;
            {
                #region RST 1225 Point

                BaseComp comp = new BaseComp();				//xover1
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos;
                comp.param1 = 8.0 / 12.0;
                comp.param2 = 2.0 / 12.0;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                comp = new BaseComp();						//xover2
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + dcLow;
                comp.param1 = 5.115 / 12.0;
                comp.param2 = 2.0 / 12.0;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += dcLow;

                comp = new BaseComp();						//xover3
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + dcLow + 144.562 / 12.0;		//03-09-07 DC
                comp.param1 = 8.0 / 12.0;
                comp.param2 = 2.0 / 12.0;
                comp.param3 = 0.284;
                comp.nonMag = false;      //add magnetic material type
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 144.562 / 12.0;
                totLen += dcUp;

                comp = new BaseComp();						//Pad 1
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + 25.81 / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);

                comp = new BaseComp();						//Pad 2
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + (25.81 + 137.505) / 12.0;		//03-09-07 DC
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);
                #endregion
            }
            return totLen;
        }
        private void HardcodeRSTPads(string guid, double initPos, List<BaseComp> list)
        {
            if (guid == EZPilotGUID.EZ850MK3 || guid == EZPilotGUID.EZ850MK4)//if (compName.CompareTo("EZ-Pilot 850 MK III") == 0 || compName.CompareTo("EZ-Pilot 850 MK IV") == 0)	//RST 850;
            {
                #region RST 850 Point
                BaseComp comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + 16.864 / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);

                comp = new BaseComp();						//Pad 2
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + (16.864 + 110.922) / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);
                #endregion
            }
            else if (guid == EZPilotGUID.EZ1225MK3) //if (compName.CompareTo("EZ-Pilot 1225 MK III") == 0)	//RST 850;
            {
                #region RST 1225 Point
                BaseComp comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + 25.81 / 12.0;
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);

                comp = new BaseComp();						//Pad 2
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + (25.81 + 137.505) / 12.0;		//03-09-07 DC
                comp.param1 = 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);
                #endregion
            }
        }
        private double HardcodeVPilotConfig(string compName, string guid, double initPos, double E_B_Stress, List<BaseComp> list)
        {
            double totLen = 0;

            if (guid == VPilotGUID.V9600) //if (compName.CompareTo("9600 V-Pilot") == 0)
            {
                #region V-Pilot
                BaseComp comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos;
                comp.param1 = 9.500 / 12;
                comp.param2 = 2.970 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.775;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 6.000 / 12;
                comp.param2 = 3.922 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.555;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 2.422 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 1.109;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 8.123 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.795;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 10.859 / 12;
                comp.param2 = 8.503 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.204;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.462 / 12;
                comp.param2 = 2.246 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.923;

                comp = new BaseComp();						//Pad 1
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + totLen;
                comp.param1 = (double.Parse(tbSingleHz.Text) / m_utHoleSize * 12 - 11.5) / 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);

                totLen += 0.922;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 2.422 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.71;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 9.309 / 12;
                comp.param3 = 0.993;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.344;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 9.523 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 4.867;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 8.734 / 12;
                comp.param3 = 0.863;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.71;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 8.123 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 2.093;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 8.520 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 1.399;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 10.751 / 12;
                comp.param2 = 7.812 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.521;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 10.751 / 12;
                comp.param2 = 7.612 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.989;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 10.751 / 12;
                comp.param2 = 3.941 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.519;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 7.330 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.694;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 6.828 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.435;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 11.000 / 12;
                comp.param2 = 2.422 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.286;

                comp = new BaseComp();						//Pad 1
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + totLen;
                comp.param1 = 12.2 / 12.0;
                comp.pad = false;
                list.Add(comp);

                totLen += 5.678;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.700 / 12;
                comp.param2 = 2.377 / 12;
                comp.param3 = 0.581;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.54;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.700 / 12;
                comp.param2 = 6.284 / 12;
                comp.param3 = 0.560;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.522;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.625 / 12;
                comp.param2 = 8.276 / 12;
                comp.param3 = 0.355;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.45;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.875 / 12;
                comp.param2 = 7.779 / 12;
                comp.param3 = 0.443;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.8;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.625 / 12;
                comp.param2 = 8.276 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 1.915;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.625 / 12;
                comp.param2 = 7.245 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.511;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.625 / 12;
                comp.param2 = 6.821 / 12;
                comp.param3 = 0.440;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 12.208;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.625 / 12;
                comp.param2 = 7.298 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 0.566;

                comp = new BaseComp();
                comp.ComponentName = "Complex";
                comp.type = BHAItemType.TYPE_DrillCollar;
                comp.position = initPos + totLen;
                comp.param1 = 9.000 / 12;
                comp.param2 = 5.000 / 12;
                comp.param3 = 0.284;
                comp.nonMag = false;
                comp.EnduranceBendingStress = E_B_Stress;
                list.Add(comp);

                totLen += 3.68;

                #endregion
            }
            return totLen;
        }
        private void HardcodeVPilotPads(string guid, double initPos, List<BaseComp> list)
        {
            double totLen = 0;
            var holeSize = HoleSize * 12;       //In inches
            var vstActivated = false;

            if (guid == VPilotGUID.V9600) //if (compName.CompareTo("9600 V-Pilot") == 0)
            {
                #region V-Pilot

                totLen += 0.775;

                totLen += 0.555;

                totLen += 1.109;

                totLen += 0.795;

                totLen += 0.204;

                totLen += 0.923;

                BaseComp comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + totLen;
                comp.param1 = (double.Parse(tbSingleHz.Text) / m_utHoleSize * 12 - 11.5) / 2.0 / 12.0;
                comp.pad = true;
                list.Add(comp);

                totLen += 0.922;

                totLen += 0.71;

                totLen += 0.344;

                totLen += 4.867;

                totLen += 0.71;

                totLen += 2.093;

                totLen += 1.399;

                totLen += 0.521;

                totLen += 0.989;

                totLen += 0.519;

                totLen += 0.694;

                totLen += 0.435;

                totLen += 0.286;

                comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + totLen;
                comp.param1 = 12.2 / 12.0;
                comp.pad = false;
                list.Add(comp);

                #endregion
            }
            else if (guid == VertiSteer_SPEC.VST718_GUID)     //7 1/8" VertiSteer
            {
                var comp = new BaseComp()                   //Pad 1
                {
                    type = BHAItemType.TYPE_Stabilizer,
                    pad = true,
                    position = initPos + 2.517
                };
                if (vstActivated)
                {
                    comp.param1 = (holeSize - 7.25);
                }
                else
                {
                    comp.param1 = (holeSize - 7.25 - 0.43);
                }
                comp.param1 = comp.param1 / 12;
                list.Add(comp);

                comp = new BaseComp()						//stab
                {
                    type = BHAItemType.TYPE_Stabilizer,
                    position = initPos + 17.917,
                    param1 = (holeSize - 0.125) / 12.0,
                    pad = false
                };

                list.Add(comp);

            }
            else if (guid == VertiSteer_SPEC.VST958_GUID)     //9 5/8" VertiSteer
            {
                var comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.pad = true;
                comp.position = initPos + 3.242;

                if (vstActivated)
                {
                    comp.param1 = (holeSize - 9);
                }
                else
                {
                    comp.param1 = (holeSize - 9 - 0.82);
                }
                comp.param1 = comp.param1 / 12;
                list.Add(comp);

                comp = new BaseComp();						//Stab
                comp.type = BHAItemType.TYPE_Stabilizer;
                comp.position = initPos + 18.975;
                comp.param1 = (holeSize - 0.125) / 12.0;
                comp.pad = false;
                list.Add(comp);

            }
            else if (guid == VertiSteer_SPEC.VST14_GUID)     //14" VertiSteer
            {
                var comp = new BaseComp();						//Pad 1
                comp.type = BHAItemType.TYPE_Stabilizer;

                totLen = holeSize <= 20 ? 3.592 : 3.379;

                comp.position = initPos + totLen;
                comp.param1 = holeSize / m_utHoleSize;

                if (vstActivated)
                {
                    comp.param1 = holeSize - 14;
                }
                else
                {
                    comp.param1 = holeSize <= 20 ? holeSize - 14 - 1.275 : holeSize - 14 - 1.725;
                }

                comp.param1 = comp.param1 / 12;

                comp.pad = true;
                list.Add(comp);
            }
        }

        private void UpdateEZPilotToolface()
        {
            var padconfig = bm.EZPilot.GetPadConfiguration();
            if (padconfig == EZPilotModel.PadConfiguration.Point)// point tool enum are even
            {
                if (bm.Toolface == 0)
                {
                    bm.GetStablizer(bhaConfig.rstStbIndex).stbType = StbType.STAB_HSide;
                    bm.GetStablizer(bhaConfig.rstStbIndex + 1).stbType = StbType.STAB_HSide;
                }
                else
                {
                    bm.GetStablizer(bhaConfig.rstStbIndex).stbType = StbType.STAB_LSide;
                    bm.GetStablizer(bhaConfig.rstStbIndex + 1).stbType = StbType.STAB_LSide;
                }
            }
            else if (padconfig == EZPilotModel.PadConfiguration.Push)// push tool enum are odd
            {
                if (bm.Toolface == 0)
                {
                    bm.GetStablizer(bhaConfig.rstStbIndex).stbType = StbType.STAB_LSide;
                    bm.GetStablizer(bhaConfig.rstStbIndex + 1).stbType = StbType.STAB_LSide;
                }
                else
                {
                    bm.GetStablizer(bhaConfig.rstStbIndex).stbType = StbType.STAB_HSide;
                    bm.GetStablizer(bhaConfig.rstStbIndex + 1).stbType = StbType.STAB_HSide;
                }
            }

        }
        public void ReloadDrillString()
        {
            if (loading) return;

            //if (cbDesc.Text == m_sDescription) return;

            //xiaobin loading = true;
            ClearSchematic();
            m_sDescription = cbDesc.Text;
            if (m_Run > 0 && m_sDescription.Length > 0)
            {
                SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);
                pictureCircle.Visible = true;
                pictureCircle.Left = plSchematic.Width / 2 - pictureCircle.Width / 2;
                pictureCircle.Top = plSchematic.Height / 2 - pictureCircle.Height / 2;

                //if (geoControl.IsOpen) geoControl.Close();
                gbSurvey.Enabled = true;
                gbGeometry.Enabled = true;
                _needLoadFromADI = false;
                Thread threadLoad = new Thread(new ThreadStart(LoadDataMode));
                threadLoad.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
                threadLoad.Start();
            }
        }
        /// <summary>
        /// Reload drill string data when user change calculation type(basic or advanced)
        /// </summary>
        private void LoadDataMode()
        {
            this.Cursor = Cursors.AppStarting;
            loading = true;
            EnableConfigPanel(false);
            if (_needLoadFromADI)
                geoControl.Open(m_sWell, m_Run, ComponentControl.GeometryType.Drillstring, m_sDescription, m_adiDB.Server);

            ComponentToBase();

            if (IsVPilot)
                UpdateVPilotBHA(_vPilotGUID);

            this.tbAPE.Text = "";
            this.lbStatus1.Text = "";
            if (_needSetRTParameters)
            {
                SetRTParameters();
                _needSetRTParameters = false;
            }

            //clear survey grid
            for (int i = 1; i < fgSurvey1.Rows.Count; i++)
            {
                fgSurvey1[i, 5] = "";
                fgSurvey1[i, 6] = "";
                fgSurvey1[i, 10] = "";
            }
            for (int i = 1; i < fgSurvey2.Rows.Count; i++)
            {
                fgSurvey2[i, 5] = "";
                fgSurvey2[i, 6] = "";
                fgSurvey2[i, 10] = "";
            }
            loading = false;
            SetProgessBarStyle_pbProgress(ProgressBarStyle.Blocks);
            pictureCircle.Visible = false;
            //refresh schematic
            bm.RestoreBHAConfig();
            UpdateSchematic();
            EnableConfigPanel(true);
            this.Cursor = Cursors.Default;
        }
        private void LoadDataEx()
        {
            this.Cursor = Cursors.AppStarting;

            surveyList1 = new List<SurveyCorrectionData>();
            surveyList2 = new List<SurveyCorrectionData>();
            ClearAll();

            loading = true;
            EnableConfigPanel(false);
            if (_needLoadFromADI)
                openGeometry();

            ComponentToBase();

            if (IsVPilot)
                UpdateVPilotBHA(_vPilotGUID);

            this.tbAPE.Text = "";
            this.lbStatus1.Text = "";

            loading = false;
            //add by xiaobin song 
            UpdateOptionControls();
            pictureCircle.Visible = false;
            EnableConfigPanel(true);
            if (_needSetRTParameters)
            {
                SetRTParameters();
                _needSetRTParameters = false;
            }
            SetProgessBarStyle_pbProgress(ProgressBarStyle.Blocks);
            this.Cursor = Cursors.Default;
        }
        private void openGeometry()
        {
            if (InvokeRequired)
                Invoke(new MethodInvoker(openGeometry));
            else
                geoControl.Open(m_sWell, m_Run, ComponentControl.GeometryType.Drillstring, m_sDescription, m_adiDB.Server);
        }
        #endregion Component Interpret

        # region Survey Correction
        private void cbSvyInput1_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            this.Cursor = Cursors.AppStarting;
            tabSurveys.SelectedTab = tabSurvey1;

            if (rbtnStandard.Checked)
                cbSvyOutput1.Text = "Sag Corrected";
            else
                cbSvyOutput1.Text = "Sag Corrected Adv";
            string description = null;
            description = (string)cbSvyInput1.SelectedItem;
            double minDep = 0.0;
            double maxDep = 0.0;

            fgSurvey1.Clear(ClearFlags.Content, 1, 1, fgSurvey1.Rows.Count - 1, fgSurvey1.Cols.Count - 1);
            if (surveyList1 != null)
                surveyList1.Clear();
            if (origList1 != null)
                origList1.Clear();
            SurveyCalc1.DeflectionDesc = SurveyCalc1.ToolfaceDesc = "";
            if (tbSvyToolfaceRec.SelectedItem != null) SurveyCalc1.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
            if (cbSvyToolface.SelectedItem != null) SurveyCalc1.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
            if (tbSvyDeflecRec.SelectedItem != null) SurveyCalc1.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
            if (cbSvyDeflec.SelectedItem != null) SurveyCalc1.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
            if (comboBoxHoleSize.SelectedItem != null) SurveyCalc1.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
            SurveyCalc1.arg.RSS = IsGeoPilot || IsRegulus;

            string tfDesc = cbSvyTFDesc1.Text;
            
            //is PCDC or DM tool
            //get internal offset
            //pass the value

            SurveyCalc1.GetDepthInfoFromSurvey(1, m_sWell, m_Run, description, tfDesc, ref minDep, ref maxDep);

            tbSvyStart.Text = minDep.ToString("0.00");  //start depth 
            tbSvyEnd.Text = maxDep.ToString("0.00");  //end depth

            if (MaxBHAToolType == ToolType.GEOPILOT)
            {
                CheckSurveyDeflectionData(fgSurvey1, 1);      // check deflection data
            }
            this.Cursor = Cursors.Default;
        }
        
        private void cbSvyInput2_SelectionChangeCommitted(object sender, System.EventArgs e)
        {
            tabSurveys.SelectedTab = tabSurvey2;
            if (rbtnStandard.Checked)
                cbSvyOutput2.Text = "Sag Corrected 2";
            else
                cbSvyOutput2.Text = "Sag Corrected Adv 2";
            string description = null;
            description = (string)cbSvyInput2.SelectedItem;
            double minDep = 0.0;
            double maxDep = 0.0;

            fgSurvey2.Clear(ClearFlags.Content, 1, 1, fgSurvey2.Rows.Count - 1, fgSurvey2.Cols.Count - 1);
            if (surveyList2 != null)
                surveyList2.Clear();

            SurveyCalc2.DeflectionDesc = SurveyCalc2.ToolfaceDesc = "";
            if (tbSvyToolfaceRec.SelectedItem != null) SurveyCalc2.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
            if (cbSvyToolface.SelectedItem != null) SurveyCalc2.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
            if (tbSvyDeflecRec.SelectedItem != null) SurveyCalc2.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
            if (cbSvyDeflec.SelectedItem != null) SurveyCalc2.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
            if (comboBoxHoleSize.SelectedItem != null) SurveyCalc2.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
            SurveyCalc2.arg.RSS = IsGeoPilot || IsRegulus;
            string tfDesc = cbSvyTFDesc2.Text;
            
            SurveyCalc2.GetDepthInfoFromSurvey(2, m_sWell, m_Run, description, tfDesc, ref minDep, ref maxDep);

            tbSvyStart2.Text = minDep.ToString("0.00");  //start depth 
            tbSvyEnd2.Text = maxDep.ToString("0.00");  //end depth

            if (MaxBHAToolType == ToolType.GEOPILOT)
            {
                CheckSurveyDeflectionData(fgSurvey2, 2);      // check deflection data
            }
        }

        private void cbHoleSize_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxHoleSize.Enabled = fgSurvey1.Cols["HoleSize"].Visible = fgSurvey2.Cols["Holesize"].Visible = cbHoleSize.Checked;
            ListOfDescriptions(comboBoxHoleSize, m_sWell, m_Run, "ACAL Tool");
        }
        private void cbSvyDeflec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;

            if (cbSvyDeflec.SelectedItem != null)
            {
                if (SurveyCalc1.DeflectionDesc != (string)cbSvyDeflec.SelectedItem)
                {
                    SurveyCalc1.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                    SurveyCalc1.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
                    SurveyCalc1.UpdateGPDeflection(m_sWell, m_Run);
                    SurveyCalc2.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                    SurveyCalc2.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
                    SurveyCalc2.UpdateGPDeflection(m_sWell, m_Run);
                }
            }

            if (MaxBHAToolType == ToolType.GEOPILOT)
            {
                CheckSurveyDeflectionData(fgSurvey1, 1);      // check deflection data
                CheckSurveyDeflectionData(fgSurvey2, 2);      // check deflection data
            }

            ValidateNull(cbSvyDeflec);
        }
        private void cbSvyToolface_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return; 

            if (cbSvyToolface.SelectedItem != null)
            {
                if (SurveyCalc1.ToolfaceDesc != (string)cbSvyToolface.SelectedItem ||
                    SurveyCalc1.ToolfaceRec != (string)tbSvyToolfaceRec.SelectedItem)
                {
                    
                    SurveyCalc1.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                    SurveyCalc1.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
                    SurveyCalc1.UpdateGPToolface(m_sWell, m_Run);
                    SurveyCalc2.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                    SurveyCalc2.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
                    SurveyCalc2.UpdateGPToolface(m_sWell, m_Run);
                }
            }
            ValidateNull(cbSvyToolface);
        }
        private void comboBoxHoleSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbHoleSize.Checked && comboBoxHoleSize.SelectedItem != null)
            {
                if (SurveyCalc1.HoleSizeDesc != (string)comboBoxHoleSize.SelectedItem)
                {
                    SurveyCalc1.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                    SurveyCalc1.UpdateHoleSizeForACAL(m_sWell, m_Run);
                    SurveyCalc2.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                    SurveyCalc2.UpdateHoleSizeForACAL(m_sWell, m_Run);
                }
            }
            ValidateNull(comboBoxHoleSize);
        }
        private void tbSvyDeflecRec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;

            int inputIndex1 = cbSvyInput1.SelectedIndex;
            int inputIndex2 = cbSvyInput2.SelectedIndex;
            _ignoreDistanceRefresh = true;
            LoadSurveyDescriptions();
            if (inputIndex1 >= 0 && inputIndex1 < cbSvyInput1.Items.Count)
                cbSvyInput1.SelectedItem = cbSvyInput1.Items[inputIndex1];
            if (inputIndex2 >= 0 && inputIndex2 < cbSvyInput2.Items.Count)
                cbSvyInput2.SelectedItem = cbSvyInput2.Items[inputIndex2];
            _ignoreDistanceRefresh = false;
        }
        private void CheckSurveyDeflectionData(C1FlexGrid fgSurvey, int surveynumber)
        {
            DeflectionDataUtility ddu = null;

            for (int index = 1; index < fgSurvey.Rows.Count; index++)
            {
                if (fgSurvey[index, "Depth"] != null)
                {
                    if (fgSurvey[index, "GPDeflection"] != null && fgSurvey[index, "GPDeflection"].ToString().CompareTo("N/A") == 0)
                    {
                        int tempIndex, direction;
                        if (index == 1)
                            direction = -1;
                        else
                            direction = 1;

                        tempIndex = index - direction;

                        try
                        {
                            while (fgSurvey[tempIndex, "Depth"] != null && fgSurvey[tempIndex, "GPDeflection"] != null
                                && fgSurvey[tempIndex, "GPDeflection"].ToString().CompareTo("N/A") == 0)
                            {
                                tempIndex -= direction;
                            }

                            double depth1 = 0.0;
                            if (fgSurvey[index, "Depth"] is string)
                                depth1 = Double.Parse(depth1.ToString().Substring(1));
                            else
                                depth1 = (double)fgSurvey[index, "Depth"];
                            double depth2 = depth1;
                            double defl = (double)fgSurvey[tempIndex, "GPDeflection"];

                            if (ddu == null || ddu.ApplyToAll == false)
                            {
                                ddu = new DeflectionDataUtility(depth1, depth2, defl);

                                if (ddu.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                                    SetSurveyDeflection(surveynumber, index, ddu.Value);
                            }
                            else
                            {
                                double value = ddu.Value;
                                if (ddu.Selection == DeflectionDataUtility.SelectionEnum.UsePrevious)
                                    value = defl;

                                SetSurveyDeflection(surveynumber, index, value);
                            }
                        }
                        catch
                        {

                        }
                    }
                }
                else
                    break;
            }
        }
        private void SetSurveyDeflection(int surveynumber, int index, double value)
        {
            if (surveynumber == 1)
            {
                fgSurvey1[index, "GPDeflection"] = Math.Round(value, 3);
                SurveyCalc1.modifyDeflection(index, value);
            }
            else if (surveynumber == 2)
            {
                fgSurvey2[index, "GPDeflection"] = Math.Round(value, 3);
                SurveyCalc2.modifyDeflection(index, value);
            }
        }
        private void CheckAcalData(C1FlexGrid fgSurvey, int surveynumber)
        {

        }
        private void tbSvyStart2_KeyDown(object sender, KeyEventArgs e)
        {
            tbSvyEnd2_KeyDown(sender, e);
        }
        private void tbSvyStart_KeyDown(object sender, KeyEventArgs e)
        {
            tbSvyEnd_KeyDown(sender, e);
        }
        private void tbSvyEnd2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (SurveyCalc2 != null)
                    {
                        //if (SurveyCalc.arg.endDepth != double.Parse(tbEnd.Text))
                        //{
                        SurveyCalc2.arg.startDepth = double.Parse(tbSvyStart2.Text);
                        SurveyCalc2.arg.endDepth = double.Parse(tbSvyEnd2.Text);
                        if (SurveyCalc2.arg.endDepth > SurveyCalc2.arg.startDepth)
                        {
                            SurveyCalc2.UpdateSurveyInfo(m_sWell, m_Run, (string)cbSvyInput2.SelectedItem, cbSvyTFDesc2.Text, SurveyCalc2.arg.startDepth, SurveyCalc2.arg.endDepth);

                            if (cbHoleSize.Checked)
                            {
                                SurveyCalc2.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                                SurveyCalc2.UpdateHoleSizeForACAL(m_sWell, m_Run);
                            }
                        }
                        //}
                    }
                }
                catch (Exception)
                {
                }
            }
        }
        private void tbSvyEnd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    if (SurveyCalc1 != null)
                    {
                        //if (SurveyCalc.arg.endDepth != double.Parse(tbEnd.Text))
                        //{
                        SurveyCalc1.arg.startDepth = double.Parse(tbSvyStart.Text);
                        SurveyCalc1.arg.endDepth = double.Parse(tbSvyEnd.Text);
                        if (SurveyCalc1.arg.endDepth > SurveyCalc1.arg.startDepth)
                        {
                            SurveyCalc1.UpdateSurveyInfo(m_sWell, m_Run, (string)cbSvyInput1.SelectedItem, cbSvyTFDesc1.Text, SurveyCalc1.arg.startDepth, SurveyCalc1.arg.endDepth);

                            if (cbHoleSize.Checked)
                            {
                                SurveyCalc1.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                                SurveyCalc1.UpdateHoleSizeForACAL(m_sWell, m_Run);
                            }
                        }
                        //}
                    }
                }
                catch (Exception)
                {
                }
            }

        }
        private void tbSvyStart_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show("Press Enter after changes to update the table!", tbSvyStart, 2000);
        }
        private void tbSvyEnd_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show("Press Enter after changes to update the table!", tbSvyEnd, 2000);
        }
        private void tbSvyStart2_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show("Press Enter after changes to update the table!", tbSvyStart2, 2000);
        }
        private void tbSvyEnd2_MouseEnter(object sender, EventArgs e)
        {
            toolTip.Show("Press Enter after changes to update the table!", tbSvyEnd2, 2000);
        }

        private void LoadSurveyDescriptions(bool updateGPRGControl = false)
        {
            if (!m_adiDB.IsConnected())
                Connect(m_sServer);

            if (m_Run > 0)
            {
                ListOfDescriptions(cbSvyInput1, m_sWell, m_Run, "Survey");
                ListOfDescriptions(cbSvyTFDesc1, m_sWell, m_Run, "Survey");
                ListOfDescriptions(cbSvyOutput1, m_sWell, m_Run, "Survey");
                ListOfDescriptions(cbSvyInput2, m_sWell, m_Run, "Survey");
                ListOfDescriptions(cbSvyOutput2, m_sWell, m_Run, "Survey");
                ListOfDescriptions(cbSvyTFDesc2, m_sWell, m_Run, "Survey");

                for (int i = 0; i < cbSvyOutput1.Items.Count; i++)
                {
                    if (cbSvyOutput1.Items[i].ToString() == "Negative Pulse Data"
                        || cbSvyOutput1.Items[i].ToString() == "Insite Read"
                        || cbSvyOutput1.Items[i].ToString() == "Insite Read - Secondary"
                        || cbSvyOutput1.Items[i].ToString() == "Realtime"
                        || cbSvyOutput1.Items[i].ToString() == "Secondary Survey")
                    {
                        cbSvyOutput1.Items.RemoveAt(i);
                        cbSvyOutput2.Items.RemoveAt(i);
                        break;
                    }
                }

                loading = true;
                //show/hide toolface and deflection controls for Geo-Pilot and iCruise
                tbSvyToolfaceRec.Enabled = cbSvyToolface.Enabled = tbSvyDeflecRec.Enabled = cbSvyDeflec.Enabled = IsGeoPilot;  // Geo-Pilot
                tbSvyDeflecRec.Visible = tbSvyToolfaceRec.Visible = cbSvyToolface.Visible = !IsRegulus;
                cbSvyTFDesc1.Visible = cbSvyTFDesc2.Visible = !IsRegulus;
                groupBox6.Visible= label18.Visible = label17.Visible = label8.Visible =  label1.Visible = label19.Visible = label9.Visible = !IsRegulus;

                fgSurvey1.Cols["GPDeflection"].Visible = fgSurvey1.Cols["GPToolface"].Visible = fgSurvey2.Cols["GPDeflection"].Visible = fgSurvey2.Cols["GPToolface"].Visible = IsGeoPilot;

                if (updateGPRGControl)
                {
                    if (IsGeoPilot)
                    {
                        groupBox6.Text = "Geo-Pilot Tool Parameters";
                        tbSvyToolfaceRec.Items.Clear();
                        tbSvyToolfaceRec.Items.AddRange(new[] { "GP Toolface", "GP Bit Toolface" });
                        tbSvyDeflecRec.Items.Clear();
                        tbSvyDeflecRec.Items.AddRange(new[] { "GP Deflection", "GP RT" });

                        tbSvyDeflecRec.SelectedIndex = tbSvyToolfaceRec.SelectedIndex = 0;
                        label18.Text = "Deflection Record";
                    }
                    else
                    {
                        tbSvyDeflecRec.Text = "";

                        //{
                        tbSvyToolfaceRec.Text = "";
                        tbSvyDeflecRec.Text = "";

                        bool showToolface = false;
                        fgSurvey1.Cols["Toolface"].Visible = fgSurvey2.Cols["Toolface"].Visible = showToolface;  // Geo-Pilot
                        //fgSurvey1.Cols["Toolface"].Visible = fgSurvey2.Cols["Toolface"].Visible = false;  // Geo-Pilot
                    }

                    if (IsRegulus)
                    {
                        groupBox6.Text = "iCruise Tool Parameters";

                        tbSvyToolfaceRec.Items.Clear();
                        tbSvyToolfaceRec.Items.AddRange(new[] { "Toolfaces", "RG GP Config" });
                        tbSvyDeflecRec.Items.Clear();
                        tbSvyDeflecRec.Items.AddRange(new[] { "RG GP RT", "RG GP Config" });
                        tbSvyDeflecRec.SelectedIndex = tbSvyToolfaceRec.SelectedIndex = 0;

                        groupBox6.Text = "iCruise Parameters";
                        fgSurvey1.Cols["GPToolface"].Caption = fgSurvey2.Cols["GPToolface"].Caption = "iCruise Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                        fgSurvey1.Cols["GPDeflection"].Caption = fgSurvey2.Cols["GPDeflection"].Caption = "iCruise Duty Cycle (%)";
                        label18.Text = "Duty Cycle Record";
                    }
                    else
                    {
                        tbSvyDeflecRec.Text = "";
                        bool showToolface = File.Exists(DEBUG_FLAG_FILE) ? true : false;
                        fgSurvey1.Cols["Toolface"].Visible = fgSurvey2.Cols["Toolface"].Visible = showToolface;
                        
                        //fgSurvey1.Cols["Toolface"].Visible = fgSurvey2.Cols["Toolface"].Visible = false;  // Geo-Pilot
                                                                                                          //{
                        tbSvyToolfaceRec.Text = "";
                        tbSvyDeflecRec.Text = "";

                        //fgSurvey1.Cols["Toolface"].Visible = fgSurvey2.Cols["Toolface"].Visible = false;  // Geo-Pilot

                        groupBox6.Text = "Geo-Pilot Parameters";
                        fgSurvey1.Cols["GPToolface"].Caption = fgSurvey2.Cols["GPToolface"].Caption = "GP Toolface (" + m_units[Constants.Units.HoleAngle].ShortName + ")";
                        fgSurvey1.Cols["GPDeflection"].Caption = fgSurvey2.Cols["GPDeflection"].Caption = "GP Deflec (%)";
                    }
                }

                int lastIndex = cbSvyDeflec.SelectedIndex;
                int lastIndex2 = tbSvyDeflecRec.SelectedIndex;
                ListOfDescriptions(cbSvyDeflec, m_sWell, m_Run, (string)this.tbSvyDeflecRec.SelectedItem);
                if (cbSvyDeflec.Items.Count > 0 && lastIndex == -1)
                    cbSvyDeflec.SelectedIndex = 0;
                else if (cbSvyDeflec.Items.Count > lastIndex)
                    cbSvyDeflec.SelectedIndex = lastIndex;
                if (tbSvyDeflecRec.Items.Count > 0 && lastIndex2 == -1)
                    tbSvyDeflecRec.SelectedIndex = 0;
                else if (tbSvyDeflecRec.Items.Count > lastIndex2)
                    tbSvyDeflecRec.SelectedIndex = lastIndex2;

                lastIndex = cbSvyToolface.SelectedIndex;
                lastIndex2 = tbSvyToolfaceRec.SelectedIndex;
                ListOfDescriptions(cbSvyToolface, m_sWell, m_Run, (string)this.tbSvyToolfaceRec.SelectedItem);
                if (cbSvyToolface.Items.Count > 0 && lastIndex == -1)
                    cbSvyToolface.SelectedIndex = 0;
                else if (cbSvyToolface.Items.Count > lastIndex)
                    cbSvyToolface.SelectedIndex = lastIndex;
                if (tbSvyToolfaceRec.Items.Count > 0 && lastIndex2 == -1)
                    tbSvyToolfaceRec.SelectedIndex = 0;
                else if (tbSvyToolfaceRec.Items.Count > lastIndex2)
                    tbSvyToolfaceRec.SelectedIndex = lastIndex2;

                loading = false;


                if (cbHoleSize.Checked) ListOfDescriptions(comboBoxHoleSize, m_sWell, m_Run, "ACAL Tool");

                //load distance from bit from sensor tool information
                if (!_ignoreDistanceRefresh)
                {
                    ListOfFirstSensor(m_sWell, m_Run);
                }
                if (rbDualSurvey.Checked && !_ignoreDistanceRefresh) ListOfSecondSensor(m_sWell, m_Run);

                InternalOffsetToolsServiceHelper.Instance.Initialize(); //Not needed but safe to call multiple times
                InternalOffsetToolsServiceHelper.Instance.BuildInternalOffsets(m_adiDB, m_sWell, m_Run);
            }
        }

        public void UpdateSurveyGrid(CalcParams results)
        {
            List<SurveyCorrectionData> surveyList = results.surveyList;
            C1FlexGrid fgSurvey = fgSurvey1;
            if (results.surveynumber == 1)
            {
                fgSurvey = fgSurvey1;
                surveyList1 = surveyList;
            }
            else if (results.surveynumber == 2)
            {
                fgSurvey = fgSurvey2;
                surveyList2 = surveyList;
            }

            if (results.showSurveyData)
            {
                if (surveyList == null || results.counter > surveyList.Count - 1)
                {
                    Debug.Assert(false, "survey list wrong");
                    return;
                }
                fgSurvey.Rows.Count = surveyList.Count + 1;
                //if (fgSurvey.Rows.Count < surveyList.Count + 1) fgSurvey.Rows.Count = surveyList.Count + 1;

                SurveyCorrectionData surveyData = surveyList[results.counter];
                int index = results.counter + 1;
                fgSurvey[index, "Depth"] = Math.Round(surveyData.Depth, 2);
                fgSurvey[index, "Inclination"] = Math.Round(surveyData.RawInclination * UnitConv.CONV_RD, 3);
                fgSurvey[index, "Azimuth"] = Math.Round(surveyData.Azimuth, 2);
                if (IsGeoPilot || IsRegulus)
                {
                    if (surveyData.GPDeflection == DATA.INVALID) fgSurvey[index, "GPDeflection"] = "N/A";
                    else fgSurvey[index, "GPDeflection"] = Math.Round(surveyData.GPDeflection, 3);
                    if (surveyData.GPToolface == DATA.INVALID) fgSurvey[index, "GPToolface"] = "N/A";
                    else fgSurvey[index, "GPToolface"] = Math.Round(surveyData.GPToolface, 3);
                }
                else
                    fgSurvey[index, "Toolface"] = Math.Round(surveyData.Toolface, 3);

                if (surveyData.DLS == DATA.INVALID) fgSurvey[index, "DLS"] = " ";
                else fgSurvey[index, "DLS"] = Math.Round(surveyData.DLS, 3);

                if (cbHoleSize.Checked)
                {
                    if (surveyData.HoleSize == DATA.INVALID) fgSurvey[index, "HoleSize"] = "N/A";
                    else fgSurvey[index, "HoleSize"] = Math.Round(surveyData.HoleSize, 3);
                }

                if (surveyData.SagResult == -1)
                {
                    fgSurvey[index, "CorrctedInclination"] = "";
                    fgSurvey[index, "DeltaInclination"] = "";
                    fgSurvey[index, "DLS"] = "";
                }
                else if (surveyData.SagResult == 0)
                {
                    fgSurvey[index, "Depth"] = "* " + Math.Round(surveyData.Depth, 2);
                    fgSurvey[index, "CorrctedInclination"] = Math.Round(surveyData.RawInclination * UnitConv.CONV_RD, 3);
                    fgSurvey[index, "DeltaInclination"] = 0.0;
                }
                else
                {
                    fgSurvey[index, "CorrctedInclination"] = Math.Round(surveyData.CorrectedInclination, 3);//
                    fgSurvey[index, "DeltaInclination"] = Math.Round(surveyData.DeltaInclination, 3);
                }
                fgSurvey.Cols["CorrctedInclination"].Style.ForeColor = Color.Blue;
                fgSurvey.Refresh();
                fgSurvey.Select(index, 0, true);
            }
        }
        private void ListOfDescriptions(ComboBox cbBox, string well, int run, string rec)
        {
            cbBox.Items.Clear();
            //TODO replace ICollection cDescriptions = m_Connection.ListOfDescriptionsGiven(well, Convert.ToInt16(run), rec) as ICollection;
            if (rec == null)
                return;
            List<string> descList = m_adiDB.QueryRecDesc(well, Constants.GetRunFromInt(run), rec);
            foreach (string desc in descList)
                cbBox.Items.Add(desc);
        }

        private async void ListOfFirstSensor(string well, int run)
        {
            //add sensor name to the list
            cbSvySensor1.Items.Clear();
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.DM_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.DM_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PCDC_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PCDC_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PCDP4M_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PCDP4M_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PM_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PM_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PM3_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PM3_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PCD_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PCD_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.REGULUS_DM_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.REGULUS_DM_ID));
            }
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.EVADER_ID)))
            {
                cbSvySensor1.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.EVADER_ID));
            }

            // iTom API post call
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string s_Run = m_adiDB.ConvertToRunAlias(run);
                    string unitmode = "English"; //m_adiDB.UnitSetName;
                    iTomAPIURL = iTomAPIURL + unitmode;
                  //  MessageBox.Show($"Calling iTomAPI: {iTomAPIURL} with Run: {s_Run} and Well: {well}");
                    lstiTomTools?.Clear();
                    // Json request body
                    string jsonString = $@"{{""JobKey"":{{""DatabaseServernfo"":{{""ServerName"": ""-LOCAL-"",""Username"": """",""Password"": """",""TableDescription"": null}},""WellID"": ""{ well }"",""RunNumber"": ""{ s_Run }""}}}}";
                    var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(iTomAPIURL, content);
                    string responseBody = await response.Content.ReadAsStringAsync();
                    
                    if (!response.IsSuccessStatusCode)
                    {
                       // MessageBox.Show($"iTomAPI Call Status: {(int)response.StatusCode}, Error: {response.ReasonPhrase}");
                    }

                    // json response
                    if (!string.IsNullOrEmpty(responseBody))
                        lstiTomTools = JsonConvert.DeserializeObject<Dictionary<string, ToolDataiTom>>(responseBody);

                    foreach (string key in lstiTomTools.Keys)
                    {
                        lstiTomTools[key].ShortUnit = m_units[Constants.Units.Depth].ShortName;
                        double distFromBit = Convert.ToDouble(lstiTomTools[key].DistFromBit);
                 //       MessageBox.Show($"Original distance from bit for tool {key}: {distFromBit}");
                        lstiTomTools[key].DistFromBit = m_units[Constants.Units.Depth].FromBase(distFromBit).ToString();
                  //      MessageBox.Show($"Converted distance from bit for tool {key}: {lstiTomTools[key].DistFromBit}");
                    }
                }
                catch (Exception ex)
                { }
            }

            if (lstiTomTools != null && lstiTomTools.Count > 0)
            {
                foreach (var tool in lstiTomTools)
                {
                    // remove _ID from toolname
                    string toolName = tool.Key.EndsWith("_ID",StringComparison.OrdinalIgnoreCase) ? tool.Key.Substring(0,tool.Key.Length - 3) : tool.Key;
                    cbSvySensor1.Items.Add(toolName);                  
                    tool.Value.ToolName = toolName;
                }
            }

            if (cbSvySensor1.Items.Count > 0)
            {
                //set default text
                cbSvySensor1.SelectedIndex = 0;
                //get distance from bit
                tbSvyBit1.Text = GetDistanceFromBit(well, run, cbSvySensor1.Text).ToString("#0.00");
            }
            else
            {
                tbSvyBit1.Text = "";
            }
        }
        private void ListOfSecondSensor(string well, int run)
        {
            cbSvySensor2.Items.Clear();
            if (RecordExisted(well, run, ToolConversions.RetrieveToolInfoNameBasedOnToolID(ToolID.PCD_ID)))
            {
                cbSvySensor2.Items.Add(ToolConversions.RetrieveToolNameBasedOnToolID(ToolID.PCD_ID));
            }
            if (cbSvySensor2.Items.Count > 0)
            {
                //set default text
                cbSvySensor2.SelectedIndex = 0;
                //get distance from bit
                tbSvyBit2.Text = GetDistanceFromBit(well, run, cbSvySensor2.Text).ToString("#0.00");
            }
            else
            {
                tbSvyBit2.Text = "";
            }
        }
        /// check if a record exist in a run 
        /// <param name="well"></param>
        /// <param name="run"></param>
        /// <param name="recordName">record name to be checked</param>
        /// <returns>true: exist; false: not exist</returns>
        private bool RecordExisted(string well, int run, string recordName)
        {
            bool result = false;
            List<string> recordList = m_adiDB.QueryRecordList(well, Constants.GetRunFromInt(run));
            if (recordList == null) return result;
            foreach (string record in recordList)
            {
                if (record == recordName)
                {
                    result = true;
                    break;
                }
            }
            return result;
        }
        private bool DescriptionExisted(string well, int run, string recordName, string description)
        {
            bool result = false;
            List<string> descList = m_adiDB.QueryRecDesc(well, Constants.GetRunFromInt(run), recordName);
            foreach (string desc in descList)
            {
                if (desc == description)
                {
                    result = true;
                    break;
                }
            }
            return result;
        }
        private double GetDistanceFromBit(string well, int run, string record)
        {
            double result = 0;
            AdiDataSet ads = new AdiDataSet(m_adiDB, record + " Info", "",
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            ads.Well = well;
            ads.Run = Constants.GetRunFromInt(run);
            ads.RealTimeMode = false;
            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();
                ar.Add("Dist From Bit");
                bd.AddVariables(ar);

                if (bd.Open())
                {
                    if (bd.Read())
                    {
                        bd.GetValue(0, 0, ref result);
                    }
                }
            }

            ads.Dispose();

            return result * m_utDepth;
        }

        private void rbSingleSurvey_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSingleSurvey.Checked)
            {
                //single
                cbHoleSize.Enabled = true;

                lblInput.Text = "Input";
                lblOutput.Text = "Output";
                tabSurveys.TabPages.Remove(tabSurvey2);
                tabSurvey1.Text = "Survey";
                lblSensor.Text = "Sensor";
                tbSvyBit2.Enabled = false;
                cbSvyInput2.Enabled = false;
                cbSvyTFDesc2.Enabled = false;
                cbSvyOutput2.Enabled = false;
                cbSvySensor2.Enabled = false;
                tbSvyStart2.Enabled = false;
                tbSvyEnd2.Enabled = false;
                //cancle error check for  
                SetError_ErrorProvider(tbSvyStart2, "");
                SetError_ErrorProvider(tbSvyEnd2, "");
                SetError_ErrorProvider(tbSvyBit2, "");

                InitTabOptions();
            }
            else
            {
                //dual
                cbHoleSize.Enabled = false;
                cbHoleSize.Checked = false;

                lblInput.Text = "Input #1";
                lblOutput.Text = "Output #1";
                tabSurveys.TabPages.Add(tabSurvey2);
                //change focus page, or there will be error on message
                tabSurveys.SelectedIndex = 1;
                //tabSurveys.SelectedIndex = 0;
                //
                tabSurvey1.Text = "Survey #1";
                lblSensor.Text = "Sensor #1";
                tbSvyBit2.Enabled = true;
                cbSvyInput2.Enabled = true;
                cbSvyTFDesc2.Enabled = true;
                cbSvyOutput2.Enabled = true;
                cbSvySensor2.Enabled = true;
                tbSvyStart2.Enabled = true;
                tbSvyEnd2.Enabled = true;
                if (m_sWell != "")
                {
                    ListOfSecondSensor(m_sWell, m_Run);
                }
                InitTabOptions();
            }
        }
        # endregion

        #region Realtime Survey Correction

        private AdiDB adi_Connection;
        private AdiDB adi_Connection2;
        private Boolean _survey1IsCalculating = false;
        private Boolean _survey2IsCalculating = false;

        //notification 
        private int FirstNotifyID = 1;
        private int SecondNotifyID = 2;
        private void NotifyFirstSensor(AdiDataSetNotification.NotifyType t, int id, object o)
        {
            OnRtData(new object());

            ValidateSurvey(1);
        }
        private void NotifySecondSensor(AdiDataSetNotification.NotifyType t, int id, object o)
        {
            OnRtSecondSurvey(new object());

            ValidateSurvey(2);
        }

        /// <summary>
        /// Start or end real time calculation
        /// </summary>
        private void RunRealTime()
        {
            if (menuRealtimeRun.Checked)
            {
                // register real time delegation 
                menuRealtimeRun.Checked = false;
                tsbRealtime.Checked = false;
                adi_Connection.CancelDataSetNotification(FirstNotifyID);
                adi_Connection.Disconnect();
                adi_Connection.Dispose();
                if (rbDualSurvey.Checked)
                {
                    adi_Connection2.CancelDataSetNotification(SecondNotifyID);
                    adi_Connection2.Disconnect();
                    adi_Connection2.Dispose();
                }
                // Enable the controls
                InitTabOptions();
                SetProgessBarStyle_pbProgress(ProgressBarStyle.Blocks);
                EnableConfigPanelRT(true);

                _survey1IsCalculating = _survey2IsCalculating = calcInProcess = false;
            }
            else
            {
                string errorMessage = "";
                if (ValidateGeometry() && ValidateParameters(true))
                {
                    SetError_ErrorProvider(tbSvyStart, "");
                    SetError_ErrorProvider(tbSvyEnd, "");
                    SetError_ErrorProvider(tbSvyStart2, "");
                    SetError_ErrorProvider(tbSvyEnd2, "");
                    if (ValidateAndSetParametersRT(ref errorMessage))
                    {
                        SaveSagInfo();

                        menuRealtimeRun.Checked = true;
                        tsbRealtime.Checked = true;
                        adi_Connection = new AdiDB(true);
                        adi_Connection.Initialize(m_sServer);
                        string description = (string)cbSvyInput1.SelectedItem;
                        adi_Connection.RegisterDataSetNotificationDelegate(new AdiDataSetNotification.NotificationDelegate(NotifyFirstSensor), null);
                        AdiBasePrimaryKey firstKey = new AdiBasePrimaryKey(m_sWell,
                                                                      Constants.GetRunFromInt(m_Run),
                                                                      Constants.SurveyRecord.Survey,
                                                                      description);
                        adi_Connection.RequestDataSetNotification(firstKey, AdiDataSetNotification.NotifyType.All, FirstNotifyID);

                        if (rbDualSurvey.Checked)
                        {
                            // Second survey sensor
                            adi_Connection2 = new AdiDB(true);
                            adi_Connection2.Initialize(m_sServer);
                            adi_Connection2.RegisterDataSetNotificationDelegate(new AdiDataSetNotification.NotificationDelegate(NotifySecondSensor), null);
                            string description2 = (string)cbSvyInput2.SelectedItem;
                            AdiBasePrimaryKey secondKey = new AdiBasePrimaryKey(m_sWell,
                                                                      Constants.GetRunFromInt(m_Run),
                                                                      Constants.SurveyRecord.Survey,
                                                                      description2);
                            adi_Connection2.RequestDataSetNotification(secondKey, AdiDataSetNotification.NotifyType.All, SecondNotifyID);
                        }
                        // disable the controls
                        InitTabOptions();
                        EnableConfigPanelRT(false);
                        tsbRun.Enabled = true;
                        SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);
                    }
                    else
                    {
                        MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

                //string errorMessage = "";
                //if (ValidateParameters(true))
                //{
                //    if (ValidateAndSetParametersRT(ref errorMessage))
                //    {
                //        // register real time delegation 
                //        if (menuRealtimeRun.Checked)
                //        {
                //            menuRealtimeRun.Checked = false;
                //            tsbRealtime.Checked = false;
                //            _rtRecord.Close();
                //            _rtRecord.Dispose();
                //            // Enable the controls
                //            InitTabOptions();
                //            SetProgessBarStyle_pbProgress(ProgressBarStyle.Blocks);
                //            EnableConfigPanelRT(true);
                //        }
                //        else
                //        {
                //            menuRealtimeRun.Checked = true;
                //            tsbRealtime.Checked = true;
                //            adi_Connection = new AdiDB(true);
                //            adi_Connection.Initialize(m_sServer);
                //            string description = (string)cbSvyInput1.SelectedItem;
                //            _rtRecord = new AdiRtRecord(adi_Connection, "Survey", AdiRecord.OpenMode.Read, description, false, false, false);
                //            del = new AdiRtRecord.OnRecordFunction(OnRtData);
                //            _rtRecord.RegisterOnRecordFunction(del, _rtRecord);
                //            _rtRecord.Open();
                //            if (rbDualSurvey.Checked)
                //            {
                //                // Second survey sensor
                //                string description2 = (string)cbSvyInput2.SelectedItem;
                //                _rtRecord2 = new AdiRtRecord(adi_Connection, "Survey", AdiRecord.OpenMode.Read, description2, false, false, false);
                //                del2 = new AdiRtRecord.OnRecordFunction(OnRtSecondSurvey);
                //                _rtRecord2.RegisterOnRecordFunction(del2, _rtRecord2);
                //                _rtRecord2.Open();
                //            }
                //            // disable the controls
                //            InitTabOptions();
                //            EnableConfigPanelRT(false);
                //            SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);
                //        }
                //    }
                //    else
                //    {
                //        MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    }
        }

        object locker = new object();
        /// <summary>
        /// calculate the first survey
        /// </summary>
        /// <param name="arg"></param>
        private void OnRtData(object arg)
        {
            Console.WriteLine("1: onrtdata");

            while (true)
            {
                lock (locker)
                {
                    if (_survey1IsCalculating || _survey2IsCalculating || calcInProcess)
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    firstSurvey = true;  //calcuate first survey 
                    _survey1IsCalculating = true;
                }

                Console.WriteLine("1: begin");

                string description = null;
                description = (string)cbSvyInput1.SelectedItem;
                double minDep = 0.0;
                double maxDep = 0.0;

                //fgSurvey1.Clear(ClearFlags.Content, 1, 1, fgSurvey1.Rows.Count - 1, fgSurvey1.Cols.Count - 1);

                List<SurveyCorrectionData> origList = new List<SurveyCorrectionData>();
                foreach (SurveyCorrectionData surveyData in surveyList1)
                    origList.Add(surveyData.DeepCopy());

                if (surveyList1 != null)
                    surveyList1.Clear();

                SurveyCalc1.DeflectionDesc = SurveyCalc1.ToolfaceDesc = "";
                if (tbSvyToolfaceRec.SelectedItem != null) SurveyCalc1.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                if (cbSvyToolface.SelectedItem != null) SurveyCalc1.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
                if (tbSvyDeflecRec.SelectedItem != null) SurveyCalc1.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                if (cbSvyDeflec.SelectedItem != null) SurveyCalc1.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
                if (comboBoxHoleSize.SelectedItem != null) SurveyCalc1.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                SurveyCalc1.arg.RSS = IsGeoPilot || IsRegulus;
                string tfDesc = cbSvyTFDesc1.Text;
                
                SurveyCalc1.GetDepthInfoFromSurvey(1, m_sWell, m_Run, description, tfDesc, false, ref minDep, ref maxDep);

                for (int i = 0, j = 0; i < surveyList1.Count && j < origList.Count; )
                {
                    SurveyCorrectionData curr = surveyList1[i];
                    SurveyCorrectionData orig = origList[j];

                    if (curr.Time.Equals(orig.Time))
                    {
                        surveyList1[i] = orig;

                        i++;
                        j++;
                    }
                    else if (curr.Time > orig.Time)// current list is missing a point
                        j++;
                    else if (curr.Time < orig.Time)// is a new point
                        i++;
                }

                tbSvyStart.Text = minDep.ToString("0.00");  //start depth 
                tbSvyEnd.Text = maxDep.ToString("0.00");  //end depth
                if (minDep <= maxDep)
                {
                    if (MaxBHAToolType == ToolType.GEOPILOT)
                    {
                        CheckSurveyDeflectionData(fgSurvey1, 1);      // check deflection data
                    }
                    RunCalculation(true);
                }
                //_survey1IsCalculating = false;
                //calcInProcess = false;
                break;
            }
        }
        /// <summary>
        /// calculate the second survey
        /// </summary>
        /// <param name="arg"></param>
        private void OnRtSecondSurvey(object arg)
        {
            Console.WriteLine("2: onrtdata");

            while (true)
            {
                lock (locker)
                {
                    if (_survey1IsCalculating || _survey2IsCalculating || calcInProcess)
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    firstSurvey = false;  // calculate second survey 
                    _survey2IsCalculating = true;
                }

                Console.WriteLine("2: begin");

                string description = null;
                description = (string)cbSvyInput2.SelectedItem;
                double minDep = 0.0;
                double maxDep = 0.0;

                //fgSurvey2.Clear(ClearFlags.Content, 1, 1, fgSurvey2.Rows.Count - 1, fgSurvey2.Cols.Count - 1);

                List<SurveyCorrectionData> origList = new List<SurveyCorrectionData>();
                foreach (SurveyCorrectionData surveyData in surveyList2)
                    origList.Add(surveyData.DeepCopy());

                if (surveyList2 != null)
                    surveyList2.Clear();

                SurveyCalc2.DeflectionDesc = SurveyCalc2.ToolfaceDesc = "";
                if (tbSvyToolfaceRec.SelectedItem != null) SurveyCalc2.ToolfaceRec = (string)tbSvyToolfaceRec.SelectedItem;
                if (cbSvyToolface.SelectedItem != null) SurveyCalc2.ToolfaceDesc = (string)cbSvyToolface.SelectedItem;
                if (tbSvyDeflecRec.SelectedItem != null) SurveyCalc2.DeflectionRec = (string)tbSvyDeflecRec.SelectedItem;
                if (cbSvyDeflec.SelectedItem != null) SurveyCalc2.DeflectionDesc = (string)cbSvyDeflec.SelectedItem;
                if (comboBoxHoleSize.SelectedItem != null) SurveyCalc2.HoleSizeDesc = (string)comboBoxHoleSize.SelectedItem;
                SurveyCalc2.arg.RSS = IsGeoPilot || IsRegulus;
                string tfDesc = cbSvyTFDesc2.Text;
                
                SurveyCalc2.GetDepthInfoFromSurvey(2, m_sWell, m_Run, description, tfDesc, false, ref minDep, ref maxDep);

                for (int i = 0, j = 0; i < surveyList2.Count && j < origList.Count; )
                {
                    SurveyCorrectionData curr = surveyList2[i];
                    SurveyCorrectionData orig = origList[j];

                    if (curr.Time.Equals(orig.Time))
                    {
                        surveyList2[i] = orig;

                        i++;
                        j++;
                    }
                    else if (curr.Time > orig.Time)// current list is missing a point
                        j++;
                    else if (curr.Time < orig.Time)// is a new point
                        i++;
                }

                tbSvyStart2.Text = minDep.ToString("0.00");  //start depth 
                tbSvyEnd2.Text = maxDep.ToString("0.00");  //end depth
                if (minDep <= maxDep)
                {
                    if (MaxBHAToolType == ToolType.GEOPILOT)
                    {
                        CheckSurveyDeflectionData(fgSurvey2, 2);      // check deflection data
                    }
                    RunCalculation(true);
                }
                //_survey2IsCalculating = false;
                //calcInProcess = false;
                break;
            }
        }

        #endregion

        # region Extend Survey Grid Control
        private void btnExtend_Click(object sender, EventArgs e)
        {
            ShowSurveyParameters();
        }

        private void tabSurveys_DoubleClick(object sender, EventArgs e)
        {
            ShowSurveyParameters();
        }

        private void rbSingleHole_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSingleHole.Checked == false)
            {
                tbSingleHz.Enabled = false;
                fgHole.Enabled = true;
                fgHole.BackColor = Color.White;
                fgHole.ForeColor = Color.Black;
            }
            else
            {
                tbSingleHz.Enabled = true;
                fgHole.Enabled = false;
                fgHole.BackColor = SystemColors.Control;
                fgHole.ForeColor = Color.Gray;
            }
        }

        private void splitter2_DoubleClick(object sender, EventArgs e)
        {
            plConfig.Height = _configPanelHeight;
        }

        private void splitter2_SplitterMoved(object sender, SplitterEventArgs e)
        {
            if (plConfig.Height > _configPanelHeight)
                plConfig.Height = _configPanelHeight;
        }

        private void label6_DoubleClick(object sender, EventArgs e)
        {
            DlgAbout dlg = new DlgAbout();
            dlg.ShowDialog(this);
        }

        private void fgSurvey1_DoubleClick(object sender, EventArgs e)
        {
            ShowSurveyParameters();
        }

        private void rbtnStandard_CheckedChanged(object sender, EventArgs e)
        {
            RestrainControlErrorFlag();
            if (rbtnAdvance.Checked)
            {
                rbSingleSurvey.Enabled = true;
                rbDualSurvey.Enabled = true;
                cbHoleSize.Enabled = true;
            }
            else
            {
                rbSingleSurvey.Checked = true;
                rbSingleSurvey.Enabled = false;
                rbDualSurvey.Enabled = false;
                cbHoleSize.Enabled = false;
                cbHoleSize.Checked = false;
                cbSvyInput2.Enabled = false;
                cbSvyOutput2.Enabled = false;
                cbSvySensor2.Enabled = false;
                tbSvyBit2.Enabled = false;
                tbSvyStart2.Enabled = false;
                tbSvyEnd2.Enabled = false;
            }
            tsbReport.Enabled = false;
            menuReport.Enabled = false;
            //fgSurvey1.Clear();
            //fgSurvey2.Clear();
            ReloadDrillString();
        }

        private void tbSvyStart2_TextChanged(object sender, EventArgs e)
        {
            ValidateStartEnd2(false);
        }

        private void tbSvyEnd2_TextChanged(object sender, EventArgs e)
        {
            ValidateStartEnd2(false);
        }

        private void tbSvyStart_TextChanged(object sender, EventArgs e)
        {
            ValidateStartEnd(false);
        }

        private void tbSvyEnd_TextChanged(object sender, EventArgs e)
        {
            ValidateStartEnd(false);
        }

        private void tbSingleHz_TextChanged(object sender, EventArgs e)
        {
            ValidateDecimal(tbSingleHz);
        }

        private void tbMud_TextChanged(object sender, EventArgs e)
        {
            ValidateDecimal(tbMud);
        }

        private void tbSvyBit1_TextChanged(object sender, EventArgs e)
        {
            ValidateDecimal(tbSvyBit1);
        }

        private void tbSvyBit2_TextChanged(object sender, EventArgs e)
        {
            ValidateDecimal(tbSvyBit2);
        }

        private void cbSvyOutput1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateNull(cbSvyOutput1);
        }

        private void cbSvyInput2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateNull(cbSvyInput2);

            ValidateSurvey(2);
        }

        private void cbSvyToolface_EnabledChanged(object sender, EventArgs e)
        {
            SetError_ErrorProvider(cbSvyToolface, "");
        }

        private void cbSvyDeflec_EnabledChanged(object sender, EventArgs e)
        {
            SetError_ErrorProvider(cbSvyDeflec, "");
        }


        private void cbSvyOutput2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateNull(cbSvyOutput2);
        }

        private void cbSvyInput1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateNull(cbSvyInput1);

            ValidateSurvey(1);
        }

        private void menuSetRTParameters_Click(object sender, EventArgs e)
        {
            SetRealTimeParameters();
        }

        public static int callnum = 0;
        private void ValidateSurvey(int index)
        {
            List<SurveyCorrectionData> list;
            Label lb;

            if (index == 1)
            {
                list = surveyList1;
                lb = lbWarning1;
            }
            else if (index == 2)
            {
                list = surveyList2;
                lb = lbWarning2;
            }
            else
                return;

            if (list != null)
                lb.Visible = list.Count < 2;
        }
        private void ValidateDecimal(Control control)
        {
            Regex rg = new Regex(@"^\d+(\.\d+)?$");
            if (control.Enabled && !rg.Match(control.Text).Success)
            {
                SetError_ErrorProvider(control, "Please input correct number");
                _validateResult = false;
            }
            else
            {
                SetError_ErrorProvider(control, "");
            }
        }
        private void ValidateNull(Control control)
        {
            if (control.Enabled && control.Text == "")
            {
                SetError_ErrorProvider(control, "Please select a correct description");
                _validateResult = false;
            }
            else
            {
                SetError_ErrorProvider(control, "");
            }
        }
        private void ValidateStartEnd(bool IsRealTime)
        {
            //don't validate in real time calculation
            if (IsRealTime) return;

            if (tbSvyStart.Enabled == false) return;
            // validate start depth control
            ValidateDecimal(tbSvyStart);
            // validate end depth control
            ValidateDecimal(tbSvyEnd);
            // validate the value
            try
            {
                double start = Convert.ToDouble(tbSvyStart.Text);
                double end = Convert.ToDouble(tbSvyEnd.Text);
                if (start >= end)
                {
                    _validateResult = false;
                    SetError_ErrorProvider(tbSvyStart, "End depth must be larger than start depth.");
                    SetError_ErrorProvider(tbSvyEnd, "End depth must be larger than start depth.");
                    callnum++;
                }
            }
            catch
            {
                ;
            }
        }
        private void ValidateStartEnd2(bool IsRealTime)
        {
            //don't validate in real time calculation
            if (IsRealTime) return;

            if (tbSvyStart2.Enabled == false)
                return;
            // validate start depth control
            ValidateDecimal(tbSvyStart2);
            // validate end depth control
            ValidateDecimal(tbSvyEnd2);
            // validate the value
            try
            {
                double start = Convert.ToDouble(tbSvyStart2.Text);
                double end = Convert.ToDouble(tbSvyEnd2.Text);
                if (start >= end)
                {
                    _validateResult = false;
                    SetError_ErrorProvider(tbSvyStart2, "End depth must be larger than start depth.");
                    SetError_ErrorProvider(tbSvyEnd2, "End depth must be larger than start depth.");
                    callnum++;
                }
            }
            catch
            {
                ;
            }
        }
        bool _validateResult = true;

        private bool ValidateParameters(bool IsRealTime)
        {
            _validateResult = true;
            // general information
            ValidateNull(cbWell);
            ValidateNull(cbRun);
            ValidateNull(cbDesc);
            if (_validateResult == false)
                return false;
            // Survye parameters
            if (gbSurvey.Enabled)
            {
                if (rbtnAdvance.Checked)
                {
                    if (cbHoleSize.Checked)
                    {
                        ValidateNull(comboBoxHoleSize);
                    }
                    if (rbDualSurvey.Checked)
                    {
                        ValidateNull(cbSvyInput2);
                        ValidateNull(cbSvyOutput2);
                        ValidateDecimal(tbSvyBit2);
                        ValidateStartEnd2(IsRealTime);
                    }
                }
                ValidateNull(cbSvyInput1);
                ValidateNull(cbSvyOutput1);
                ValidateDecimal(tbSvyBit1);

                ValidateStartEnd(IsRealTime);
            }
            // geometry data
            if (gbGeometry.Enabled)
            {
                if (rbSingleHole.Checked)
                {
                    ValidateDecimal(tbSingleHz);
                }
                ValidateDecimal(tbMud);
            }
            return _validateResult;
        }
        private bool ValidateGeometry()
        {
            if (!UpdateBHAConfig())
            {
                return false;
            }

            List<string> errors, warnings;
            if (!bm.ValidateBHAComponents(out errors, out warnings))
            {
                string msg = "";
                foreach (string err in errors)
                    msg += err + "\n";

                MessageBox.Show(msg, "Invalid BHA Configuration", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_containsBit == false)
            {
                MessageBox.Show("Sag Correction does not support drillstrings without a bit.", "Missing Bit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (MaxBHAToolType == ToolType.VPILOT && string.IsNullOrEmpty(_vPilotGUID))
            {
                MessageBox.Show("MaxBHA can't run in V-Pilot mode without a V-Pilot component.", "Missing V-Pilot", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (MaxBHAToolType == ToolType.EZPILOT && _containsEZPilot == false)
            {
                MessageBox.Show("MaxBHA can't run in EZ-Pilot mode without an EZ-Pilot component.", "Missing EZ-Pilot", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string padWarning = "";
            for (int i = 0; i < bm.NumStab; i++)
            {
                Stabilizer stb = bm.GetStablizer(i);
                if (stb.IsPad())
                {
                    double maxPad = 0.0;
                    if (bm.ValidatePadThickness(out stb, out maxPad) == false)
                    {
                        padWarning += "Pad at " + (stb.bitDistance * m_utDepth).ToString("0.000") + " " + GetUnitName("Depth") + " exceeds recommended pad thickness! " + (stb.gauge * m_utDiameter).ToString("0.0000") + " " + GetUnitName("Bit diameter") + " > " + (maxPad * m_utDiameter).ToString("0.0000") + " " + GetUnitName("Bit diameter") + "\n";
                    }
                }
            }
            if (padWarning.Length > 0)
            {
                MessageBox.Show(padWarning, "Potential Problem with Pad Thickness!");
            }

            if (MaxBHAToolType != ToolType.EZPILOT)	//!rst)
            {
                if (IsRotary)
                {
                    bool bPad = false;
                    for (int i = 0; i < bm.NumStab; i++)
                    {
                        if ((bm.GetStablizer(i).stbType == StbType.STAB_HSide || bm.GetStablizer(i).stbType == StbType.STAB_LSide) && !bm.GetStablizer(i).bearing)
                            bPad = true;
                    }
                    if (bm.NumBend > 0 || bPad)
                    {
                        MessageBox.Show("Can't perform force analysis at rotary mode!", "Force Analysis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            else
            {
                var padconfig = bm.EZPilot.GetPadConfiguration();
                if (padconfig == EZPilotModel.PadConfiguration.None)
                {
                    MessageBox.Show("Error! Invalid RST Model!", "RST", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }
        private bool ValidateAndSetParametersRT(ref string message)
        {
            message = "";
            //check and set survey input and output
            //First survey input
            if (cbWell.Text != m_adiDB.CurrentWell)
            {
                if (message == null)
                {
                    message = "The well is not the current well.";
                }
                else
                {
                    message = message + "\n\r" + "The well is not the current well.";
                }
            }
            if (cbRun.Text != m_adiDB.CurrentRun)
            {
                if (message == null)
                {
                    message = "The run is not the current run.";
                }
                else
                {
                    message = message + "\n\r" + "The run is not the current run.";
                }
            }
            if (cbDesc.Text != "Drillstring")
            {
                if (message == null)
                {
                    message = "The description must be Drillstring.";
                }
                else
                {
                    message = message + "\n\r" + "The description must be Drillstring.";
                }
            }
            // alfred - survey description can be anything
            //if (cbSvyInput1.Text != Constants.Parameters.RTInputRecordFirst)
            //{
            //    if (message == null)
            //    {
            //        message = "Input description of first survey is not \"" + Constants.Parameters.RTInputRecordFirst + "\"";
            //    }
            //    else
            //    {
            //        message = message + "\n\r" + "Input description is not \"" + Constants.Parameters.RTInputRecordFirst + "\"";
            //    }
            //}
            //if (rbDualSurvey.Checked && cbSvyInput2.Text != Constants.Parameters.RTInputRecordSecond)
            //{
            //    if (message == null)
            //    {
            //        message = "Input description of second survey is not \"" + Constants.Parameters.RTInputRecordSecond + "\"";
            //    }
            //    else
            //    {
            //        message = message + "\n\r" + "Input description is not \"" + Constants.Parameters.RTInputRecordSecond + "\"";
            //    }
            //}
            return (message == "");
        }

        private void RestrainControlErrorFlag()
        {
            SetError_ErrorProvider(comboBoxHoleSize, "");
            SetError_ErrorProvider(cbSvyInput2, "");
            SetError_ErrorProvider(cbSvyOutput2, "");
            SetError_ErrorProvider(tbSvyBit2, "");
            SetError_ErrorProvider(cbSvyInput1, "");
            SetError_ErrorProvider(cbSvyOutput1, "");
            SetError_ErrorProvider(tbSvyBit1, "");
            SetError_ErrorProvider(tbSingleHz, "");
            SetError_ErrorProvider(tbMud, "");
            SetError_ErrorProvider(tbSvyStart, "");
            SetError_ErrorProvider(tbSvyEnd, "");
            SetError_ErrorProvider(tbSvyStart2, "");
            SetError_ErrorProvider(tbSvyEnd2, "");
        }

        #endregion

        #region Interface Control
        public void ClearAll()
        {
            //TODO
            tbSvyBit1.TextChanged -= tbSvyBit1_TextChanged;
            tbSvyBit2.TextChanged -= tbSvyBit2_TextChanged;
            tbSvyStart.TextChanged -= tbSvyStart_TextChanged;
            tbSvyEnd.TextChanged -= tbSvyEnd_TextChanged;
            tbSvyStart2.TextChanged -= tbSvyStart2_TextChanged;
            tbSvyEnd2.TextChanged -= tbSvyEnd2_TextChanged;
            cbSvyInput1.SelectedIndexChanged -= cbSvyInput1_SelectedIndexChanged;
            cbSvyOutput1.SelectedIndexChanged -= cbSvyOutput1_SelectedIndexChanged;
            cbSvyInput2.SelectedIndexChanged -= cbSvyInput2_SelectedIndexChanged;
            cbSvyOutput2.SelectedIndexChanged -= cbSvyOutput2_SelectedIndexChanged;

            cbSvyInput1.Text = "";
            cbSvyInput2.Text = "";
            cbSvyOutput1.Text = "";
            cbSvyOutput2.Text = "";
            tbSvyBit1.Text = "";
            tbSvyBit2.Text = "";

            cbSvyDeflec.Text = "";
            cbSvyToolface.Text = "";
            //tbSvyDeflecRec.Text = "";
            tbSvyStart.Clear();
            tbSvyEnd.Clear();
            tbSvyStart2.Clear();
            tbSvyEnd2.Clear();
            ClearSchematic();
            fgSurvey1.Clear(ClearFlags.Content, 1, 1, fgSurvey1.Rows.Count - 1, fgSurvey1.Cols.Count - 1);
            fgSurvey2.Clear(ClearFlags.Content, 1, 1, fgSurvey2.Rows.Count - 1, fgSurvey2.Cols.Count - 1);
            fgResultChart.ClearAll();

            //clear combo box
            cbSvyInput1.Items.Clear();
            cbSvyOutput1.Items.Clear();
            cbSvySensor1.Items.Clear();
            cbSvyInput2.Items.Clear();
            cbSvyOutput2.Items.Clear();
            cbSvySensor2.Items.Clear();


            //
            tbSvyBit1.TextChanged += new EventHandler(tbSvyBit1_TextChanged);
            tbSvyBit2.TextChanged += new EventHandler(tbSvyBit2_TextChanged);
            tbSvyStart.TextChanged += new EventHandler(tbSvyStart_TextChanged);
            tbSvyEnd.TextChanged += new EventHandler(tbSvyEnd_TextChanged);
            tbSvyStart2.TextChanged += new EventHandler(tbSvyStart2_TextChanged);
            tbSvyEnd2.TextChanged += new EventHandler(tbSvyEnd2_TextChanged);
            cbSvyInput1.SelectedIndexChanged += cbSvyInput1_SelectedIndexChanged;
            cbSvyOutput1.SelectedIndexChanged -= cbSvyOutput1_SelectedIndexChanged;
            cbSvyInput2.SelectedIndexChanged += cbSvyInput2_SelectedIndexChanged;
            cbSvyOutput2.SelectedIndexChanged -= cbSvyOutput2_SelectedIndexChanged;
        }
        private void EnableConfigPanelRT(bool enabled)
        {
            gbOption.Enabled =
            gbGeneral.Enabled =
            gbDrillstringType.Enabled =
            gbSurvey.Enabled =
            gbGeometry.Enabled =
            gbTimeLimit.Enabled = enabled;

            tsbRun.Enabled = enabled;
            tsbZoomIn.Enabled = enabled;
            tsbZoomAll.Enabled = enabled;
            tsbPan.Enabled = enabled;
            tsbZoominMain.Enabled = enabled;
            tsbZoomAllMain.Enabled = enabled;
            tsbPanMain.Enabled = enabled;
            tsbServer.Enabled = enabled;
            tsbReport.Enabled = ReportReady && enabled;
            tsbRefreshWell.Enabled = enabled;
            tsbLoadDefaultDrillstring.Enabled = enabled;
            tsbSetRTParameter.Enabled = enabled;
            menuRefreshWell.Enabled = enabled;
            menuLoadDefaultDrillstring.Enabled = enabled;
            menuSetRTParameters.Enabled = enabled;

            menuReport.Enabled = ReportReady && enabled;
            menuServer.Enabled = enabled;
            menuRun.Enabled = enabled;
        }
        private void EnableConfigPanel(bool enabled)
        {
            EnableConfigPanelRT(enabled);
            if (!menuRealtimeRun.Checked)
            {
                tsbRealtime.Enabled = enabled;
                menuRealtimeRun.Enabled = enabled;
                gbRealtime.Enabled = enabled;
            }
            //gbSurvey.Enabled = enabled;
        }
        private void EnableControlForServer(bool enabled)
        {
            EnableConfigPanelRT(enabled);
            menuRealtimeRun.Enabled = enabled;
            tsbRealtime.Enabled = enabled;
            gbRealtime.Enabled = enabled;
            tsbServer.Enabled = true;
            menuServer.Enabled = true;
        }
        private void tsbSetRTParameter_Click(object sender, EventArgs e)
        {
            SetRealTimeParameters();
        }
        #endregion Interface Control

        #region Action Methods
        private void Run()
        {
            if (!calcInProcess)
            {
                //UpdateConfigFromDrillString();
                if (ValidateGeometry() && ValidateParameters(false))
                {
                    if (chkUseDDE.Checked)
                        DDEServerLauncher.Instance.EnsureDDEServerIsRunning();
                    RunCalculation();
                }
                else
                {
                    ;// MessageBox.Show("Please input the correct parameters.");
                }
            }
            else
            {
                pbProgress.Value = 0;
                bhaCalcThread.ShutdownThreads();
                calcThread.Abort();
                firstSurvey = true;
                tsbRun.Image = global::Sag_Correction_MaxBHA.Properties.Resources.Run_Button;
                Cursor = Cursors.Default;
                bm.RestoreBHAConfig();
                EnableConfigPanel(true);
                calcInProcess = false;
            }
        }//hcontact Shichao Xu

        private void RunCalculation()
        {
            RunCalculation(false);
        }
        private void RunCalculation(bool realTime)
        {
            //ComponentToBase(); vi 121628 - unnecessary call?

            stpCalcStatus.Text = lbStatus1.Text = "";

            fgResultChart.ClearAll();

            SaveSagInfo();
            SaveModeData();

            bm.UsePseudoStab = true;
            bhaCalcThread = new BHACalcThread(m_units);
            bhaCalcThread.getOriginalBHA += new GetOrigBHA(GetOriginalBHA);
            bhaCalcThread.calcOption = calcOption;
            bhaCalcThread.toolType = MaxBHAToolType;
            bhaCalcThread.calcResults = new CalcParams(calcOption);
            bhaCalcThread.updateFlexGrid = new UpdateCalcResults(UpdateCalcResultsOnFlexGrids);
            bhaCalcThread.updateFinalResults = new UpdateCalcResults(CalcFinishNotify);

            calcOption = CalculationOption.CALC_OPT_SURVEYCORRECT;
            if (SetParamsForCalc())
            {
                int numPoints = 1;
                if (realTime)
                {
                    if (tbxNum.Enabled)
                    {
                        if (!int.TryParse(tbxNum.Text, out numPoints) || numPoints < 2)
                        {
                            tbxNum.Text = "2";
                            numPoints = 2;
                        }
                        bhaCalcThread.SurveyCalc.numToReprocess = numPoints;
                        bhaCalcThread.SurveyCalc.processAll = false;
                    }
                    else
                        bhaCalcThread.SurveyCalc.processAll = true;
                }
                else
                {
                    bhaCalcThread.SurveyCalc.processAll = true;
                }

                EnableConfigPanel(false);
                tsbRun.Enabled = true;
                SetProgessBarStyle_pbProgress(ProgressBarStyle.Blocks);
                bhaCalcThread.bhaModel = bm;
                calcThread = new Thread(new ThreadStart(bhaCalcThread.CalcModel));
                calcThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
                calcThread.CurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
                calcThread.Start();
                calcInProcess = true;
                tsbRun.Image = global::Sag_Correction_MaxBHA.Properties.Resources.Stop_Button;
                Cursor = Cursors.WaitCursor;
            }
        }
        private void SelectServer()
        {
            //if (!Connect(m_sServer)) return;
            string adiServer = m_sServer;
            Sperry.NetInsiteWrapper.AdiServerSelect(out adiServer);

            if (adiServer == "") return;
            m_sServer = adiServer;

            ConnectServer();
        }
        private void ReloadADIData()
        {
            loading = true;

            if (!m_adiDB.IsConnected()) return;
            /*TODO replace
            Array wells; 
            wells = m_Connection.ListOfWellsGiven(-1, null, null) as Array;
             */
            List<string> wellList = m_adiDB.QueryWellList();
            if (wellList != null)
            {
                // order the well, put the current well on the top
                ArrayList wellstemp = new ArrayList(wellList);
                wellstemp.Sort();
                //cbWell.Items.Clear();
                cbWell.DataSource = wellstemp;
                cbWell.Text = m_sWell;
                m_sWell = cbWell.Text;
            }

            //TODO replace Array runs = m_Connection.ListOfRunsGiven(cbWell.Text, "Drillstring", null) as Array;
            List<string> runList = m_adiDB.QueryRunList(cbWell.Text, "Drillstring", false);
            if (runList != null) cbRun.DataSource = runList;
            //short r = m_Run;
            cbRun.Text = Constants.GetRunFromInt(m_Run);
            if (cbRun.Text != "")
                m_Run = Convert.ToInt16(cbRun.Text);

            //Array descs = m_Connection.ListOfDescriptionsGiven(m_sWell, r, "DrillString") as Array;
            List<string> descList = m_adiDB.QueryRecDesc(cbWell.Text, cbRun.Text, "Drillstring");
            if (descList != null) cbDesc.DataSource = descList;

            cbDesc.Text = m_sDescription;
            m_sDescription = cbDesc.Text;

            if (m_sWell != "")
            {
                SetProgessBarStyle_pbProgress(ProgressBarStyle.Marquee);
                pictureCircle.Visible = true;
                pictureCircle.Left = plSchematic.Width / 2 - pictureCircle.Width / 2;
                pictureCircle.Top = plSchematic.Height / 2 - pictureCircle.Height / 2;

                if (geoControl.IsOpen) geoControl.Close();
                _needLoadFromADI = true;
                Thread thread = new Thread(new ThreadStart(LoadDataEx));
                thread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
                thread.Start();
            }

        }
        private void ConnectServer()
        {
            bm = new ComplexModel(_dde);
            bm.CalcEvent += new GenericBHAModel.ComplexModel.CalcEventHandler(Model_CalcEvent);

            if (Connect(m_sServer))
            {
                stpServer.Text = m_sServer;
                stpUnit.Text = m_adiDB.UnitSetName;

            }
            else
            {
                stpServer.Text = "NONE";
                stpUnit.Text = "Default";
            }

            SetDefaultBHA();
            bm.SaveBHAConfig();

            if (Connected)
            {
                #region init flexgrid columns

                lblSingleHoleSize.Text = "Hole Size (" + GetUnitName("Bit diameter") + ")";
                lbMudWeight.Text = "Mud Wt. (" + GetUnitName("Mud density") + ")";

                fgHole.Cols["Depth"].Caption = "Dist (" + m_units[Constants.Units.Length].ShortName + ")";
                fgHole.Cols["Gauge"].Caption = "Hole (" + m_units[Constants.Units.BitDiameter].ShortName + ")";
                //fgHole.Cols["WOB"].Caption = "Hole (" + m_units[Constants.Units.HookWeights].ShortName + ")";
                #endregion
            }

            tabSurveys.TabPages.Remove(tabSurvey2);

            FillOptions();
            InitTabOptions();

            if (Connected)
            {
                m_sWell = m_adiDB.CurrentWell;
                m_Run = Convert.ToInt16(m_adiDB.CurrentRun);
                m_sDescription = Constants.DrillStringDesc; ;
                ClearAll();
                ReloadADIData();
            }

            EnableControlForServer(true);
        }
        private void ClearSchematic()
        {
            bhaConfig.ClearAll();
            bhaConfig.Refresh();
        }
        private void PrintReport()
        {
            if (!resultReady) return;

            frmPrint printDlg = new frmPrint(this, rbtnStandard.Checked);
            printDlg.ShowDialog();
        }
        private void SetDefaultGeneral()
        {
            //1. well/run/discription
            if (m_adiDB.CurrentWell != "")
            {
                cbWell.Text = m_adiDB.CurrentWell;
                if (m_adiDB.CurrentRun != "")
                {
                    cbRun.Text = m_adiDB.CurrentRun;
                    if (DescriptionExisted(m_sWell, m_Run, Constants.DrillStringRecord, Constants.DrillStringDesc))
                    {
                        cbDesc.Text = Constants.DrillStringDesc;
                    }
                    else
                    {
                        MessageBox.Show("There is no description \"Drillstring\" in record \"Drillstring\".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }
        private void SetRTParameters()
        {
            // alfred - survey description can be anything
            //set parameters for real time calculation 
            // input and output
            if (DescriptionExisted(m_sWell, m_Run, Constants.SurveyRecord.Survey, Constants.Parameters.RTInputRecordFirst))
            {
                cbSvyInput1.Text = Constants.Parameters.RTInputRecordFirst;
                cbSvyInput1_SelectionChangeCommitted(new object(), new System.EventArgs());
            }
            //else
            //{
            //    MessageBox.Show("There is no description \"" + Constants.Parameters.RTInputRecordFirst + "\" in record \"Survey\".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            if (rbDualSurvey.Checked)
            {
                if (DescriptionExisted(m_sWell, m_Run, Constants.SurveyRecord.Survey, Constants.Parameters.RTInputRecordSecond))
                {
                    cbSvyInput2.Text = Constants.Parameters.RTInputRecordSecond;
                    cbSvyInput2_SelectionChangeCommitted(new object(), new System.EventArgs());
                }
                //else
                //{
                //    MessageBox.Show("There is no description \"" + Constants.Parameters.RTInputRecordSecond + "\" in record \"Survey\".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    return;
                //}
            }
        }
        private void SetRealTimeParameters()
        {
            if ((cbWell.Text == m_adiDB.CurrentWell) &&
                (cbRun.Text == m_adiDB.CurrentRun) &&
                (cbDesc.Text == Constants.DrillStringDesc))
            {
                SetRTParameters();
            }
            //SetRTParameters();
            else
            {
                _needSetRTParameters = true;
                SetDefaultGeneral();
            }
        }
        private void TerminateRoutine()
        {
            // Do whatever you need to do to handle System Manager shutting down or when System Manager is asking this app to shut down
            IControlProcess.PostMessageByProcessName(IControlProcess.ErrorLevel.Warning, "IXO server is shutting down since INSITE is shutting down...", "IxoServer");
            //DialogResult result = MessageBox.Show("INSITE is shutting down, the application will be closed", " Server Shut Down Message", MessageBoxButtons.YesNo);
            //if (result == System.Windows.Forms.DialogResult.Yes)
            //{
            Application.Exit();
            //}
        }
        private void ShowSurveyParameters()
        {
            if (plConfig.Height == 0)
            {
                plConfig.Height = _configPanelHeight;
                btnExtend.ImageIndex = 0;
                tsbSurveyParameters.Checked = true;
                menuConfigPanel.Checked = true;
            }
            else
            {
                plConfig.Height = 0;
                btnExtend.ImageIndex = 1;
                tsbSurveyParameters.Checked = false;
                menuConfigPanel.Checked = false;
            }
        }
        private void LoadDefaultDrillstring()
        {
            ClearAll();
            if (!m_adiDB.IsConnected())
            {
                Connect(m_sServer);
            }
            if (m_adiDB.IsConnected())
            {
                m_sWell = m_adiDB.CurrentWell;
                m_Run = Convert.ToInt16(m_adiDB.CurrentRun);
                m_sDescription = Constants.DrillStringDesc;
                ReloadADIData();
            }
        }
        private void RefreshWell()
        {
            //Refresh well from ADI 
            cbWell.SelectedIndexChanged -= cbWell_SelectedIndexChanged;
            m_adiDB.Disconnect();
            m_adiDB.Initialize(m_sServer, true);
            if (m_adiDB.IsConnected())
            {
                List<string> wellList = m_adiDB.QueryWellList();
                if (wellList != null)
                {
                    // order the well, put the current well on the top
                    ArrayList wellstemp = new ArrayList(wellList);
                    wellstemp.Sort();
                    //cbWell.Items.Clear();
                    cbWell.DataSource = wellstemp;
                }
                cbWell.Text = m_sWell;
                if (m_sWell == "")
                    cbWell.SelectedIndex = -1;
                cbRun.Refresh();
            }
            cbWell.SelectedIndexChanged += new EventHandler(cbWell_SelectedIndexChanged);
        }
        private void ZoomInResultChart()
        {
            if (tsbZoominMain.Checked)
            {
                fgResultChart.Mode = FlexGraphControl.ZOOMMODE.NONE;
                tsbZoominMain.Checked = false;
                tsbPanMain.Checked = false;
                tsbZoomIn.Checked = false;
                menuZoomIn.Checked = false;
            }
            else
            {
                fgResultChart.Mode = FlexGraphControl.ZOOMMODE.ZOOM;
                tsbZoominMain.Checked = true;
                tsbPanMain.Checked = false;
                tsbZoomIn.Checked = true;
                tsbPan.Checked = false;
                menuZoomIn.Checked = true;
                menuPan.Checked = false;
            }
        }
        private void ZoomAllResultChart()
        {
            UpdateChartResult(fgResultChart);
        }
        private void PanResultChart()
        {
            if (tsbPanMain.Checked)
            {
                fgResultChart.Mode = FlexGraphControl.ZOOMMODE.NONE;
                tsbPanMain.Checked = false;
                tsbPan.Checked = false;
                menuPan.Checked = false;
            }
            else
            {
                fgResultChart.Mode = FlexGraphControl.ZOOMMODE.PAN;
                tsbZoominMain.Checked = false;
                tsbPanMain.Checked = true;
                tsbZoomIn.Checked = false;
                tsbPan.Checked = true;
                menuPan.Checked = true;
                menuZoomIn.Checked = false;
            }
        }
        private void SaveSagInfo()
        {
            AdiDataSet ds = null;
            AdiEditBagData bag = null;

            string sagDesc1 = cbSvyInput1.Text;
            string sagDesc2 = cbSvyInput2.Text;

            try
            {
                AdiRecord.OpenMode openmode = AdiRecord.OpenMode.Write | AdiRecord.OpenMode.Create | AdiRecord.OpenMode.NoTruncate;
                AdiDataSet.DataSetWriteMode writemode = AdiDataSet.DataSetWriteMode.StoreData;

                ds = new AdiDataSet(m_adiDB, "SAG Info", "", openmode, false, false, false);
                ds.WriteMode = writemode;
                ds.Well = m_sWell;
                ds.Run = m_adiDB.ConvertToRunAlias(m_Run);
                ds.RealTimeMode = false;
                ds.BagDataMode = true;
                ds.DescriptionFlag = false;

                ds.Open();
                if (ds.IsOpen)
                {
                    bag = new AdiEditBagData(ds, AdiRecord.OpenMode.Write);

                    string varName1 = "SAG Source Desc";
                    string varName2 = "SAG Src Desc 2";

                    AdiVariable adiVar1 = new AdiVariable();
                    AdiVariable adiVar2 = new AdiVariable();

                    if (m_adiDB.QueryVarInfo(varName1, adiVar1) == false)
                        return;
                    if (m_adiDB.QueryVarInfo(varName2, adiVar2) == false)
                        return;

                    AdiVarInfo varInfo1 = new AdiVarInfo(varName1, adiVar1.UnitOptionShortName, adiVar1.VarType);
                    AdiVarInfo varInfo2 = new AdiVarInfo(varName2, adiVar2.UnitOptionShortName, adiVar2.VarType);

                    bag.RemoveAllVariables();
                    bag.AddVariables(new AdiVarInfo[] { varInfo1, varInfo2 });

                    bag.Open();
                    if (bag.IsOpen)
                    {
                        bag.PutVariantValue(sagDesc1, 0, 0);
                        bag.PutVariantValue(sagDesc2, 1, 0);
                        bag.Write();
                    }
                }
            }
            catch
            {

            }
            finally
            {
                if (bag != null)
                {
                    bag.RemoveAllVariables();
                    bag.Dispose();
                }

                if (ds != null)
                {
                    ds.Dispose();
                }
            }
        }
        #endregion

        #region Delegate for interface operation from other thread

        private void SetProgessBarStyle_pbProgress(ProgressBarStyle style)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    SetProgressBarStyle setProgress = new SetProgressBarStyle(SetProgessBarStyle_pbProgress);
                    this.Invoke(setProgress, new object[] { style });
                }
                else
                {
                    pbProgress.Style = style;
                }
            }
            catch (Exception)
            {
                ;
            }
        }
        private void SetError_ErrorProvider(Control control, string message)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    SetError setError = new SetError(SetError_ErrorProvider);
                    this.Invoke(setError, new object[] { control, message });
                }
                else
                {
                    errorProvider.SetError(control, message);
                }
            }
            catch (Exception)
            {
                ;
            }
        }

        #endregion

        private void tbxNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsNumber(e.KeyChar))
                e.Handled = true;
        }

        private void chkReprocessAll_CheckedChanged(object sender, EventArgs e)
        {
            tbxNum.Enabled = !chkReprocessAll.Checked;
        }

        private void cbDDEMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bm != null && bm.Regulus != null && bm.Regulus.ModelConfig != null)
            {
                // Set DDEMode = 1 for index 0, DDEMode = 2 for index 1, etc.
                if (cbDDEMode.SelectedIndex + 1 == 1) {
                    bm.Regulus.ModelConfig.DDEMode = "NonLinear";
                } 
                else if (cbDDEMode.SelectedIndex + 1 == 2) 
                {
                    bm.Regulus.ModelConfig.DDEMode = "LinearV2";
                } 
                else 
                {
                    bm.Regulus.ModelConfig.DDEMode = "LinearV3";
                }
                  //  bm.Regulus.ModelConfig.DDEMode = cbDDEMode.Text;// (cbDDEMode.SelectedIndex + 1).ToString();
            }
         /*   LinearV1
LinearV2
NonLinear
LinearV3*/
        }

        private void chkUseDDE_CheckedChanged(object sender, EventArgs e)
        {
            cbDDEMode.Enabled = chkUseDDE.Checked;
            cbBorehole.Visible = chkUseDDE.Checked;
            if (chkUseDDE.Checked)
            {
                if (cbBorehole.Items.Count > 0)
                    cbBorehole.SelectedIndex = 0;
            }
            UpdateBoreholeString();
        }
    }
    public delegate void SetProgressBarStyle(ProgressBarStyle style);
    public delegate void SetError(Control control, string message);
}
