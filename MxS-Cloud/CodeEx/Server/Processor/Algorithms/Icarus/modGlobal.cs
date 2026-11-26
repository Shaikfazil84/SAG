
namespace Icarus
{

    static class modGlobal
    {

        internal static bool gbResult;
        internal static bool gbCompiled;
        // Global gbCancelled As Boolean
        internal static bool gbDebugMode;
        internal static bool gbSilentMode;
        internal static bool gbError;

        internal static int gnResult;

        // Friend glLicense As Integer
        internal static int glErrorNumber;

        internal static string gsScratch;
        internal static string gsIniFile;
        internal static string gsFilePath;
        internal static string gsErrorMessage;

        internal static modTypeDef.typeLicense gtLicense;

        internal enum eLicense
        {
            All = -1,
            CazStd = 0,
            CazPro = 1,
            Icarus = 2,
            AzmErr = 3
        }

    }
}