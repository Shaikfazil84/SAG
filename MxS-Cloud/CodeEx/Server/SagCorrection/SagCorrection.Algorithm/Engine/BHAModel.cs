// *******************************************************************//
// * Copyright @
// * Energy Service Group, Halliburton
// * 
// * Min Wu
// * Version: Nov 2009
// *******************************************************************//
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

using System.IO;
using System.Reflection;
using System.Globalization;

namespace GenericBHAModel
{

	#region enums
	public enum ChartType
	{
		E_DISP,
		E_SLOPE,
		E_MOMENT,
		E_SHEAR,
        E_STRESS,          // Bending stress -- add by Xiaobin 04/07/2009
        E_E_STRESS,        // Endurance stress -- add by Xiaobin 04/07/2009
	}

	public enum CalculationStatus
	{
		CALC_SUCCESS,
		CALC_NOT_CONVERGED,
		CALC_FORCE_ERR,
		CALC_REPERFORM,
		CALC_WBCONTACT,
		CALC_ERR,
	}

	public enum CalculationOption
	{
		CALC_OPT_FORCE = 0,
		CALC_OPT_RATE,
		CALC_OPT_FORMATIONINDEX,
		CALC_OPT_PREDICT,
		CALC_OPT_SENSITIVITY,
		CALC_OPT_SURVEYCORRECT,
		CALC_OPT_WHIRL,
		CALC_OPT_FORMINDEXLOG,
		CALC_OPT_SLOPE,
        CALC_OPT_STEERINGEFFICIENCY,
	}
    public enum RATE
    {
        BUILD,
        TURN,
    }
	#endregion

	public class BHAModel
	{
		#region variable definition
		private const double MIN_CONTACT = 0.0001;
		private const double MAXL = 400;

		internal List<BaseItem> _bhaComponents = new List<BaseItem>();
		private List<BaseItem> _origBhaComponents = new List<BaseItem>();
        private List<Stabilizer> _origStabilizers = new List<Stabilizer>();
		private int[] _stbIndex;
		private int[] _dcIndex;
		private int[] _bendIndex;
        internal int[] OrigStbIdx;
        internal int[] OrigDCIdx;
        internal int[] OrigBendIdx;

		private double [,] _sectionBuf; 

		private double _holeDLS = 0;           //              ' Dog Leg Severity
        private double gHoleDLS2 = 0;           // ' can be negative
		private double _incl = 0;             //                 ' Incl. at bit
		private double _mudWt = 0;             //                ' Mud Weight
		private double _alz = 0;             //                  ' Start of curvature, Dist from bit along z-azis (A)
		private double _formIndex = 0;
		private double _bitAngle = 0;
		private double _toolFace = 0;
		private double _defl = 100.0;
        private double gBuild = 0;          // rad
        private double gTurn = 0;           // rad

		private CalculationStatus _status;
		private double L;
		private double _initL = 50;
		private bool _converged = true;
		private int _numRetry = 0;
		private double _topCompDist, _topStbDist;

		private double[] _FA;			
		private double[] _FG;			
		private double[] _LX;			
		private double[] _GA;			
		private double[] _XA;
        private double[] WZ;  //buckling factor  Add by Xiaobin 04/07/2009
        private double[] ES;  //endurance stress Add by Xiaobin 04/07/2009

        private List<double[,]> _dcCoeff_A = new List<double[,]>();
        private List<double[]> _dcCoeff_B = new List<double[]>();

		private double[] _LS;
		private double[] _DA;
		private double[] _H0;
		private int[] _errCount;

		private double _gamma;
		private double _radius;

		private  bool _wbContact = false;
		private  bool _stbContact = false;

		private bool _usePseudoStb = false;
		private double _pseudoStbDist = 0;
		private double _pseudoStbGauge = 0;

        private bool useOuija = false;

        private double _rateConvergenceCondition = 3.0;
        private double _rateConvergenceTarget = 0.0;

        public double SceCoeff { get; set; }
        public bool UseSCE { get; set; }

		#endregion

		#region events
		public delegate void CalcEventHandler(BHAModelEventArgs e);
		public event CalcEventHandler CalcEvent;
		#endregion

		public BHAModel() 
		{
			Stabilizer stbBit = new Stabilizer();
			stbBit.bitDistance = 0;
			AddBHAItem(stbBit);
		}

		#region properties

        public bool userDLS = false;
        public RATE rate = RATE.BUILD;
		public double Inclination
		{
			get	{ return _incl * UnitConv.CONV_RD; }
			set	{ _incl = value * UnitConv.CONV_DR;	}
		}

		public double DoglegSeverity
		{
			get	{ return _holeDLS * UnitConv.CONV_RD; }
			set	{ _holeDLS = value * UnitConv.CONV_DR;	}
		}

        public double DoglegSeverity2
        {
            get { return gHoleDLS2 * UnitConv.CONV_RD; }
            set { gHoleDLS2 = value * UnitConv.CONV_DR; }
        }

		public double FormationIndex
		{
			get { return _formIndex; }
			set { _formIndex = value; }
		}

		public double HoleSize
		{
			get	
            {
                if (holeSizeConfig != null && holeSizeConfig.Count > 0)
                    return holeSizeConfig[0].gauge;
                else
                    return 0.0;
            }
		}
        public double MaxHoleSize
        {
            get
            {
                if (holeSizeConfig != null && holeSizeConfig.Count > 0)
                {
                    double maxHS = holeSizeConfig[0].gauge;
                    for (int i = 0; i < holeSizeConfig.Count; i++)
                    {
                        if (holeSizeConfig[i].gauge > maxHS) maxHS = holeSizeConfig[i].gauge;
                    }
                    return maxHS;
                }
                else
                    return 0.0;
            }
        }


        public double DepthStep
        {
            get
            {
                return _depthStep;
            }
        }

		public double MudWeight
		{
			get { return _mudWt; }
			set	{ _mudWt = value;	}
		}

        public double WOB
        {
            get
            {
                if (holeSizeConfig != null && holeSizeConfig.Count > 0)
                    return holeSizeConfig[0].wob;
                else
                    return 0.0;
            }
        }

		public double ToolFace
		{
			get 
            { 
                return _toolFace;	
            }
            set
            {
                // keep values between 0 and 360
                if (value < 0)
                {
                    _toolFace = 360 + value % 360;
                }
                else
                {
                    _toolFace = value % 360;
                }
            }
		}

		public double Deflection
		{
			get { return _defl;	}
			set { _defl = value;	}
		}

		public bool UsePseudoStb
		{
			get 
            { return _usePseudoStb;	}
			set { _usePseudoStb = value;	}
		}

        public bool UseOuijaBoard
        {
            get { return useOuija; }
            set { useOuija = value; }
        }

        private int _maxStbCount = 20;
        public int MaxStbAllowed
        {
            get { return _maxStbCount; }
            set { _maxStbCount = value; }
        }

        public List<HoleConfigData> holeSizeConfig = new List<HoleConfigData>();
        public List<HoleConfigData> HoleSizes
        {
            get { return holeSizeConfig; }
            set { holeSizeConfig = value; }
            
        }

		public bool WellboreContact { get { return _wbContact; } }
		public double WellboreTangentDistance
        {
            get { return L;	}
            set { L = value; }
        }
		public int NumBHAItems { get { return _bhaComponents.Count; }	}
		public int NumStab { get { return _stbIndex.Length; } }
		public int NumDC { get { return _dcIndex.Length; } }
		public int NumBend { get { return _bendIndex.Length; } }
		public CalculationStatus CalcStatus	{ get { return _status; } }
		public double BitAngle
        {
            get { return _bitAngle * UnitConv.CONV_RD; }
            set { _bitAngle = value / UnitConv.CONV_RD; }
        }


        public double BuildRate
        {
            get { return gBuild * UnitConv.CONV_RD; }
            set { gBuild = value * UnitConv.CONV_DR; }
        }
        public double TurnRate
        {
            get { return gTurn * UnitConv.CONV_RD; }
            set { gTurn = value * UnitConv.CONV_DR; }
        }

		public double R{ get { return _radius; } }

        public int rstPadIndex = -999;
        public int RSTPadIndex
        {
            get { return rstPadIndex; }
            set { rstPadIndex = value; }
        }
		public int RSTBtmCollarIndex
		{
			get
			{
				if (rstPadIndex <= 0) return -999;

				Stabilizer stb = GetStablizer(rstPadIndex, true);
				return GetNextDCIndex(stb.bitDistance) - 1;
			}
		}

        public int vPliotPadIndex = -999;
        public int VPilotPadIndex
        {
            get { return vPliotPadIndex; }
            set { vPliotPadIndex = value; }
        }
        public double actVPilotPadExt = -999;
        public double VPilotPadExt
        {
            get { return actVPilotPadExt; }
            set { actVPilotPadExt = value; }
        }

        private double _depthStep = 0.1;     // ft

        public BaseItem TopComponent { get { return _bhaComponents[_bhaComponents.Count - 1]; } }

        private bool _useWholeBHA = false;
        public bool UseWholeBHA
        {
            get
            {
                return _useWholeBHA;
            }
            set
            {
                _useWholeBHA = value;
            }
        }

        public double RateConvergenceCondition
        {
            get { return _rateConvergenceCondition; }
            set { _rateConvergenceCondition = value; }
        }

        public double RateConvergenceTarget
        {
            get { return _rateConvergenceTarget; }
            set { _rateConvergenceTarget = value; }
        }
		#endregion

		#region BHAItem Function

		public void UpdateBHAItemIndex()
		{
            List<int> lstStb = new List<int>();
            List<int> lstDC = new List<int>();
            List<int> lstBend = new List<int>();

			for (int i = 0; i < _bhaComponents.Count; i++)
			{
				BaseItem item = _bhaComponents[i];

                if (item.GetType() == typeof(Stabilizer))
				{
					lstStb.Add(i);
				}
                else if (item.GetType() == typeof(DrillCollar))
				{
                    lstDC.Add(i);
				}
                else if (item.GetType() == typeof(Bend))
				{
                    lstBend.Add(i);
				}
    		}
            _stbIndex = lstStb.ToArray();
            _dcIndex = lstDC.ToArray();
            _bendIndex = lstBend.ToArray();

            lstStb.Clear(); lstDC.Clear(); lstBend.Clear();
            for (int i = 0; i < _origBhaComponents.Count; i++)
            {
                BaseItem item = _origBhaComponents[i];

                if (item.GetType() == typeof(Stabilizer))
                {
                    lstStb.Add(i);
                }
                else if (item.GetType() == typeof(DrillCollar))
                {
                    lstDC.Add(i);
                }
                else if (item.GetType() == typeof(Bend))
                {
                    lstBend.Add(i);
                }
            }

            OrigStbIdx = lstStb.ToArray();
            OrigDCIdx = lstDC.ToArray();
            OrigBendIdx = lstBend.ToArray();
        }

		public ArrayList GetOrigConfig()
        {
            ArrayList list = new ArrayList();

            foreach (BaseItem it in _origBhaComponents)
                list.Add(it.Duplicate());

            return list;
		}
        public void SetOrigConfig(ArrayList list)
        {
            _origBhaComponents.Clear();
            foreach (BaseItem it in list)
                _origBhaComponents.Add(it);

            UpdateBHAItemIndex();
        }

        public DrillCollar GetDrillCollar(int n)
        {
            return GetDrillCollar(n, false);
        }
        public DrillCollar GetDrillCollar(int n, bool original)
        {
            DrillCollar dc = null;
            if (original && n < OrigDCIdx.Length)
                dc = (DrillCollar)_origBhaComponents[OrigDCIdx[n]];
            else if (!original && n < NumDC)
                dc = (DrillCollar)_bhaComponents[_dcIndex[n]];
            return dc;
        }

        public Stabilizer GetStablizer(int n)
        {
            return GetStablizer(n, false);
        }
        public Stabilizer GetStablizer(int n, bool original)
        {
            try
            {
                Stabilizer stb = null;
                if (original && n < OrigStbIdx.Length)
                    stb = (Stabilizer)_origBhaComponents[OrigStbIdx[n]];
                else if (!original && n < NumStab)
                    stb = (Stabilizer)_bhaComponents[_stbIndex[n]];
                return stb;
            }
            catch
            {
                return null;
            }
        }

        public Stabilizer GetVPilotPad()
        {
            try
            {
                Stabilizer stb = null;

                Stabilizer origpad = GetStablizer(vPliotPadIndex - 1, true);
                for (int i = 0; i < NumStab; i++)
                    if (origpad.bitDistance.Equals(GetStablizer(i).bitDistance) && GetStablizer(i).IsPad())
                    {
                        stb = GetStablizer(i);
                        break;
                    }

                return stb;
            }
            catch
            {
                return null;
            }
        }

        //public DrillCollar GetDrillCollar(int n)
        //{
        //    if (n >= NumDC) return null;
        //    DrillCollar dc = (DrillCollar)_bhaComponents[_dcIndex[n]];
        //    return dc;
        //}

        //public Stabilizer GetStablizer(int n)
        //{
        //    if (n >= NumStab) return null;
        //    Stabilizer stb = (Stabilizer)_bhaComponents[_stbIndex[n]];
        //    return stb;
        //}

		public Stabilizer GetStablizerAtDepth(double d)
		{
            Stabilizer stb = null;
			for (int i = 0; i < NumStab; i++)
			{
				stb = (Stabilizer)_bhaComponents[_stbIndex[i]];
				if (stb.bitDistance == d) return stb;
			}
			return null;
		}

		public int GetBitBlade()
		{
			int blade = 0;		//default
			Stabilizer stb = GetStablizer(0);
			if (stb != null) blade = stb.numBlade;

			return blade;
		}

		public Bend GetBend(int n)
		{
            return GetBend(n, false);
		}
        public Bend GetBend(int n, bool original)
        {
            Bend b = null;
            if (original && n < OrigBendIdx.Length)
                b = (Bend)_origBhaComponents[OrigBendIdx[n]];
            else if (!original && n < NumBend)
                b = (Bend)_bhaComponents[_bendIndex[n]];
            return b;
        }

		public void AddBend(double distFromBit, double aAngle)
		{
			Bend bend = new Bend();
			bend.bitDistance = distFromBit;
			bend.angle = aAngle * UnitConv.CONV_DR;
  		 
			AddBHAItem(bend);
		}
		public void RemoveBend(int n)
		{
			_bhaComponents.RemoveAt(_bendIndex[n]);
			UpdateBHAItemIndex();
		}

		public void AddStablizer(double distFromBit, double gauge, int blade, StbType st)
        {
            AddStablizer(distFromBit, gauge, blade, st, false, true);
		}
        public void AddStablizer(double distFromBit, double gauge, int blade, StbType st, bool bearing)
        {
            AddStablizer(distFromBit, gauge, blade, st, bearing, true);
        }
        public void AddStablizer(double distFromBit, double gauge, int blade, StbType st, bool bearing, bool removable, double force = 0)
        {
            Stabilizer stab = new Stabilizer();
            stab.bitDistance = distFromBit;
            stab.gauge = gauge;
            stab.numBlade = blade;
            stab.stbType = st;
            stab.bearing = bearing;
            stab.removable = removable;
            stab.force = force;

            AddBHAItem(stab);
        }
		
        public void SetBitBlade(int n)
		{
			Stabilizer stb = GetStablizer(0);
			if (stb != null)
				stb.numBlade = n;
		}


		public void RemoveStabilizer(int n)
		{
			_bhaComponents.RemoveAt(_stbIndex[n]);
			UpdateBHAItemIndex();
		}

		public double GetStbForce(double d)
		{
			double f = 0.0;
			int n = NumStab;
			for (int i = 0; i < n; i++)
			{
				Stabilizer stb = GetStablizer(i);
				if (stb.bitDistance == d)
				{
					f = stb.force;
					break;
				}
			}
			return f;
		}

        public void AddDrillCollar(double distFromBit, double OD, double ID, double wt, string material, double E_B_Stress, double youngsMod = MMaterial.EI_Steel)
        {
            DrillCollar dc = new DrillCollar();
            dc.bitDistance = distFromBit;
            dc.OD = OD;
            dc.ID = ID;
            dc.StiffFactor = 1.0;
            dc.material = material;
            dc.E_B_Stress = E_B_Stress;    // Endurance bending stress - add by xiaobin song, 05/31/2009
            dc.YoungsModulus = youngsMod;
            dc.Density = wt;

            AddBHAItem(dc);
        }

        /// <summary>
        /// Keep for other application to build successfully
        /// </summary>
        public void AddDrillCollar(double distFromBit, double OD, double ID, double wt, string material)
        {
            AddDrillCollar(distFromBit, OD, ID, wt, material, 0);
        }

        /// <summary>
        /// Keep for other application to build successfully
        /// </summary>
        public void AddonDrillCollar(double distFromBit, double OD, double ID, double wt, string material)
        {
            AddonDrillCollar(distFromBit, OD, ID, wt, material, 0);
        }

        /// <summary>
        /// Keep for other application to build successfully
        /// </summary>
        public void AddDrillCollarForValidation(ref List<BaseItem> list, double distFromBit,
            double OD, double ID, double wt, string material)
        {
            AddDrillCollarForValidation(ref list, distFromBit, OD, ID, wt, material, 0);
        }

