using MaxSurvey.Client.Common.Enum;

namespace Sperry.TempMgr.App.License
{
    internal class LicenseHelper
    {
        internal readonly static string FullUserFeature = RoleTypes.Full.ToString();
        internal readonly static string ReadOnlyUserFeature = RoleTypes.Basic.ToString();
        internal readonly static string StandardUserFeature = RoleTypes.Standard.ToString();

        internal readonly static string ApplicationPrefix = "MaxSurvey";
        internal readonly static string ApplicationVersion = "6.0";
        internal readonly static string ApplicationName = ApplicationPrefix + ApplicationVersion;

        private readonly ILicenseChecker _licenseChecker;

        public LicenseHelper(ILicenseChecker licenseChecker)
        {
            _licenseChecker = licenseChecker;
        }

        public string CheckLicense(out string message)
        {
            message = string.Empty;
            var role = string.Empty;

            var features = new string[] { FullUserFeature, StandardUserFeature, ReadOnlyUserFeature };
            foreach (var feature in features)
            {
                string error;
                var result = _licenseChecker.Check(feature, out error);
                if (!result && string.IsNullOrEmpty(message))
                {
                    message = error;
                }
                if (result)
                {
                    role = feature;
                    break;
                }
            }

            return role;
        }
    }
}
