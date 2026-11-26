
namespace Cazandra
{

    static class modGlobal
    {

        public static bool gbResult;
        public static bool gbCompiled;
        // Global gbCancelled As Boolean
        public static bool gbDebugMode;
        public static bool gbSilentMode;
        public static bool gbError;

        public static short gnResult;

        public static int glErrorNumber;

        public static string gsScratch;
        public static string gsIniFile;
        public static string gsFilePath;
        public static string gsErrorMessage;

        public static modTypeDef.typeLicense gtLicense;

        public enum eLicense
        {
            All = -1,
            CazStd = 0,
            CazPro = 1,
            Icarus = 2,
            AzmErr = 3
        }

        public enum eNorthRef : int
        {
            GridNorth = 0,
            TrueNorth = 1,
            MagneticNorth = 2
        }

    }
}