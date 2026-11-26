using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public class MxSWellBAckupConstants
    {
        public const string SaveWellForBackup = "WellBackup/SaveWellForBackup";
        public const string GetAllWellBackups = "WellBackup/GetAllWellBackups";
        public const string GetWellBackupDetails = "WellBackup/GetWellBackupDetails/{id}/";
        public const string SaveBackupWellToMain = "WellBackup/SaveBackupWellToMain/";
    }
}