        public void AddonDrillCollar(double distFromBit, double OD, double ID, double wt, string material, double E_B_Stress)
        {
            DrillCollar dc = new DrillCollar();
            dc.bitDistance = distFromBit;
            dc.OD = OD;
            dc.ID = ID;
            dc.StiffFactor = 1.0;
            dc.material = material;
            dc.E_B_Stress = E_B_Stress;    // Endurance bending stress - add by xiaobin song, 05/31/2009

            //dc.YoungsMod = MMaterial.E_Steel;
            dc.Density = wt;
            dc.addOn = true;

            AddBHAItem(dc);
        }

        public void AddDrillCollarForValidation(ref List<BaseItem> list, double distFromBit,
            double OD, double ID, double wt, string material, double E_B_Stress)
        {
            DrillCollar dc = new DrillCollar();
            dc.bitDistance = distFromBit;
            dc.OD = OD;
            dc.ID = ID;
            dc.StiffFactor = 1.0;
            dc.material = material;
            dc.E_B_Stress = E_B_Stress;    // Endurance bending stress - add by xiaobin song, 05/31/2009
            //dc.YoungsMod = MMaterial.E_Steel;
            dc.Density = wt;

            dc.addOn = true;

            list.Add(dc);
        }

        public void RemoveDrillCollar(int n)
        {
            _bhaComponents.RemoveAt(_dcIndex[n]);
            UpdateBHAItemIndex();
        }

		private void RemoveAddOnDC()
		{
			for (int i = 0; i < _bhaComponents.Count; i++)
			{
				BaseItem item = _bhaComponents[i];
                if (item.GetType() == typeof(DrillCollar))
				{
					DrillCollar dc = (DrillCollar) item;
					if (dc.addOn)
					{
						_bhaComponents.Remove(item);
						i--;
					}
				}
			}

			UpdateBHAItemIndex();
		}

        public void CheckSlickMotor()
        {
            _slickMotor = false;

            var numStab = this.NumStab;

            if (numStab == 1)
            {
                _slickMotor = true;
            }
            else if (numStab <= 3 && NumBend > 0)
            {
                if (GetStablizer(numStab - 1).bitDistance < GetBend(NumBend - 1).bitDistance + 0.001)
                {
                    _slickMotor = true;
                }
            }
        }

        private void RemoveExtraComponents()
        {
            if (_slickMotor) return;

            bool foundStab = false;
            do
            {
                var item = _bhaComponents[_bhaComponents.Count - 1];
                if (item.GetType() == typeof(Stabilizer) || item.GetType() == typeof(Bend))
                    foundStab = true;
                else
                    _bhaComponents.RemoveAt(_bhaComponents.Count - 1);
            } while (!foundStab && _bhaComponents.Count > 0);

            UpdateBHAItemIndex();
        }

		public void AddBHAItem(BaseItem item)
		{
			int i;
            bool add = true;
            for (i = 0; i < _bhaComponents.Count; i++)
            {
                var bhaItem = _bhaComponents[i];
                if (item.bitDistance <= bhaItem.bitDistance)
                {
                    if (item.bitDistance == bhaItem.bitDistance && item.bitDistance > 0)
                    {
                        item.bitDistance -= 0.000001;

                        if (item.GetType() == typeof(Stabilizer) && bhaItem.GetType() == typeof(Stabilizer))
                        {
                            add = false;
                        }
                    }
                    break;
                }

            }
			if (add) _bhaComponents.Insert(i, item);
		}

        public double GetHoleSize(double distance)
        {
            if (holeSizeConfig.Count == 0) return -1;
            double hs = holeSizeConfig[0].gauge;

            if (holeSizeConfig.Count == 1)
            {
                hs = holeSizeConfig[0].gauge;
            }
            else
            {
                for (int idx = 1; idx < holeSizeConfig.Count; idx++)
                {
                    HoleConfigData hd = holeSizeConfig[idx];
                    if (hd.distance - distance > 0.001)   // since in fgstb, distance only save as 0.000
                    {
                        hs = holeSizeConfig[idx - 1].gauge;
                        break;
                    }
                    hs = hd.gauge;
                }
            }
            return hs;
        }

        public double GetWOB(double distance)
        {
            if (holeSizeConfig.Count == 0) return -1;
            double wob = holeSizeConfig[0].wob;

            if (holeSizeConfig.Count == 1)
            {
                wob = holeSizeConfig[0].wob;
            }
            else
            {
                for (int idx = 1; idx < holeSizeConfig.Count; idx++)
                {
                    HoleConfigData hd = holeSizeConfig[idx];
                    if (hd.distance - distance > 0.001)   // since in fgstb, distance only save as 0.000
                    {
                        wob = holeSizeConfig[idx - 1].wob;
                        break;
                    }
                    wob = hd.wob;
                }
            }

            if (wob == 0)
            {
                wob = 100;
            }

            return wob;
        }

        public string GetBHAModel(bool original)
		{
			StringBuilder sb= new StringBuilder();

            sb.Append("W-");

			int num = _bhaComponents.Count;
			if (original) num = _origBhaComponents.Count;

			for (int i = 2; i < num; i++)
			{
				BaseItem item;
				if (original)
					item = _origBhaComponents[i];
				else
					item = _bhaComponents[i];

                if (item.GetType() == typeof(Stabilizer))
				{
					Stabilizer stb = item as Stabilizer;
					if (stb.stbType == StbType.STAB_HSide || stb.stbType == StbType.STAB_LSide)
						sb.Append('P');
					else if (stb.stbType == StbType.STAB_Stabilizer)
						sb.Append('S');
					else
						sb.Append('U');
				}
                else if (item.GetType() == typeof(DrillCollar))
					sb.Append('X');
                else if (item.GetType() == typeof(Bend))
					sb.Append('B');
			}
			return sb.ToString();
		}

        public int GetNextDCIndex(double d)
        {
            return GetNextDCIndex(d, false, 0);
        }

        public int GetNextDCIndex(double d, double threshold)
        {
            return GetNextDCIndex(d, false, threshold);
        }
        public int GetNextDCIndex(double d, bool original, double threshold = 0)
        {
            int num = NumDC;
            if (original) num = OrigDCIdx.Length;
            for (int index = num - 1; index >= 0; index--)
            {
                DrillCollar dc = GetDrillCollar(index, original);
                if (d >= dc.bitDistance - threshold) return index;
            }
            return 0;
        }

        private int GetNextStbIndex(double d)
        {
            return GetNextStbIndex(d, false);
        }

        private int GetNextStbIndex(double d, bool original)
        {
            int num = NumStab;
            if (original) num = OrigStbIdx.Length;
            for (int index = num - 1; index >= 0; index--)
            {
                Stabilizer stab = GetStablizer(index, original);
                if (d >= stab.bitDistance) return index;
            }
            return 0;
        }
		private void SaveBHALogInfo()
		{
			try
			{
				//            If Not Directory.Exists(strLogFilePath) Then
				//                Directory.CreateDirectory(strLogFilePath)
				//            End If
				//
				string filePath = "C:\\BHAConfig.log";
				FileStream fs = new FileStream(filePath, FileMode.Create);
				StreamWriter sw = new StreamWriter(fs);

				sw.WriteLine("");
				sw.WriteLine("Stabilizers");
				
				for (int i = 0; i < NumStab; i++)
				{
					Stabilizer stb = GetStablizer(i);
                    sw.Write(stb.bitDistance.ToString("F4"));
					sw.Write("	");
                    sw.Write(stb.gauge.ToString("F4"));
					sw.Write("	");
                    sw.Write(stb.DF.ToString("F4"));
					sw.WriteLine();
				}
				
				sw.WriteLine("DrillCollars");
				for (int i = 0; i < NumDC; i++)
				{
					DrillCollar dc = GetDrillCollar(i);
                    sw.Write(dc.bitDistance.ToString("F4"));
					sw.Write("	");
					sw.Write(dc.OD.ToString("F4"));
					sw.Write("	");
                    sw.Write(dc.ID.ToString("F4"));
					sw.Write("	");
                    sw.Write(dc.F.ToString("F4"));
					sw.Write("	");
                    sw.Write(dc.G1.ToString("F4"));
					sw.Write("	");
                    sw.Write(dc.G2.ToString("F4"));
					sw.WriteLine();
				}
				sw.Close();
				fs.Close();
			}
			catch (Exception)
			{
			}
		}

		public void SaveBHAConfig()
		{
			_origBhaComponents.Clear();
			for (int i = 0; i < _bhaComponents.Count; i++)
			{
				//BaseItem item = _bhaComponents[i];
				var newItem = _bhaComponents[i].Duplicate();
				_origBhaComponents.Add(newItem);
			}
			UpdateBHAItemIndex();
		}

		public void RestoreBHAConfig()
		{
			_bhaComponents.Clear();
			for (int i = 0; i < _origBhaComponents.Count; i++)
			{
				var item = _origBhaComponents[i];
				var newItem = item.Duplicate();
				_bhaComponents.Add(newItem);
            }

            UpdateBHAItemIndex();

            if (_useWholeBHA == false)
            {
                if (_estimate)
                {
                    EstimateTopComponent(_sensorDistance);
                }
                else
                {
                    SetTopComponent(_depthCutoff);
                }
            }
		}
        
        public bool ValidateBHAConfig()
        {
            return ValidateBHAConfig(false);
        }

        public bool ValidateBHAConfig(bool addBendStab)
		{
            //var item = _bhaComponents[0];
            //if (item.GetType() != typeof(DrillCollar)) return false;
            //item = _bhaComponents[1];
            //if (item.GetType() != typeof(Stabilizer)) return false;
            if (!(_bhaComponents[0] is DrillCollar) || !(_bhaComponents[1] is Stabilizer)) return false;

			UpdateBHAItemIndex();

            
            if (addBendStab)
            {
                for (int i = 0; i < NumBend; i++)
                {
                    Bend b = GetBend(i);

                    int idx = GetNextDCIndex(b.bitDistance);
                    DrillCollar dc = GetDrillCollar(idx);
                    AddStablizer(b.bitDistance + 0.000001, dc.OD, 1, StbType.STAB_Pseudo, false, false);

                    UpdateBHAItemIndex();
                }
            }

            if (!_extendedMode)
            {
                RemoveExtraComponents();
            }

            if (NumStab > 1)
            {
                ValidateNonSlickBoreBHA();
            }
            else
            {
                ValidateSlickBoreBHA();
            }

            return true;
        }

        private void AddSlickWearBand()
        {
            var stb = GetStablizerAtDepth(50.0);
            if (stb != null) return;

            var n = GetNextDCIndex(50.0);
            var dc = GetDrillCollar(n);
            AddStablizer(50.0, dc.OD + 0.1 / 12.0, 1, StbType.STAB_WB);        //Add slick wearband @ 50 ft;
            UpdateBHAItemIndex();

        }

        public bool CheckPadThickness(Stabilizer stb, ref double maxPad)
        {
            // vi 121541
            bool success = true;

            if (NumBend > 0)
            {
                Bend bend = GetBend(0);

                if (stb.IsPad())
                {
                    double max = GetHoleSize(stb.bitDistance) / 2 - GetDrillCollar(GetNextDCIndex(stb.bitDistance)).OD / 2 - bend.bitDistance * Math.Sin(bend.angle * UnitConv.CONV_DR);
                    if (stb.gauge > max)
                    {
                        success = false;
                        maxPad = max;
                    }
                }
            }

            return success;
        }

        private void ValidateSlickBoreBHA()
        {
            if (_bhaComponents.Count < 3)
            {
                DrillCollar dc = (DrillCollar)_bhaComponents[0];
                AddBend(1.0, 0);
                AddDrillCollarForValidation(ref _bhaComponents, 2.0, dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);
            }
            else
            {
                BaseItem item = _bhaComponents[2];
                if (item.GetType() != typeof(Bend))
                {
                    AddBend(item.bitDistance / 2, 0);       //add pseudo-bend
                }

                UpdateBHAItemIndex();

                item = _bhaComponents[_bhaComponents.Count - 1];
                if (item.GetType() != typeof(DrillCollar))
                {
                    DrillCollar dc = GetDrillCollar(NumDC - 1);
                    AddDrillCollarForValidation(ref _bhaComponents, item.bitDistance + 0.1, dc.OD, dc.ID, dc.Density, dc.material,dc.E_B_Stress);
                }
            }
            UpdateBHAItemIndex();
        }

        private void ValidateNonSlickBoreBHA()
        {
            RemoveAddOnDC();

            List<BaseItem> bhaList = new List<BaseItem>();
			DrillCollar lastDC = (DrillCollar)_bhaComponents[0];
			bhaList.Add(lastDC);	//add bit
			bhaList.Add(_bhaComponents[1]);	//add 1st dc
			
			bool addDC1 = false;
			bool addDC2 = false;
			double lastBD = 0;

            BaseItem item = _bhaComponents[2];

            DrillCollar dc_val = new DrillCollar(lastDC);
            dc_val.bitDistance = item.bitDistance / 2;
            dc_val.addOn = true;
            bhaList.Add(dc_val);

            if (item.GetType() == typeof(Stabilizer))
			{
				addDC1 = addDC2 = true;
			}
            else if (item.GetType() == typeof(DrillCollar))
			{
				addDC1 = true;
				lastDC = (DrillCollar)item;
			}

			bhaList.Add(_bhaComponents[2]);	//add 3rd item
			lastBD = item.bitDistance;

			for (int i = 3; i < _bhaComponents.Count; i++)	//Check stabilizers
			{
				item = _bhaComponents[i];
                if (item.GetType() != typeof(DrillCollar))
				{
					if (addDC1 && addDC2)
					{
						AddDrillCollarForValidation(ref bhaList, lastBD + (item.bitDistance - lastBD) / 3, 
							lastDC.OD , lastDC.ID , lastDC.Density, lastDC.material, lastDC.E_B_Stress);
						AddDrillCollarForValidation(ref bhaList, lastBD + (item.bitDistance - lastBD) / 2,
                            lastDC.OD, lastDC.ID, lastDC.Density, lastDC.material, lastDC.E_B_Stress);
					}
					else if (addDC1 || addDC2)
					{
						AddDrillCollarForValidation(ref bhaList, lastBD + (item.bitDistance - lastBD) / 2,
                            lastDC.OD, lastDC.ID, lastDC.Density, lastDC.material, lastDC.E_B_Stress);
					}
					addDC1 = addDC2 = true;
				}
				else
				{
					lastDC = (DrillCollar)item;
					addDC2 = addDC1;
					addDC1 = false;
				}
                
                    lastBD = item.bitDistance;                    
                    bhaList.Add(item);                
			}

            //_bhaComponents = (List<BaseItem>)bhaList.Clone();
            _bhaComponents = new List<BaseItem>();
            foreach (BaseItem it in bhaList)
                _bhaComponents.Add(it.Duplicate());

            UpdateBHAItemIndex();

            //Remove SB case 08/20/07
			Stabilizer stb = GetStablizer(1);
			int n = GetNextDCIndex(stb.bitDistance);
			DrillCollar dc = GetDrillCollar(n);
            
			AddonDrillCollar((stb.bitDistance + dc.bitDistance)/2,
                dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);
            
			UpdateBHAItemIndex();
            //

			if (NumStab <= 3)	//Fix ...BS... case 12/27
			{
				stb = GetStablizer(1);
				n = GetNextDCIndex(stb.bitDistance / 2);
				dc = GetDrillCollar(n);

                AddonDrillCollar(stb.bitDistance / 2, dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);

				UpdateBHAItemIndex();
			}


			if (NumBend > 0)
			{
				Bend b = GetBend(0);
				n = GetNextDCIndex(b.bitDistance);
				dc = GetDrillCollar(n);
				
				BaseItem it = _bhaComponents[_bendIndex[0] - 1];
				double diff = b.bitDistance - it.bitDistance;

                AddonDrillCollar(it.bitDistance + diff * 0.5, dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);
				
				UpdateBHAItemIndex();
				n = _bendIndex[0];

                if (n < _bhaComponents.Count - 1)
                {
                    it = _bhaComponents[n + 1];
                    if (item.GetType() != typeof(DrillCollar))
                    {
                        diff = it.bitDistance - b.bitDistance;
                        AddonDrillCollar(b.bitDistance + diff * 0.5, dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);
                        UpdateBHAItemIndex();
                    }
                }
                else
                {
                    AddonDrillCollar(b.bitDistance + 0.1, dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);
                    UpdateBHAItemIndex();
                }
			}

            //Add bottom DC 08/20/07, Fix 10/21/09
            stb = GetStablizer(NumStab - 1);
            n = GetNextDCIndex(stb.bitDistance);
            dc = GetDrillCollar(n);

            AddonDrillCollar((stb.bitDistance + dc.bitDistance) / 2,
                dc.OD, dc.ID, dc.Density, dc.material, dc.E_B_Stress);

            UpdateBHAItemIndex();

		}

        private void ValidateWBTangent()
        {
            if (_origStabilizers.Count >= 1)
            {
                var l = _origStabilizers.Last().bitDistance;

                var index = NumStab - 1;
                BaseItem topItem = null;
                for (int i = index; i > 0; i--)
                {
                    var stb = GetStablizer(i);
                    if (stb.stbType != StbType.STAB_Pseudo) break;

                    if (stb.bitDistance > l) topItem = stb;
                }

                if (topItem != null)
                {
                    L = topItem.bitDistance;
                    _bhaComponents.RemoveAll(x => (x is Stabilizer) && (x.bitDistance >= L));
                }

                UpdateBHAItemIndex();
            }
        }


