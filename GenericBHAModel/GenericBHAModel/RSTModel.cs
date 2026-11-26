using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;
using System.IO;


namespace GenericBHAModel
{
	/// <summary>
	/// Summary description for RSTModel.
	/// </summary>
    /// 
    public delegate bool GetOriginBHA(ref BHAModel bm, bool b);

	public enum RSTModelType
	{
        // odd # = push tool, even # = point tool
        // this convention is used in a few places in RSTModel.cs and MaxBHA.cs
        // model % 2 == 0, model % 2 == 1, rstType % 2 == 0, rstType % 2 == 1
        RST_NONE,
		RST_850_MK3_PUSH,		//#1. 850 Mark 3 PUSH Tool 
        RST_850_MK3_POINT,		//#2. 850 Mkar 3 POINT (Long-Gauge) Tool
        RST_850_MK3LE_PUSH,		//#3. 850 Mark 4 PUSH Tool 
        RST_850_MK3LE_POINT,		//#4. 850 Mark 4 POINT (Long-Gauge) Tool
		RST_1225_PUSH,		//#5. 1225 PUSH Tool 
		RST_1225_POINT,		//#6. 1225 POINT (Long-Gauge) Tool
	}

	public enum HSG_ANGLE
	{
		MAJOR,
		MINOR
	}

	public class RSTToolParam
	{
		public bool bToolfaceHS = true;
        public double gauge = 8.476;
		public double HPadDisToBtm = 19.62;
		public double camSize = 3.75;
		public double optCam = 3.75;
        public double Rhous_Maj = 4.05;
        public double LwallToBtm = 115.104;
        public double LengthChange = 0;
        public double CONV_LIMIT = 1000;

        public RSTToolParam()
        { }
        public RSTToolParam(RSTToolParam rstTool)
        {
            this.bToolfaceHS = rstTool.bToolfaceHS;
            this.gauge = rstTool.gauge;
            this.HPadDisToBtm = rstTool.HPadDisToBtm;
            this.camSize = rstTool.camSize;
            this.optCam = rstTool.optCam;
            this.LengthChange = rstTool.LengthChange;
            this.Rhous_Maj = rstTool.Rhous_Maj;
            this.LwallToBtm = rstTool.LwallToBtm;
            this.CONV_LIMIT = rstTool.CONV_LIMIT;
        }
	}

	public class RSTModel
	{
		#region events
		public delegate void CalcEventHandler(BHAModelEventArgs e);
		public event CalcEventHandler CalcEvent;
		#endregion

		public double Rpadinit;
		public double Rhous_Min; //Change Rhouse to Rhouse_Maj, add in Rhouse_Min

		public double HoleDia;
		public double Inclination;
		public double MudDensity;

        public GetOriginBHA getOriginalBHA;
		private double dls;
		public double DLS
		{
			get{return dls;}
			set
            {
                if (value == 0) dls = 0.000001;
                else dls = value;
			}
		}
		public double Rpad_Maj, Rpad_Min;
        public bool CalcDelt_Y = true;
		public double Delta_Y = 0.0;      //new param		

		public RSTModelType rstType = RSTModelType.RST_850_MK3LE_PUSH; 
		private double[] X = new double[7];
		private int lowPadIndex = 1;	//default to PUSH tool
		public double mandrel_OD = 0.0;		//madrel/center collar info
		private double lowPadPos, upPadPos;	//2 pad position
		private double housingStbLow, housingStbHigh;

		public bool housingContact = false;
		private double housingAngle = 0;
		private double elow, eup;
		public double housingForce = 0;
		public double wallForce = 0; 
		private bool mandrelContact = false;
		public bool MandrelContact { get { return  mandrelContact; } }

        public List<string> DebugLog
        {
            get { return dbgList; }
        }
        public List<string> MomentLog
        {
            get { return momList; }
        }
        List<string> dbgList = new List<string>();
        List<string> momList = new List<string>();
        StringBuilder sbDbg = new StringBuilder();
        StringBuilder sbMom = new StringBuilder();
        public bool first_run = false;
        public bool in_calculation = false;
        public bool dlsAppro = false;

		private RSTToolParam toolParam;
		public RSTToolParam ToolParam
		{
			get { return toolParam; }
			set { toolParam = value; }
		}

        public ArrayList origConfig = new ArrayList();

        public EZPilotDebugInfo debugInfo = new EZPilotDebugInfo();

		public RSTModel(RSTModelType type) 
		{
			rstType = type; 
		}

        private void Initialize()
        {
            CalcDelt_Y = true;
            Delta_Y = 0.0;      //new param		

            X = new double[7];
            lowPadIndex = 1;	//default to PUSH tool
            mandrel_OD = 0.0;		//madrel/center collar info

            housingContact = false;
            housingAngle = 0;
            housingForce = 0;
            wallForce = 0;
            mandrelContact = false;

            dbgList = new List<string>();
            momList = new List<string>();
            sbDbg = new StringBuilder();
            sbMom = new StringBuilder();
            first_run = false;
            in_calculation = false;
            dlsAppro = false;
        }

        public void InitEZPilot(double doglegS, RSTToolParam tp, BHAModel bm)
        {
            InitEZPilot(doglegS, tp, ref bm);
        }


