using System;
using System.IO;
using System.Net;

namespace MaxSurvey.Agent.Common.Constants
{
    public class MxSConstants
    {
        public static readonly DateTime MinDateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public const double EarthRadius = 6378.137;

        public const string AllRunsFilter = "All";

        public const string SurveyIndicationFormat = "yyyy-MM-dd HH:mm:ss";

        private const string ServerSettingsFolderLocation = "\\Halliburton\\MaxSurvey\\ServerSettings";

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

        public static string PublicUserDataFolder => Path.GetPathRoot(Environment.SystemDirectory) + "Users\\Public";

        public static string ServerSettingsFolder => Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + ServerSettingsFolderLocation;

        public static string DefaultExportPath => PublicUserDataFolder + "\\MaxSurvey\\Output";

        public static string DefaultImportPath => PublicUserDataFolder + "\\MaxSurvey\\Input";

        public const string RunFilterSplitterChar = "-";

        
        public static string UserName = Dns.GetHostName().ToUpper();
        

        public static string SaveCaller { get; set; }

        public const string RunsPropertyName = "Runs";

        public const string WaypointsPropertyName = "Waypoints";

        public const string OdisseusToolCodeSectionsPropertyName = "OdisseusToolCodeSection";

        public const string SolutionsPropertyName = "Solutions";

        public const string RawSurveysPropertyName = "RawSurveys";

        public const string ShortSurveysPropertyName = "ShortSurveys";

        public const string PlanSurveysPropertyName = "PlanSurveys";

        public const string ASARulesPropertyName = "ASARules";

        public const string RunPropertyName = "Run";

        public const string SolutionPropertyName = "Solution";

        public const string MainWindowTitle = "MaxSurvey Agent";
        public const string TimeDepthRecordName = "Time/Depth";
        public const string TimeDepthRecordDescription = "Master";
        public const string DateTimeVarName = "Time & Date";
        public const string SagCorrectedInclinationVarName = "Inclination";
        public const string SurveyRecordName = "Survey";
        public const string SurveyDisabledRecordName = "Survey Disabled";
        public const string MaxSurveySurveyDescription = "MaxSurvey";
        public const string SurveyDescription = "Realtime";
        public const string SagCorrectedRecordDescription = "Sag Corrected";
        public const string SagCorrectedRecordAdvancedDescription = "Sag Corrected Adv";
        public const string AudioFilePath = @"\Bin\MaxSurvey.Agent\AudioFiles\";
        public const string QueryRigTimeInformationPath = "QueryRigTimeInformation.dat";
        public const string RecordsFileName = "Records.Json";
        public const string DefaultAudioFileName = "NotifyAgentUser.wav";
        public const string DateTimeFormat = "yyyy/MM/dd HH:mm:ss";
        public const string ToolfaceOffsetVarName = "Toolface Offset";
        public const int InsiteTimeActiveTestWaitMiliSec = 5000;
        public const int StaleThreshold = 60;
        public const string DirectionalCompanyName = "Sperry Drilling Services";
        public const string AgentFolderPath = "Sperry.MxS.Agent/";
    }
}