        public bool ValidateCollarAndStb(ref string ErrMsg)
		{
			bool res = true;

            if (holeSizeConfig.Count == 0)
            {
                ErrMsg = "Error! There is no hole size information!";
                res = false;
            }
            else
            {
                foreach (BaseItem item in _bhaComponents)
                {
                    if (item.GetType() == typeof(DrillCollar))
                    {
                        DrillCollar dc = (DrillCollar)item;
                        double hs = GetHoleSize(dc.bitDistance);

                        if (dc.bitDistance == 0.0)
                        {
                            if (Math.Abs(dc.OD - GetHoleSize(dc.bitDistance)) < 0.00001)
                            {
                                //ErrMsg = "Error! Bit OD can not be the same size as the hole size!  Check to make sure that the bit body/shank OD is being used - it should be smaller than the bit gauge.";
                                //res = false;
                            }
                        }

                        if (dc.ID <= 0.0 || dc.OD <= 0.0)
                        {
                            ErrMsg = "Error! Collar size must be a positive value!";
                            res = false;
                        }
                        else if (dc.OD <= dc.ID)
                        {
                            ErrMsg = "Error! OD must be larger than ID!";
                            res = false;
                        }
                        //else if (Math.Abs(dc.OD - GetHoleSize(dc.bitDistance)) < 0.00001)
                        //{
                        //    ErrMsg = "Error! Collar OD can not be the same size as the hole size!";
                        //    res = false;
                        //}
                        else if (dc.OD - hs > 0.00001 )
                        {
                            if (hs <= 0)
                            {
                                ErrMsg = "Error! Hole size must be a positive value!";
                                res = false;
                            }
                            else
                            {
                                ErrMsg = "Error! Collar OD must be smaller than the hole size!";
                                res = false;
                            }
                        }
                    }
                    else if (item.GetType() == typeof(Stabilizer))
                    {
                        Stabilizer stb = (Stabilizer)item;

                        if (stb.gauge <= 0)
                        {
                            ErrMsg = "Error! Stabilizer gauge must be a positive value!";
                            res = false;
                        }
                        else
                        {
                            double hs = GetHoleSize(stb.bitDistance);
                            if (stb.stbType == StbType.STAB_Stabilizer)
                            {
                                double t = stb.gauge - hs;
                                if (t > 0.00001)
                                {
                                    ErrMsg = "Error! Stabilizer gauge exceeds the hole size!";
                                    res = false;
                                }
                            }
                            else if (stb.stbType == StbType.STAB_HSide || stb.stbType == StbType.STAB_LSide)
                            {
                                double t = stb.gauge + GetDrillCollar(GetNextDCIndex(stb.bitDistance)).OD - hs;
                                if (t > 0.00001)
                                {
                                    ErrMsg = "Error! Pad thickness exceeds the hole size!";
                                    res = false;
                                }
                            }
                        }
                    }

                    if (!res) break;
                }
            }

			return res;
		}

        public void WriteWhirlInpout(string path, string fileName, double tangentValue, double maxRPM)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            FileStream fs = new FileStream(fileName, FileMode.Create);
            TextWriter writer = new StreamWriter(fs);

            string text = createWhirlInput(tangentValue, maxRPM);
           
            writer.Write(text);

            writer.Close();
            fs.Close();
        }
        public string createWhirlInput(double tangentValue, double maxRPM)
        {
            StringBuilder sb = new StringBuilder();
            
            sb.AppendLine("Input file for WHIRL");
            sb.AppendLine("Hole size(in)    WOB(klbs)    Max RPM   Inclination    mud wt (ppg)");
            string dataString = string.Format(CultureInfo.InvariantCulture,"{0:F3},{1:F2},{2:F0},{3:F2},{4:F2}", HoleSize * 12f, WOB / 1000, maxRPM, Inclination, MudWeight / 7.48f);
            sb.AppendLine(dataString);
            sb.AppendLine("Length    Mat   ID    OD    Type");

            double lastDCPos = -1, lastDCOD = 0, lastDCID = 0;
            int t = 1;
            double len = 0;
            Stabilizer stb = new Stabilizer();
            DrillCollar dc = new DrillCollar();
            object lastitem = null;

            for (int i = 0; i < _origBhaComponents.Count; i++)
            {
                BaseItem item = (BaseItem)_origBhaComponents[i];

                if (item.bitDistance > tangentValue)
                {
                    break;
                }

                if (item.GetType() == typeof(DrillCollar))
                {
                    dc = (DrillCollar)item;
                    if (lastDCPos >= 0)
                    {
                        if (dc.bitDistance > 0.0)
                        {
                            t = 1;
                            len = dc.bitDistance - lastDCPos;
                            if (len > 0)
                            {
                                dataString = string.Format(CultureInfo.InvariantCulture, "{0:F3},1,{1:F3},{2:F3},{3:D}", len, lastDCID * 12f, lastDCOD * 12f, t);
                                sb.AppendLine(dataString);
                            }
                            lastDCPos = dc.bitDistance;
                            lastDCID = dc.ID;
                            lastDCOD = dc.OD;
                        }
                    }
                    else
                    {
                        lastDCPos = dc.bitDistance;
                        lastDCID = dc.ID;
                        lastDCOD = dc.OD;
                    }
                }
                else if (item.GetType() == typeof(Stabilizer))
                {
                    stb = (Stabilizer)item;
                    if (stb.stbType == StbType.STAB_WB) continue;

                    if (lastDCPos >= 0)
                    {
                        if (!IsStabilizerValid(stb.bitDistance)) continue;

                        len = stb.bitDistance - lastDCPos;
                        t = 1;
                        if (len > 0)
                        {
                            dataString = string.Format(CultureInfo.InvariantCulture, "{0:F3},1,{1:F3},{2:F3},{3:D}", len, lastDCID * 12f, lastDCOD * 12f, t);
                            sb.AppendLine(dataString);
                        }
                    }
                    len = 0;
                    t = 4;
                    dataString = string.Format(CultureInfo.InvariantCulture, "{0:F3},1,{1:F3},{2:F3},{3:D}", len, lastDCID * 12f, stb.gauge * 12f, t);
                    sb.AppendLine(dataString);
                    lastDCPos = stb.bitDistance;

                }

                lastitem = item;
            }
            t = 1;
            if (lastitem is DrillCollar)
            {
                DrillCollar dclast = (DrillCollar)lastitem;
                len = tangentValue - dclast.bitDistance;
            }
            else if (lastitem is Stabilizer)
            {
                Stabilizer stblast = (Stabilizer)lastitem;
                len = tangentValue - stblast.bitDistance;
            }
            dataString = string.Format(CultureInfo.InvariantCulture, "{0:F3},1,{1:F3},{2:F3},{3:D}", len, lastDCID * 12f, lastDCOD * 12f, t);
            sb.AppendLine(dataString);

            return Convert.ToString(sb.ToString(),CultureInfo.InvariantCulture);
        }

        private bool IsStabilizerValid(double pos)
        {
            for (int i = 0; i < NumStab; i++)
            {
                Stabilizer stb = GetStablizer(i);
                if (stb != null && Math.Abs(pos - stb.bitDistance) < 0.0001)
                {
                    return true;
                }
            }
            return false;
        }

        public void Reset()
        {
            int blade = GetBitBlade();
            double bitGauge = 0;
            if (GetStablizer(0) != null) bitGauge = GetStablizer(0).gauge;
            _bhaComponents.Clear();
            _origBhaComponents.Clear();

            _dcCoeff_A.Clear();
            _dcCoeff_B.Clear();

            _stbIndex = null;
            _dcIndex = null;
            _bendIndex = null;
            rstPadIndex = -999;
            vPliotPadIndex = -999;

            Stabilizer stbBit = new Stabilizer();
            stbBit.bitDistance = 0;
            stbBit.numBlade = blade;
            stbBit.gauge = bitGauge;
            AddBHAItem(stbBit);

            UpdateBHAItemIndex();
        }

		#endregion

		#region Calculations
		#region initialization

		private void InitBendsAndPads()
		{
			for (int i = 0; i < NumBend; i++)
			{
				Bend bend = GetBend(i);
				double angle = bend.angle;
				if(rate == RATE.BUILD) 
                    bend.angle = (_defl * angle / 100.0) * Math.Cos(_toolFace * UnitConv.CONV_DR);
                else
                    bend.angle = (_defl * angle / 100.0) * Math.Abs(Math.Sin(_toolFace * UnitConv.CONV_DR));
			}
            
            // vi 121542
            for (int i = 0; i < NumStab; i++)
            {
                Stabilizer stb = GetStablizer(i);
                if (stb.IsPad() && stb.bearing == false)
                {
                    if (_toolFace < 60 || _toolFace > 300)
                    {

                    }
                    else if (_toolFace > 120 && _toolFace < 240)
                    {
                        if (stb.stbType == StbType.STAB_HSide)
                            stb.stbType = StbType.STAB_LSide;
                        else if (stb.stbType == StbType.STAB_LSide)
                            stb.stbType = StbType.STAB_HSide;
                    }
                    else
                    {
                        RemoveStabilizer(i);
                        _origStabilizers.RemoveAt(i);
                        i--;
                    }

                    //stb.gauge = stb.gauge * Math.Cos(_toolFace * UnitConv.CONV_DR);

                    //if (stb.gauge < 0)
                    //{
                    //    stb.gauge *= -1;

                    //    if (stb.stbType == StbType.STAB_HSide)
                    //        stb.stbType = StbType.STAB_LSide;
                    //    else if (stb.stbType == StbType.STAB_LSide)
                    //        stb.stbType = StbType.STAB_HSide;
                    //}
                }
            }
		}

        private void InitBHAModel(double Fctr)
        {
            double Ecc = 0;
            int num = NumDC;
            _dcCoeff_A.Clear();
            _dcCoeff_B.Clear();

            _FA = new double[num];
            _FG = new double[num];
            _LX = new double[num];
            _GA = new double[num];
            _XA = new double[num];
            WZ = new double[num];  //Add by Xiaobin 04/07/2009
            ES = new double[num];  //Add by Xiaobin 04/07/2009

            for (int i = 0; i < num; i++)
            {
                DrillCollar dc = GetDrillCollar(i);

                double hs = GetHoleSize(dc.bitDistance);
                double wob = 0;
                if (i < num - 1)
                {
                    wob = GetWOB(dc.bitDistance);
                }
                else
                {
                    Stabilizer stb = GetStablizer(NumStab - 1);
                    wob = GetWOB(stb.bitDistance);
                }

                if (dc != null)
                {
                    double DCArea = (dc.OD * dc.OD - dc.ID * dc.ID) * Math.PI / 4.0;
                    //dc.P = DCArea * dc.density - DCArea * _mudWt * 7.48;
                    dc.P = DCArea * dc.density - DCArea * _mudWt;	//use base unit remove 7.48 factor, 02/28/06
                    dc.b = (hs - dc.OD) / 2.0;

                    double YoungsMod = MMaterial.E_Steel;
                    if (dc.material != "Steel") YoungsMod = MMaterial.E_NONMAG;
                    dc.EI = YoungsMod * Math.PI * (dc.OD * dc.OD * dc.OD * dc.OD -
                        dc.ID * dc.ID * dc.ID * dc.ID) / (16 * 4);
                    dc.EI = dc.EI * dc.StiffFactor;
                    dc.F = Math.Sqrt(wob / (dc.EI * Fctr));

                    if (i == 0)
                        Ecc = 50000.0 * _formIndex / 100.0 * hs / 2.0 / (dc.EI * Fctr); // Only apply FI correction

                    _GA[i] = dc.G2 = (dc.P * Math.Sin(_incl)) / (2.0 * wob);
                    dc.G1 = (2 * dc.G2 - Ecc) / (dc.F * dc.F);

                    _FA[i] = dc.F;
                    _LX[i] = dc.bitDistance;
                    // caculate the buckling factor for different section of component  -- add by xiaobin, 04/07/2009
                    WZ[i] = Math.PI * (dc.OD * dc.OD * dc.OD) * (1 - (dc.ID / dc.OD) * (dc.ID / dc.OD) * (dc.ID / dc.OD) * (dc.ID / dc.OD)) / 32;
                    ES[i] = dc.E_B_Stress; //Endurance bending stress - add by Xiaobin 05/26/2009

                    if (i > 0)
                    {
                        _FG[i - 1] = _FA[i] / _FA[i - 1];
                        _XA[i - 1] = (_GA[i - 1] - _GA[i]) * (2.0 / _FA[i - 1] / _FA[i - 1] + _LX[i] * _LX[i])
                            - 2.0 * _GA[i] / _FA[i - 1] / _FA[i - 1] * (1.0 / _FG[i - 1] / _FG[i - 1] - 1.0);

                        double[,] coeff_A = new double[2, 2];
                        double[] coeff_B = new double[2];

                        double delta = _LX[i] * _FA[i - 1];

                        coeff_A[0, 0] = Math.Cos(_LX[i] * _FA[i]) * Math.Cos(_LX[i] * _FA[i - 1]) + _FG[i - 1] * Math.Sin(_LX[i] * _FA[i]) * Math.Sin(_LX[i] * _FA[i - 1]);
                        coeff_A[0, 1] = Math.Sin(_LX[i] * _FA[i]) * Math.Cos(_LX[i] * _FA[i - 1]) - _FG[i - 1] * Math.Cos(_LX[i] * _FA[i]) * Math.Sin(_LX[i] * _FA[i - 1]);
                        coeff_A[1, 0] = Math.Cos(_LX[i] * _FA[i]) * Math.Sin(_LX[i] * _FA[i - 1]) - _FG[i - 1] * Math.Sin(_LX[i] * _FA[i]) * Math.Cos(_LX[i] * _FA[i - 1]);
                        coeff_A[1, 1] = Math.Sin(_LX[i] * _FA[i]) * Math.Sin(_LX[i] * _FA[i - 1]) + _FG[i - 1] * Math.Cos(_LX[i] * _FA[i]) * Math.Cos(_LX[i] * _FA[i - 1]);

                        coeff_B[0] = 2.0 * (_GA[i - 1] - _GA[i]) / (_FA[i - 1] * _FA[i - 1]) * (_FA[i - 1] * _LX[i] * Math.Sin(_LX[i] * _FA[i - 1]) + Math.Cos(_LX[i] * _FA[i - 1]))
                            + 2.0 * _GA[i] / (_FA[i - 1] * _FA[i - 1]) * Math.Cos(_LX[i] * _FA[i - 1]) * (1.0 - 1.0 / (_FG[i - 1] * _FG[i - 1]));
                        coeff_B[1] = 2.0 * (_GA[i - 1] - _GA[i]) / (_FA[i - 1] * _FA[i - 1]) * (-_FA[i - 1] * _LX[i] * Math.Cos(_LX[i] * _FA[i - 1]) + Math.Sin(_LX[i] * _FA[i - 1]))
                            + 2.0 * _GA[i] / (_FA[i - 1] * _FA[i - 1]) * Math.Sin(_LX[i] * _FA[i - 1]) * (1.0 - 1.0 / (_FG[i - 1] * _FG[i - 1]));

                        _dcCoeff_A.Add(coeff_A);
                        _dcCoeff_B.Add(coeff_B);
                    }
                }            
            }

            //Init stablizer array
            num = NumStab;
            _LS = new double[num];
            _DA = new double[num];
            _H0 = new double[num];
            _errCount = new int[num];
            
			for (int i = 0; i < num; i++)
			{
				Stabilizer stab = GetStablizer(i);
				if (stab != null)
				{
					_LS[i] = stab.bitDistance;

					if (stab.stbType == StbType.STAB_HSide || stab.stbType == StbType.STAB_LSide)	//pad
					{
						int n = GetNextDCIndex(stab.bitDistance);
						DrillCollar dc = GetDrillCollar(n);
                        stab.DF = (GetHoleSize(dc.bitDistance) - dc.OD) / 2 - stab.gauge;
					}
					else	//regular stb
					{
                        stab.DF = (GetHoleSize(stab.bitDistance) - stab.gauge) / 2.0;
					}
				}
			}

			_radius = 1e10;
			if (Math.Abs(_holeDLS) > 0.00000001)
                _radius = 100 / _holeDLS;

            if (NumStab == 1)
            {
                _topCompDist = 0;
            }
            else
            {
                _topCompDist = TopComponent.bitDistance;
            }

            if (_topCompDist < 10) _topCompDist = 10;

            Stabilizer stb0 = GetStablizer(NumStab - 1);
            _topStbDist = stb0.bitDistance;

            _wbContact = false;
            _stbContact = false;
		}


		private void InitStabCoeff(int m)
		{
			int bitChk = 1;
			
			for (int i = 0; i < NumStab - 1; i++)
			{
				Stabilizer stab = GetStablizer(i + 1);

				if (stab.stbType == StbType.STAB_HSide)
				{
					_DA[i] = -stab.DF + FB(stab.bitDistance, 4);
				}
				else if ( stab.stbType == StbType.STAB_LSide)
				{
					_DA[i] = stab.DF + FB(stab.bitDistance, 4);
				}
				else
				{
					if ((m & bitChk) != 0)
						_DA[i] = -stab.DF + FB(stab.bitDistance, 4);
					else
						_DA[i] = stab.DF + FB(stab.bitDistance, 4);
				}

				_H0[i+1] = -0.3;
				bitChk *= 2;
			}
		}

		#endregion

		double [,] param = new double[4,3];

