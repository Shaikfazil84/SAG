using Halliburton.INSITE.ClassAdi;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Helpers
{
    public static class AdiDBHelper
    {
        public static AdiDB CreateAdiConnection(DatabaseServerInfo databaseServerInfo)
        {
            AdiDB adiDB = new AdiDB();
            adiDB.SilentMode = true;
            bool returnValue = false;
            if (!string.IsNullOrEmpty(databaseServerInfo.UserName))
            {
                returnValue = adiDB.Initialize(databaseServerInfo.ServerName, databaseServerInfo.UserName, databaseServerInfo.Password, "", true);
            }
            else
            {
                returnValue = adiDB.Initialize(databaseServerInfo.ServerName);
                if (!returnValue && string.IsNullOrEmpty(databaseServerInfo.ServerName))
                {
                    returnValue = adiDB.Initialize();
                }
            }
            if (returnValue)
            {
                return adiDB;
            }
            return null;
        }
    }
}
