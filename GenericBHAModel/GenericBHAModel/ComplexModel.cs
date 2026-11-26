using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Net.Http;
using GenericBHAModel.DDE;
using Newtonsoft.Json;

namespace GenericBHAModel
{
    /// <summary>
    /// BHAToolType enum
    /// </summary>
    public enum BHAToolType : int
    {
        None = -1,
        Motor = 0,
        GeoPilot = 1,
        EZPilot = 2,
        VPilot = 3,
        Rotary = 4,
        Regulus = 5
    }
    public enum CalculationResult
    {
        Success,
        NoSolution,
        Error,
    }

    public class ComplexModel : IModel
    {
        #region Fields and Properties

        public delegate void CalcEventHandler(BHAModelEventArgs e);
        public event CalcEventHandler CalcEvent;
        public const double INVALID = -999.25;

        private HttpClient _client;
        public HttpClient MatClient { get { return _client; } }


        internal BHAModel _model;
        public BHAModel GeneralModel { get { return _model; } }
        [JsonIgnore]
        public EZPilotModel EZPilot { get; private set; }
        public GeoPilotModel GeoPilot { get; private set; }
        public MotorModel Motor { get; private set; }
        public VPilotModel VPilot { get; private set; }
        [JsonIgnore]
        public DDEModel Regulus { get; private set; }
        public WhirlModel Whirl { get; private set; }
        private const string LoggingEnvVar = "Lubinski_Logging";
        private static bool? _shouldLog;

        /// <summary>
        /// Gets or sets a deep copy of the BHA component list.
        /// </summary>
        public List<BaseItem> BHAComponents
        {
            get
            {
                List<BaseItem> list = new List<BaseItem>();
                foreach (BaseItem i in _model._bhaComponents)
                    list.Add(i.Duplicate());

                return list;
            }
            set
            {
                _model._bhaComponents.Clear();

                List<BaseItem> list = new List<BaseItem>();
                foreach (BaseItem it in value)
                    list.Add(it.Duplicate());

                _model._bhaComponents = list;
                _model.UpdateBHAItemIndex();
            }
        }

        /// <summary>
        /// Gets a deep copy of the original BHA component list.
        /// </summary>
        public List<BaseItem> OrigBHAComponents
        {
            get
            {
                List<BaseItem> list = new List<BaseItem>();
                foreach (BaseItem it in _model.GetOrigConfig())
                    list.Add(it.Duplicate());

                return list;
            }
        }

        private BHAToolType toolType = BHAToolType.None;
        /// <summary>
        /// The BHA tool type.
        /// </summary>
        public BHAToolType ToolType
        {
            get
            {
                return toolType;
            }
            set
            {
                toolType = value;

            }
        }

        public List<HoleConfigData> HoleSizes
        {
            get { return _model.HoleSizes; }
            set { _model.HoleSizes = value; }
        }
        /// <summary>
        /// The hole diameter at the bit. (in)
        /// </summary>
        public double HoleSize
        {
            get { return _model.HoleSize; }
            set
            {
                if (_model.HoleSizes.Count == 0)
                {
                    HoleConfigData h = new HoleConfigData();
                    h.gauge = value;
                    h.wob = 10000;
                    h.Length = 350;
                    _model.HoleSizes.Add(h);
                }
                else
                {
                    HoleConfigData h = _model.holeSizeConfig[0];
                    h.gauge = value;
                }
            }
        }
        /// <summary>
        /// Gets the largest hole diameter along the BHA. (in)
        /// </summary>
        public double LargestHoleSize
        {
            get { return _model.MaxHoleSize; }
        }
        /// <summary>
        /// The WOB at the bit. (in)
        /// </summary>
        public double WOB
        {
            get { return _model.WOB; }
            set
            {
                if (_model.HoleSizes.Count == 0)
                {
                    HoleConfigData h = new HoleConfigData();
                    h.gauge = 0.0;
                    h.wob = value;
                    h.Length = 350;
                    _model.HoleSizes.Add(h);
                }
                else
                {
                    HoleConfigData h = _model.HoleSizes[0];
                    h.wob = value;
                }
            }
        }
        /// <summary>
        /// The dogleg severity of the hole. (deg per 100 ft)
        /// </summary>
        public double DoglegSeverity
        {
            get { return _model.DoglegSeverity; }
            set { _model.DoglegSeverity = value; }
        }
        /// <summary>
        /// Gets the build rate result. (deg per 100 ft)
        /// </summary>
        public double BuildRate
        {
            get;
            internal set;
        }
        /// <summary>
        /// Gets the low side build rate result (only used with Rotary motor calculations). (deg per 100 ft)
        /// </summary>
        public double BuildRateLo
        {
            get;
            internal set;
        }
        /// <summary>
        /// Gets the turn rate result. (deg per 100 ft)
        /// </summary>
        public double TurnRate
        {
            get;
            internal set;
        }
        /// <summary>
        /// The formation index of the hole. (unitless)
        /// </summary>
        public double FormationIndex
        {
            get { return _model.FormationIndex; }
            set { _model.FormationIndex = value; }
        }
        /// <summary>
        /// The inclination of the hole. (%)
        /// </summary>
        public double Inclination
        {
            get { return _model.Inclination; }
            set { _model.Inclination = value; }
        }
        /// <summary>
        /// The mud weight. (lbs per ft3)
        /// </summary>
        public double MudWeight
        {
            get { return _model.MudWeight; }
            set { _model.MudWeight = value; }
        }
        /// <summary>
        /// The toolface. (deg)
        /// </summary>
        public double Toolface
        {
            get { return _model.ToolFace; }
            set { _model.ToolFace = value; }
        }