        private void CalcBHAModel()
        {
            int stabCount = NumStab - 1;

            // Limit combinations to prevent exponential blowup
            int maxCombinations = Math.Min((int)Math.Pow(2, stabCount), 4096);

            int cnt;
            for (cnt = 0; cnt < maxCombinations; cnt++)
            {
                InitStabCoeff(cnt);
                writeDebug("\n  init stab: " + cnt);

                this.L = TopComponent.bitDistance + _initL;
                _converged = true;
                _status = CalculationStatus.CALC_NOT_CONVERGED;

                // Adaptive initial perturbations based on problem scale
                double deltaL = Math.Max(1.0, this.L * 0.05);
                double deltaH = 0.1;

                double Ln = this.L + deltaL;
                double Hn = _H0[stabCount - 1] + deltaH;
                double Hn1 = _H0[stabCount] + deltaH;

                int lpCount = 0;
                const int maxIterations = 500;
                const double convergenceTol = 1e-6;
                const double relaxationFactor = 0.8; // Under-relaxation for stability

                for (int m = 0; m < 4; m++)
                    for (int n = 0; n < 3; n++)
                        param[m, n] = 0;

                double[] del = new double[3];
                double[] prevDel = new double[] { 1, 1, 1 };
                double prevNorm = double.MaxValue;

                do
                {
                    // Calculate secant parameters (reuse param[0] from previous iteration when possible)
                    Calc_SecantParam(L, _H0[stabCount - 1], _H0[stabCount], ref param[0, 0], ref param[0, 1], ref param[0, 2]);
                    Calc_SecantParam(Ln, _H0[stabCount - 1], _H0[stabCount], ref param[1, 0], ref param[1, 1], ref param[1, 2]);
                    Calc_SecantParam(L, Hn, _H0[stabCount], ref param[2, 0], ref param[2, 1], ref param[2, 2]);
                    Calc_SecantParam(L, _H0[stabCount - 1], Hn1, ref param[3, 0], ref param[3, 1], ref param[3, 2]);

                    CalcMatrix(ref param, ref del);

                    // Apply under-relaxation for improved stability
                    double currentNorm = Math.Sqrt(del[0] * del[0] + del[1] * del[1] + del[2] * del[2]);
                    double factor = (currentNorm > prevNorm) ? relaxationFactor * 0.5 : 1.0;

                    // Limit step size to prevent divergence
                    double maxStep = 50.0;
                    for (int i = 0; i < 3; i++)
                    {
                        del[i] = Math.Max(-maxStep, Math.Min(maxStep, del[i] * factor));
                    }

                    double temp = this.L;
                    this.L = this.L - del[0] * (this.L - Ln);
                    Ln = temp;

                    temp = _H0[stabCount - 1];
                    _H0[stabCount - 1] = _H0[stabCount - 1] - del[1] * (_H0[stabCount - 1] - Hn);
                    Hn = temp;

                    temp = _H0[stabCount];
                    _H0[stabCount] = _H0[stabCount] - del[2] * (_H0[stabCount] - Hn1);
                    Hn1 = temp;

                    lpCount++;
                    prevNorm = currentNorm;
                    Array.Copy(del, prevDel, 3);

                    CheckConvergence(this.L, del, ref _status, true, lpCount);

                } while (_converged && lpCount < maxIterations);

                if (_status == CalculationStatus.CALC_SUCCESS ||
                    _status == CalculationStatus.CALC_NOT_CONVERGED ||
                    _status == CalculationStatus.CALC_WBCONTACT)
                    break;
            }

            if (_stbContact == false && (_status == CalculationStatus.CALC_SUCCESS || _status == CalculationStatus.CALC_WBCONTACT))
            {
                double prevL = this.L;
                bool adjust = false;

                double cp = GetCollarProfileDeflection(this.L);

                if (cp < (GetHoleSize(this.L) / 2 - MIN_CONTACT))
                {
                    while (cp < GetHoleSize(this.L) / 2 - MIN_CONTACT)
                    {
                        adjust = true;
                        this.L += 0.1;
                        cp = GetCollarProfileDeflection(this.L);
                    }
                }

                if (adjust)
                {
                    writeDebug("  adjust L: " + prevL.ToString("0.00") + " to " + L.ToString("0.00"));
                }
            }
        }


        private void Calc_SecantParam(double dL, double dHn, double dHn1, ref double dPHI, ref double dPSI, ref double dCHI)
		{
   			double [] lastSectionBuf = new double[3];
            _sectionBuf = new double[_bhaComponents.Count + 1,3];

			int indexS = NumStab - 1, indexX = NumDC - 1, indexB = NumBend - 1;
			DrillCollar dc = GetDrillCollar(indexX);
			double HPL = dHn1 + 2 * dc.G2 * dL - FB(dL, 1);

			int index = _bhaComponents.Count;
            double ExprG = GetExprG(dL);
			
            _sectionBuf[index, 0] = FB(dL, 0) - ExprG - dHn1 * dL - _GA[indexX] * dL * dL;
			_sectionBuf[index, 1] = Math.Sin(_FA[indexX] * dL) * HPL / _FA[indexX] + Math.Cos(_FA[indexX] * dL) * ExprG;
			_sectionBuf[index, 2] = -Math.Cos(_FA[indexX] * dL) * HPL / _FA[indexX] + Math.Sin(_FA[indexX] * dL) * ExprG;

			lastSectionBuf[0] = _sectionBuf[index , 0];
            lastSectionBuf[1] = _sectionBuf[index , 1];
            lastSectionBuf[2] = _sectionBuf[index , 2];

			bool bStb = false, firstStablizer = true, secondStabilizer = true;
			double stbForce = dHn1, lastStbForce = dHn1;

			do 
			{
				bStb = false;
				do 
				{
					index--;
					BaseItem item = (BaseItem)_bhaComponents[index];
                    if (item.GetType() == typeof(DrillCollar))
					{
						double[,] coeff_A = _dcCoeff_A[indexX-1];
						double[] coeff_B = _dcCoeff_B[indexX-1];
						_sectionBuf[index,0] = lastSectionBuf[0] - _XA[indexX - 1];
						_sectionBuf[index,1] = lastSectionBuf[1] * coeff_A[0, 0] + lastSectionBuf[2] * coeff_A[0, 1] + coeff_B[0];
						_sectionBuf[index,2] = lastSectionBuf[1] * coeff_A[1, 0] + lastSectionBuf[2] * coeff_A[1, 1] + coeff_B[1];

						indexX--;
					}
                    else if (item.GetType() == typeof(Bend))
					{
						Bend bend = (Bend)item;
						_sectionBuf[index,0] = lastSectionBuf[0];
						_sectionBuf[index,1] = lastSectionBuf[1] - bend.angle / _FA[indexX] * Math.Sin(_FA[indexX] * bend.bitDistance);  //TBD: 1 bend case for demo ONLY
						_sectionBuf[index,2] = lastSectionBuf[2] + bend.angle / _FA[indexX] * Math.Cos(_FA[indexX] * bend.bitDistance);  //TBD: 1 bend case for demo ONLY
						
						indexB--;
					}
					else	//Stablizder
					{
						Stabilizer stab = (Stabilizer)item;
                        double angle = _FA[indexX] * _LS[indexS];


                        if (indexS > 1)
                        {
                            lastStbForce = stbForce;
                            if (firstStablizer)
                                stbForce = dHn;
                            else
                                stbForce = PredictForce(indexS, indexX, stbForce, ref lastSectionBuf);

                            double ssn = Math.Sin(angle);
                            double ccs = Math.Cos(angle);
                            _sectionBuf[index, 0] = -stbForce * stab.bitDistance
                                - _GA[indexX] * stab.bitDistance * stab.bitDistance
                                + _DA[indexS - 1] - lastSectionBuf[1] * ccs
                                - lastSectionBuf[2] * ssn;
                            _sectionBuf[index, 1] = lastSectionBuf[1] - (lastStbForce - stbForce) * Math.Sin(angle) / _FA[indexX];
                            _sectionBuf[index, 2] = lastSectionBuf[2] + (lastStbForce - stbForce) * Math.Cos(angle) / _FA[indexX];
                        }
                        else
                        {
                            lastStbForce = stbForce;

                            dc = GetDrillCollar(0);
                            double xxTotal = 0;
                            for (int i = 0; i < indexX - 1; i++) xxTotal += _XA[i];
                            double angle0 = _FA[indexX - 1] * _LS[1];
                            stbForce = (_DA[0] - lastSectionBuf[1] * Math.Cos(angle0) - lastSectionBuf[2] * Math.Sin(angle0)
                                - _GA[indexX] * _LS[1] * _LS[1] + dc.G1 - xxTotal) / _LS[1];

                            double ssn = Math.Sin(angle);
                            double ccs = Math.Cos(angle);
                            _sectionBuf[index, 0] = -stbForce * stab.bitDistance
                                - _GA[indexX] * stab.bitDistance * stab.bitDistance
                                + _DA[indexS - 1] - lastSectionBuf[1] * ccs - lastSectionBuf[2] * ssn;
                            _sectionBuf[index, 1] = lastSectionBuf[1] - (lastStbForce - stbForce) * ssn / _FA[indexX];
                            _sectionBuf[index, 2] = lastSectionBuf[2] + (lastStbForce - stbForce) * ccs / _FA[indexX];
                        }
                        if (firstStablizer)
                        {
                            firstStablizer = false;
                            dCHI = lastSectionBuf[0] - _sectionBuf[index, 0] + (lastStbForce - stbForce) * stab.bitDistance;
                        }
                        else if (secondStabilizer)
                        {
                            secondStabilizer = false;
                            dPSI = lastSectionBuf[0] + lastSectionBuf[1] * Math.Cos(angle) + lastSectionBuf[2] * Math.Sin(angle)
                                + lastStbForce * _LS[indexS] + _GA[indexX] * _LS[indexS] * _LS[indexS] - _DA[indexS - 1];
                        }


						indexS--;
						if (indexS < NumStab - 2) _H0[indexS] = stbForce;
						bStb = true;
					}

 
					lastSectionBuf[0] = _sectionBuf[index,0];
					lastSectionBuf[1] = _sectionBuf[index,1];
					lastSectionBuf[2] = _sectionBuf[index,2];

					if (indexX == 0) break;

				}while (!bStb);  
			}while (index > 2);

			_gamma = _sectionBuf[2,2];
			dc = GetDrillCollar(0);
			dPHI = lastSectionBuf[1] - dc.G1;
		}

		private void CalcBHAModel_2U()
		{
			int stabCount = NumStab - 1;
			int count = (int)Math.Pow(2, stabCount);

			int cnt;
			for (cnt = 0; cnt < count; cnt++)
			{
				InitStabCoeff(cnt);

                this.L = TopComponent.bitDistance + _initL;

				_converged = true;
				_status = CalculationStatus.CALC_NOT_CONVERGED;

                double Ln = this.L - 10;
				double Hn1 = _H0[stabCount] + 0.1;

				int lpCount = 0;

				double [,] param = new double[3,2];
				for (int m = 0; m < 3; m++)
					for (int n = 0; n < 2; n++)
						param[m,n] = 0;

                double[] del = new double[] { 0,0,0};

				do
				{
                    Calc_SecantParam_2U(this.L, _H0[stabCount], ref param[0, 0], ref param[0, 1]);
					Calc_SecantParam_2U(Ln, _H0[stabCount],	ref param[1,0], ref param[1,1]);
                    Calc_SecantParam_2U(this.L, Hn1, ref param[2, 0], ref param[2, 1]);

					CalcMatrix_2U(ref param, ref del);

					double t = this.L;
                    this.L -= (del[0] * (this.L - Ln));
					Ln = t;

					t = _H0[stabCount];
					_H0[stabCount] -= (del[1] * (_H0[stabCount] - Hn1));
					Hn1 = t;

					lpCount++;

					CheckConvergence_2U(this.L, del, ref _status, true, lpCount);
					
				} while(_converged);

				if (_status == CalculationStatus.CALC_SUCCESS || 
					_status == CalculationStatus.CALC_NOT_CONVERGED || 
					_status == CalculationStatus.CALC_WBCONTACT)
					break;
			}

            if (_stbContact == false && (_status == CalculationStatus.CALC_SUCCESS || _status == CalculationStatus.CALC_WBCONTACT))
            {
                double cp = GetCollarProfileDeflection(this.L);

                if (cp < (GetHoleSize(this.L) / 2 - MIN_CONTACT))
                {
                    while (cp < GetHoleSize(this.L) / 2 - MIN_CONTACT)
                    {
                        this.L += 0.1;
                        cp = GetCollarProfileDeflection(this.L);
                    }
                }
            }

		}

		private void Calc_SecantParam_2U(double dL, double dHn1, ref double dCHI, ref double dPHI)
		{
			int indexS = NumStab - 1, indexX = NumDC - 1, indexB = NumBend - 1;
			DrillCollar dc = GetDrillCollar(indexX);
			double HPL = dHn1 + 2 * dc.G2 * dL - FB(dL, 1);

			Stabilizer stab = GetStablizer(indexS);

			int index = _bhaComponents.Count - 1;
			double [] lastSectionBuf = new double[3];
            double ExprG = GetExprG(dL);

            //if (_sectionBuf == null) _sectionBuf = new double[_bhaComponents.Count + 1, 3];
            _sectionBuf = new double[_bhaComponents.Count + 1, 3];
			_sectionBuf[index + 1, 0] = FB(dL, 0) - ExprG - dHn1 * dL - _GA[indexX] * dL * dL;
			_sectionBuf[index + 1, 1] =  Math.Sin(_FA[indexX] * dL) * HPL / _FA[indexX] + Math.Cos(_FA[indexX] * dL) * ExprG;
			_sectionBuf[index + 1, 2] = -Math.Cos(_FA[indexX] * dL) * HPL / _FA[indexX] + Math.Sin(_FA[indexX] * dL) * ExprG;

			lastSectionBuf[0] = _sectionBuf[index + 1, 0];
			lastSectionBuf[1] = _sectionBuf[index + 1, 1];
			lastSectionBuf[2] = _sectionBuf[index + 1, 2];


			bool bStb = false, firstStablizer = true;
			double stbForce = dHn1, lastStbForce = dHn1;

			do 
			{
				bStb = false;
				do 
				{
					BaseItem item = (BaseItem)_bhaComponents[index];
                    if (item.GetType() == typeof(DrillCollar))
					{
						double[,] coeff_A = (double[,])_dcCoeff_A[indexX-1];
						double[] coeff_B = (double[])_dcCoeff_B[indexX-1];
						_sectionBuf[index,0] = lastSectionBuf[0] - _XA[indexX - 1];
						_sectionBuf[index,1] = lastSectionBuf[1] * coeff_A[0, 0] + lastSectionBuf[2] * coeff_A[0, 1] + coeff_B[0];
						_sectionBuf[index,2] = lastSectionBuf[1] * coeff_A[1, 0] + lastSectionBuf[2] * coeff_A[1, 1] + coeff_B[1];

						indexX--;
					}
                    else if (item.GetType() == typeof(Bend))
					{
						Bend bend = (Bend)item;
						_sectionBuf[index,0] = lastSectionBuf[0];
						_sectionBuf[index,1] = lastSectionBuf[1] - bend.angle / _FA[indexX] * Math.Sin(_FA[indexX] * bend.bitDistance);  //TBD: 1 bend case for demo ONLY
						_sectionBuf[index,2] = lastSectionBuf[2] + bend.angle / _FA[indexX] * Math.Cos(_FA[indexX] * bend.bitDistance);  //TBD: 1 bend case for demo ONLY
						
						indexB--;
					}
					else	//Stablizder
					{
						stab = (Stabilizer)item;

                        if (indexS > 1)
                        {
                            lastStbForce = stbForce;
                            stbForce = PredictForce(indexS, indexX, stbForce, ref lastSectionBuf);
                            double ssn = Math.Sin(_FA[indexX] * stab.bitDistance);
                            double ccs = Math.Cos(_FA[indexX] * stab.bitDistance);
                            _sectionBuf[index, 0] = -stbForce * stab.bitDistance
                                - _GA[indexX] * stab.bitDistance * stab.bitDistance
                                + _DA[indexS - 1] - lastSectionBuf[1] * ccs
                                - lastSectionBuf[2] * ssn;
                            _sectionBuf[index, 1] = lastSectionBuf[1] - (lastStbForce - stbForce) * Math.Sin(_FA[indexX] * stab.bitDistance) / _FA[indexX];
                            _sectionBuf[index, 2] = lastSectionBuf[2] + (lastStbForce - stbForce) * Math.Cos(_FA[indexX] * stab.bitDistance) / _FA[indexX];

                        }
                        else
                        {
                            lastStbForce = stbForce;

                            dc = GetDrillCollar(0);
                            double xxTotal = 0;
                            for (int i = 0; i < indexX - 1; i++) xxTotal += _XA[i];
                            double angle = _FA[indexX - 1] * _LS[1];
                            stbForce = (_DA[0] - lastSectionBuf[1] * Math.Cos(angle) - lastSectionBuf[2] * Math.Sin(angle)
                                - _GA[indexX] * _LS[1] * _LS[1] + dc.G1 - xxTotal) / _LS[1];

                            //								stbForce = PredictForce(indexS, indexX, lastStbForce,ref lastSectionBuf); 
                            double ssn = Math.Sin(_FA[indexX] * stab.bitDistance);
                            double ccs = Math.Cos(_FA[indexX] * stab.bitDistance);
                            _sectionBuf[index, 0] = -stbForce * stab.bitDistance
                                - _GA[indexX] * stab.bitDistance * stab.bitDistance
                                + _DA[indexS - 1] - lastSectionBuf[1] * ccs - lastSectionBuf[2] * ssn;
                            _sectionBuf[index, 1] = lastSectionBuf[1] - (lastStbForce - stbForce) * ssn / _FA[indexX];
                            _sectionBuf[index, 2] = lastSectionBuf[2] + (lastStbForce - stbForce) * ccs / _FA[indexX];
                        }

						if (firstStablizer)
						{
							firstStablizer = false;
							//dCHI = _sectionBuf[index + 1, 0] - _sectionBuf[index, 0]	+ (lastStbForce - stbForce) * stab.bitDistance;
							dCHI = lastSectionBuf[0] - _sectionBuf[index, 0]	+ (lastStbForce - stbForce) * stab.bitDistance;
						}

						indexS--;
						_H0[indexS] = stbForce;
						bStb = true;
					}
					lastSectionBuf[0] = _sectionBuf[index,0];
					lastSectionBuf[1] = _sectionBuf[index,1];
					lastSectionBuf[2] = _sectionBuf[index,2];

					index--;
                    if (indexX == 0) break;

				}while (!bStb);  
			}while (index > 1);

			//if (NumStab > 1) _gamma = _sectionBuf[2,2];
            _gamma = _sectionBuf[2, 2];
            if (NumStab == 1)    
            {
                //_gamma = _sectionBuf[2, 2];
                Bend b = GetBend(0);
                DrillCollar dc0 = GetDrillCollar(0);
                double angle = _FA[0] * b.bitDistance;
                double ccs = Math.Cos(angle), ssn = Math.Sin(angle);
                //dCHI = dc0.G1 * (ccs - 1) + _gamma * ssn - lastSectionBuf[0] - lastSectionBuf[1] * ccs - lastSectionBuf[2] * ssn;
                dCHI = dc0.G1 * (ccs - 1) - lastSectionBuf[0] - lastSectionBuf[1] * ccs;
                //dPHI = -dc0.G1 * _FA[0] * ssn + _gamma * _FA[0] * ccs + lastSectionBuf[1] * _FA[0] * ssn - lastSectionBuf[2] * _FA[0] * ccs - b.angle;
            }

            dc = GetDrillCollar(0);
			dPHI = lastSectionBuf[1] - dc.G1;
		}


