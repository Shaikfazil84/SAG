using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface ILogService
    {
        Task<List<string>> GetLatestLogMessages(string logDirectoryPath, int count);
    }
}
