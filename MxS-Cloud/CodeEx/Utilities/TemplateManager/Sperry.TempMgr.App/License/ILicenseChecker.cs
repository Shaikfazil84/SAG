namespace Sperry.TempMgr.App.License
{
    internal interface ILicenseChecker
    {
        bool Check(string feature, out string message);
    }
}
