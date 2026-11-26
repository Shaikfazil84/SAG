// *******************************************************************//
// * Copyright @
// * Energy Service Group, Halliburton
// * 
// * Min Wu
// * Version: Nov 2009
// *******************************************************************//
using System;
using System.Collections;

namespace GenericBHAModel
{
    /// <summary>
    /// Types of BHA items
    /// </summary>
    public enum BHAItemType
    {
        /// <summary>Stabilizer component</summary>
        TYPE_Stabilizer,
        /// <summary>Drill collar component</summary>
        TYPE_DrillCollar,
        /// <summary>Bend component</summary>
        TYPE_Bend
    }

	/// <summary>
	/// Stabilizer type enumeration
	/// </summary>
	public enum StbType
	{
		/// <summary>Standard stabilizer</summary>
		STAB_Stabilizer = 0,
		/// <summary>High side stabilizer</summary>
		STAB_HSide,
		/// <summary>Low side stabilizer</summary>
		STAB_LSide,
		/// <summary>Pseudo stabilizer</summary>
     	STAB_Pseudo,
		/// <summary>Wellbore stabilizer</summary>
        STAB_WB
    }

    /// <summary>
    /// Hole configuration data
    /// </summary>
    public struct HoleConfigData
    {
        /// <summary>Distance measurement</summary>
        public double distance;
        /// <summary>Hole gauge diameter</summary>
        public double gauge;
        /// <summary>Weight on bit</summary>
        public double wob;
		/// <summary>Section length</summary>
		public double Length;
        /// <summary>Overgauge amount</summary>
        public double overgauge;
    }

    /// <summary>
    /// Base class for all BHA items
    /// </summary>
    public abstract class BaseItem
	{
		/// <summary>Distance from the bit</summary>
		public double bitDistance;

		/// <summary>
		/// Creates a duplicate copy of this item
		/// </summary>
		/// <returns>A new BaseItem instance</returns>
		abstract public BaseItem Duplicate();
	}

    /// <summary>
    /// Represents a stabilizer component in the BHA
    /// </summary>
    public class Stabilizer : BaseItem
	{
		/// <summary>Gauge diameter of the stabilizer</summary>
		public double	gauge;
		/// <summary>Drilling fluid (DF) factor</summary>
		public double	DF;
		/// <summary>Type of stabilizer</summary>
		public StbType	stbType;
        /// <summary>Force applied by the stabilizer</summary>
        public double	force;
		/// <summary>Number of blades on the stabilizer</summary>
		public int		numBlade;
        /// <summary>Indicates if stabilizer has bearing</summary>
        public bool     bearing;
		/// <summary>Indicates if stabilizer is removable</summary>
		public bool		removable;

		/// <summary>
		/// Initializes a new instance of the Stabilizer class
		/// </summary>
		public Stabilizer()
		{
			stbType = StbType.STAB_Stabilizer;
			force = 0;
			numBlade = 1;

			removable = true;
            bearing = false;
		}

		/// <summary>
		/// Determines if this is a pad-type stabilizer
		/// </summary>
		/// <returns>True if this is a high or low side stabilizer</returns>
		public bool IsPad()
		{
			if (stbType == StbType.STAB_HSide || stbType == StbType.STAB_LSide)
				return true;
			else
				return false;
		}

		/// <summary>
		/// Creates a duplicate copy of this stabilizer
		/// </summary>
		/// <returns>A new Stabilizer instance with the same properties</returns>
		public override BaseItem Duplicate()
        {
            Stabilizer stb = new Stabilizer();
            stb.bitDistance = bitDistance;

            stb.gauge = gauge;
            stb.DF = DF;
            stb.stbType = stbType;
            stb.force = force;
            stb.numBlade = numBlade;
            stb.bearing = bearing;
            stb.removable = removable;

            return stb;
		}
	}

	/// <summary>
	/// Represents a bend component in the BHA
	/// </summary>
	public class Bend : BaseItem
	{
		/// <summary>Bend angle in degrees</summary>
		public double angle;
		
		/// <summary>
		/// Initializes a new instance of the Bend class
		/// </summary>
		public Bend()
		{
		}

