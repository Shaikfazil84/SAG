using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Services
{
    public interface IMxSWaitObservatoryProcessor
    {
        void Run();

        void Dispose();

        void Stop();
    }
}
