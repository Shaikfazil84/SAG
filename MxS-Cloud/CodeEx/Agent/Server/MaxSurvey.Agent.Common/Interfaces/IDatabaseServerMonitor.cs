using Halliburton.INSITE.ClassAdi;
using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IDatabaseServerMonitor
    {
        bool StartMonitor(string servername);
        void StopMonitor();
        string ServerWellRun { get; }
        ConnectionState ServerState { get; }
        string ServerName { get; }
        string CurrentWell { get; }
        string CurrentRun { get; }
    }
}

