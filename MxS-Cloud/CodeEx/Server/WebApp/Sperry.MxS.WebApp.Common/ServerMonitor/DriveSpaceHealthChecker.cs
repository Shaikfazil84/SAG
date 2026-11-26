using Sperry.MxS.Core.Common.Models.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.ServerMonitor
{
    public class DriveSpaceHealthChecker
    {
        public DiskHealthStat Check(MonitorConfig config)
        {
            try
            {
                if (!ValidateConfig(config)) return new DiskHealthStat() { ResultStatus = CreateStatusWithInvalidConfig() };
                var scope = CreateManagementScope(config);
                scope.Connect();
                var objectSearcher = CreateObjectSearcher(scope, config);
                var result = objectSearcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (result == null) return new DiskHealthStat() { ResultStatus = CreateStatWithDriveException() };
                var totalSpace = Convert.ToDouble(result.GetPropertyValue("Size").ToString());
                var freeSpace = Convert.ToDouble(result.GetPropertyValue("FreeSpace").ToString());
                return CreateHealthStat(totalSpace, freeSpace);
            }
            catch (Exception ex)
            {
                return CreateExceptionHealthStat(ex);
            }
        }

        private DiskHealthStat CreateExceptionHealthStat(Exception ex)
        {
            var healthStat = new DiskHealthStat();
            healthStat.ResultStatus = new ResultStatus() { WasCheckSuccessful = false, Exception = ex };
            return healthStat;
        }

        private ResultStatus CreateStatusWithInvalidConfig()
        {
            return new ResultStatus() { WasCheckSuccessful = false, Exception = new Exception("Invalid Configuration") };
        }

        private ResultStatus CreateStatWithDriveException()
        {
            return new ResultStatus() { WasCheckSuccessful = false, Exception = new Exception("Invalid Drive Letter") };
        }

        private DiskHealthStat CreateHealthStat(Double totalMemory, Double freeMemory)
        {
            var healthStat = new DiskHealthStat { FreeSpace = ConvertToGB(freeMemory), TotalSpace = ConvertToGB(totalMemory) };
            healthStat.ResultStatus = new ResultStatus() { WasCheckSuccessful = true };
            return healthStat;
        }

        private Double ConvertToGB(Double value)
        {
            return ((value / (1024)) / 1024) / 1024;
        }
        private string GetWmiServerString(MonitorConfig config)
        {
            return string.Format("\\\\{0}\\root\\cimv2", config.ServerName);
        }


        private string GetDiskQuery(MonitorConfig config)
        {
            return string.Format("SELECT * FROM Win32_LogicalDisk WHERE Name = '{0}' AND DriveType = 3", config.DriveLetter);
        }

        private ConnectionOptions CreateConnectionOptions()
        {
            return new ConnectionOptions(); // user name and password can be provided if needed
        }

        private ManagementScope CreateManagementScope(MonitorConfig config)
        {
            return new ManagementScope(GetWmiServerString(config), CreateConnectionOptions());
        }

        private ManagementObjectSearcher CreateObjectSearcher(ManagementScope scope, MonitorConfig config)
        {
            var objectQuery = new ObjectQuery(GetDiskQuery(config));
            return new ManagementObjectSearcher(scope, objectQuery);
        }

        private bool ValidateConfig(MonitorConfig config)
        {
            return true;
        }
    }
}