		/// <summary>
		/// Creates a duplicate copy of this bend
		/// </summary>
		/// <returns>A new Bend instance with the same properties</returns>
		public override BaseItem Duplicate()
		{
			Bend bend = new Bend();
			bend.bitDistance = bitDistance;

			bend.angle = angle;

			return bend;
		}
	}

	/// <summary>
	/// Represents a drill collar component in the BHA
	/// </summary>
	public class DrillCollar : BaseItem
	{
		/// <summary>Outer diameter</summary>
		public double OD;
		/// <summary>Inner diameter</summary>
		public double ID;
		/// <summary>Drill collar material type</summary>
		public string material;
		/// <summary>Young's Modulus (added 1/25/2018)</summary>
        public double YoungsModulus { get; set; }

		/// <summary>Stiffness factor for normalized sections</summary>
		public double  StiffFactor;
		/// <summary>Radial hole clearance</summary>
		public double  b;
		/// <summary>Effective unit weight</summary>
		public double  P;
		/// <summary>Stiffness value</summary>
		public double  EI;
		/// <summary>Computed force value</summary>
		public double  F;
		/// <summary>Computed G1 value</summary>
		public double  G1;
		/// <summary>Computed G2 value</summary>
        public double  G2;
		/// <summary>Endurance bending stress (added by xiaobin song, 05/26/2009)</summary>
        public double  E_B_Stress;

		/// <summary>Indicates if this is an add-on component</summary>
		public bool	   addOn;

		/// <summary>Material density (internal units)</summary>
		public double density;
		/// <summary>Gets or sets material density with unit conversion</summary>
		public double Density
		{
			get { return density * UnitConv.CONV_IF * UnitConv.CONV_IF * UnitConv.CONV_IF; }
			set { density = value * UnitConv.CONV_FI * UnitConv.CONV_FI * UnitConv.CONV_FI; }
		}
		
		/// <summary>
		/// Initializes a new instance of the DrillCollar class
		/// </summary>
		public DrillCollar()
		{
			addOn = false;
            YoungsModulus = MMaterial.EI_Steel;

        }

		/// <summary>
		/// Initializes a new instance of the DrillCollar class by copying another
		/// </summary>
		/// <param name="dc">The drill collar to copy</param>
		public DrillCollar(DrillCollar dc)
		{
            //type = BHAItemType.TYPE_DrillCollar;
			bitDistance = dc.bitDistance;
			ID = dc.ID;
			OD = dc.OD;
			material = dc.material;
			density = dc.density;
			StiffFactor = dc.StiffFactor;
			addOn = false;
            E_B_Stress = dc.E_B_Stress;   //Endurance Bending Stress - add by xiaobin song, 05/31/2009
            YoungsModulus = dc.YoungsModulus;

        }

		/// <summary>
		/// Creates a duplicate copy of this drill collar
		/// </summary>
		/// <returns>A new DrillCollar instance with the same properties</returns>
		public override BaseItem Duplicate()
        {
            DrillCollar dc = new DrillCollar();
            dc.bitDistance = bitDistance;

            dc.OD = OD;
            dc.ID = ID;
            dc.material = material;

            dc.StiffFactor = StiffFactor; // Stiffness factor (for normalized sections)
            dc.b = b; // Radial Hole clearance
            dc.P = P;// Effective Unit Wt
            dc.EI = EI; // Stiffness
            // Other computed items
            dc.F = F;
            dc.G1 = G1;
            dc.G2 = G2;
            dc.E_B_Stress = E_B_Stress;     //Endurance Bending Stress - add by xiaobin song, 05/31/2009

            dc.addOn = addOn;
            dc.YoungsModulus = this.YoungsModulus;

            dc.density = density;

            return dc;
		}

	}

	/// <summary>
	/// Drill collar material types
	/// </summary>
	public enum DCMaterialType
	{
		/// <summary>Steel material</summary>
		MATERIAL_Steel,
		/// <summary>Monel material</summary>
		MATERIAL_Monel,
		/// <summary>Berillium copper material</summary>
		MATERIAL_BeriliumCopper,
		/// <summary>Aluminium material</summary>
		MATERIAL_Aluminium,
		/// <summary>Alloy material</summary>
		MATERIAL_Alloy
	}

