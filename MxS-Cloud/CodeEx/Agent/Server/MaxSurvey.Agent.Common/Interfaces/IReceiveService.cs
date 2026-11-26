using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IReceiveService
    {
        void ReceiveAll();
        bool IsBusy { get; }
        Task InitReceive(bool enableRecive);
        void StartReceiveService();
        void StopReceiveService();
    }
}
