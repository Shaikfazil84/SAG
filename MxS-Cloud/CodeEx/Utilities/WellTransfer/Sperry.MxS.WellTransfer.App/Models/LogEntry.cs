using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WellTransfer.App.Models
{
    public enum LogLevel
    {
        Info,
        Failed,
        Success,
    }

    public class LogEntry
    {
        public string Log { get; set; }

        public LogLevel Level { get; set; }

        public LogEntry(string log, LogLevel level)
        {
            Log = log;
            Level = level;
        }
    }

    
}
