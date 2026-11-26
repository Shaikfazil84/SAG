using Halliburton.INSITE.ClassAdi;

namespace Spery.MxS.SagCorrection.InsiteReader
{
    /// <summary>INSITE record/variable names and unit helpers, mirroring the old app's Constants.</summary>
    internal static class InsiteConstants
    {
        public const string DrillStringDesc = "Drillstring";

        /// <summary>Survey record names, mirroring the old app's Constants.SurveyRecord.</summary>
        public static class SurveyRecord
        {
            public const string Survey = "Survey";
            public const string GPToolFace = "GP Toolface";
            public const string GPBitToolface = "GP Bit Toolface";
            public const string GPRT = "GP RT";
            public const string GPDeflection = "GP Deflection";
            public const string ACALTool = "ACAL Tool";
            public const string RGToolFace = "Toolfaces";
            public const string RGConfig = "RG GP Config";
            public const string RTRG = "RG GP RT";
        }

        public const double Invalid = -999.25;

        /// <summary>Desktop app's default mud weight when no saved parameter set is loaded
        /// (SetDefaultBHA: bm.MudWeight = 10.0 * 7.48, i.e. 10.0 ppg).</summary>
        public const double DefaultMudWeightPpg = 10.0;

        /// <summary>Replicates the old app's Constants.GetShortOpntionUnit.</summary>
        public static string GetShortOptionUnit(string variableName, AdiDB db)
        {
            var v = new AdiVariable();
            db.QueryVarInfo(variableName, v);
            var unit = new AdiUnitInfo(v.UnitTypeName);
            db.QueryUnitInfo(unit);
            return unit.ShortName;
        }

        /// <summary>Replicates the old app's Constants.GetRunFromInt (4-digit zero-padded run).</summary>
        public static string GetRunFromInt(int run)
        {
            string result = System.Convert.ToString(run);
            if (result.Length < 4) result = result.PadLeft(4, '0');
            return result;
        }
    }
}