		public void InitEZPilot(double doglegS, RSTToolParam tp, ref BHAModel bm)
		{
			housingStbLow = tp.HPadDisToBtm;
            toolParam = new RSTToolParam(tp);
            toolParam.bToolfaceHS = Math.Abs(bm.ToolFace % 360) < 90 || Math.Abs(bm.ToolFace % 360) > 270;
			DLS = doglegS; // 5.0;
            
            mandrel_OD = bm.GetDrillCollar(bm.GetNextDCIndex(bm.GetStablizer(lowPadIndex).bitDistance)).OD * 12;
			
			switch (rstType)
			{
                case RSTModelType.RST_850_MK3_PUSH:
				case RSTModelType.RST_850_MK3LE_PUSH:
				{
					lowPadPos = 16.878;
                    upPadPos = lowPadPos + 110.922 + tp.LengthChange;
					//housingStbLow = 19.61;
					housingStbHigh = 110.922 + tp.LengthChange - tp.HPadDisToBtm;

					lowPadIndex = 1;
					double toolStartPos = bm.GetStablizer(lowPadIndex).bitDistance * 12 - lowPadPos; //convert to inch

					X[0] = 0.0;
					X[1] = housingStbLow + lowPadPos + toolStartPos;
					X[2] = bm.GetStablizer(lowPadIndex + 2).bitDistance * 12; //convert to inch
					X[3] = lowPadPos + toolStartPos;	//lower pad position
					X[4] = upPadPos + toolStartPos;	//upper Pad position
					//X[5] = 115.09 + toolStartPos;// lwall : 115.09
					X[5] = toolParam.LwallToBtm + toolStartPos;// lwall to btm : 115.09

                   
					//mandrel_OD = 3.75;
					Rhous_Min = toolParam.Rhous_Maj;
				}
				break;
                case RSTModelType.RST_850_MK3_POINT:
				case RSTModelType.RST_850_MK3LE_POINT:
				{
					lowPadPos = 16.878;
                    upPadPos = lowPadPos + 110.922 + tp.LengthChange;
                    housingStbHigh = 110.922 + tp.LengthChange - housingStbLow;

					lowPadIndex = 2;
					double toolStartPos = bm.GetStablizer(lowPadIndex).bitDistance * 12 - lowPadPos; //convert to inch

					X[0] = 0.0;
					X[1] = housingStbLow + lowPadPos + toolStartPos; //73.464;
					X[2] = bm.GetStablizer(lowPadIndex + 2).bitDistance * 12; //convert to inch //225.264;
					X[3] = lowPadPos + toolStartPos;	//lower pad position //54.396;
					X[4] = upPadPos + toolStartPos;	//upper Pad position //165.324;
					//X[5] = 115.09 + toolStartPos; //152.628;
					X[5] = toolParam.LwallToBtm + toolStartPos;

                
					//mandrel_OD = 3.75;
					//Rhous_Maj = 4.05;//param
					Rhous_Min = toolParam.Rhous_Maj;
				}
				break;
				case RSTModelType.RST_1225_PUSH:
				{
					lowPadPos = 25.81;
                    upPadPos = lowPadPos + 137.505 + tp.LengthChange;
					//housingStbLow = tp.HPadDisToBtm;
					//housingStbHigh = 64.14;
                    housingStbHigh = 137.505 + tp.LengthChange - housingStbLow;

					lowPadIndex = 1;
					double toolStartPos = bm.GetStablizer(lowPadIndex).bitDistance * 12 - lowPadPos; //convert to inch

					X[0] = 0.0;
					X[1] = housingStbLow + lowPadPos + toolStartPos;
					X[2] = bm.GetStablizer(lowPadIndex + 2).bitDistance * 12; //convert to inch
					X[3] = lowPadPos + toolStartPos;	//lower pad position
					X[4] = upPadPos + toolStartPos;	//upper Pad position
					//X[5] = 147.81 + toolStartPos;
					X[5] = toolParam.LwallToBtm + toolStartPos;// lwall to btm : 147.81
					
					//mandrel_OD = 5.115;
					//Rhous_Maj = 5.7;					//03-09-07, DC
					Rhous_Min = toolParam.Rhous_Maj;
				}
				break;
				case RSTModelType.RST_1225_POINT:
				{
					lowPadPos = 25.81;
					upPadPos = lowPadPos + 137.505 + tp.LengthChange;
					//housingStbLow = 25.47;
                    housingStbHigh = 137.505 + tp.LengthChange - housingStbLow;

					lowPadIndex = 2;
					double toolStartPos = bm.GetStablizer(lowPadIndex).bitDistance * 12 - lowPadPos; //convert to inch

					X[0] = 0.0;
					X[1] = housingStbLow + lowPadPos + toolStartPos;
					X[2] = bm.GetStablizer(lowPadIndex + 2).bitDistance * 12; //convert to inch
					X[3] = lowPadPos + toolStartPos;	//lower pad position
					X[4] = upPadPos + toolStartPos;	//upper Pad position
					//X[5] = 147.81 + toolStartPos;
				    X[5] = toolParam.LwallToBtm + toolStartPos;// lwall to btm : 147.81
					
					//mandrel_OD = 5.115;
					//Rhous_Maj = 5.7;					//03-09-07, DC
					Rhous_Min = toolParam.Rhous_Maj;
				}
				break;
			}
			AdjustCamDirection();

			MudDensity = bm.MudWeight / 7.841; //9.3
			Inclination = bm.Inclination; // 90;
			HoleDia = bm.HoleSize * UnitConv.CONV_FI;
			Rpadinit = bm.HoleSize * UnitConv.CONV_FI / 2;
			//Rpad = _model.HoleSize * UnitConv.CONV_FI / 2;
			
			if(Math.Abs(HoleDia - tp.gauge) < 0.00001)
			{
				Delta_Y = 0.0;
				Rpad_Maj = HoleDia / 2 ;
				Rpad_Min = HoleDia  / 2 ;
//				Rpad_Maj = tp.gauge / 2 ;
//				Rpad_Min = tp.gauge  / 2 ;
			}
			else if( (HoleDia - tp.gauge) > 0.001) // Under Gauge
			{
                if (CalcDelt_Y)
                {
                    Delta_Y = 0.0;
                    Rpad_Maj = HoleDia / 2;
                    Rpad_Min = HoleDia / 2;

                    CalculationStatus st = CalculateForce(ref bm, _extendedMode);
                    if (st != CalculationStatus.CALC_ERR)
                    {
                        if (housingForce > 0) Delta_Y = (HoleDia - tp.gauge) / 2;
                        if (housingForce < 0) Delta_Y = -(HoleDia - tp.gauge) / 2;
                    }
                    else
                        Delta_Y = (HoleDia - tp.gauge) / 2;

                }
                  
				if(DLS >=0)//build
				{
					Rpad_Maj = HoleDia / 2 - Delta_Y; // Calculated with delta //4.15
					Rpad_Min = HoleDia  / 2 + Delta_Y; // Calculated with delta //4.35
				}
				else
				{
					Rpad_Maj =  HoleDia / 2 + Delta_Y; // Calculated with delta //4.35
					Rpad_Min = HoleDia / 2 - Delta_Y; // Calculated with delta //4.15
				}
			}
		}
		private void AdjustCamDirection()
		{
			eup = toolParam.camSize / 25.4;	//0.1476;
			elow = toolParam.optCam / 25.4;	//0.1476;

            if ((int)rstType % 2 == 1)// push enum are odd
            {
                lowPadIndex = 1;
                if ((toolParam.bToolfaceHS && DLS > 0) || (!toolParam.bToolfaceHS && DLS < 0))
                {
                    eup = -eup;
                    elow = -elow;
                }
            }
            else if ((int)rstType % 2 == 0)//point
            {
                lowPadIndex = 2;
                if ((toolParam.bToolfaceHS && DLS < 0) || (!toolParam.bToolfaceHS && DLS > 0))
                {
                    eup = -eup;
                    elow = -elow;
                }
            }
		}
		public double GetHousingAngle(HSG_ANGLE type)
		{
			double X0 = (X[0] + X[2]) / 2;
			double RHole = 360 * 12 * 100 / (2 * Math.PI * Math.Abs(DLS));

			double R, theta_Hous;

			if(type == HSG_ANGLE.MAJOR)
			{
				R = RHole + HoleDia  / 2; //RMaj
				double t0 = GetT_850Point(X[5], R); // Change to point reference frame already
				double t1 = GetT_850Point(X[1], R);
				theta_Hous = Math.Atan((toolParam.Rhous_Maj - Rpad_Maj - t0 + t1) / (X[5] - X[1])) * 180 / Math.PI;
			}
			else
			{
				R = RHole - HoleDia  / 2; //RMin
				double t0 = GetT_850Point(X[5], R);
				double t1 = GetT_850Point(X[1], R);
				theta_Hous = Math.Atan((Rpad_Min - Rhous_Min - t0 + t1) / (X[5] - X[1])) * 180 / Math.PI;
			}
			return theta_Hous;
		}