		private double PredictForce(int idxS, int idxX, double stbForce, ref double[] buf)
		{
			Stabilizer stab = GetStablizer(idxS - 1);
			int idx = _stbIndex[idxS - 1] + 1;

			bool reachStab = false, findBend = false;

			double [] MB = new double[3];		//prev buf
			double [] MQ = new double[3];		//current buf

            Type lastSectionType = typeof(Stabilizer);
			int iX = GetNextDCIndex(stab.bitDistance) + 1;
			int initX = iX;

			double [,] coeff_A = _dcCoeff_A[iX];
			double [] coeff_B = _dcCoeff_B[iX];

			double [,] coeff_A1 = _dcCoeff_A[iX - 1];
			double [] coeff_B1 = _dcCoeff_B[iX - 1];

			double angle = 0, delta = 0, bb = 0.0;

			do
			{
				idx++;
				BaseItem item = (BaseItem)_bhaComponents[idx];
                if (item.GetType() == typeof(DrillCollar))
				{
					if (lastSectionType == typeof(Stabilizer))			//S-X case
					{
						angle = _LS[idxS - 1] * _FA[iX - 1];
						MQ[0] = (coeff_A[0,0] * coeff_A1[0,0] + coeff_A[1,0] * coeff_A1[0,1]) * Math.Cos(angle)
							+ (coeff_A[0,0] * coeff_A1[1,0] + coeff_A[1,0] * coeff_A1[1,1]) * Math.Sin(angle);
						
						MQ[1] = (coeff_A[0,1] * coeff_A1[0,0] + coeff_A[1,1] * coeff_A1[0,1]) * Math.Cos(angle)
							+ (coeff_A[0,1] * coeff_A1[1,0] + coeff_A[1,1] * coeff_A1[1,1]) * Math.Sin(angle);

						MQ[2] = -_XA[iX] - _XA[iX - 1] + (coeff_B[0] * coeff_A1[0,0] + coeff_B[1] * coeff_A1[0,1] + coeff_B1[0]) * Math.Cos(angle)
							+ (coeff_B[0] * coeff_A1[1,0] + coeff_B[1] * coeff_A1[1,1] + coeff_B1[1]) * Math.Sin(angle);

					}
                    else if (lastSectionType == typeof(DrillCollar))	//X-X case
					{
						coeff_A = _dcCoeff_A[iX];
						coeff_B = _dcCoeff_B[iX];

						MB[0] = MQ[0]; MB[1] = MQ[1]; MB[2] = MQ[2];
						MQ[0] = (coeff_A[0,0] * MB[0] + coeff_A[1,0] * MB[1]);
						MQ[1] = (coeff_A[0,1] * MB[0] + coeff_A[1,1] * MB[1]);
						MQ[2] = -_XA[iX] + coeff_B[0] * MB[0] + coeff_B[1] * MB[1] + MB[2];
					}

					iX++;
					lastSectionType = typeof(DrillCollar);
				}
                else if (item.GetType() == typeof(Bend))
				{
					Bend bend = (Bend)item;
					findBend = true;

					bb = - MQ[0] * bend.angle / _FA[iX] * Math.Sin(_FA[iX] * bend.bitDistance)
						+ MQ[1] * bend.angle / _FA[iX] * Math.Cos(_FA[iX] * bend.bitDistance);

				}
                else if (item.GetType() == typeof(Stabilizer))
				{
					angle = _LS[idxS] * _FA[idxX];
					MB[0] = MQ[0];	MB[1] = MQ[1];	MB[2] = MQ[2];

					MQ[0] = MB[0] - Math.Cos(angle);
					MQ[1] = MB[1] - Math.Sin(angle);
					MQ[2] = MB[1] * Math.Cos(angle) - MB[0] * Math.Sin(angle);

					delta = _LS[idxS] - _LS[idxS - 1] + MQ[2] / _FA[iX];

					reachStab = true;
				}
			} while (!reachStab);

			double force = 0;
			if (findBend)
			{
				force = (_DA[idxS - 1] - _DA[idxS - 2] + buf[1] * MQ[0] + buf[2] * MQ[1]
					+ stbForce * MQ[2] / _FA[iX]	- _GA[iX] * _LS[idxS] * _LS[idxS] + MB[2]
					+ _GA[initX - 1] * _LS[idxS - 1] * _LS[idxS - 1] + bb) / delta;
			}
			else
			{
				force = (_DA[idxS - 1] - _DA[idxS - 2] + buf[1] * MQ[0] + buf[2] * MQ[1]
					+ stbForce * MQ[2] / _FA[iX]	- _GA[iX] * _LS[idxS] * _LS[idxS] + MB[2]
					+ _GA[initX - 1] * _LS[idxS - 1] * _LS[idxS - 1]) / delta;
			}
			return force;
		}

		private void CheckConvergence(double tangentL, double[] del, ref CalculationStatus status, bool chkErr, int counter)
		{
            if (counter > 20 && LOutOfRange(tangentL))
			{
                writeDebug("  not converged: counter > 20 && L out of range: " + tangentL.ToString("0.00"));
				_converged = false;
				status = CalculationStatus.CALC_NOT_CONVERGED;
			}
			else
			{
				double iterVal = Math.Sqrt(del[0] * del[0] + del[1] * del[1] + del[2] * del[2]);

                if (iterVal < 0.0001)
                {
                    writeDebug("  converged : " + tangentL.ToString("0.00"));
                    Stabilizer stb = GetStablizer(0);
                    stb.force = GetWOB(stb.bitDistance) * _H0[0];                         // Bit
                    for (int i = 1; i < NumStab; i++)
                    {
                        double prevD = GetStablizer(i - 1).bitDistance;
                        stb = GetStablizer(i);
                        stb.force = GetWOB(stb.bitDistance) * _H0[i] - GetWOB(prevD) * _H0[i - 1];		// Contacting Stb
                    }

                    _converged = false;
                    status = CheckStbForces(chkErr);

                    if (LNotValid(tangentL))
                    {
                        writeDebug("  L not valid: " + tangentL.ToString("0.00"));
                        status = CalculationStatus.CALC_NOT_CONVERGED;
                    }
                    else if (status == CalculationStatus.CALC_SUCCESS)
                    {
                        writeDebug("  L is valid: " + tangentL.ToString("0.00"));
                        _bitAngle = GetProfile(0, ChartType.E_SLOPE);
                        _wbContact = CheckWellboreContact(tangentL);

                        if (_wbContact) status = CalculationStatus.CALC_WBCONTACT;
                    }
                }
			}
            if (counter > 500)
            {
                writeDebug("  not converged: counter > 500");
                _converged = false;
            }
		}


		private void CheckConvergence_2U(double tangentL, double[] del, ref CalculationStatus status, bool chkErr, int counter)
		{
            if (counter > 20 && LOutOfRange(tangentL))
			{
				_converged = false;
				status = CalculationStatus.CALC_NOT_CONVERGED;
			}
			else
			{
				double iterVal = Math.Sqrt(del[0] * del[0] + del[1] * del[1]);

				if (iterVal < 0.0001)
				{
					Stabilizer stb = GetStablizer(0);
                    stb.force = GetWOB(stb.bitDistance) * _H0[0];                         // Bit
					for (int i = 1; i < NumStab; i++)
					{
                        double prevD = GetStablizer(i - 1).bitDistance;
                        stb = GetStablizer(i);
                        stb.force = GetWOB(stb.bitDistance) * _H0[i] - GetWOB(prevD) * _H0[i - 1];		// Contacting Stb
                    }

					_converged = false;
					status = CheckStbForces(chkErr);

                    if (LNotValid(tangentL))
                        status = CalculationStatus.CALC_NOT_CONVERGED;
                    else 
                        if (status == CalculationStatus.CALC_SUCCESS)
					{
						_bitAngle = GetProfile(0, ChartType.E_SLOPE);
                        _wbContact = CheckWellboreContact(tangentL);

						if (_wbContact) status = CalculationStatus.CALC_WBCONTACT;
					}
				}
			}
			if (counter > 500)	_converged = false;
		}

		private CalculationStatus CheckStbForces(bool chkErr)
		{
			CalculationStatus res = CalculationStatus.CALC_SUCCESS;

			double [] mPP = new double[NumStab];

			for (int i = 1; i < NumStab; i++)
			{
				Stabilizer stab = GetStablizer(i);

				mPP[i] = GetProfile(_LS[i], ChartType.E_DISP) - FB(_LS[i], 4);

				if (!CheckStbPad(ref stab, mPP[i]))
				{
                    writeDebug("    force error: type " + stab.stbType + " dist " + stab.bitDistance.ToString("0.00") + " force " + stab.force.ToString("0.00") + " clearance " + stab.DF.ToString("0.00"));
					res = CalculationStatus.CALC_FORCE_ERR;
					if (chkErr)	_errCount[i]++;
				}
			}
			return res;
		}

		public bool CheckStbPad(ref Stabilizer stb, double displacement)
		{
			bool result = true;
			if (stb.stbType == StbType.STAB_HSide)	//pad
			{
				if (stb.force <-2.5) result = false;	//High side
			}
			else if(stb.stbType == StbType.STAB_LSide)
			{
				if (stb.force > 2.5) result = false; //Low side 
			}
			else	//stabilizer
			{
				if (Math.Abs(stb.force) >= 2.5 && Math.Abs(stb.DF) > 0.000001)
				{
					if (displacement * stb.force > 0.0)	result = false;
				}
			}
			return result;
		}

        private bool CheckStbPlacement(double d)
        {
            foreach (BaseItem item in _bhaComponents)
            {
                //if (item.bitDistance == d) { return false; }
                if (item.GetType() == typeof(Bend) && item.bitDistance == d)// can't put a stabilizer at the bend
                {
                    return false;
                }
                else if (item.GetType() == typeof(Stabilizer) && item.bitDistance == d)// can't put 2 stabilizers in the same place
                {
                    return false;
                }
                else if (item.GetType() == typeof(DrillCollar) && item.bitDistance == d)// check for cross-over
                {
                    return false;
                }
            }
            return true;
        }

		public void AdjustPseudoStb(double d, double g)
		{
			int n = GetNextStbIndex(_pseudoStbDist);
			Stabilizer stb1 = GetStablizer(n);
            Stabilizer stb2 = GetStablizer(n + 1);

            writeDebug("");

            if (stb1 != null && stb2 != null)
            {
                if (stb1.stbType == StbType.STAB_Pseudo && stb2.stbType != StbType.STAB_Pseudo)
                {
                    Stabilizer stb = GetStablizer(n - 1);
                    if (stb != null && stb.stbType == StbType.STAB_Pseudo)
                    {
                        d = (stb1.bitDistance + d) / 2;
                        _bhaComponents.RemoveAt(_stbIndex[n]);
                        Debug.WriteLine("Adjust Pseudo Stb: " + stb1.bitDistance.ToString("0.00"));
                        writeDebug("  adjust pseudo stb " + stb1.bitDistance.ToString("0.00"));
                    }
                }
                else if (stb1.stbType != StbType.STAB_Pseudo && stb2.stbType == StbType.STAB_Pseudo)
                {
                    Stabilizer stb = GetStablizer(n + 2);
                    if (stb != null && stb.stbType == StbType.STAB_Pseudo)
                    {
                        d = (stb2.bitDistance + d) / 2;
                        _bhaComponents.RemoveAt(_stbIndex[n + 1]);
                        Debug.WriteLine("Adjust Pseudo Stb: " + stb2.bitDistance.ToString("0.00"));
                        writeDebug("  adjust pseudo stb " + stb2.bitDistance.ToString("0.00"));
                    }
                }
            }

            while (CheckStbPlacement(d) == false)// added 4-03-09, checks to make sure placement is ok (not on top of the bend, a collar cross-over, or another stab). -alfred
            {
                d += .001;
            }

			AddStablizer(d, g, 1, StbType.STAB_Pseudo);
            Debug.WriteLine("Add Pseudo Stb: " + d.ToString("0.00"));
            writeDebug("  add pseudo stb " + d.ToString("0.00"));
		}

        private bool CheckWellboreContact(double tangentL)
        {
            bool contact = false;

            int num = (int)Math.Ceiling(tangentL / _depthStep);
            double maxChkLength = TopComponent.bitDistance;

            double maxDefl = -1;
            for (int i = 0; i < num; i++)
            {
                double d = i * _depthStep;
                double centerProf = GetProfile(d, ChartType.E_DISP) - FB(d, 4);
                int n = GetNextDCIndex(d);
                DrillCollar dc = GetDrillCollar(n);

                double def = Math.Abs(centerProf) + dc.OD / 2;
                if (def > (GetHoleSize(dc.bitDistance) / 2 + MIN_CONTACT))// && d < maxChkLength)
                {
                    int idx = GetNextStbIndex(d);

                    int idxStb = 0, idxPrevStb = 0, idxNextStb = 0;
                    if (idx >= 0)
                    {
                        Stabilizer stb = GetStablizer(idx);
                        //Stabilizer stb = GetStablizerAtDepth(d);

                        for (idxStb = 0; idxStb < NumStab; idxStb++)
                        {
                            if (GetStablizer(idxStb).bitDistance == stb.bitDistance) break;
                        }

                        for (idxPrevStb = idxStb - 1; idxPrevStb >= 0; idxPrevStb--)
                        {
                            if (GetStablizer(idxPrevStb).stbType != StbType.STAB_Pseudo) break;
                        }

                        for (idxNextStb = idxStb; idxNextStb < NumStab; idxNextStb++)
                        {
                            if (GetStablizer(idxNextStb).stbType != StbType.STAB_Pseudo) break;
                        }
                    }

                    if (idxNextStb - idxPrevStb <= 8)    //Max 6 pseudo stbs per section
                    {
                        contact = true;
                        if (def > maxDefl)
                        {
                            maxDefl = def;
                            _pseudoStbDist = d;
                            _pseudoStbGauge = dc.OD;

                            bool overLap = false;
                            foreach (BaseItem item in _bhaComponents)
                            {
                                if (Math.Abs(_pseudoStbDist - item.bitDistance) < 0.001)
                                {
                                    overLap = true;
                                    break;
                                }
                            }

                            if (overLap) _pseudoStbDist += 0.001;
                        }
                    }
                    else
                    {

                    }
                }
            }

            foreach (Stabilizer stb in _origStabilizers)
            {
                bool restoreStb = false;

                double def = GetProfile(stb.bitDistance, ChartType.E_DISP) - FB(stb.bitDistance, 4);
                if (stb.IsPad())
                {
                    if (stb.stbType == StbType.STAB_LSide)
                        def = -def;

                    if (stb.gauge > (GetHoleSize(stb.bitDistance) - GetDrillCollar(GetNextDCIndex(stb.bitDistance)).OD) / 2 + def + MIN_CONTACT)
                        restoreStb = true;
                }
                else
                {
                    def = Math.Abs(def);

                    if (def + stb.gauge / 2 > GetHoleSize(stb.bitDistance) / 2 + MIN_CONTACT)
                        restoreStb = true;
                }

                if (restoreStb)
                {
                    Stabilizer stb_restore = GetStablizerAtDepth(stb.bitDistance);
                    //if (stb_restore != null && stb_restore.bitDistance != stb.bitDistance)	//
                    if (stb_restore == null || stb_restore.bitDistance != stb.bitDistance)	//
                    {
                        stb_restore = (Stabilizer)stb.Duplicate();
                        stb_restore.removable = false;
                        AddBHAItem(stb_restore);

                        _stbContact = true;
                        ValidateBHAConfig(_useBendStb);

                        writeDebug(string.Format(" _stbContact: {0} at {1}", stb.stbType, stb.bitDistance));
                    }
                    break;
                }
            }

            return contact;
        }
	