        /// <summary>
        /// Indicates if pseudo stabilizers will be used to constrain the BHA within the wellbore.
        /// </summary>
        public bool UsePseudoStab
        {
            get { return _model.UsePseudoStb; }
            set { _model.UsePseudoStb = value; }
        }
        /// <summary>
        /// Indicates if the build and turn rates will be calculated from the Ouija board.
        /// </summary>
        public bool UseOuijaBoard
        {
            get { return _model.UseOuijaBoard; }
            set { _model.UseOuijaBoard = value; }
        }
        /// <summary>
        /// Indicates if the whole BHA will be used or if the BHA length will be estimated.
        /// </summary>
        public bool UseWholeBHA
        {
            get { return _model.UseWholeBHA; }
            set { _model.UseWholeBHA = value; }
        }

        private double depthStep = 0.1;
        /// <summary>
        /// The depth resolution of the output arrays. (ft)
        /// </summary>
        public double DepthStep
        {
            get { return depthStep; }
        }
        /// <summary>
        /// The bit force convergence condition for the equilibrium rate calculation. (lb)
        /// </summary>
        public double RateConvergenceCondition
        {
            get { return _model.RateConvergenceCondition; }
            set { _model.RateConvergenceCondition = value; }
        }
        /// <summary>
        /// The bit force convergence target for the equilibrium rate calculation. (lb)
        /// </summary>
        public double RateConvergenceTarget
        {
            get { return _model.RateConvergenceTarget; }
            set { _model.RateConvergenceTarget = value; }
        }
        /// <summary>
        /// The cutoff for the drillstring's top component will be estimated based in some cases.
        /// </summary>
        public bool IsEstimatingTopComponent
        {
            get { return _model.IsEstimatingTopComponent; }
            set { _model.IsEstimatingTopComponent = value; }
        }

        public bool UseSCE
        {
            get { return _model.UseSCE; }
            set { _model.UseSCE = value; }
        }

        public double SCECoefficient
        {
            get { return _model.SceCoeff; }
            set { _model.SceCoeff = value; }
        }

        public int MaxNumContact
        {
            get { return _model.MaxStbAllowed; }
            set { _model.MaxStbAllowed = value; }
        }

        #endregion

        public ComplexModel(HttpClient client = null)
        {
            _model = new BHAModel();

            _client = client;

            EZPilot = new EZPilotModel(this);
            GeoPilot = new GeoPilotModel(this);
            Motor = new MotorModel(this);
            VPilot = new VPilotModel(this);
            Whirl = new WhirlModel(this);
            Regulus = new DDEModel(this);

            UseSCE = false;
            SCECoefficient = 1.0;
        }

        #region BHA methods

        public void ResetNonGPModelDefl()
        {
            _model.Deflection = 100;
        }