		public double GetHousingMoment(double fLow, double fHigh, ref double weightlow, ref double weightup)
		{
			/* 850 POINT/PUSH */
			double wLow = 4.65;
			double LwLow = 50.922;
			double wup = 8.17;

			double odLow = 7.5;
			double idLow = 5.35;
			double odup = 7.5;
			double idup = 4.44;

			/* 1225 POINT/PUSH */
			if (rstType == RSTModelType.RST_1225_POINT || rstType == RSTModelType.RST_1225_PUSH)
			{
				wLow = 12.8;
				LwLow = 42.93;
				wup = 11.6;
				
				odLow = 9.884;
				idLow = 5.447;
				odup = 9.884;
				idup = 6.614;
			}

			double Lwup = X[4] - X[3] - LwLow;

			double wlEq = GetEqWeightMoment(wLow, odLow, idLow);
			double wuEq = GetEqWeightMoment(wup, odup, idup);
            
			weightlow = wlEq * LwLow;
			weightup = wuEq * Lwup;

			double moment = ( fHigh ) * housingStbHigh - ( fLow )  * housingStbLow;
			moment += wuEq * Lwup * (Lwup / 2 + LwLow - housingStbLow);
			moment += wlEq * (LwLow - housingStbLow) * (LwLow - housingStbLow) / 2;
			moment -= wlEq * housingStbLow * housingStbLow / 2;

			return moment;
		}

		private double GetEqWeightMoment(double w, double od, double id)
		{
			return (w - MudDensity * (Math.PI / 4) * (od * od - id * id) * 7.481 / (12*12*12)) *
				Math.Sin(Inclination * Math.PI / 180);
		}

		public void calcRSTPads(double angle, out double lowPad_Maj, out double lowPad_Min,
			out double highPad_Maj, out double highPad_Min, ref double hPadLow, ref double hPadUp)
		{
			double RHole = 360 * 12 * 100 / (2 * Math.PI * Math.Abs(DLS));
			double RMaj = RHole + HoleDia  / 2; //RMaj
			
			hPadLow = Rpad_Maj - elow - GetT_850Point(X[1], RMaj) + GetT_850Point(X[3], RMaj) - (X[1] - X[3])* Math.Tan(angle * Math.PI / 180);
            hPadUp = Rpad_Maj - eup - GetT_850Point(X[1], RMaj) + GetT_850Point(X[4], RMaj) + (X[4] - X[1]) * Math.Tan(angle * Math.PI / 180);
	
			lowPad_Maj = hPadLow - mandrel_OD / 2.0;
			lowPad_Min = HoleDia - hPadLow - mandrel_OD / 2.0;
			highPad_Maj = hPadUp - mandrel_OD / 2.0;
			highPad_Min = HoleDia - hPadUp - mandrel_OD / 2.0;
		}

		private double GetT_850Point(double d, double r)
		{
			return Math.Sqrt(r * r - ((2 * d - X[1] - X[0]) * (2 * d - X[1] - X[0])) / 4);
		}

		private double GetWallForce(double angle, HSG_ANGLE type,ref BHAModel bm, ref double housingForce)
		{
			double Fwall = 0.0;
		    double Lwall = 0.0, Lwall_HS = 0.0;
			Lwall_HS = Lwall  = X[4] - X[5];

			double mmt = 0.0;
			double padheightUp = 0, padheightLow = 0;
			double hpad_Maj, lpad_Maj, hpad_Min, lpad_Min;
			calcRSTPads(angle, out lpad_Maj, out lpad_Min, out hpad_Maj, out hpad_Min, ref padheightLow, ref padheightUp);

			bm.RestoreBHAConfig();
			double lForce = 0, hForce = 0, weightlow = 0, weightup = 0;

			CalculationStatus st = UpdateRSTPadsAndCalc(ref bm, ref lForce, ref hForce, lpad_Maj, hpad_Maj, lpad_Min, hpad_Min);

			if ( st == CalculationStatus.CALC_SUCCESS)
			{
				mmt = GetHousingMoment(-lForce, -hForce, ref weightlow, ref weightup);
			}
			if(type == HSG_ANGLE.MAJOR)
			{
				if(DLS > 0)//build
				{
					Fwall = mmt/(housingStbHigh - Lwall);
					housingForce =  - Fwall  - lForce - hForce + weightlow + weightup; 
				}
				else // Flip
				{
					Fwall = -1  * mmt/(housingStbHigh - Lwall_HS);
					housingForce =  Fwall  - lForce - hForce + weightlow + weightup;;
				}
			}
			else//Minor
			{
				if(DLS > 0)//build flip
				{
					Fwall = -1  * mmt/(housingStbHigh - Lwall_HS);
					housingForce =  Fwall  - lForce - hForce + weightlow + weightup;;
				}
				else
				{
					Fwall = mmt/(housingStbHigh - Lwall);
					housingForce =  - Fwall  - lForce - hForce + weightlow + weightup;;
				}
			}
			return Fwall;
		}

		private double GetMoment(ref BHAModel bm, double angle)
		{
			double mmt = 0.0;
			double padheightUp = 0, padheightLow = 0;

			double hpad_Maj, lpad_Maj, hpad_Min, lpad_Min;

			calcRSTPads(angle, out lpad_Maj, out lpad_Min, out hpad_Maj, out hpad_Min, ref padheightLow, ref padheightUp);

			double lForce = 0, hForce = 0, weightlow = 0, weightup = 0;

			CalculationStatus st = UpdateRSTPadsAndCalc(ref bm, ref lForce, ref hForce, lpad_Maj, hpad_Maj, lpad_Min, hpad_Min);
            
			//Console.WriteLine("lpad_Maj: " + lpad_Maj.ToString() + " hpad_Maj:  " + hpad_Maj.ToString() +  "  lpad_Min: " + lpad_Min.ToString() + "  hpad_Min: " + hpad_Min.ToString());
			//Console.WriteLine("lForce:   " + lForce.ToString() + "hForce:   " + hForce.ToString());

			if ( st == CalculationStatus.CALC_SUCCESS)
			{
				mmt = GetHousingMoment(-lForce, -hForce, ref weightlow, ref weightup);
			}
			bm.RestoreBHAConfig();
			return mmt;
		}

        bool _extendedMode = false;

        public CalculationStatus CalculateForceEx(BHAModel bm)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            first_run = true;
            in_calculation = true;

            st = CalculateForce(ref bm);

            if (st != CalculationStatus.CALC_ERR && Delta_Y * housingForce < 0)
            {
                double temp = -Delta_Y;
                bm.RestoreBHAConfig();
                Initialize();
                CalcDelt_Y = false;
                Delta_Y = temp;
                first_run = false;
                in_calculation = true;

                st = CalculateForce(ref bm);
                if (st != CalculationStatus.CALC_ERR && Delta_Y * housingForce < 0)
                    st = CalculationStatus.CALC_ERR;
            }

            in_calculation = false;

            return st;
        }

        public CalculationStatus CalculateForce(BHAModel bm)
        {
            return CalculateForce(ref  bm);
        }
        public CalculationStatus CalculateForce(ref BHAModel bm)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            first_run = true;
            in_calculation = true;

