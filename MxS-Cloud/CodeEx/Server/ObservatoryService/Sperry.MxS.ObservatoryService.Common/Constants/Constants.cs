using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Constants
{
    public class Constants
    {
        //  public const double METRICTOFEET = 3.280839895013123;
        //   public static double Rad2Deg = 180d / Math.PI;
        //   public const string WaypointProcessor = "Waypoint Processor";
        //public const string DefaultServerAddress = @"https://maxsurvey.corp.halliburton.com/";
        //    public const string ServerUriSuffix = "Services/V1/SurveyManagementService.svc";
        //date format
        //    public const string SurveyIndicationFormat = "yyyy-MM-dd HH:mm:ss";

        #region wait observatory
        public const double RangeObservatoryTime = 0.5d;
        //   public const string ObservatoryProcessor = "Observatory Processor";
        public const double LevelOneCheckObservatoryTimeSpan = 10d;
        public const double LevelOneWaitObservatoryTime = 300d;
        public const double LevelTwoCheckObservatoryTimeSpan = 20d;
        public const double LevelTwoWaitObservatoryTime = 600d;
        public const double LevelThreeCheckObservatoryTimeSpan = 30d;
        public const double LevelThreeWaitObservatoryTime = 1200d;
        public const double LastCheckObservatoryTimeSpan = 40d;
        #endregion

        #region Logger constants

        /*  public const string TraceLogger = "TraceLogger";
          public const string EmptyLogger = "EmptyLogger";
          public const string EnterpriseLogger = "EnterpriseLogger";*/
        #endregion

        #region compute contracts
        /* public const string ComputeMFM = "ComputeMFM";
         public const string ComputeIFR1 = "ComputeIFR1";
         public const string ComputeIFR2 = "ComputeIFR2";
         public const string ComputeIca = "ComputeIca";
         public const string ComputeCaz = "ComputeCaz";
         public const string ComputeDynamicQC = "ComputeDynamicQC";
         public const string ComputeRaw = "ComputeRaw";*/
        #endregion

        #region configraturn key for observatory and waypoint
        public const string BgsUserNameKey = "bgsUserName";
        public const string BgsPasswordKey = "bgsPassword";
        public const string BgsWaypointUrlKey = "bgsWaypointUrl";
        public const string BgsObservatoryUrlKey = "bgsObservatoryUrl";
        public const string ProxyUrlKey = "proxyUrl";
        public const string CredentialUserNameKey = "credentialUserName";
        public const string CredentialPasswordKey = "credentialPassword";
        public const string ServerUrlKey = "maxSurveyUrl";
        public const string ObservatoryStationInterval = "observatoryStationInterval";
        public const string ObservatoryReadingInterval = "observatoryReadingInterval";
        #endregion
        #region AppSettingsKey
        //   public const string InternetTimeServerAppSettingKey = "InternetTimeServer";
        public const string EnableLoadBalanceKey = "EnableLoadBalance";
        //     public static string InternetAccount = "InternetAccount";
        //     public static string InternetAccountDomain = "InternetAccountDomain";
        //     public static string InternetAccountPassword = "InternetAccountPassword";
        public const string DisableAdminPageCheck = "DisableAdminPageCheck";
        #endregion

        //    public const int ServiceUsedFlagValue = 1;
        //    public const int ServiceNotUsedFlagValue = 0;

        #region Dynamic QC Constants

        //  public const string MWD = "MWD";
        /*   public const string MWDSC = "MWD+SC";
           public const string MS = "MS";
           public const string DynamicQCParameter = "/DynamicQCParameters/";
           public const string AccelorometerBias = "AccelorometerBias";
           public const string MagBiases = "MagBiases";
           public const string AMIL = "AMIL";
           public const string DEC = "DEC";
           public const string DBH = "DBH";
           public const string MDI = "MDI";
           public const string MFI = "MFI";
           public const string Sxy = "Sxy";
           public const string DeltaBNoise = "DeltaBNoise";
           public const string DeltaDipNoise = "DeltaDipNoise";
           public const string Plus = "+";*/

        #endregion

    }
}