        internal ArrayList GetOrigConfig()
        {
            return _model.GetOrigConfig();
        }
        internal void SetOrigConfig(ArrayList list)
        {
            _model.SetOrigConfig(list);
        }
        public void SaveBHAConfig()
        {
            _model.SaveBHAConfig();
        }
        public void RestoreBHAConfig()
        {
            _model.RestoreBHAConfig();
        }
        public void Reset()
        {
            _model.Reset();
        }

        public DrillCollar GetDrillCollar(int i)
        {
            return _model.GetDrillCollar(i);
        }
        public DrillCollar GetDrillCollar(int i, bool original)
        {
            return _model.GetDrillCollar(i, original);
        }
        public DrillCollar GetDrillCollarAt(double d)
        {
            return GetDrillCollarAt(d, false);
        }
        public DrillCollar GetDrillCollarAt(double d, bool original)
        {
            return GetDrillCollar(GetDrillCollarIndexAt(d, original), original);
        }
        public int GetDrillCollarIndexAt(double d)
        {
            return _model.GetNextDCIndex(d);
        }
        public int GetDrillCollarIndexAt(double d, bool original)
        {
            return _model.GetNextDCIndex(d, original);
        }
        public Stabilizer GetStablizer(int n)
        {
            return _model.GetStablizer(n);
        }
        public Stabilizer GetStablizer(int n, bool original)
        {
            return _model.GetStablizer(n, original);
        }
        public Stabilizer GetFirstStablizerAt(double d)
        {
            Stabilizer stb = null;
            for (int i = 0; i < NumStab; i++)
            {
                stb = (Stabilizer)_model.GetStablizer(i);
                if (stb.bitDistance >= d)
                    return stb;
            }
            return stb;
        }
        public Stabilizer GetFirstStablizerAt(double d, StbType type)
        {
            Stabilizer stb = null;
            for (int i = 0; i < NumStab; i++)
            {
                stb = (Stabilizer)_model.GetStablizer(i);
                if (stb.stbType == type)
                    if (stb.bitDistance >= d)
                        return stb;
            }
            return stb;
        }
        public Bend GetBend(int n)
        {
            return _model.GetBend(n);
        }
        public Bend GetBend(int n, bool original)
        {
            return _model.GetBend(n, original);
        }

        public void AddBHAItem(BaseItem item)
        {
            _model.AddBHAItem(item);
        }
        public void AddDrillCollar(double distFromBit, double OD, double ID, double wt, string material, double E_B_Stress, double youngsMod = MMaterial.EI_Steel)
        {
            _model.AddDrillCollar(distFromBit, OD, ID, wt, material, E_B_Stress, youngsMod);
        }
        public void AddStablizer(double distFromBit, double gauge, int blade, StbType st)
        {
            _model.AddStablizer(distFromBit, gauge, blade, st);
        }
        public void AddStablizer(double distFromBit, double gauge, int blade, StbType st, bool bearing)
        {
            _model.AddStablizer(distFromBit, gauge, blade, st, bearing);
        }
        public void AddStablizer(double distFromBit, double gauge, int blade, StbType st, bool bearing, bool removable, double force)
        {
            _model.AddStablizer(distFromBit, gauge, blade, st, bearing, removable, force);
        }
        public void AddBend(double distFromBit, double aAngle)
        {
            _model.AddBend(distFromBit, aAngle);
        }

        public void RemoveBend(int n)
        {
            _model.RemoveBend(n);
        }
        public void RemoveDrillCollar(int n)
        {
            _model.RemoveDrillCollar(n);
        }
        public void RemoveStabilizer(int n)
        {
            _model.RemoveStabilizer(n);
        }
        public int NumBend
        {
            get { return _model.NumBend; }
        }
        public int NumDC
        {
            get { return _model.NumDC; }
        }
        public int NumStab
        {
            get { return _model.NumStab; }
        }

        public double GetHoleSize(double distance)
        {
            return _model.GetHoleSize(distance);
        }
        public double GetWOB(double distance)
        {
            return _model.GetWOB(distance);
        }
        public string GetBHAModel(bool original)
        {
            return _model.GetBHAModel(original);
        }