            if (bm.NumStab > 1)
            {
                InitEZPilot(bm.DoglegSeverity, toolParam, ref bm);

                bm.RestoreBHAConfig();

                st = CalculateForce(ref bm, false);
            }

            if (st != CalculationStatus.CALC_REPERFORM && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                bm.RestoreBHAConfig();

                InitEZPilot(bm.DoglegSeverity, toolParam, ref bm);

                bm.RestoreBHAConfig();

                st = CalculateForce(ref bm, true);
            }

            in_calculation = false;

            return st;
        }
        public CalculationStatus CalculateForce(ref BHAModel bm, bool extendedMode)
        {
            ArrayList list = bm.GetOrigConfig();
            origConfig = list;

            _extendedMode = extendedMode;

			double maxAngle_Maj = GetHousingAngle(HSG_ANGLE.MAJOR);
			double maxAngle_Min = GetHousingAngle(HSG_ANGLE.MINOR);

            double step = Math.Abs(maxAngle_Maj) / 10;

			bm.SaveBHAConfig();

			CalculationStatus st = CalculationStatus.CALC_ERR;
		
			housingAngle = ( maxAngle_Maj + maxAngle_Min ) / 2; // start angle
			double prevAngle = housingAngle;
			double moment = 0.0, prevMmt = 0.0;

			mandrelContact = false;
			housingContact = false;
			
	       	//Use convergence logic to determine whether to increase or decrease 
			//angle with respect to "theta AVG".
			bool bApproachMinor = false;
            int loop = 0;
			while(true)
			{
				double mmt_avg = GetMoment(ref bm, housingAngle);
				double mmt_ToMinor = GetMoment(ref bm, housingAngle + step);
				double mmt_ToMajor = GetMoment(ref bm, housingAngle - step);
		
				if(mmt_avg == 0 && mmt_ToMinor == 0 && mmt_ToMajor == 0) 
				{
					return CalculationStatus.CALC_ERR;
				}
				if(mmt_avg * mmt_ToMinor > 0 && Math.Abs( mmt_avg ) > Math.Abs( mmt_ToMinor))
				{
					bApproachMinor = true;
					break;
				}
				else if((Math.Abs(mmt_ToMajor) < Math.Abs(mmt_avg) && (mmt_ToMajor * mmt_avg > 0)))
				{
					bApproachMinor = false;
					break;
				}	
				else if((mmt_avg * mmt_ToMinor < 0 && Math.Abs( mmt_avg ) > Math.Abs( mmt_ToMinor ))
					 || (mmt_avg * mmt_ToMajor < 0 && Math.Abs( mmt_avg ) > Math.Abs( mmt_ToMajor )) 
					 || (Math.Abs(mmt_ToMajor) > Math.Abs(mmt_avg) && Math.Abs(mmt_ToMinor) > Math.Abs( mmt_avg )))
				{
					step = step / 10;
				}
                loop++;
				if(step < 0.0001 || loop > 10) 
					break;
            }

            step = Math.Abs(maxAngle_Maj) / 10;

            try
            {
                if (in_calculation)
                {
                    if (first_run == true)
                        sbMom = new StringBuilder();

                        if (first_run == true)
                        {
                            sbMom.AppendLine("Moment Results @ " + DateTime.Now.ToLongDateString());
                            sbMom.AppendLine();
                            sbMom.AppendLine("Round 1");
                        }
                        else
                            sbMom.AppendLine("Round 2");

                    first_run = false;
                }
            }
            catch{
            }

            loop = 0;
			while(true)
			{
				if (housingAngle <= maxAngle_Maj) //wall contact at major radius of borehole
				{
					housingAngle = maxAngle_Maj;
					housingContact = true;
					wallForce = GetWallForce(housingAngle, HSG_ANGLE.MAJOR, ref bm, ref housingForce);
					st = CalculationStatus.CALC_REPERFORM;
					//Console.WriteLine("major: " + maxAngle_Maj.ToString() + "\n" + "Minor: "+ maxAngle_Min.ToString() + "\n" +  "Solution: " +  housingAngle.ToString("0.000"));

                    sbMom.AppendLine("calculation stopped: wall contact at major radius of borehole.");
                    
					break;
				}
				if (housingAngle >= maxAngle_Min) //wall contact at minor radius of borehole
				{
					housingAngle = maxAngle_Min;
					housingContact = true;
					wallForce = GetWallForce(housingAngle, HSG_ANGLE.MINOR, ref bm, ref housingForce);
					st = CalculationStatus.CALC_REPERFORM;
					//Console.WriteLine("major: " + maxAngle_Maj.ToString() + "\n" + "Minor: "+ maxAngle_Min.ToString() + "\n" +  "Solution: " +  housingAngle.ToString("0.000"));

                    sbMom.AppendLine("calculation stopped: wall contact at minor radius of borehole");

                    break;
				}

				double padheightUp = 0, padheightLow = 0;
				double lForce = 0, hForce = 0, weightlow = 0, weightup = 0;

				double hpad_Maj, lpad_Maj, hpad_Min, lpad_Min;
				calcRSTPads(housingAngle, out lpad_Maj, out lpad_Min, out hpad_Maj, out hpad_Min, ref padheightLow, ref padheightUp);
				
				bm.RestoreBHAConfig();
				st = UpdateRSTPadsAndCalc(ref bm, ref lForce, ref hForce, lpad_Maj, hpad_Maj, lpad_Min, hpad_Min);

				if ( st == CalculationStatus.CALC_SUCCESS)
				{
					moment = GetHousingMoment(-lForce, -hForce, ref weightlow, ref weightup);
					//Console.WriteLine(moment.ToString("0.000"));
				
					if (Math.Abs(moment) < toolParam.CONV_LIMIT && (lForce != 0.0 && hForce != 0.0)) 
					{
						housingForce = -lForce - hForce + weightlow + weightup ; // should include the weight also
						//Console.WriteLine("Low force: " + lForce.ToString("0.000") + "   Upper Force: " + hForce.ToString("0.000"));
						//Console.WriteLine("major: " + maxAngle_Maj.ToString() + "\n" + "Minor: "+ maxAngle_Min.ToString() + "\n" +  "Solution: " +  housingAngle.ToString("0.000"));
						break;
					}
				}
   				
				if (moment * prevMmt < 0)
				{
					housingAngle = prevAngle;
					step = step / 10;
				}
				else
				{
					prevAngle = housingAngle;
					prevMmt = moment;
				}
                loop++;
				if ( step < 0.00001 || loop > 200) 
				{
					st = CalculationStatus.CALC_ERR;
					Console.WriteLine("Can not converge!");
					break;
				}

				if(bApproachMinor) housingAngle += step;
				else housingAngle -= step;

                if (in_calculation)
                {
                    sbMom.AppendLine(moment.ToString("0.000").PadLeft(12));
                }
			}

            momList.Add(sbMom.ToString());
            sbMom.Clear();
	
			if (st == CalculationStatus.CALC_SUCCESS || st == CalculationStatus.CALC_REPERFORM)
			{
				mandrelContact = CheckMandrelClearance(ref bm);
            }

            bm.SetOrigConfig(list);

			return st;
		}

        //public CalculationStatus CalcEqRate(ref BHAModel _model)
        //{
            
        //    in_calculation = true;
        //    //Binary search Method
        //    CalculationStatus status = CalculationStatus.CALC_ERR;
        //    dlsAppro = false;
        //    int loopCount = 0;
        //    double dlsHigh = 10, dlsLow = -10, dlsMiddle = 0, bitForceH = 0, bitForceL = 0, bitForceM = 0;
        //    bool success = false, calcHigh = true, calcLow = true;
            
        //    while(true)
        //    {
        //        //Console.WriteLine(loopCount.ToString());
        //        //Console.WriteLine("      DLS High: " + dlsHigh.ToString() + "      DLS Low: " + dlsLow.ToString());
        //        success = false;

        //        if(calcHigh)
        //        {
        //            while (true)
        //            {
        //                success = GetBitForce(ref _model, dlsHigh, out bitForceH);
        //                if (bitForceH != -999999)
        //                    break;
        //                dlsHigh -= (dlsHigh - dlsLow) /5 ;
        //            }
        //            if (success)
        //                break;
        //        }

        //        if(calcLow)
        //        {
        //            while (true)
        //            {
        //                success = GetBitForce(ref _model, dlsLow, out bitForceL);
        //                if (bitForceL != -999999)
        //                    break;
        //                dlsLow += (dlsHigh - dlsLow) / 5;
        //            }
        //            if (success)
        //                break;
        //        }

        //        dlsMiddle = (dlsHigh + dlsLow) / 2;

        //        int middeCount = 0;
        //        while (middeCount < 5)
        //        {
        //            success = GetBitForce(ref _model, dlsMiddle, out bitForceM);
        //            if (bitForceM != -999999)
        //                break;
        //            dlsMiddle += (dlsHigh - dlsMiddle) / 5;
        //            middeCount++;
        //        }
        //        if (success)
        //            break;
        //        if (middeCount >= 5)
        //            break;
			
        //        Console.WriteLine("bit High: " + bitForceH.ToString() + "      bit Low: " + bitForceL.ToString() + "   bit Middle: " + bitForceM.ToString());
        //        if(bitForceH * bitForceL < 0)
        //        {
        //            if(bitForceH * bitForceM < 0)
        //            {
        //                dlsLow = dlsMiddle;
        //                bitForceL = bitForceM;
        //                calcHigh = calcLow = false;
        //            }
        //            else
        //            {
        //                dlsHigh = dlsMiddle;
        //                bitForceH = bitForceM;
        //                calcHigh = calcLow = false;
        //            }
        //        }
        //        else
        //        {
        //            if(bitForceM * bitForceH < 0) 
        //            {
        //                dlsHigh = dlsMiddle;
        //                bitForceH = bitForceM;
        //                calcHigh = calcLow = false;
        //            }
        //            else
        //            {
        //                dlsLow = dlsMiddle;
        //                bitForceL = bitForceM;
        //                calcHigh = calcLow = false;
        //            }
        //        }
        //        if( Math.Abs(dlsHigh - dlsLow) <= 0.001 || loopCount > 30)
        //        {
        //            success = false;
        //            break;
        //        }

        //        if (CalcEvent != null)
        //            CalcEvent(new BHAModelEventArgs(status, CalculationOption.CALC_OPT_RATE, false, DLS, _model.GetStablizer(0).force));
				
        //        loopCount++;
        //    }

        //    if (success)
        //    {
        //        dlsMiddle = _model.DoglegSeverity;
        //        dlsLow = _model.DoglegSeverity - 0.1;
        //        //dlsHigh = _model.DoglegSeverity + 0.3;
        //        //GetBitForce(ref _model, dlsHigh, out bitForceH);
        //        GetBitForce(ref _model, dlsLow, out bitForceL);

        //        if (bitForceL < bitForceM)
        //        {
        //            dlsMiddle = dlsLow - 0.1;
        //            //InitEZPilot(dlsMiddle, ToolParam, ref _model);
        //            bool flag = false;
                    
        //            while (true)
        //            {
        //                GetBitForce(ref _model, dlsMiddle, out bitForceM);
        //                if (bitForceM > 0 && flag)
        //                {
        //                    dlsLow = dlsMiddle;
        //                    bitForceL = bitForceM;
        //                    break;
        //                }
        //                else if (bitForceM < 0 && bitForceM != -999999)
        //                {
        //                    dlsHigh = dlsMiddle;
        //                    bitForceH = bitForceM;
        //                    flag = true;
        //                }

        //                dlsMiddle -= 0.1;
        //            }

        //            dlsMiddle = (bitForceL * dlsHigh - bitForceH * dlsLow) / (bitForceL - bitForceH);

        //            if (GetBitForce(ref _model, dlsMiddle, out bitForceM))
        //                success = true;
        //            else
        //            {
        //                success = false;
        //                dlsAppro = true;
        //            }
        //        }
        //    }
        //    else if (bitForceH < 0 && bitForceL > 0)
        //    {
        //        dlsMiddle = (bitForceL * dlsHigh - bitForceH * dlsLow) / (bitForceL - bitForceH);
        //        _model.DoglegSeverity = dlsMiddle;
        //        success = false;
        //        dlsAppro = true;
        //    }
        //    else
        //    {
        //        success = false;
        //        dlsAppro = false;
        //    }

        //    if (success) status = CalculationStatus.CALC_SUCCESS;
        //    else status = CalculationStatus.CALC_ERR;

			
        //    if (CalcEvent != null)
        //        CalcEvent(new BHAModelEventArgs(status, CalculationOption.CALC_OPT_RATE, true, DLS, _model.GetStablizer(0).force));

        //    in_calculation = false;

        //    return status;
        //}

        public CalculationStatus CalcEqRate(ref BHAModel bm)
        {
            bm.DoglegSeverity = 0.0;

            CalculationStatus st = CalculationStatus.CALC_ERR;

            first_run = true;
            in_calculation = true;

            if (bm.NumStab > 1)
            {
                InitEZPilot(bm.DoglegSeverity, toolParam, ref bm);

                bm.RestoreBHAConfig();

                st = CalcEqRate(ref bm, false);
            }

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                bm.RestoreBHAConfig();

                InitEZPilot(bm.DoglegSeverity, toolParam, ref bm);

                bm.RestoreBHAConfig();

                st = CalcEqRate(ref bm, true);
            }

            in_calculation = false;

            return st;
        }
        public CalculationStatus CalcEqRate(ref BHAModel bm, bool extendedMode)
        {
            ArrayList list = bm.GetOrigConfig();
            origConfig = list;

            in_calculation = true;
            CalculationStatus status = CalculationStatus.CALC_ERR;
            dlsAppro = false;
            double dlsHigh = 15, dlsLow = -15, dlsMiddle = 0, bitForceH = 0, bitForceL = 0, bitForceM = 0;
            bool success = false;

            while (true)
            {
                while (true)
                {
                    success = GetBitForce(ref bm, dlsLow, out bitForceL);
                    if (success)
                        break;
                    if (bitForceL != -999999)
                        break;
                    dlsLow += (dlsHigh - dlsLow) / 5;
                }
                if (success)
                    break;

                dlsMiddle = dlsLow;
                do 
                {
                    dlsMiddle += 0.1;
                    success = GetBitForce(ref bm, dlsMiddle, out bitForceM);
                } while (bitForceM == -999999);

                if (success)
                    break;

                dlsHigh = (bitForceL * dlsMiddle - bitForceM * dlsLow) / (bitForceL - bitForceM);

                if (GetBitForce(ref bm, dlsHigh, out bitForceH))
                    break;

                double step = 0.2;
                if (bitForceH > 0)              // find out the range for zero-acrossing
                {
                    dlsLow = dlsHigh;
                    dlsMiddle = dlsHigh + step;
                    while (true)
                    {
                        if(GetBitForce(ref bm, dlsMiddle, out bitForceM))
                            break;
                        if (bitForceM > 0)
                        {
                            dlsLow = dlsMiddle;
                            bitForceL = bitForceM;
                        }
                        else if (bitForceM < 0 && bitForceM != -999999)
                        {
                            dlsHigh = dlsMiddle;
                            bitForceH = bitForceM;
                            break;
                        }
                        dlsMiddle += step;
                    }
                }
                else if (bitForceH < 0 && bitForceH != -999999)
                {
                    dlsMiddle = dlsHigh - step;
                    while (true)
                    {
                        if (GetBitForce(ref bm, dlsMiddle, out bitForceM))
                            break;
                        if (bitForceM < 0 && bitForceM != -999999)
                        {
                            dlsHigh = dlsMiddle;
                            bitForceH = bitForceM;
                        }
                        else if (bitForceM > 0)
                        {
                            dlsLow = dlsMiddle;
                            bitForceL = bitForceM;
                            break;
                        }
                        dlsMiddle -= step;
                    }
                }
                else if (bitForceH == -999999)
                {
                    dlsMiddle = dlsHigh;
                    dlsLow = dlsMiddle - step;
                    while (true)
                    {
                        if (GetBitForce(ref bm, dlsLow, out bitForceL))
                            break;
                        if (bitForceL > 0)
                            break;
                        dlsLow -= step;
                    }
                    dlsHigh = dlsMiddle + step;
                    while (true)
                    {
                        if (GetBitForce(ref bm, dlsHigh, out bitForceH))
                            break;
                        if (bitForceH < 0 && bitForceH != -999999)
                            break;
                        dlsHigh += step;
                    }
                }


                int loopCount = 0;
                double subStep = (dlsHigh - dlsLow) / 10;       // zero across, binary search
                while (true)
                {
                    if (bitForceH * bitForceM < 0)
                    {
                        dlsLow = dlsMiddle;
                        bitForceL = bitForceM;
                    }
                    else
                    {
                        dlsHigh = dlsMiddle;
                        bitForceH = bitForceM;
                    }

                    dlsMiddle = (dlsLow + dlsHigh) / 2;

                    int subLoop = 0;
                    int maxLoop = 5;
                    while (true)
                    {
                        success = GetBitForce(ref bm, dlsMiddle, out bitForceM);
                        if (success)
                            break;
                        if (bitForceM != -999999)
                            break;
                        dlsMiddle -= subStep;
                        subLoop++;
                        if (subLoop > maxLoop)
                            break;
                    }

                    if (success || subLoop > maxLoop)
                        break;

                    loopCount++;
                    subStep /= 2;

                    if (Math.Abs(dlsHigh - dlsLow) <= 0.001 || loopCount > 10)
                    {
                        success = false;
                        break;
                    }
                }


                if (!success)       // if no results
                {
                    dlsMiddle = (bitForceL * dlsHigh - bitForceH * dlsLow) / (bitForceL - bitForceH);
                    bm.DoglegSeverity = dlsMiddle;
                    success = GetBitForce(ref bm, dlsMiddle, out bitForceM);
                }
                break;
            }

            if (success) 
                status = CalculationStatus.CALC_SUCCESS;
            else
            {
                status = CalculationStatus.CALC_ERR;
                if (bm.DoglegSeverity < -15 || bm.DoglegSeverity > 15)
                    dlsAppro = false;
                else
                    dlsAppro = true;
            }
            in_calculation = false;

            bm.SetOrigConfig(list);

            return status;
        }

		private bool GetBitForce(ref BHAModel bm, double Dls, out double bitForce)
		{
			bool success = false;
            CalculationStatus status = CalculationStatus.CALC_ERR;

            bm.SetOrigConfig(origConfig);
            bm.RestoreBHAConfig();

            HoleConfigData holeData = bm.holeSizeConfig[0];
            //double tempGauge = holeData.gauge;
            //getOriginalBHA(ref _model, false);
            //holeData.gauge = tempGauge;
            bm.holeSizeConfig[0] = holeData;
            bm.DoglegSeverity = DLS = Dls;
            InitEZPilot(bm.DoglegSeverity, ToolParam, ref bm);

            bm.SetOrigConfig(origConfig);
            bm.RestoreBHAConfig();

            status = CalculateForce(ref bm, _extendedMode);
            if (status == CalculationStatus.CALC_SUCCESS || status == CalculationStatus.CALC_REPERFORM)
                bitForce = bm.GetStablizer(0).force;
            else
                bitForce = -999999;
			if(Math.Abs(bitForce) < 10.0 && (status == CalculationStatus.CALC_SUCCESS || status == CalculationStatus.CALC_REPERFORM))
				success = true;

			return success;
		}

        public bool CheckMandrelClearance(ref BHAModel bm)
        {
            debugInfo = new EZPilotDebugInfo();

            sbDbg = new StringBuilder();
            sbDbg.AppendLine("Version: Sep 21th " + "  Results @ " + DateTime.Now.ToLongDateString());
            debugInfo.HousingContact = housingContact;
            if (housingContact)
            {
                sbDbg.AppendLine("Housing contact. " + " Fwall : " + wallForce.ToString("0.000"));
                debugInfo.WallForce = wallForce;
            }
            else wallForce = 0;

            double padheightUp = 0, padheightLow = 0;
            double hpad_Maj, lpad_Maj, hpad_Min, lpad_Min;

            calcRSTPads(housingAngle, out lpad_Maj, out lpad_Min, out hpad_Maj, out hpad_Min, ref padheightLow, ref padheightUp);
            sbDbg.AppendLine("CAL:  " + toolParam.optCam.ToString("0.0000") + "   CAU: " + toolParam.camSize.ToString("0.000"));
            sbDbg.AppendLine("Delta_Y:  " + Delta_Y.ToString("0.000") + "   Housing Force: " + housingForce.ToString("0.000"));
            sbDbg.AppendLine("Rpad MAJ:  " + Rpad_Maj.ToString("0.000") + "   Rpad MIN:  " + Rpad_Min.ToString("0.000"));
            sbDbg.AppendLine("X2(Center of Pad on RST Housing): " + X[1].ToString("0.000"));
            sbDbg.AppendLine("X4: " + X[3].ToString("0.00000") + "      X5: " + X[4].ToString("0.0000") + "    X6: " + X[5].ToString("0.0000"));
            sbDbg.AppendLine("Housing Angle : " + housingAngle.ToString("0.00000"));
            sbDbg.AppendLine("Pad Height Low:  " + padheightLow.ToString("0.00000") + "   Pad Height Up:  " + padheightUp.ToString("0.00000"));
            sbDbg.AppendLine("Lower Pad (Maj):  " + lpad_Maj.ToString("0.00000") + "   Lower Pad (Min):  " + lpad_Min.ToString("0.00000")
                + "   Upper Pad (Maj):  " + hpad_Maj.ToString("0.00000") + "   Upper Pad (Min):  " + hpad_Min.ToString("0.00000"));

            debugInfo.CAL = toolParam.optCam;
            debugInfo.CAU = toolParam.camSize;
            debugInfo.DeltaY = Delta_Y;
            debugInfo.HousingForce = housingForce;
            debugInfo.RpadMajor = Rpad_Maj;
            debugInfo.RpadMinor = Rpad_Min;
            debugInfo.X2 = X[1];
            debugInfo.X4 = X[3];
            debugInfo.X5 = X[4];
            debugInfo.X6 = X[5];
            debugInfo.HousingAngle = housingAngle;
            debugInfo.PadHeightLower = padheightLow;
            debugInfo.PadHeightUpper = padheightUp;
            debugInfo.LowerPadMajor = lpad_Maj;
            debugInfo.LowerPadMinor = lpad_Min;
            debugInfo.UpperPadMajor = hpad_Maj;
            debugInfo.UpperPadMinor = hpad_Min;

            if (bm.GetStablizer(1).stbType != StbType.STAB_Stabilizer) lowPadIndex = 1;
            else lowPadIndex = 2;

            bm.rstPadIndex = lowPadIndex;
            Stabilizer stbL = bm.GetStablizer(lowPadIndex);
            Stabilizer stbH = bm.GetStablizer(lowPadIndex + 1);

            if (stbL != null)
            {
                double stbL_gauge = stbL.gauge * 12;
                sbDbg.AppendLine("Solution:  " + "Low Pad:   " + stbL.stbType.ToString() + "  " + stbL_gauge.ToString("0.000001"));
            }

            if (stbH != null)
            {
                double stbH_gauge = stbH.gauge * 12;
                sbDbg.AppendLine("Solution:  " + "Upper Pad: " + stbH.stbType.ToString() + "  " + stbH_gauge.ToString("0.000001"));
            }
            sbDbg.AppendLine("  ");

            debugInfo.LowerPadSolutionType = stbL.stbType;
            debugInfo.UpperPadSolutionType = stbH.stbType;
            debugInfo.LowerPadSolution = stbL.gauge * 12;
            debugInfo.LowerPadSolution = stbH.gauge * 12;

            //Internal contact
            int n = bm.RSTBtmCollarIndex;
            if (n <= 0) return false;

            DrillCollar dc = bm.GetDrillCollar(n);
            double initPos = dc.bitDistance;


            //			double start = 30.308 / 12.0, end = 158.808 / 12.0;
            //			if (rstType == RSTModelType.RST_850_MK4_PUSH || rstType == RSTModelType.RST_850_MK4_POINT)
            //			{
            //				start = 20.678 / 12.0;
            //				end = 123.979 / 12.0;
            //			}

            double start = lowPadPos / 12.0;
            double end = upPadPos / 12.0;
            double pos = start;

            bool cont = true, contact = false;
            double D1 = bm.GetDeflection(lowPadPos / 12.0 + initPos) * 12.0;
            double D2 = bm.GetDeflection(upPadPos / 12.0 + initPos) * 12.0;

            sbDbg.AppendLine("D1:  " + D1.ToString("0.00000") + "   D2:  " + D2.ToString("0.00000"));

            debugInfo.D1 = D1;
            debugInfo.D2 = D2;

            sbDbg.AppendLine("Position  ".PadLeft(12) + "CL_Clearance".PadLeft(14) + "CSx".PadLeft(6) + "S".PadLeft(6) +
                "Deflection".PadLeft(16)+"E".PadLeft(5)+"Delta_CLR".PadLeft(13)+"Interference(HS)".PadLeft(18)+
                "Interference(LS)".PadLeft(18));

            sbDbg.AppendLine("(in)".PadLeft(8) + "(in)".PadLeft(14) + "(in)".PadLeft(10) + "(in)".PadLeft(8) +
                "(in)".PadLeft(11) + "(in)".PadLeft(9) + "(in)".PadLeft(9) + "(in)".PadLeft(15) +
                "(in)".PadLeft(18));
            
            while (cont)
            {
                double defl = bm.GetDeflection(pos + initPos) * 12.0;

                // hardcoded clearances 0mm Cam Offset
                double t_defl = 0.645;		// RST1225
                if (rstType == RSTModelType.RST_850_MK3_PUSH || rstType == RSTModelType.RST_850_MK3_POINT)
                {
                    t_defl = 0.250;
                    if (pos >= start + 0.710 && pos <= start + 3.500)
                    {
                        t_defl = 0.345;
                    }
                    if (pos >= start + 3.500 && pos <= start + 8.050)
                    {
                        t_defl = 0.380;
                    }
                    if (pos >= start + 8.050 && pos <= start + 8.900)
                    {
                        t_defl = 0.385;
                    }
                }
                if (rstType == RSTModelType.RST_850_MK3LE_PUSH || rstType == RSTModelType.RST_850_MK3LE_POINT)
                {
                    t_defl = 0.250;
                    if (pos >= start + 0.430 && pos <= start + 0.615)
                    {
                        t_defl = 0.375;
                    }
                    if (pos >= start + 0.615 && pos <= start + 3.372)
                    {
                        t_defl = 0.518;
                    }
                    if (pos >= start + 3.372 && pos <= start + 7.372)
                    {
                        t_defl = 0.555;
                    }
                    if (pos >= start + 7.372 && pos <= start + 7.970)
                    {
                        t_defl = 0.518;
                    }
                    if (pos >= start + 7.970 && pos <= start + 8.650)
                    {
                        t_defl = 0.468;
                    }
                    if (pos >= start + 8.650 && pos <= start + 8.800)
                    {
                        t_defl = 0.393;
                    }
                }

                double L = upPadPos - lowPadPos;
                double L0 = pos * 12.0 - lowPadPos;
                double R = bm.R * 12.0;
                double alpha = L / R;
                double h = R * (1 - Math.Cos(alpha / 2));
                double C = 2 * Math.Sqrt(h * (2 * R - h));
                double x = C / 2 - R * Math.Sin(alpha * (0.5 - L0 / L));
                double S = (D2 - D1) * x / C;
                double E = R * (Math.Cos(alpha * (0.5 - L0 / L)) - Math.Cos(alpha / 2));

                double delta_clr = defl + E - D1 - S;

                double CL_Clr = t_defl;
                //				double delta = D1 + (D2 - D1) * (pos * 12.0 - lowPadPos) / L; 
                //				double clr = E1 + Math.Abs(defl) - Math.Abs(delta);

                //				double delta_Cam = elow + (eup - elow) * (pos * 12.0 - lowPadPos) / L;
                double CSx = (toolParam.camSize / 25.4 - toolParam.optCam / 25.4) * x / C;
                double delta_Cam = toolParam.optCam / 25.4 + (toolParam.camSize / 25.4 - toolParam.optCam / 25.4) * x / C;

                double ILS = CL_Clr - delta_Cam - delta_clr;
                double IHS = CL_Clr + delta_Cam + delta_clr;

                if (DLS < 0)
                {
                    ILS = CL_Clr + delta_Cam - delta_clr;
                    IHS = CL_Clr - delta_Cam + delta_clr;
                }

                if (ILS < 0 || IHS < 0) contact = true;

                    string dbgString = (string)(pos * 12.0).ToString("0.000").PadLeft(9) + (string)CL_Clr.ToString("0.0000").PadLeft(14) + 
                        (string)CSx.ToString("0.000").PadLeft(9) + (string)S.ToString("0.0000").PadLeft(10) + (string)defl.ToString("0.0000").PadLeft(10)+
                        (string)E.ToString("0.0000").PadLeft(9) + (string)delta_clr.ToString("0.0000").PadLeft(10) + string.Format("{0:F3}", IHS).PadLeft(14) +
                        string.Format("{0:F3}", ILS).PadLeft(18);
                    sbDbg.AppendLine(dbgString);

                    EZPilotDebugInfo.Row r = new EZPilotDebugInfo.Row();
                    r.Position = pos * 12;
                    r.CLClearance = CL_Clr;
                    r.CSx = CSx;
                    r.S = S;
                    r.Deflection = defl;
                    r.E = E;
                    r.DeltaClr = delta_clr;
                    r.InterferenceHS = IHS;
                    r.InterferenceLS = ILS;
                    debugInfo.MandrelData.Add(r);

                if (pos >= end) cont = false;
                pos += 0.1;
            }

            dbgList.Add(sbDbg.ToString());
            sbDbg.Clear();

            return contact;
        }


		private double GetUpdatedeDefl(double r, double L0, double L)
		{
			double alpha = L / r;
			double E = r * (Math.Cos(alpha * (0.5 - L0 / L)) - Math.Cos(alpha / 2));
			return E;
		}

		private CalculationStatus UpdateRSTPadsAndCalc(ref BHAModel bm, 
			ref double dFL, ref double dFH,
			double lpad_Maj, double hpad_Maj, 
			double lpad_Min, double hpad_Min)
		{
			double lpad_hs, lpad_ls, hpad_hs, hpad_ls;

			if(DLS > 0 )//Build
			{
				lpad_ls = lpad_Maj;
				hpad_ls = hpad_Maj;
				lpad_hs = lpad_Min;
				hpad_hs = hpad_Min;
			}
			else//Drop
			{
				lpad_ls = lpad_Min;
				hpad_ls = hpad_Min;
				lpad_hs = lpad_Maj;
				hpad_hs = hpad_Maj;
			}
			
			bm.rstPadIndex = this.lowPadIndex;
			Stabilizer stbL = bm.GetStablizer(lowPadIndex);
			Stabilizer stbH = bm.GetStablizer(lowPadIndex + 1);
            if (stbH == null)
            {
                return CalculationStatus.CALC_ERR;
            }
			double dL = stbL.bitDistance, dH = stbH.bitDistance;

			StbType or, or1;

            if ((bm.ToolFace < 60 && (int)rstType % 2 == 1)// push enum are odd
                || (bm.ToolFace > 60 && (int)rstType % 2 == 0))// point enum are even
            {
                or = StbType.STAB_LSide;
                or1 = StbType.STAB_HSide;
            }
            else if ((bm.ToolFace > 60 && (int)rstType % 2 == 1)
                || (bm.ToolFace < 60 && (int)rstType % 2 == 0))
            {
                or = StbType.STAB_HSide;
                or1 = StbType.STAB_LSide;
            }
            else
            {
                or = StbType.STAB_HSide;
                or1 = StbType.STAB_LSide;
                MessageBox.Show("Wrong!");

            }

			stbL.stbType = or;
			if(stbL.stbType == StbType.STAB_LSide) stbL.gauge = lpad_ls / 12;
			else stbL.gauge = lpad_hs / 12;

			stbH.stbType = or;
			if(stbH.stbType == StbType.STAB_LSide) stbH.gauge = hpad_ls / 12;
			else stbH.gauge = hpad_hs / 12;
			
	
			if (bm.CalculateForce(_extendedMode) == CalculationStatus.CALC_SUCCESS)
			{
				dFL = bm.GetStbForce(dL);
				dFH = bm.GetStbForce(dH);

				if (dFL != 0 && dFH != 0)
					return CalculationStatus.CALC_SUCCESS;
			}

			bm.RestoreBHAConfig();

			stbL = bm.GetStablizer(lowPadIndex);
			stbH = bm.GetStablizer(lowPadIndex + 1);

			stbL.stbType = or;
			if(stbL.stbType == StbType.STAB_LSide) stbL.gauge = lpad_ls / 12;
			else stbL.gauge = lpad_hs / 12;

			stbH.stbType = or1;
			if(stbH.stbType == StbType.STAB_LSide) stbH.gauge = hpad_ls / 12;
			else stbH.gauge = hpad_hs / 12;

            if (bm.CalculateForce(_extendedMode) == CalculationStatus.CALC_SUCCESS)
			{
				dFL = bm.GetStbForce(dL);
				dFH = bm.GetStbForce(dH);

				if (dFL != 0 && dFH != 0)
					return CalculationStatus.CALC_SUCCESS;
			}

			bm.RestoreBHAConfig();
			
			stbL = bm.GetStablizer(lowPadIndex);
			stbH = bm.GetStablizer(lowPadIndex + 1);

			stbL.stbType = or1;
			if(stbL.stbType == StbType.STAB_LSide) stbL.gauge = lpad_ls / 12;
			else stbL.gauge = lpad_hs / 12;

			stbH.stbType = or;
			if(stbH.stbType == StbType.STAB_LSide) stbH.gauge = hpad_ls / 12;
			else stbH.gauge = hpad_hs / 12;

            if (bm.CalculateForce(_extendedMode) == CalculationStatus.CALC_SUCCESS)
			{
				dFL = bm.GetStbForce(dL);
				dFH = bm.GetStbForce(dH);

				if (dFL != 0 && dFH != 0)
					return CalculationStatus.CALC_SUCCESS;
			}

			bm.RestoreBHAConfig();
			stbL = bm.GetStablizer(lowPadIndex);
			stbH = bm.GetStablizer(lowPadIndex + 1);
			
			stbL.stbType = or1;
			if(stbL.stbType == StbType.STAB_LSide) stbL.gauge = lpad_ls / 12;
			else stbL.gauge = lpad_hs / 12;

			stbH.stbType = or1;
			if(stbH.stbType == StbType.STAB_LSide) stbH.gauge = hpad_ls / 12;
			else stbH.gauge = hpad_hs / 12;

            if (bm.CalculateForce(_extendedMode) == CalculationStatus.CALC_SUCCESS)
			{
				dFL = bm.GetStbForce(dL);
				dFH = bm.GetStbForce(dH);

				if (dFL != 0 && dFH != 0)
					return CalculationStatus.CALC_SUCCESS;
			}

			return CalculationStatus.CALC_ERR;
		}

	}
}
