using Sperry.MxS.Core.Common.Models.Admin;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.ServerMonitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSHealthMoniterService : IMxSHealthMoniterService
    {
        public DiskHealthStat CheckDiskHealthStat(string accessToken, MonitorConfig monitorConfig)
        {
            DriveSpaceHealthChecker healthChecker = new DriveSpaceHealthChecker();
            return healthChecker.Check((MonitorConfig)monitorConfig);
        }

        public CpuHealthStat CheckCpuHealthStat(string accessToken, MonitorConfig monitorConfig)
        {
            CpuHealthChecker healthChecker = new CpuHealthChecker();
            return (CpuHealthStat)healthChecker.Check(monitorConfig);
        }
    }
}
