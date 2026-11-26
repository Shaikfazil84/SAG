using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Constants
{
    public class MaxSurveyConstants
    {
        public static readonly DateTime MinDateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public const string AllRunsFilter = "All";
        public const string SurveyIndicationFormat = "yyyy-MM-dd HH:mm:ss";
        private const string ServerSettingsFolderLocation = @"\Halliburton\MaxSurvey\ServerSettings";

        public const int MFMFlag = 1;
        public const int IFR1Flag = 2;
        public const int IFR2Flag = 4;
        public const int IcaFlag = 8;
        public const int CazFlag = 16;

        public const int ServiceUsedFlagValue = 1;
        public const int ServiceNotUsedFlagValue = 0;

        public const string DefaultCultureCode = "en-US";
        public const string DefaultDatePattern = "dd-MMM-yy";
        public const string DefaultTimePattern = "HH:mm:ss";
        public const string DefaultDateTimeFormat = "dd-MMM-yy HH:mm:ss";

        public const string DefaultImportADIServer = "-LOCAL-";

        public static string PublicUserDataFolder
        {
            get { return Path.GetPathRoot(System.Environment.SystemDirectory) + "Users\\Public"; }
        }

        public static string ServerSettingsFolder
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + ServerSettingsFolderLocation; }
        }

        public static string DefaultExportPath
        {
            get { return PublicUserDataFolder + "\\MaxSurvey\\Output"; }
        }

        public static string DefaultImportPath
        {
            get { return PublicUserDataFolder + "\\MaxSurvey\\Input"; }
        }

        public static string UserName
        {
            get; set;
        }

        public static string SaveCaller
        {
            get; set;
        }
    }
}
