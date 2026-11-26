using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface ISendService 
    {
        void SendAll();
        bool IsBusy { get; }
        Task InitSend(bool enable);
        void StartSendService();
        void StopSendService();
    }
}