        /// <summary>
        /// Used to determine the BHA length if UseWholeBHA is false.
        /// </summary>
        /// <param name="cutoff"></param>
        public void SetTopComponent(double cutoff)
        {
            _model.SetTopComponent(cutoff);
        }
        /// <summary>
        /// Attempts to estimate a reasonable BHA length if UseWholeBHA is false.
        /// </summary>
        public void EstimateTopComponent()
        {
            _model.EstimateTopComponent();
        }
        /// <summary>
        /// Attempts to estimate a reasonable BHA length if UseWholeBHA is false, making sure that it is above the sensor distance.
        /// </summary>
        public void EstimateTopComponent(double sensorDistance)
        {
            _model.EstimateTopComponent(sensorDistance);
        }
        /// <summary>
        /// Set cutoff depth for the last hole section as hole section length
        /// </summary>
        public void CutWellboreToCutoffDepth()
        {
            
            _model.CutWellboreToCutoffDepth();
        }
        /// <summary>
        /// Modifies the BHA so that collars above the estimate BHA length are simplified into one single collar.
        /// </summary>
        public void SimplifyUpperCollars()
        {
            _model.SimplifyUpperCollars();
        }

        #endregion

        private IModel getModel()
        {
            switch (toolType)
            {
                case BHAToolType.EZPilot:
                    return EZPilot;
                case BHAToolType.GeoPilot:
                    return GeoPilot;
                case BHAToolType.Motor:
                    return Motor;
                case BHAToolType.VPilot:
                    return VPilot;
                case BHAToolType.Regulus:
                    return Regulus;
                default:
                    return this;
            }
        }
        /// <summary>
        /// Calculates the BHA profile and side forces.
        /// </summary>
        /// <returns></returns>
        public CalculationResult CalcForce()
        {
            IModel m = getModel();
            WriteToJson();
            GeneralModel.CheckSlickMotor();
            status = m.CalculateForce();

            return status;
        }

        private void WriteToJson()
        {
            if (!EnableLogging())
                return;

            try
            {
                string jsonFile = JsonHandler.Serialize(this);
                string path = GetApplicationDataPath() + "LubinskiModelDetails.json";
                File.WriteAllText(path, jsonFile);
            } catch(Exception e)
            {
                string path = GetApplicationDataPath() + "LubinskiModelErrorLogging.json";
                File.WriteAllText(path, e.Message);
            }
            
        }

        private static bool EnableLogging()
        {
            if (!_shouldLog.HasValue)
            {
                _shouldLog = Environment.GetEnvironmentVariable(LoggingEnvVar) != null;
            }
            return _shouldLog.Value;
        }

