using Sperry.MxS.Core.Common.Models.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.ServerMonitor
{
    public class CpuHealthChecker
    {
        public CpuHealthStat Check(MonitorConfig config)
        {
            try
            {
                var upTime = GetServerUpTime();
                var processUpTime = GetProcessUpTime();
                var memoryStats = CreateMemoryStats();
                var cpuLoad = FindCpuUsage();
                return new CpuHealthStat() { UpTime = upTime, ProcessUpTime = processUpTime, CpuLoadPercentage = cpuLoad, TotalMemory = memoryStats.Item1, AvailableFreeMemory = memoryStats.Item2, ResultStatus = CreateSucessfulResutStatus() };
            }
            catch (Exception exception)
            {
                return new CpuHealthStat() { ResultStatus = CreateExceptionResultStat(exception) };
            }
        }

        private TimeSpan GetServerUpTime()
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("Select SystemUpTime From Win32_PerfFormattedData_PerfOS_System"))
            {
                var something = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (something == null) return new TimeSpan();
                var upTime = Double.Parse(something.GetPropertyValue("SystemUpTime").ToString());
                return TimeSpan.FromSeconds(upTime);
            }
        }

        private TimeSpan GetProcessUpTime()
        {
            var time = System.Diagnostics.Process.GetCurrentProcess().StartTime;
            var name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            return DateTime.Now.Subtract(time);
        }

        private Tuple<double, double> CreateMemoryStats()
        {
            var totalRamMemory = new Double();
            var totalFreePhysicalMemory = new Double();
            using (var mgmtObj = CreateMemoryObjectSearcher())
            {
                foreach (ManagementObject obj in mgmtObj.Get())
                {
                    totalRamMemory = Math.Round(GetTotalRamUsage(obj) / 1024, 2);
                    totalFreePhysicalMemory = Math.Round(GetFreePhysicalMemory(obj) / 1024, 2);
                }
            }
            return Tuple.Create(totalRamMemory, totalFreePhysicalMemory);
        }

        private ManagementObjectSearcher CreateMemoryObjectSearcher()
        {
            return new ManagementObjectSearcher("root\\CIMV2", "Select * from Win32_OPeratingSystem");

        }
        private Double GetTotalRamUsage(ManagementObject m)
        {
            return Convert.ToDouble(m["TotalVisibleMemorySize"]);
        }
        //Method which takes Management Object and returns a Int64 value of
        //Free Physical Memory.
        private Double GetFreePhysicalMemory(ManagementObject m)
        {
            return Convert.ToDouble(m["FreePhysicalMemory"]);
        }

        private ResultStatus CreateExceptionResultStat(Exception exception)
        {
            return new ResultStatus() { WasCheckSuccessful = false, Exception = exception };
        }

        private ResultStatus CreateSucessfulResutStatus()
        {
            return new ResultStatus() { WasCheckSuccessful = true };
        }

        private int FindCpuUsage()
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("select * from Win32_PerfFormattedData_PerfOS_Processor"))
            {
                var cpuTimes = searcher.Get().Cast<ManagementObject>().Select(mo => new {
                    Name = mo["Name"],
                    Usage = mo["PercentProcessorTime"]
                }).ToList();
                var query = cpuTimes.Where(x => x.Name.ToString() == "_Total").Select(x => x.Usage);
                var cpuUsage = query.SingleOrDefault();
                return cpuUsage == null ? 0 : Int32.Parse(cpuUsage.ToString());
            }
        }

        /*private PerformanceCounter CreateMemoryCounter()
        {
            var memoryCounter = new PerformanceCounter("Memory", "Available MBytes");
            memoryCounter.NextValue();
            return memoryCounter;
        }

        private PerformanceCounter CreateSystemUpTimeCounter()
        {
            var upTimeCounter = new PerformanceCounter("System", "System Up Time");
            upTimeCounter.NextValue();
            return upTimeCounter;
        }*/
    }
}