		public void GetBHAProfileArray(out double[,] prof)
		{
            int num = (int)Math.Ceiling(L / _depthStep);
            if (num < 0) num = 0;
			prof = new double[4, num];
			for (int i = 0; i < num; i++)
			{                            
                double d = i * _depthStep;                
				double centerProf = GetProfile(d, ChartType.E_DISP) - FB(d,4);

                double calcMaxBitDist = _bhaComponents[_bhaComponents.Count - 1].bitDistance;
                //bool original = d > calcMaxBitDist;
                bool original = false;
                int n = GetNextDCIndex(d, original);
				DrillCollar dc = GetDrillCollar(n, original);

				prof[0,i] = centerProf + dc.OD / 2;
				prof[1,i] = centerProf - dc.OD / 2;
				prof[2,i] = centerProf + dc.ID / 2;
				prof[3,i] = centerProf - dc.ID / 2;

			}
		}

		public double GetSlope(double d)
		{
            double slope = 0;
            if (d <= L)
            {
                slope = GetProfile(d, ChartType.E_SLOPE);
                slope -= FB(d, 1);
                slope *= UnitConv.CONV_RD;
            }

			return slope;
		}

		public double GetDeflection(double d)
		{
			double defl = GetProfile(d, ChartType.E_DISP);
			defl -= FB(d, 4);

			return defl;
		}

        double GetCollarProfileDeflection(double d)
        {
            double centerProf = GetProfile(d, ChartType.E_DISP) - FB(d, 4);
            int n = GetNextDCIndex(d);
            DrillCollar dc = GetDrillCollar(n);

            return Math.Abs(centerProf) + dc.OD / 2;
        }

		public void GetOptionalProfileArray(ChartType type, out double[] prof)
		{
			int num = (int)Math.Ceiling(L / _depthStep);
			prof = new double[num];
			for (int i = 0; i < num; i++)
			{
                double d = i * _depthStep;
				prof[i] = GetProfile(d, type);

				if (type == ChartType.E_DISP)
				{
					prof[i] -= FB(d, 4);
				}
				else if (type == ChartType.E_SLOPE)
				{
					prof[i] -= FB(d, 1);
				}

			}
		}

        public double GetProfile(double d, ChartType type)
        {
            double CC0 = 0, CC1 = 0, CC2 = 0, HH = 0;

            bool firstSec = true;

            int nn = 2;
            //if (XB) nn = 2;
            for (int i = _bhaComponents.Count - 1; i >= nn; i--)
            {
                BaseItem item = _bhaComponents[i];
                if (d >= item.bitDistance)
                {
                    int si = GetNextStbIndex(d);
                    if (si < _H0.Length)
                    {
                        CC0 = _sectionBuf[i + 1, 0];
                        CC1 = _sectionBuf[i + 1, 1];
                        CC2 = _sectionBuf[i + 1, 2];
                        HH = _H0[si];
                    }
                    firstSec = false;
                    break;
                }
            }

            double opt = 0;
            int n = GetNextDCIndex(d);
            DrillCollar dc = GetDrillCollar(n);

            switch (type)
            {
                case ChartType.E_DISP:
                    if (firstSec)
                    {
                        opt = dc.G1 * (Math.Cos(dc.F * d) - 1) + _gamma * Math.Sin(dc.F * d) + _H0[0] * d + dc.G2 * d * d;
                    }
                    else
                    {
                        opt = CC0 + CC1 * Math.Cos(_FA[n] * d) + CC2 * Math.Sin(_FA[n] * d) + HH * d + _GA[n] * d * d;
                    }
                    break;
                case ChartType.E_MOMENT:
                    if (firstSec)
                    {
                        opt = (-dc.F * dc.F * dc.G1 * Math.Cos(dc.F * d) - dc.F * dc.F * _gamma * Math.Sin(dc.F * d) + 2 * dc.G2) * dc.EI;
                    }
                    else
                    {
                        opt = (-_FA[n] * _FA[n] * CC1 * Math.Cos(_FA[n] * d) - _FA[n] * _FA[n] * CC2 * Math.Sin(_FA[n] * d) + 2 * _GA[n]) * dc.EI;
                    }
                    break;
                case ChartType.E_SHEAR:
                    if (firstSec)
                    {
                        opt = ((dc.F * dc.F * dc.F) * dc.G1 * Math.Sin(dc.F * d) - (dc.F * dc.F * dc.F) * _gamma * Math.Cos(dc.F * d)) * dc.EI;
                    }
                    else
                    {
                        opt = ((_FA[n] * _FA[n] * _FA[n]) * CC1 * Math.Sin(_FA[n] * d) - (_FA[n] * _FA[n] * _FA[n]) * CC2 * Math.Cos(_FA[n] * d)) * dc.EI;
                    }
                    break;
                case ChartType.E_SLOPE:
                    if (firstSec)
                    {
                        opt = -dc.F * dc.G1 * Math.Sin(dc.F * d) + dc.F * _gamma * Math.Cos(dc.F * d) + _H0[0] + 2 * dc.G2 * d;
                    }
                    else
                    {
                        opt = -_FA[n] * CC1 * Math.Sin(_FA[n] * d) + _FA[n] * CC2 * Math.Cos(_FA[n] * d) + HH + 2 * _GA[n] * d;
                    }
                    break;
                case ChartType.E_STRESS:          // calculate bending stress  -- add by xiaobin, 04/07/2009
                    if (firstSec)
                    {
                        opt = (-dc.F * dc.F * dc.G1 * Math.Cos(dc.F * d) - dc.F * dc.F * _gamma * Math.Sin(dc.F * d) + 2 * dc.G2) * dc.EI;
                        opt = Math.Abs(opt) / (Math.PI * dc.OD * dc.OD * dc.OD / 32);
                    }
                    else
                    {
                        opt = (-_FA[n] * _FA[n] * CC1 * Math.Cos(_FA[n] * d) - _FA[n] * _FA[n] * CC2 * Math.Sin(_FA[n] * d) + 2 * _GA[n]) * dc.EI;
                        if (WZ[n] != 0)
                            opt = Math.Abs(opt) / WZ[n];
                    }
                    break;
                case ChartType.E_E_STRESS:       // get endurance stress  -- add by xiaobin, 04/07/2009
                    opt = ES[n];
                    break;
            }
            return opt;
        }

        /// <summary>
        /// Calculate the bending stress and get related data
        /// MaxBHA will use this function to get the tabular data of bending stress
        /// 04/07/2009 Add by xiaobin
        /// </summary>
        /// <param name="StressList">object list of bending stress</param>
        public void GetBendingStress(out List<BHABendingStress> StressList)
        {
            StressList = new List<BHABendingStress>();
            int num = (int)Math.Ceiling(L / _depthStep);
            int dcIndex = 0;
            int oldDcIndex = 0;
            BHABendingStress maxStress;
            maxStress = new BHABendingStress();
            maxStress.BendingStress = 0;
            for (int i = 0; i < num; i++)
            {
                BHABendingStress stress = new BHABendingStress();
                double d = i * _depthStep;
                dcIndex = GetStress(d, ref stress);
                // save one per 100
                if (i % 100 == 0)
                {
                    StressList.Add(stress);
                }
                // Record the max stress 
                if (Math.Abs(maxStress.BendingStress) < Math.Abs(stress.BendingStress))
                {
                    maxStress = stress;
                }
                //
                Boolean needInsert = true;
                if (dcIndex != oldDcIndex)
                {
                    foreach (BHABendingStress item in StressList)
                    {
                        if (Math.Abs(item.DistFromBit - maxStress.DistFromBit) < 0.0000001)
                        {
                            needInsert = false;
                            break;
                        }
                    }
                    if (needInsert)
                        StressList.Add(maxStress);
                    maxStress = new BHABendingStress();
                    maxStress.BendingStress = 0;
                    oldDcIndex = dcIndex;
                }
            }
        }
        /// <summary>
        /// Get bending stress for given depth
        /// 
        /// 04/07/2009 add by xiaobin
        /// </summary>
        /// <param name="d">given depth</param>
        /// <param name="stress">bending stress object</param>
        /// <returns></returns>
        private int GetStress(double d, ref BHABendingStress stress)
        {
            double CC0 = 0, CC1 = 0, CC2 = 0, HH = 0;

            bool firstSec = true;

            int nn = 2;
            //if (XB) nn = 2;
            for (int i = _bhaComponents.Count - 1; i >= nn; i--)
            {
                BaseItem item = _bhaComponents[i];
                if (d >= item.bitDistance)
                {
                    CC0 = _sectionBuf[i + 1, 0];
                    CC1 = _sectionBuf[i + 1, 1];
                    CC2 = _sectionBuf[i + 1, 2];

                    HH = _H0[GetNextStbIndex(d)];
                    firstSec = false;
                    break;
                }
            }

            double bendingMoment = 0;
            double bendingStress = 0;
            int n = GetNextDCIndex(d);
            DrillCollar dc = GetDrillCollar(n);

            if (firstSec)
            {
                bendingMoment = (-dc.F * dc.F * dc.G1 * Math.Cos(dc.F * d) - dc.F * dc.F * _gamma * Math.Sin(dc.F * d) + 2 * dc.G2) * dc.EI;
                bendingStress = Math.Abs(bendingMoment) / (Math.PI * dc.OD * dc.OD * dc.OD / 32);
            }
            else
            {
                bendingMoment = (-_FA[n] * _FA[n] * CC1 * Math.Cos(_FA[n] * d) - _FA[n] * _FA[n] * CC2 * Math.Sin(_FA[n] * d) + 2 * _GA[n]) * dc.EI;
                if (WZ[n] != 0)
                    bendingStress = Math.Abs(bendingMoment) / WZ[n];
            }
            if (dc.GetType() == typeof(Bend))
            {
                stress.Component = "Bend";
            }
            else if (dc.GetType() == typeof(DrillCollar))
            {
                stress.Component = "Drill Collar";
            }
            else if (dc.GetType() == typeof(Stabilizer))
            {
                if (n == 0)
                    stress.Component = "Bit";
                else
                    stress.Component = "Stabilizer";
            }
            stress.BendingMoment = bendingMoment;
            stress.BendingStress = bendingStress;
            stress.DistFromBit = d;
            stress.EnduranceStress = ES[n];
            stress.OD = dc.OD;
            stress.StiffnessID = dc.ID;
            if (ES[n] > 0)
                stress.Ratio = Math.Abs(bendingStress) / ES[n] * 100;
            return n;
        }

        private bool _estimate = true;
        public bool IsEstimatingTopComponent
        {
            get { return _estimate; }
            set { _estimate = value; }
        }

        private double _cutOffDistance = 0.0;
        public double CutoffDistance
        {
            get { return _cutOffDistance; }
            set { _cutOffDistance = value; }
        }

        private double _sensorDistance = -1;

        private double _depthCutoff = -1;
        public void EstimateTopComponent()
        {
            EstimateTopComponent(0);
        }
        public void EstimateTopComponent(double sensorDistance)
        {
            _sensorDistance = sensorDistance;

            _cutOffDistance = calcCutoff();

            //while ((_bhaComponents[_bhaComponents.Count - 1] as BaseItem).bitDistance - cutoff > 0.001)
            //{
            //    _bhaComponents.RemoveAt(_bhaComponents.Count - 1);
            //}
            _bhaComponents.RemoveAll(x => x.bitDistance - _cutOffDistance > 0.001);
            
            UpdateBHAItemIndex();
        }
        private double calcCutoff()
        {
            double topStbDist = 0;
            if (NumStab > 0)
            {
                topStbDist = GetStablizer(NumStab - 1).bitDistance;
            }

            double topBendDist = 0;
            if (NumBend > 0)
            {
                topBendDist = GetBend(NumBend - 1).bitDistance;
            }

            double topCompDist = topStbDist > topBendDist ? topStbDist : topBendDist;

            double offset = 40 + 40 * Math.Cos(_incl);// 40 to 80 depending on inclination

            return topCompDist > _sensorDistance ? topCompDist + offset : _sensorDistance + offset;
        }

        public void SetTopComponent(double cutoff)
        {
            _depthCutoff = cutoff;
            _cutOffDistance = cutoff;
            _bhaComponents.RemoveAll(x => x.bitDistance - cutoff > 0.001);

            UpdateBHAItemIndex();
        }


        public void CutWellboreToCutoffDepth()
        {
            if (HoleSizes.Count > 0)
            {
                // Fix for CS1612: copy, modify, and re-assign the struct
                var last = HoleSizes[HoleSizes.Count - 1];
                last.Length = last.Length <= 0 ? _cutOffDistance + _cutOffDistance<150?350:200 : last.Length;
                HoleSizes[HoleSizes.Count - 1] = last;
            }
        }

        bool _extendedMode = false;
        bool _useBendStb = false;
        bool _slickMotor = false;

        #region DEBUG CODE
        public bool DebugMode
        {
            get { return debugMode; }
            set { debugMode = value; }
        }
        private bool debugMode = false;
        FileStream f = null;
        TextWriter w = null;
        private void writeDebug(string s)
        {
            if (w != null)
                w.WriteLine(s);
        }
        #endregion

        public CalculationStatus CalculateForce()
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;
            //CheckSlickMotor();
#if DEBUG
            Console.WriteLine("Slick Mode: " + _slickMotor.ToString());
#endif

            st = CalculateForce(true);

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT && !_slickMotor)
            {
                RestoreBHAConfig();
                st = CalculateForce(false);

                if (_useWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
#if DEBUG
                    Console.WriteLine("Model Switched...");
#endif
                    RestoreBHAConfig();
                    SimplifyUpperCollars();
                    st = CalculateForce(false);
                }
            }

            return st;
        }
        public CalculationStatus CalculateForce(bool extendedMode)
        {
            CalculationStatus st = CalculateForce(extendedMode, false);

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                RestoreBHAConfig();
                st = CalculateForce(extendedMode, true);
            }

            return st;
        }
        public CalculationStatus CalculateForce(bool extendedMode, bool addBendStb)
		{
            //EstimateTopComponent(_sensorDistance);

			_initL = 50;
			_numRetry = 0;

            if (NumStab == 1) AddSlickWearBand();

            _origStabilizers = new List<Stabilizer>();
            for (int i = 0; i < NumStab; i++)
            {
                _origStabilizers.Add(GetStablizer(i));
            }

			InitBendsAndPads();

            _extendedMode = extendedMode;
            _useBendStb = addBendStb;

#if DEBUG
            {
                try
                {
                    f = new FileStream(@"D:\Test\MaxBHA_Debug.log", FileMode.Create);
                    w = new StreamWriter(f);
                }
                catch
                {

                }
            }
#endif
			do
			{
                bool finish = false;
                
                if (!ValidateBHAConfig(addBendStb))
				{
					finish = true;
					_status = CalculationStatus.CALC_ERR;
				}
				else
				{
					InitBHAModel(1.0);

                    if (debugMode)
                        SaveBHALogInfo();

                    writeDebug("\n-- iteration " + _numRetry + ", initL " + _initL);

                    if (NumStab > 2)
                        CalcBHAModel();
                    else
                        CalcBHAModel_2U();

					_numRetry++;

					if (_status == CalculationStatus.CALC_NOT_CONVERGED)
                    {
                        writeDebug("\n  not converged");
                        _initL += 5;
						//Debug.WriteLine("Change L: " + _initL.ToString());
						_status = CalculationStatus.CALC_REPERFORM;

						if (CalcEvent != null)
							CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_FORCE, finish, _initL, 0.0));

					}
					else if (_status == CalculationStatus.CALC_FORCE_ERR)
					{
						if (UpdateBHAModel())
						{
							_initL = 50;
							_status = CalculationStatus.CALC_REPERFORM;
						}
						else
                        {
                            writeDebug("\n*** fail: bit force error");
							finish = true;
							_status = CalculationStatus.CALC_ERR;
						}
					}
					else if (_status == CalculationStatus.CALC_WBCONTACT)
					{
                        if (_usePseudoStb)
                        {
                            if (NumStab <= _maxStbCount)
                            {
                                AdjustPseudoStb(_pseudoStbDist, _pseudoStbGauge + 0.001 / 12);
                                _initL = 50;
                                _status = CalculationStatus.CALC_REPERFORM;
                            }
                            else
                            {
                                writeDebug("\n*** fail: numstab exceeded " + NumStab + " > " + _maxStbCount);
                                finish = true;
                                _status = CalculationStatus.CALC_ERR;
                            }
                        }
                        else
                        {
                            writeDebug("\n*** success: wbcontact");
                            finish = true;
                            ValidateWBTangent();
                            _status = CalculationStatus.CALC_SUCCESS;
                        }
					}

					if (_status == CalculationStatus.CALC_SUCCESS)
                    {
                        writeDebug("\n*** success");
                        ValidateWBTangent();
                        finish = true;
					}

					if (_stbContact)
                    {
                        writeDebug("*** reperform: stbcontact");
						_status = CalculationStatus.CALC_REPERFORM;
						finish = false;
					}

					if (_numRetry > 100)
                    {
                        writeDebug("*** fail: numRetry > 100");
						finish = true;
						_status = CalculationStatus.CALC_ERR;
					}
				}

				if (CalcEvent != null)
					CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_FORCE, finish, _initL, 0.0));

			}while (_status == CalculationStatus.CALC_REPERFORM);

            if (w != null)
                w.Close();

			return _status;
		}

        public CalculationStatus CalculateEqRate()
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;
            //CheckSlickMotor();

