using Sperry.MxS.Core.Common.Models.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSHealthMoniterService
    {
        CpuHealthStat CheckCpuHealthStat(string accessToken,MonitorConfig monitorConfig);

        DiskHealthStat CheckDiskHealthStat(string accessToken,MonitorConfig monitorConfig);
    }
}