	/// <summary>
	/// Material properties and constants
	/// </summary>
	public class MMaterial
	{
        /// <summary>Young's Modulus for steel (28260000 lb/sq ft)</summary>
        public const double EI_Steel = 28260000;
        /// <summary>Young's Modulus for steel (4320000000 lb/sq ft)</summary>
        public static double E_Steel  = 4320000000;
        /// <summary>Young's Modulus for non-magnetic material (4132800000 lb/sq ft)</summary>
        public static double E_NONMAG = 4132800000;
	}

	/// <summary>
	/// Unit conversion constants
	/// </summary>
	public class UnitConv
	{
		/// <summary>Degrees to radians conversion</summary>
		public static double CONV_DR = Math.PI / 180.0;
		/// <summary>Radians to degrees conversion</summary>
		public static double CONV_RD = 180.0 / Math.PI;

		/// <summary>Inches to feet conversion</summary>
		public static double CONV_IF = 1.0 / 12.0;
		/// <summary>Feet to inches conversion</summary>
		public static double CONV_FI = 12.0;

		/// <summary>Gallons to cubic feet conversion</summary>
		public static double CONV_GF = 7.48049461;
		/// <summary>Cubic feet to gallons conversion</summary>
		public static double CONV_FG = 0.133681;
	}

	/// <summary>
	/// Event arguments for BHA model calculation events
	/// </summary>
	public class BHAModelEventArgs
	{
		/// <summary>Current calculation status</summary>
		public CalculationStatus calcStatus;
		/// <summary>Calculation option being used</summary>
		public CalculationOption option;
		/// <summary>Indicates if calculation has finished</summary>
		public bool calcFinish;
		/// <summary>First calculated value</summary>
		public double val1;
		/// <summary>Second calculated value</summary>
		public double val2;

		/// <summary>
		/// Initializes a new instance of the BHAModelEventArgs class
		/// </summary>
		/// <param name="stat">Calculation status</param>
		/// <param name="opt">Calculation option</param>
		/// <param name="b">Calculation finished flag</param>
		/// <param name="d1">First value</param>
		/// <param name="d2">Second value</param>
		public BHAModelEventArgs(CalculationStatus stat, CalculationOption opt, bool b, double d1, double d2)
		{
			calcStatus = stat;
			option = opt;
			calcFinish = b;
			val1 = d1;
			val2 = d2;
		}
	}

    
    /// <summary>
    /// Bending Stress Class which can save properties about bending stress. 
    /// 04/07/2009 Add by Xiaobin Song
    /// </summary>
    public class BHABendingStress : IComparable
    {
        /// <summary>Component name</summary>
        public string Component;
        /// <summary>Distance from bit</summary>
        public double DistFromBit;
        /// <summary>Outer diameter</summary>
        public double OD;
        /// <summary>Stiffness inner diameter</summary>
        public double StiffnessID;
        /// <summary>Bending moment value</summary>
        public double BendingMoment;
        /// <summary>Bending stress value</summary>
        public double BendingStress;
        /// <summary>Endurance stress value</summary>
        public double EnduranceStress;
        /// <summary>Ratio of bending stress to endurance stress</summary>
        public double Ratio;

        #region IComparable Members
        /// <summary>
        /// Compares this instance to another object
        /// </summary>
        /// <param name="right">The object to compare to</param>
        /// <returns>Comparison result</returns>
        int IComparable.CompareTo(object right)
        {
            if (!(right is BHABendingStress))
                throw new ArgumentException("Argument not a BHABendingStress", "right");
            BHABendingStress rightBHABendingStress = (BHABendingStress)right;
            return CompareTo(rightBHABendingStress);

        }
        /// <summary>
        /// Compares this instance to another BHABendingStress
        /// </summary>
        /// <param name="right">The BHABendingStress to compare to</param>
        /// <returns>Comparison result based on DistFromBit</returns>
        public int CompareTo(BHABendingStress right)
        {
            return DistFromBit.CompareTo(right.DistFromBit);
        }
        #endregion
    }
}


