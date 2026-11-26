using System;
using System.Collections.Generic;
using System.Text;
using Halliburton.INSITE.ClassAdi;
using GenericBHAModel;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Sag_Correction_MaxBHA
{
    public enum ToolType
    {
        MOTOR,
        MOTOR_ROT,
        GEOPILOT,
        EZPILOT,
        VPILOT,
        REGULUS,
        ROTARY,
    }
    [Serializable]
    public struct BaseComp
    {
        public BHAItemType type;
        public bool pad;
        public double position;
        public double param1;   //OD
        public double param2;   //ID
        public double param3;	//density
        public bool nonMag;
        public double EnduranceBendingStress;   //Endurance bending stress of component - add by xiaobin song, 05/31/2009
        public string ComponentName;
    }

    public class Constants
    {
        public const string DrillStringDesc = "Drillstring";
        public const string DrillStringRecord = "Drillstring";
        public const string BoreholeDesc = "Borehole";

        private static bool _isLicensed = false;
        public static bool IsLicensed
        {
            get { return _isLicensed; }
            set { _isLicensed = value; }
        }

        public static class Parameters
        {
            public const string RTInputRecordFirst = "Realtime";
            public const string RTInputRecordSecond = "Secondary Survey";
            public const string RTOutputRecondFirst = "Sag Corrected";
            public const string RTOutputRecondSecond = "Sag Corrected 2";
        }
        public static class Units
        {
            public const string HoleAngle = "Hole angle";
            public const string Depth = "Depth";
            public const string Length = "Length";
            public const string PipeDiameter = "Pipe diameter";
            public const string DoglegSeverity = "Dogleg severity";
            public const string Force = "Force";
            public const string BitDiameter = "Bit diameter";
            public const string MudDensity = "Mud density";
            public const string RotarySpeed = "Rotary Speed";
            public const string HookWeights = "Hook weights";
            public const string BendMoment = "Bend Moment";
            public const string Density = "Density";
            public const string NomPipeWeight = "Nom pipe weight";
            public const string Percent = "Percent";
            public const string Pressure = "Pressure"; 
        }

        public static class SurveyRecord
        {
            public const string GPToolFace = "GP Toolface";
            public const string GPBitToolface = "GP Bit Toolface";
            public const string GPRT = "GP RT";
            public const string GPDeflection = "GP Deflection";
            public const string ACALTool = "ACAL Tool";
            public const string Survey = "Survey";

            public const string RGToolFace = "Toolfaces";
            public const string RGConfig = "RG GP Config";
            public const string RTRG = "RG GP RT";


        }

        public static AdiUnitInfo GetUnitInfo(string UnitName, AdiDB db)
        {
            AdiUnitInfo unit = new AdiUnitInfo(UnitName);
            db.QueryUnitInfo(unit, db.QueryUnitOptionShortName(UnitName)); 
            return unit;
        }

        public static string GetRunFromInt(int run)
        {
            string result = Convert.ToString(run);
            if (result.Length < 4)
                result = result.PadLeft(4, '0');
            return result;
        }

        public static string GetShortOpntionUnit(string VariableName, AdiDB db)
        {
            AdiVariable var = new AdiVariable();
            db.QueryVarInfo(VariableName, var);
            AdiUnitInfo unit = new AdiUnitInfo(var.UnitTypeName);
            db.QueryUnitInfo(unit);
            return unit.ShortName;
        }
        public static bool ConvertFromBaseValue(AdiDB adiDB,double value, string varName, string displayUnit, ref double newValue)
        {
            AdiVariable variable = new AdiVariable();
            adiDB.QueryVarInfo(varName, variable);
            AdiUnitInfo unitInfo = new AdiUnitInfo(variable.UnitTypeName);
            if (!adiDB.QueryUnitInfo(unitInfo, displayUnit))
            {
                return false;
            }
            newValue = unitInfo.FromBase(value);
            return true;
        }
    }

    public class WinHotKey
    {
        public WinHotKey()
        {

        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(
              IntPtr hWnd,
              int id,
              KeyModifiers fsModifiers,
              Keys vk
              );

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(
              IntPtr hWnd,
              int id
              );

        [Flags()]
        public enum KeyModifiers
        {
            None = 0,
            Alt = 1,
            Control = 2,
            Shift = 4,
            Windows = 8
        }

    }
}
