using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface IJobManagerService
    {
        bool StartProcessing();

        bool StopProcessing();

        bool IsSimulationMode();
    }
}