#if DEBUG
            Console.WriteLine("Slick Mode: " + _slickMotor.ToString());
#endif
            st = CalculateEqRate(true);


            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT && !_slickMotor)
            {
#if DEBUG
                Console.WriteLine("Model Switched...");
#endif
                RestoreBHAConfig();
                st = CalculateEqRate(false);

                if (_useWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    RestoreBHAConfig();
                    SimplifyUpperCollars();
                    st = CalculateEqRate(true);
                }
            }

            return st;
        }

        private double CalcSCE()
        {
            //SceCoeff = 0.15;        //Test

            var fl = -GetStablizer(0).force;
            var beta = -_bitAngle;
            var sce = fl * (SceCoeff * Math.Cos(beta) * Math.Cos(beta) + Math.Sin(beta) * Math.Sin(beta));
            sce += -WOB * ((SceCoeff - 1) * Math.Sin(beta) * Math.Cos(beta));

            return sce;
        }

        private CalculationStatus CalculateEqRateSCE(bool extendedMode)
        {
            _extendedMode = extendedMode;

            double dlsHigh = 10;    //initial dls window at -10 ~ + 10 deg /100 ft
            double dlsLow = -10;

            int loopCount = 0;
            double bitForce0 = 0, bitForce1 = 0, sce0 = 0, sce1 = 0;

            CalculationStatus calcStat0 = CalculationStatus.CALC_ERR, calcStat1 = CalculationStatus.CALC_ERR;
            bool success, calcHigh = true, calcLow = true;

            var results = new Dictionary<double, EqRateResult>();

            do
            {
                success = false;

                if (calcHigh)
                {
                    if (results.ContainsKey(dlsHigh))
                    {
                        calcStat0 = results[dlsHigh].CalcStatus;
                        bitForce0 = results[dlsHigh].BitForce;
                        sce0 = results[dlsHigh].SCEFactor;
                        //forceOffset0 = bitForce0 - _rateConvergenceTarget;
                    }
                    else
                    {
                        RestoreBHAConfig();
                        DoglegSeverity = dlsHigh;


                        calcStat0 = CalculateForce(extendedMode);
                        bitForce0 = GetStablizer(0).force;
                        sce0 = CalcSCE();
                        //forceOffset0 = bitForce0 - _rateConvergenceTarget;

                        var res = new EqRateResult()
                        {
                            CalcStatus = calcStat0,
                            BitForce = bitForce0,
                            SCEFactor = sce0
                        };

                        results.Add(dlsHigh, res);

                        if (Math.Abs(sce0) < 0.01 && calcStat0 == CalculationStatus.CALC_SUCCESS)
                        {
                            success = true;
                            break;
                        }
                    }

                    calcHigh = false;
                }

                if (calcLow)
                {
                    if (results.ContainsKey(dlsLow))
                    {
                        calcStat1 = results[dlsLow].CalcStatus;
                        bitForce1 = results[dlsLow].BitForce;
                        sce1 = results[dlsLow].SCEFactor;
                    }
                    else
                    {
                        RestoreBHAConfig();
                        DoglegSeverity = dlsLow;

                        calcStat1 = CalculateForce(extendedMode);
                        bitForce1 = GetStablizer(0).force;
                        sce1 = CalcSCE();

                        EqRateResult res = new EqRateResult()
                        {
                            CalcStatus = calcStat1,
                            BitForce = bitForce1,
                            SCEFactor = sce1
                        };
                        results.Add(dlsLow, res);

                        if (Math.Abs(sce1) < 0.01 && calcStat1 == CalculationStatus.CALC_SUCCESS)
                        {
                            success = true;
                            break;
                        }
                    }

                    calcLow = false;
                }

                double dlsIncl = dlsHigh - dlsLow;
                if (calcStat0 != CalculationStatus.CALC_SUCCESS)
                {
                    dlsHigh = dlsLow + dlsIncl / 2;
                    calcHigh = true;
                }

                if (calcStat1 != CalculationStatus.CALC_SUCCESS)
                {
                    dlsLow = dlsHigh - dlsIncl / 2;
                    calcLow = true;
                }

                if (!calcHigh && !calcLow)
                {
                    if (sce0 * sce1 > 0)	//need to move
                    {
                        if (Math.Abs(sce0) > Math.Abs(sce1))
                        {
                            dlsHigh = dlsLow;
                            dlsLow -= dlsIncl;
                        }
                        else
                        {
                            dlsLow = dlsHigh;
                            dlsHigh += dlsIncl;
                        }
                        calcHigh = calcLow = true;
                    }
                    else
                    {
                        if (Math.Abs(sce0) > Math.Abs(sce1))
                        {
                            dlsHigh -= dlsIncl / 2;
                            calcHigh = true;
                        }
                        else
                        {
                            dlsLow += dlsIncl / 2;
                            calcLow = true;
                        }
                    }
                }

                if (CalcEvent != null)
                    CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_RATE, false, DoglegSeverity, GetStablizer(0).force));
                loopCount++;
            } while (loopCount <= 30);

            if (CalcEvent != null)
                CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_RATE, true, DoglegSeverity, GetStablizer(0).force));

            if (success)
                return CalculationStatus.CALC_SUCCESS;
            else
            {
                //List<double> dlsList = new List<double>();
                //List<double> forceList = new List<double>();

                //// sort by force, ascending
                //foreach (double dls in results.Keys)
                //{
                //    EqRateResult res = results[dls];
                //    if (res.CalcStatus == CalculationStatus.CALC_SUCCESS)
                //    {
                //        int index = -1;
                //        for (int i = 0; i < dlsList.Count; i++)
                //        {
                //            if (dls < dlsList[i])
                //            {
                //                dlsList.Insert(i, dls);
                //                index = i;
                //                break;
                //            }
                //        }
                //        if (index == -1)
                //        {
                //            dlsList.Add(dls);
                //            index = dlsList.Count - 1;
                //        }

                //        forceList.Insert(index, res.BitForce);
                //    }
                //}

                //// find interpolated dogleg
                //for (int i = 1; i < forceList.Count; i++)
                //{
                //    double force0 = forceList[i - 1];
                //    double force1 = forceList[i];
                //    double offset0 = force0 - _rateConvergenceTarget;
                //    double offset1 = force1 - _rateConvergenceTarget;

                //    if (offset0 * offset1 < 0)
                //    {
                //        if (Math.Abs(force0 - force1) < 500)
                //        {
                //            double ratio = Math.Abs(force0 / (Math.Abs(force0) + Math.Abs(force1)));

                //            RestoreBHAConfig();
                //            DoglegSeverity = ratio < 0.5 ? dlsList[i - 1] : dlsList[i];
                //            calcStat1 = CalculateForce(extendedMode);

                //            DoglegSeverity = dlsList[i - 1] + (dlsList[i] - dlsList[i - 1]) * ratio;

                //            _status = CalculationStatus.CALC_SUCCESS;
                //            return CalculationStatus.CALC_SUCCESS;
                //        }
                //    }
                //}

                //_status = CalculationStatus.CALC_ERR;
                return CalculationStatus.CALC_ERR;
            }
        }
		public CalculationStatus CalculateEqRate(bool extendedMode)
		{
            if (UseSCE)
            {
                return CalculateEqRateSCE(extendedMode);
            }

            _extendedMode = extendedMode;

			double dlsHigh = 10;    //initial dls window at -10 ~ + 10 deg /100 ft
			double dlsLow = -10;

			int loopCount = 0;
			double bitForce0 = 0;
            double bitForce1 = 0;
            double forceOffset0 = 0;
            double forceOffset1 = 0;

			CalculationStatus calcStat0 = CalculationStatus.CALC_ERR;
			CalculationStatus calcStat1 = CalculationStatus.CALC_ERR;
			bool success, calcHigh = true, calcLow = true;

            Dictionary<double, EqRateResult> results = new Dictionary<double, EqRateResult>();

            do
			{
				success = false;

                if (calcHigh)
                {
                    if (results.ContainsKey(dlsHigh))
                    {
                        calcStat0 = results[dlsHigh].CalcStatus;
                        bitForce0 = results[dlsHigh].BitForce;
                        forceOffset0 = bitForce0 - _rateConvergenceTarget;
                    }
                    else
                    {
                        RestoreBHAConfig();
                        DoglegSeverity = dlsHigh;


                        calcStat0 = CalculateForce(extendedMode);
                        bitForce0 = GetStablizer(0).force;
                        forceOffset0 = bitForce0 - _rateConvergenceTarget;

                        EqRateResult res = new EqRateResult();
                        res.CalcStatus = calcStat0;
                        res.BitForce = bitForce0;
                        results.Add(dlsHigh, res);

                        if (Math.Abs(forceOffset0) < _rateConvergenceCondition && calcStat0 == CalculationStatus.CALC_SUCCESS)
                        {
                            success = true;
                            break;
                        }
                    }

                    calcHigh = false;
                }

                if (calcLow)
                {
                    if (results.ContainsKey(dlsLow))
                    {
                        calcStat1 = results[dlsLow].CalcStatus;
                        bitForce1 = results[dlsLow].BitForce;
                        forceOffset1 = bitForce1 - _rateConvergenceTarget;
                    }
                    else
                    {
                        RestoreBHAConfig();
                        DoglegSeverity = dlsLow;

                        calcStat1 = CalculateForce(extendedMode);
                        bitForce1 = GetStablizer(0).force;
                        forceOffset1 = bitForce1 - _rateConvergenceTarget;

                        EqRateResult res = new EqRateResult();
                        res.CalcStatus = calcStat1;
                        res.BitForce = bitForce1;
                        results.Add(dlsLow, res);

                        if (Math.Abs(forceOffset1) < _rateConvergenceCondition && calcStat1 == CalculationStatus.CALC_SUCCESS)
                        {
                            success = true;
                            break;
                        }
                    }

                    calcLow = false;
                }

				double dlsIncl = dlsHigh - dlsLow;
				if (calcStat0 != CalculationStatus.CALC_SUCCESS)
				{
					dlsHigh = dlsLow + dlsIncl / 2;
					calcHigh = true;
               	}

				if (calcStat1 != CalculationStatus.CALC_SUCCESS)
				{
					dlsLow = dlsHigh - dlsIncl / 2;
					calcLow = true;
				}
				
				if (!calcHigh && !calcLow)
                {
                    if (forceOffset0 * forceOffset1 > 0)	//need to move
                    {
                        if (Math.Abs(forceOffset0) > Math.Abs(forceOffset1))
						{
							dlsHigh = dlsLow;
							dlsLow -= dlsIncl;
						}
						else
						{
							dlsLow = dlsHigh;
							dlsHigh += dlsIncl;
						}
						calcHigh = calcLow = true;
					}
					else
                    {
                        if (Math.Abs(forceOffset0) > Math.Abs(forceOffset1))
						{
							dlsHigh -= dlsIncl / 2;
							calcHigh = true;
						}
						else
						{
							dlsLow += dlsIncl / 2;
							calcLow = true;
						}
					}
				}

				if (CalcEvent != null)
					CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_RATE, false, DoglegSeverity, GetStablizer(0).force));
                loopCount++;
			}while (loopCount <= 30);

			if (CalcEvent != null)
				CalcEvent(new BHAModelEventArgs(_status, CalculationOption.CALC_OPT_RATE, true, DoglegSeverity, GetStablizer(0).force));

            if (success)
                return CalculationStatus.CALC_SUCCESS;
            else
            {
                List<double> dlsList = new List<double>();
                List<double> forceList = new List<double>();

                // sort by force, ascending
                foreach (double dls in results.Keys)
                {
                    EqRateResult res = results[dls];
                    if (res.CalcStatus == CalculationStatus.CALC_SUCCESS)
                    {
                        int index = -1;
                        for (int i = 0; i < dlsList.Count; i++)
                        {
                            if (dls < dlsList[i])
                            {
                                dlsList.Insert(i, dls);
                                index = i;
                                break;
                            }
                        }
                        if (index == -1)
                        {
                            dlsList.Add(dls);
                            index = dlsList.Count - 1;
                        }

                        forceList.Insert(index, res.BitForce);
                    }
                }

                // find interpolated dogleg
                for (int i = 1; i < forceList.Count; i++)
                {
                    double force0 = forceList[i - 1];
                    double force1 = forceList[i];
                    double offset0 = force0 - _rateConvergenceTarget;
                    double offset1 = force1 - _rateConvergenceTarget;

                    if (offset0 * offset1 < 0)
                    {
                        if (Math.Abs(force0 - force1) < 500)
                        {
                            double ratio = Math.Abs(force0 / (Math.Abs(force0) + Math.Abs(force1)));

                            RestoreBHAConfig();
                            DoglegSeverity = ratio < 0.5 ? dlsList[i - 1] : dlsList[i];
                            calcStat1 = CalculateForce(extendedMode);

                            DoglegSeverity = dlsList[i - 1] + (dlsList[i] - dlsList[i - 1]) * ratio;

                            _status = CalculationStatus.CALC_SUCCESS;
                            return CalculationStatus.CALC_SUCCESS;
                        }
                    }
                }

                _status = CalculationStatus.CALC_ERR;
                return CalculationStatus.CALC_ERR;
            }
		}

        public CalculationStatus CalculateEqRateRotary(out double rate0, out double rate1, out double rate2)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;
            rate0 = rate1 = rate2 = 0;

            st = CalculateEqRateRotary(true, out rate0, out rate1, out rate2);

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                RestoreBHAConfig();
                st = CalculateEqRateRotary(false, out rate0, out rate1, out rate2);

                if (_useWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    RestoreBHAConfig();
                    SimplifyUpperCollars();
                    st = CalculateEqRateRotary(true, out rate0, out rate1, out rate2);
                }
            }

            return st;
        }
        public CalculationStatus CalculateEqRateRotary(bool extendedMode, out double rate0, out double rate1, out double rate2)
        {
            _extendedMode = extendedMode;

            rate0 = 0;
            rate1 = 0;
            rate2 = 0;

            ToolFace = 0;

            CalculationStatus st = CalculateEqRate(extendedMode);
            rate0 = DoglegSeverity;
            if (st != CalculationStatus.CALC_SUCCESS) return st;
            RestoreBHAConfig();

            ToolFace = 180;

            st = CalculateEqRate(extendedMode);
            rate1 = DoglegSeverity;
            if (st != CalculationStatus.CALC_SUCCESS) return st;
            RestoreBHAConfig();

            ToolFace = 90;

            st = CalculateEqRate(extendedMode);
            rate2 = DoglegSeverity;
            if (st != CalculationStatus.CALC_SUCCESS) return st;
            RestoreBHAConfig();

            ToolFace = 0;
            DoglegSeverity = rate0;

            CalculateForce(extendedMode);

            BuildRate = rate2 + (rate0 + rate1 - 2 * rate2) / 3.0;
            return st;
        }

        public CalculationStatus CalculateFormIndex()
        {
            return CalculateFormIndex(false);
        }
        public CalculationStatus CalculateFormIndex(bool rotary)
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;

            st = CalculateFormIndex(rotary, true);

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
            {
                RestoreBHAConfig();
                st = CalculateFormIndex(rotary, false);

                if (_useWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    RestoreBHAConfig();
                    SimplifyUpperCollars();
                    st = CalculateFormIndex(rotary, true);
                }
            }

            return st;
        }
        public CalculationStatus CalculateFormIndex(bool rotary, bool extendedMode)
        {
            _extendedMode = extendedMode;

            double tempBuild = gBuild;
            double tempTurn = gTurn;

            double target = DoglegSeverity;

            double idxHigh = 20.0;    //initial formation index window at +/- 20
            double idxLow = -20.0;

            int loopCount = 0;
            double rate0 = 0;
            double rate1 = 0;

            CalculationStatus calcStat0 = CalculationStatus.CALC_ERR;
            CalculationStatus calcStat1 = CalculationStatus.CALC_ERR;
            bool success = false;
            bool calcHigh = true;
            bool calcLow = true;

            do
            {
                if (calcHigh)
                {
                    RestoreBHAConfig();
                    _formIndex = idxHigh;

                    if (useOuija)
                    {
                        calcStat0 = CalculateDogleg(extendedMode);

                        if (rate == RATE.BUILD)
                            rate0 = BuildRate - target;
                        else if (rate == RATE.TURN)
                            rate0 = TurnRate - target;
                    }
                    else
                    {
                        if (rotary)
                        {
                            double r0, r1, r2;// unused, just want build rate
                            calcStat0 = CalculateEqRateRotary(out r0, out r1, out r2);
                            rate0 = BuildRate - target;
                        }
                        else
                        {
                            calcStat0 = CalculateEqRate(extendedMode);
                            rate0 = DoglegSeverity - target;
                        }
                    }

                    if (Math.Abs(rate0) < 0.01 && calcStat0 == CalculationStatus.CALC_SUCCESS)
                    {
                        success = true;
                        break;
                    }
                    calcHigh = false;
                }

                if (calcLow)
                {
                    RestoreBHAConfig();
                    _formIndex = idxLow;

                    if (useOuija)
                    {
                        calcStat1 = CalculateDogleg(extendedMode);
                        if (rate == RATE.BUILD)
                            rate1 = BuildRate - target;
                        else if (rate == RATE.TURN)
                            rate1 = TurnRate - target;
                    }
                    else
                    {
                        if (rotary)
                        {
                            double a = 0, b = 0, c = 0;// unused, just want build rate
                            calcStat1 = CalculateEqRateRotary(extendedMode, out a, out b, out c);
                            rate1 = BuildRate - target;
                        }
                        else
                        {
                            calcStat1 = CalculateEqRate(extendedMode);
                            rate1 = DoglegSeverity - target;
                        }
                    }


                    if (Math.Abs(rate1) < 0.01 && calcStat1 == CalculationStatus.CALC_SUCCESS)
                    {
                        success = true;
                        break;
                    }
                    calcLow = false;
                }

                double idxIncl = idxHigh - idxLow;
                if (calcStat0 != CalculationStatus.CALC_SUCCESS)
                {
                    idxHigh = idxLow + idxIncl / 2;
                    calcHigh = true;
                }
                else if (calcStat1 != CalculationStatus.CALC_SUCCESS)
                {
                    idxLow = idxHigh - idxIncl / 2;
                    calcLow = true;
                }
                else	//both OK
                {
                    if (rate0 * rate1 > 0)	//need to move
                    {
                        if (Math.Abs(rate0) > Math.Abs(rate1))
                        {
                            idxHigh = idxLow;
                            idxLow -= idxIncl;
                        }
                        else
                        {
                            idxLow = idxHigh;
                            idxHigh += idxIncl;
                        }

                        calcHigh = calcLow = true;
                    }
                    else
                    {
                        if (Math.Abs(rate0) > Math.Abs(rate1))
                        {
                            idxHigh -= idxIncl / 2;
                            calcHigh = true;
                        }
                        else
                        {
                            idxLow += idxIncl / 2;
                            calcLow = true;
                        }
                    }
                }

                loopCount++;
            } while (loopCount <= 30);

            DoglegSeverity = target;
            gBuild = tempBuild;
            gTurn = tempTurn;

            if (success)
                return CalculationStatus.CALC_SUCCESS;
            else
                return CalculationStatus.CALC_ERR;
        }

        public CalculationStatus CalculateDogleg()
        {
            CalculationStatus st = CalculationStatus.CALC_ERR;
            //CheckSlickMotor();
#if DEBUG
            Console.WriteLine("Slick Mode: " + _slickMotor.ToString());
#endif

            st = CalculateDogleg(true);

            if (st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT && !_slickMotor)
            {
#if DEBUG
                Console.WriteLine("Model Switched...");
#endif
                DoglegSeverity = -999.25;
                RestoreBHAConfig();
                st = CalculateDogleg(false);

                if (_useWholeBHA == false && st != CalculationStatus.CALC_SUCCESS && st != CalculationStatus.CALC_WBCONTACT)
                {
                    DoglegSeverity = -999.25;
                    RestoreBHAConfig();
                    SimplifyUpperCollars();
                    st = CalculateDogleg(true);
                }
            }

            return st;
        }
        public CalculationStatus CalculateDogleg(bool extendedMode)
        {
            _extendedMode = extendedMode;

            RATE tempRate = rate;
            rate = RATE.BUILD;
            CalculationStatus status = CalculationStatus.CALC_SUCCESS;

            double dls0a = -999.25, dls90a = -999.25, dls180a = -999.25;
            double dls0 = -999.25, dls90 = -999.25, dls180 = -999.25;
            double a = 0, b = 0;// y = ax + b, for x: 0 to 180 and non-negative dogleg
            double c = 0, d = 0;// for negative dogleg, not used for now
            double tf = _toolFace;
            double inc = _incl;

            bool calcDLS = _holeDLS == -999.25 * UnitConv.CONV_DR;
            if (calcDLS)
            {
                // override ouija board at hi/lo toolface to use the regular bhamodel calculation
                if (_toolFace == 0 || _toolFace == 180)
                {
                    status = CalculateEqRate(extendedMode);
                    gBuild = _holeDLS;
                    gTurn = 0;
                    _holeDLS = Math.Abs(_holeDLS);   //Eq rate bug, fix in ComplexModel CalcEqRate
                    return status;
                }

                status = CalculationStatus.CALC_ERR;
                _toolFace = 0;
                status = CalculateEqRate(extendedMode);
                if (status == CalculationStatus.CALC_SUCCESS)
                {
                    dls0a = Math.Abs(_holeDLS);
                    dls0 = _holeDLS;
                }
                else
                {
                    _toolFace = tf;
                    _incl = inc;
                    return status;// need the first point
                }
                _toolFace = 180;
                status = CalculateEqRate(extendedMode);
                if (status == CalculationStatus.CALC_SUCCESS)
                {
                    dls180a = Math.Abs(_holeDLS);
                    dls180 = _holeDLS;
                }
                else
                {
                    Inclination = .1;
                    _toolFace = 0;
                    status = CalculateEqRate(extendedMode);
                    dls90a = Math.Abs(_holeDLS);
                    dls90 = _holeDLS;

                    if (status != CalculationStatus.CALC_SUCCESS)
                    {
                        _toolFace = tf;
                        _incl = inc;
                        return status;// not enough points to make a linear eq
                    }
                }

                if (dls90a == -999.25)
                {
                    a = (dls180a - dls0a) / 180;
                    b = dls0a;
                    c = (dls180 - dls0) / 180;
                    d = dls0;
                }
                else if (dls180a == -999.25)
                {
                    a = (dls90a - dls0a) / 180;
                    b = dls0a;
                    c = (dls90 - dls0) / 180;
                    d = dls0;
                }

                _holeDLS = a * Math.Abs(tf) + b;
                if (tf > 180)// mirrored at tf = 180
                {
                    if (dls180a == -999.25)
                        b = dls90a;
                    else
                        b = dls180a;

                    _holeDLS = -1 * a * (Math.Abs(tf) - 180) + b;
                }
                gHoleDLS2 = c * Math.Abs(tf) + d;
                if (tf > 180)
                {
                    if (dls180 == -999.25)
                        b = dls90;
                    else
                        b = dls180;

                    gHoleDLS2 = -1 * c * (Math.Abs(tf) - 180) + d;
                }

                _toolFace = tf;
                _incl = inc;
            }
            else
            {
                gHoleDLS2 = _holeDLS;
            }

            dls0a = _holeDLS;
            dls0 = gHoleDLS2;
            //_holeDLS = dls0a;
            tf = tf * UnitConv.CONV_DR;
            //inc = inc;

            int sign = 1;
            // special case for 180 tf, acos(cos(inc - dls)) messes up the result's sign if dls > inc
            if (tf / UnitConv.CONV_DR == 180 && inc - dls0a < 0)
                sign = -1;
           
            double tempdls = dls0 * (Math.Cos(tf) / Math.Abs(Math.Cos(tf)));
            gBuild = (Math.Acos(Math.Cos(inc) * Math.Cos(dls0a) - Math.Sin(inc) * Math.Sin(dls0a) * Math.Cos(tf)) - inc * sign) * sign;// build rate
            gTurn = tf == 0 ? 0 : Math.Atan((Math.Tan(dls0a) * Math.Sin(tf)) / (Math.Sin(inc) + Math.Tan(dls0a) * Math.Cos(inc) * Math.Cos(tf)));// turn rate

            //if (calcDLS)
            //{
                _holeDLS = gBuild;
                RestoreBHAConfig();
                status = CalculateForce(extendedMode);
                if (status != CalculationStatus.CALC_SUCCESS)
                {
                    RestoreBHAConfig();
                    status = CalculateForce(!extendedMode);
                    if (status != CalculationStatus.CALC_SUCCESS)
                    {
                        tf = _toolFace;
                        _toolFace = 0;
                        RestoreBHAConfig();
                        status = CalculateForce();
                        _toolFace = tf;
                    }
                }

            //CalculateEqRate(extendedMode);// to get the correct force values for the bha schem
            //var f = 1.0;                     //Eq rate bug, fix in ComplexModel CalcEqRate
            //if (_holeDLS < 0) f = -1.0;      //Eq rate bug, fix in ComplexModel CalcEqRate
            //_holeDLS = f * Math.Abs(dls0a);  //Eq rate bug, fix in ComplexModel CalcEqRate
            _holeDLS = dls0a;
            //}

            rate = tempRate;
            return status;
        }

		private bool UpdateBHAModel()
		{
			int idx = 0;
			for (int i = 1; i < NumStab; i++)
			{
				int refErr = -1;
				if (idx >= 1) refErr = _errCount[idx];
				if (_errCount[i] >= refErr)
				{
					Stabilizer stb = GetStablizer(i);

					//Do not remove the pseudo stab if it's just added.
					if (stb.bitDistance != _pseudoStbDist && stb.removable) 
					{
						// idx = i;
						if (_errCount[i] == refErr)
						{
							Stabilizer stb1 = GetStablizer(idx);
							{
								if (stb.DF > stb1.DF) idx = i;
							}
						}
						else
						{
							idx = i;
						}
					}
				}
			}

			bool res = false;
			if (NumStab > 1 && idx > 0)		//return false when # of stab is below 2
			{
                writeDebug("  remove stab " + (_bhaComponents[_stbIndex[idx]] as Stabilizer).bitDistance.ToString("0.00"));
				res = true;
				_bhaComponents.RemoveAt(_stbIndex[idx]);
			}

			return res;
		}
		private void CalcMatrix(ref double [,] p, ref double [] del)
		{
			double [,] A = new double[3,3];

			for (int m = 0; m < 3; m++)
			{
				for (int n = 0; n < 3; n++)
				{
					A[m,n] = p[0, m] - p[n + 1, m];
				}
			}
			double [,] AA = new double[3,3];
			AA[0, 0] = A[1, 1] * A[2, 2] - A[1, 2] * A[2, 1];
			AA[1, 0] = -A[0, 1] * A[2, 2] + A[0, 2] * A[2, 1];
			AA[2, 0] = A[0, 1] * A[1, 2] - A[0, 2] * A[1, 1];
			AA[0, 1] = -A[1, 0] * A[2, 2] + A[1, 2] * A[2, 0];
			AA[1, 1] = A[0, 0] * A[2, 2] - A[0, 2] * A[2, 0];
			AA[2, 1] = -A[0, 0] * A[1, 2] + A[0, 2] * A[1, 0];
			AA[0, 2] = A[1, 0] * A[2, 1] - A[1, 1] * A[2, 0];
			AA[1, 2] = -A[0, 0] * A[2, 1] + A[0, 1] * A[2, 0];
			AA[2, 2] = A[0, 0] * A[1, 1] - A[0, 1] * A[1, 0];
		
			// Determinant of Matrix "A" and its reciprocal
			double AAA = A[0, 0] * AA[0, 0] + A[0, 1] * AA[0, 1] 
				+ A[0, 2] * AA[0, 2];
			if (Math.Abs(AAA) < 1.0E-40) AAA = 1.0E-40;

			for (int m = 0; m < 3; m++)
				del[m] = (AA[0, m] * p[0,0] + AA[1, m] * p[0,1] + AA[2, m] * p[0,2]) / AAA;
		}

		private void CalcMatrix_2U(ref double [,] p, ref double [] del)
		{
			double [,] A = new double[2,2];

			A[0,0] = -(p[1,1] - p[0,1]);
			A[0,1] = -(p[2,1] - p[0,1]);
			A[1,0] = -(p[1,0]/*CHI_L*/ - p[0,0]);
			A[1,1] = -(p[2,0]/*CHI_H*/ - p[0,0]);

			// Determinant of Matrix "A" and its reciprocal
			double AAA = A[0, 0] * A[1, 1] - A[1, 0] * A[0, 1];

			del[0] = ( A[1, 1] * p[0,1] - A[0, 1] * p[0,0]) / AAA;
			del[1] = (-A[1, 0] * p[0,1] + A[0, 0] * p[0,0]) / AAA;
		}

		private double GetExprG(double tangentL)
		{
			DrillCollar dc = GetDrillCollar(NumDC - 1);
            return (2 * dc.G2 - FB(tangentL, 2)) / (dc.F * dc.F);
		}

		private bool LOutOfRange(double LVal)
		{
			bool b = false;
			//if (LVal < _topCompDist || LVal > (_topCompDist + MAXL))	b = true;
            double minL = _topStbDist;
            if (NumStab < 2) minL = _topCompDist;
            if (LVal < minL || LVal > (_topStbDist + MAXL)) b = true;

			return b;
		}

		private bool LNotValid(double LVal)
		{
			if (LOutOfRange(LVal)) return true;

            double pos = (TopComponent.bitDistance + LVal) / 2;
			double defl = GetProfile(pos, ChartType.E_DISP) - FB(pos, 4);

            if (Math.Abs(defl) > (2.0 * GetHoleSize(pos))) return true;

			return false;
		}

		#endregion

		#region curvature function

		private double GetCurB(double d)
		{
            DrillCollar dc = GetDrillCollar(NumDC - 1);
            double cb = (GetHoleSize(d) - dc.OD) / 2.0;

            return cb;
		}

		private double FB(double d, int option)
		{
			if (d <= _alz) return 0;
				
			switch (option)
			{
				case 0:			
					return GetCurB(d) - ((d - _alz) * (d - _alz)) / (2 * _radius);
				case 1:
					return -(d - _alz) / _radius;
				case 2:
					return -1.0 / _radius;
				case 3:
					return -3.0 * (d - _alz) / (_radius * _radius * _radius);
				case 4:
					return -(d - _alz) * (d - _alz) / (2 * _radius);
			}
			return 0;
		}

		#endregion

        public void SimplifyUpperCollars()
        {
            RestoreBHAConfig();

            List<DrillCollar> collars = new List<DrillCollar>();

            int index = _stbIndex[NumStab - 1];
            if (NumBend > 0 && _bendIndex[NumBend - 1] > index)
                index = _bendIndex[NumBend - 1];

            for (int i = index; i < _bhaComponents.Count; i++)
            {
                if (_bhaComponents[i] is DrillCollar)
                {
                    collars.Add(_bhaComponents[i] as DrillCollar);
                    _bhaComponents.RemoveAt(i);
                    i--;
                }
            }

            if (collars.Count == 0)
                return;

            double bitDistance = collars[0].bitDistance;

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

            for (int i = 0; i < collars.Count; i++)
            {
                DrillCollar c = collars[i];

                double length = 0.0;
                if (i == collars.Count - 1)
                {
                    if (_useWholeBHA == false)
                    {
                        if (_estimate)
                        {
                            length = calcCutoff() - c.bitDistance;
                        }
                        else
                        {
                            length = _depthCutoff;
                        }
                    }
                }
                else
                {
                    length = collars[i + 1].bitDistance - c.bitDistance;
                }

                sumL += length;

                youngsMod = MMaterial.E_Steel;
                if (c.material != "Steel")
                {
                    youngsMod = MMaterial.E_NONMAG;
                }

                sumLEI += length / (youngsMod * Math.PI * (Math.Pow(c.OD, 4) - Math.Pow(c.ID, 4)) / 64);

                weightedTotalDensity += c.Density * length;

                // get a weighted average
                weightedTotalOD += c.OD * length;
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

            AddDrillCollar(bitDistance, equivalentOD, equivalentID, density, "Steel", E);

            SaveBHAConfig();
        }
        public bool UsesInternalSections { get; set; }
        public int GeoPilotIndex { get; set; }

        public bool ConvertToEDL()
        {
            if (GeoPilotIndex <= 0 || GeoPilotIndex >= NumDC)
                return false;

            if (NumBend == 0)
                return false;

            double gpPos = GetDrillCollar(GeoPilotIndex).bitDistance;
            int stbIndex = -1;
            Stabilizer gpStb = null;
            for (int i = 0; i < NumStab; i++)
            {
                Stabilizer stb = GetStablizer(i);
                if (stb.stbType == StbType.STAB_Stabilizer)
                {
                    if (stb.bitDistance >= gpPos)
                    {
                        gpStb = stb;
                        stbIndex = i;
                        break;
                    }
                }
            }

            if (stbIndex == -1 || gpStb == null)
                return false;

            double bendPos = GetBend(0).bitDistance;
            double bendAngle = GetBend(0).angle;

            double stbPos = gpStb.bitDistance;
            double stbGauge = gpStb.gauge;
            double EDLstabdist = bendPos - gpStb.bitDistance;
            
            double offset = EDLstabdist * 12 * Math.Sin(bendAngle);
            offset *= Deflection / 100;
            if (ToolFace == 180)
                offset *= -1;

            double clearance = (stbGauge - GetDrillCollar(GetNextDCIndex(stbPos)).OD) / 2 * 12;
            double hiPadSize = clearance - offset;
            double loPadSize = clearance + offset;

            RemoveStabilizer(stbIndex);

            AddStablizer(stbPos + 0.001, hiPadSize / 12, 0, StbType.STAB_HSide);
            AddStablizer(stbPos, loPadSize / 12, 0, StbType.STAB_LSide);

            SaveBHAConfig();

            return true;
        }

        struct EqRateResult
        {
            public CalculationStatus CalcStatus;
            public double BitForce;
            public double SCEFactor;
        }

        public void LogBHAComponents()
        {
#if DEBUG
            for (int i = 0; i < _bhaComponents.Count; i++)
            {
                var comp = _bhaComponents[i];
                FieldInfo[] flds = comp.GetType().GetFields();
                Console.WriteLine(string.Format("{0} {1}", comp.GetType(), (comp as BaseItem).bitDistance.ToString("0.00")));
                for (int j = 0; j < flds.Length; j++)
                {
                    FieldInfo fld = flds[j];
                    Console.WriteLine(string.Format("{0} = {1}", fld.Name, fld.GetValue(comp)));
                }
            }
#endif
        }
	}
}
