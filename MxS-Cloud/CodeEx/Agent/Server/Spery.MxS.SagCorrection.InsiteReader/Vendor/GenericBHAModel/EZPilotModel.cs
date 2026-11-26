using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public class EZPilotModel : IModel
    {
        private ComplexModel bm;
        private RSTModel rm;
        private RSTToolParam tp;
        private RSTModelType rstType;

        /// <summary>
        /// The EZ-Pilot component type.
        /// </summary>
        public Type EZPilotType { get; set; }
        /// <summary>
        /// The Housing Pad gauge. (in)
        /// </summary>
        public double HousPadGauge { get; set; }
        /// <summary>
        /// The position of the Housing Pad. (in)
        /// </summary>
        public double HousPadDist { get; set; }
        /// <summary>
        /// The upper cam size.  CAM Offset Up from the Geometry parameters. (mm)
        /// </summary>
        public double UpperCamSize { get; set; }
        /// <summary>
        /// The optional lower cam size. CAM Offset Low from the Geometry parameters. (mm)
        /// </summary>
        public double LowerCamSize { get; set; }
        /// <summary>
        /// Rhous_Maj from the Geometry parameters. (in)
        /// </summary>
        public double Rhous_Maj { get; set; }
        /// <summary>
        /// LwallToBtm from the Geometry parameters. (in)
        /// </summary>
        public double LwallToBtm { get; set; }
        /// <summary>
        /// LengthChange from the Geometry parameters. (in)
        /// </summary>
        public double LengthChange { get; set; }
        /// <summary>
        /// Conv_Limit from the Geometry parameters. 
        /// </summary>
        public double MomentTolerance { get; set; }

        /// <summary>
        /// Gets the wall force if there is a housing contact. (lb)
        /// </summary>
        public double WallForce
        {
            get { return rm.wallForce; }
            private set { rm.wallForce = value; }
        }
        /// <summary>
        /// Gets the housing force. (lb)
        /// </summary>
        public double HousingForce
        {
            get  {  return rm.housingForce;  } 
            private set { rm.housingForce = value;  }
        }
        /// <summary>
        /// Gets if there is a housing contact.
        /// </summary>
        public bool HousingContact
        {
            get { return rm.housingContact; }
            private set { rm.housingContact = value; }
        }
        /// <summary>
        /// Gets if there is a mandrel contact.
        /// </summary>
        public bool MandrelContact
        { 
            get { return rm.MandrelContact; } 
        }
        /// <summary>
        /// Gets if the result is an approximated Dogleg Severity.
        /// </summary>
        public bool ApproximateDLS 
        { 
            get { return rm.dlsAppro; } 
            private set { rm.dlsAppro = value; } 
        }

        /// <summary>
        /// Gets the pad configuration.
        /// </summary>
        public PadConfiguration GetPadConfiguration()
        {
            PadConfiguration config = PadConfiguration.None;

            if (bm.NumStab < 4) return config;	//Invalid RST BHA

            Stabilizer stb1 = bm.GetStablizer(1);
            Stabilizer stb2 = bm.GetStablizer(2);
            Stabilizer stb3 = bm.GetStablizer(3);

            if (!stb1.IsPad())
            {
                if (stb2.IsPad() && stb3.IsPad())
                    config = PadConfiguration.Point;
            }
            else
            {
                if (stb1.IsPad() && stb2.IsPad())
                    config = PadConfiguration.Push;
            }

            return config;
        }

        public EZPilotDebugInfo DebugInfo
        {
            get { return rm.debugInfo; }
        }
        public List<string> DebugLog
        {
            get { return rm.DebugLog; }
        }
        public List<string> MomentLog
        {
            get { return rm.MomentLog; }
        }

        internal EZPilotModel(ComplexModel bm)
        {
            this.bm = bm;
            rm = new RSTModel(RSTModelType.RST_NONE);

            EZPilotType = Type.EZP850Mk3;

            HousPadGauge = 8.476;
            HousPadDist = 19.62;
            UpperCamSize = 3.75;
            LowerCamSize = 3.75;
            Rhous_Maj = 4.05;
            LwallToBtm = 115.104;
            LengthChange = 0;
            MomentTolerance = 1000;

            HousingForce = 0;
            WallForce = 0;
            ApproximateDLS = false;
        }

        private RSTModelType getRSTModelType()
        {
            PadConfiguration config = GetPadConfiguration();

            RSTModelType type = RSTModelType.RST_NONE;

            if (EZPilotType == Type.EZP1225Mk3)
            {
                if (config == PadConfiguration.Point)
                    type = RSTModelType.RST_1225_POINT;
                else if (config == PadConfiguration.Push)
                    type = RSTModelType.RST_1225_PUSH;
            }
            else if (EZPilotType == Type.EZP850Mk3LE)
            {
                if (config == PadConfiguration.Point)
                    type = RSTModelType.RST_850_MK3LE_POINT;
                else if (config == PadConfiguration.Push)
                    type = RSTModelType.RST_850_MK3LE_PUSH;
            }
            else if (EZPilotType == Type.EZP850Mk3)
            {
                if (config == PadConfiguration.Point)
                    type = RSTModelType.RST_850_MK3_POINT;
                else if (config == PadConfiguration.Push)
                    type = RSTModelType.RST_850_MK3_PUSH;
            }

            return type;
        }
        private RSTToolParam createToolParam()
        {
            RSTToolParam p = new RSTToolParam();
            p.bToolfaceHS = bm.Toolface == 0;
            p.gauge = HousPadGauge;
            p.HPadDisToBtm = HousPadDist;
            p.camSize = UpperCamSize;
            p.optCam = LowerCamSize;
            p.LengthChange = LengthChange;
            p.Rhous_Maj = Rhous_Maj;
            p.LwallToBtm = LwallToBtm;
            p.CONV_LIMIT = MomentTolerance;

            return p;
        }

        CalculationResult IModel.CalculateForce()
        {
            rm = new RSTModel(getRSTModelType());
            rm.ToolParam = createToolParam();

            return bm.convertResult(rm.CalculateForceEx(bm._model));
        }
        CalculationResult IModel.CalculateEqRate()
        {
            rm = new RSTModel(getRSTModelType());
            rm.ToolParam = createToolParam();

            CalculationStatus st = rm.CalcEqRate(ref bm._model);

            bm.BuildRate = bm._model.DoglegSeverity;
            bm.TurnRate = 0;

            return bm.convertResult(st);
        }
        CalculationResult IModel.CalculateFormIndex()
        {
            return CalculationResult.Error;
        }

        public enum Type
        {
            EZP850Mk3,
            EZP850Mk3LE,
            EZP1225Mk3,
        }
        public enum PadConfiguration
        {
            None,
            Point,
            Push,
        }
    }

    public class EZPilotDebugInfo
    {
        public string Version { get; set; }
        public DateTime Date { get; set; }
        public bool HousingContact { get; set; }
        /// <summary>
        /// (lb)
        /// </summary>
        public double WallForce { get; set; }
        /// <summary>
        /// (mm)
        /// </summary>
        public double CAL { get; set; }
        /// <summary>
        /// (mm)
        /// </summary>
        public double CAU { get; set; }
        public double DeltaY { get; set; }
        /// <summary>
        /// (lb)
        /// </summary>
        public double HousingForce { get; set; }
        public double RpadMajor { get; set; }
        public double RpadMinor { get; set; }
        /// <summary>
        /// Center of pad on RST Housing.
        /// </summary>
        public double X2 { get; set; }
        public double X4 { get; set; }
        public double X5 { get; set; }
        public double X6 { get; set; }
        public double HousingAngle { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double PadHeightLower { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double PadHeightUpper { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double LowerPadMajor { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double LowerPadMinor { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double UpperPadMajor { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double UpperPadMinor { get; set; }
        public StbType LowerPadSolutionType { get; set; }
        public StbType UpperPadSolutionType { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double LowerPadSolution { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double UpperPadSolution { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double D1 { get; set; }
        /// <summary>
        /// (in)
        /// </summary>
        public double D2 { get; set; }
        public List<Row> MandrelData { get; set; }

        public EZPilotDebugInfo()
        {
            Version = "Sep 21th";
            Date = DateTime.Now;
            MandrelData = new List<Row>();
        }

        public class Row
        {
            /// <summary>
            /// (in)
            /// </summary>
            public double Position { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double CLClearance { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double CSx { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double S { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double Deflection { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double E { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double DeltaClr { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double InterferenceHS { get; set; }
            /// <summary>
            /// (in)
            /// </summary>
            public double InterferenceLS { get; set; }
        }
    }
}
