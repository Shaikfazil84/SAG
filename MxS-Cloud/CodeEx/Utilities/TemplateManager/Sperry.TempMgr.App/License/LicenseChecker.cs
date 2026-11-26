using Halliburton.INSITE.License;

namespace Sperry.TempMgr.App.License
{
    internal class LicenseChecker : ILicenseChecker
    {
        public bool Check(string feature, out string message)
        {
#if DEBUG
            message = string.Empty;
            return true;
#endif
            using (var flexLm = new FlexLM())
            {
                // Format: MAXSURVEY_6_0_0_{ROLETYPE}_FINAL
                feature = string.Format("{0}_6_0_0_{1}_FINAL", LicenseHelper.ApplicationPrefix.ToUpper(), feature.ToUpper());
                message = string.Empty;
                return flexLm.CheckOutLicense(feature, LicenseHelper.ApplicationVersion, ref message);
            }
        }
    }
}