        public static string GetApplicationDataPath()
        {
            try
            {
                var path = Directory.GetParent(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)).FullName;
                if (Environment.OSVersion.Version.Major >= 6)
                {
                    path = Directory.GetParent(path).ToString();
                }
                if (path[path.Length - 1] != Path.DirectorySeparatorChar)
                {
                    path += Path.DirectorySeparatorChar;
                }
                return path;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        /// <summary>
        /// Calculates the equilibrium rate of the BHA so that the bit side force is 0.
        /// </summary>
        /// <returns></returns>
        public CalculationResult CalcEqRate()
        {
            IModel m = getModel();
            WriteToJson();
            BuildRate = 0;
            BuildRateLo = 0;
            TurnRate = 0;
            GeneralModel.CheckSlickMotor();

            status = m.CalculateEqRate();
            
            //var f = BuildRate < 0 ? -1.0 : 1.0;               //Eq rate bug, here is main switch, fix here
            //DoglegSeverity = f * Math.Abs(DoglegSeverity);    //Eq rate bug, here is main switch, fix here, does it affect after calculation if use dls???

            return status;
        }
        /// <summary>
        /// Calculates the formation index so that the bit side force is 0.
        /// </summary>
        /// <returns></returns>
        public CalculationResult CalcFormIndex()
        {
            IModel m = getModel();

            GeneralModel.CheckSlickMotor();
            status = m.CalculateFormIndex();

            return status;
        }

        /// <summary>
        /// Checks that the pads are an acceptable thickness for the given hole characteristics.  This warning can be ignored and does not necessarily mean the calculation will fail.
        /// </summary>
        /// <param name="pad">The pad that is potentially invalid.</param>
        /// <param name="maxPadThickness">The theoritical max pad thickness allowed.</param>
        /// <returns></returns>
        public bool ValidatePadThickness(out Stabilizer pad, out double maxPadThickness)
        {
            pad = null;
            maxPadThickness = 0.0;

            for (int i = 0; i < NumStab; i++)
            {
                Stabilizer stb = _model.GetStablizer(i);
                if (stb.IsPad())
                {
                    double maxPad = 0.0;
                    if (!_model.CheckPadThickness(stb, ref maxPad))
                    {
                        pad = stb;
                        maxPadThickness = maxPad;
                        return false;
                    }
                }
            }

            return true;
        }
        /// <summary>
        /// Checks for various common errors and warnings regarding the BHA or parameters.
        /// </summary>
        /// <param name="errors">Errors that should be fixed before running a calculation.</param>
        /// <param name="warnings">Warnings that can potentially cause problems.</param>
        /// <returns></returns>
        public bool ValidateBHAComponents(out List<string> errors, out List<string> warnings)
        {
            errors = new List<string>();
            warnings = new List<string>();

            string errMsg = "";

            if (!_model.ValidateCollarAndStb(ref errMsg))
            {
                errors.Add(errMsg);
            }

            return errors.Count == 0;
        }

        #region Calculations

        internal CalculationStatus CalculateForce()
        {
            return _model.CalculateForce();
        }
        internal CalculationStatus CalculateForce(bool extendedMode)
        {
            return _model.CalculateForce(extendedMode);
        }
        internal CalculationStatus CalculateForce(bool extendedMode, bool addBendStb)
        {
            return _model.CalculateForce(extendedMode, addBendStb);
        }

        internal CalculationStatus CalculateEqRate()
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            if (UseOuijaBoard)
            {
                st = _model.CalculateDogleg();

                BuildRate = _model.BuildRate;
                TurnRate = _model.TurnRate;
            }
            else
            {
                st = _model.CalculateEqRate();

                BuildRate = _model.DoglegSeverity;
                TurnRate = 0;
            }

            return st;
        }
        internal CalculationStatus CalculateEqRate(bool extendedMode)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            if (UseOuijaBoard)
            {
                BuildRate = _model.BuildRate;
                TurnRate = _model.TurnRate;

                st = _model.CalculateDogleg(extendedMode);
            }
            else
            {
                st = _model.CalculateEqRate(extendedMode);

                BuildRate = _model.DoglegSeverity;
                TurnRate = 0;
            }

            return st;
        }

        internal CalculationStatus CalculateEqRateRotary(out double buildhi, out double buildlo, out double turn)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            st = _model.CalculateEqRateRotary(out buildhi, out buildlo, out turn);

            DoglegSeverity = _model.BuildRate;
            BuildRate = buildhi;
            BuildRateLo = buildlo;
            TurnRate = turn;

            return st;
        }
        internal CalculationStatus CalculateEqRateRotary(bool extendedMode, out double buildhi, out double buildlo, out double turn)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            st = _model.CalculateEqRateRotary(extendedMode, out buildhi, out buildlo, out turn);

            DoglegSeverity = BuildRate;
            BuildRate = buildhi;
            BuildRateLo = buildlo;
            TurnRate = turn;

            return st;
        }

        internal CalculationStatus CalculateFormIndex()
        {
            return _model.CalculateFormIndex();
        }
        internal CalculationStatus CalculateFormIndex(bool rotary)
        {
            return _model.CalculateFormIndex(rotary);
        }
        internal CalculationStatus CalculateFormIndex(bool rotary, bool extendedMode)
        {
            return _model.CalculateFormIndex(rotary, extendedMode);
        }

        internal CalculationStatus CalculateDogleg()
        {
            return _model.CalculateDogleg();
        }
        internal CalculationStatus CalculateDogleg(bool extendedMode)
        {
            return _model.CalculateDogleg(extendedMode);
        }

        #endregion

        #region Results

        internal CalculationResult convertResult(CalculationStatus st)
        {
            if (st == CalculationStatus.CALC_SUCCESS || st == CalculationStatus.CALC_WBCONTACT || st == CalculationStatus.CALC_REPERFORM)
                return CalculationResult.Success;
            else
                return CalculationResult.NoSolution;
        }

        private CalculationResult status = CalculationResult.Error;
        /// <summary>
        /// Gets the result of the most recently run calculation.
        /// </summary>
        public CalculationResult CalcResult
        {
            get { return status; }
            internal set { status = value; }
        }
        /// <summary>
        /// Gets the wellbore tangent distance where the BHA modeling ends. (ft)
        /// </summary>
        public double WellboreTangentDistance
        {
            //get
            //{
            //    if (ToolType == BHAToolType.Regulus)
            //        return Regulus.BHALength;
            //    else
            //        return _model.WellboreTangentDistance;
            //}
            get { return _model.WellboreTangentDistance; }
            set { _model.WellboreTangentDistance = value; }
        }
        /// <summary>
        /// Gets if the BHA contacts the wellbore.
        /// </summary>
        public bool WellboreContact
        {
            get { return _model.WellboreContact; }
        }
        /// <summary>
        /// Gets the bit angle result. (deg)
        /// </summary>
        public double BitAngle
        {
            get { return _model.BitAngle; }
        }

        /// <summary>
        /// Gets a two-dimensional array representing the BHA profile.
        /// 
        /// [0,i] is the lower OD trace
        /// [1,i] is the lower ID trace
        /// [2,i] is the upper ID trace
        /// [3,i] is the upper OD trace
        /// 
        /// Each array index represents one DepthStep of distance along the wellbore. (ft)
        /// Each array value represents the deflection of the BHA from center. (ft)
        /// </summary>
        /// <param name="prof"></param>
        public void GetBHAProfileArray(out double[,] prof)
        {
            if (ToolType == BHAToolType.Regulus)
                Regulus.GetBHAProfileArray(out prof);
            else
                _model.GetBHAProfileArray(out prof);
        }
        /// <summary>
        /// Gets an array representing a particular type of plot.
        /// 
        /// Each array index represents one DepthStep of distance along the wellbore. (ft)
        /// 
        /// </summary>
        /// <param name="prof"></param>
        public void GetOptionalProfileArray(ChartType type, out double[] prof)
        {
            if (ToolType == BHAToolType.Regulus)
                Regulus.GetOptionalProfileArray(type, out prof);
            else
                _model.GetOptionalProfileArray(type, out prof);
        }
        /// <summary>
        /// Gets the slope. (deg)
        /// </summary>
        /// <param name="d">Distance from bit. (ft)</param>
        /// <returns></returns>
        public double GetSlope(double d)
        {
            if (ToolType == BHAToolType.Regulus)
                return Regulus.GetSlope(d);
            else
                return _model.GetSlope(d);
        }
        /// <summary>
        /// Gets the BHA deflection from center. (ft)
        /// </summary>
        /// <param name="d">Distance from bit. (ft)</param>
        /// <returns></returns>
        public double GetDeflection(double d)
        {
            //            return _model.GetDeflection(d);
            if (ToolType == BHAToolType.Regulus)
                return Regulus.GetDeflection(d);
            else
                return _model.GetDeflection(d);

        }
        /// <summary>
        /// Gets the requested value.
        /// </summary>
        /// <param name="d">Distance from bit. (ft)</param>
        /// <param name="type"></param>
        /// <returns></returns>
        public double GetProfile(double d, ChartType type)
        {
            //return _model.GetProfile(d, type);
            if (ToolType == BHAToolType.Regulus)
                return Regulus.GetProfile(d, type);
            else
                return _model.GetProfile(d, type);

        }
        /// <summary>
        /// Gets a list of bending stresses along the BHA.
        /// </summary>
        /// <param name="stressList"></param>
        public void GetBendingStress(out List<BHABendingStress> stressList)
        {
            stressList = new List<BHABendingStress>();
            if (ToolType != BHAToolType.Regulus)
                _model.GetBendingStress(out stressList);
        }

        #endregion

        #region IModel members
        CalculationResult IModel.CalculateForce()
        {
            return convertResult(CalculateForce());
        }
        CalculationResult IModel.CalculateEqRate()
        {
            return convertResult(CalculateEqRate());
        }
        CalculationResult IModel.CalculateFormIndex()
        {
            return convertResult(CalculateFormIndex());
        }
        #endregion

        #region DDE

        public void UpdateDDEModelConfigFromBHAModel(DDEBHAModelConfig config)
        {
            this.GeneralModel.UpdateBHAItemIndex();

            config.ToolType = 1;        //default geopilot
            if (ToolType == BHAToolType.GeoPilot || ToolType == BHAToolType.Motor)
            {
                config.ToolType = 1;                // GP/Motor: 1
                config.Actuator = this.GetBend(0).angle * 180 / Math.PI;
                config.ActuatorPos = this.GetBend(0).bitDistance;
            }
            else if (ToolType == BHAToolType.Regulus)
            {
                config.ToolType = 2;                   //Regulus: 2
                config.Actuator = this.Regulus.ModelConfig.Actuator;
                config.ActuatorPos = this.Regulus.ModelConfig.ActuatorPos;
            }
            config.CutoffDistance = this.GeneralModel.CutoffDistance;
            config.HoleSectionWOB = this.HoleSizes.Select(h => h.wob).ToArray();// new double[] { this.WOB };
            config.DLS = new double[] { this.DoglegSeverity, this.DoglegSeverity };
            config.HoleSectionSize = this.HoleSizes.Select(h => h.gauge).ToArray();
            config.Theta = this.Inclination;
            config.MudWeight = this.MudWeight / 7.48;
            config.SCE = this.SCECoefficient;
            config.HoleSectionLength = this.HoleSizes.Select(h => h.Length).ToArray();//Sai: to check: Find the cutoff point. make a list of sizes of borehole sections from top
            config.HoleSectionOvergauge = this.HoleSizes.Select(h => h.overgauge).ToArray();
            var lenArray = new List<double>();
            var odArray = new List<double>();
            var idArray = new List<double>();
            var wgtArray = new List<double>();
            var eiArray = new List<double>();


            var components = this.OrigBHAComponents;
            var l = (from comp in components
                     where comp is DrillCollar
                     select ((DrillCollar)comp)).ToArray();

            for (int i = 0; i < l.Length - 1; i++)
            {
                var len = l[i + 1].bitDistance - l[i].bitDistance;
                lenArray.Add(len);
                idArray.Add(l[i].ID);
                wgtArray.Add(l[i].Density);

                var stb = GetFirstStablizerAt(l[i].bitDistance);
                var od = (stb != null && stb.bitDistance > l[i].bitDistance && stb.bitDistance - l[i].bitDistance <= len) ? stb.gauge : l[i].OD;

                odArray.Add(od);

                eiArray.Add(l[i].YoungsModulus);   

                if (config.ToolType == 1 && (config.ActuatorPos < l[i+1].bitDistance && config.ActuatorPos >= l[i].bitDistance))
                {
                    config.ActuatorPos = i;
                }
            }

            

            config.L = lenArray.ToArray();
            config.OD = odArray.ToArray();
            config.ID = idArray.ToArray();
            config.W = wgtArray.ToArray();
            config.E = eiArray.ToArray();

            List<double> stbPos = new List<double>();

            for (int i = 1; i < _model.NumStab; i++)
            {
                var d = _model.GetStablizer(i).bitDistance;
                int n = this.GeneralModel.GetNextDCIndex(d, 0.01);

                if (n == config.ActuatorPos) n++;
                stbPos.Add(n);          
            }
            config.StabPos = stbPos.ToArray();
        }



        public void SetupModelHoleSectionsData(DDEBHAModelConfig ddeModelInputs, List<HoleConfigData> holeSections, double holeSectionOvergauge)
        {
            ddeModelInputs.HoleSectionLength = new double[holeSections.Count];
            ddeModelInputs.HoleSectionOvergauge = new double[holeSections.Count];
            ddeModelInputs.HoleSectionSize = new double[holeSections.Count];
            ddeModelInputs.HoleSectionWOB = new double[holeSections.Count];

            double totalHoleLength = 0;
            for (int i = 0; i < holeSections.Count; i++)
            {
                var holeSection = holeSections[i];
                ddeModelInputs.HoleSectionLength[i] = holeSection.Length;
                ddeModelInputs.HoleSectionSize[i] = Math.Round(holeSection.gauge, 8);
                ddeModelInputs.HoleSectionOvergauge[i] = i == 0 ? Math.Round(holeSectionOvergauge, 8) : 0;
                ddeModelInputs.HoleSectionWOB[i] = 500;
                totalHoleLength += holeSection.Length;
            }

            // DDE model assumes hole size is at least 325 ft long.
            const int minHoleLength = 350;
            if (totalHoleLength < minHoleLength)
            {
                ddeModelInputs.HoleSectionLength[ddeModelInputs.HoleSectionLength.Length - 1] += minHoleLength - totalHoleLength;
            }
        }
        #endregion

    }
}
