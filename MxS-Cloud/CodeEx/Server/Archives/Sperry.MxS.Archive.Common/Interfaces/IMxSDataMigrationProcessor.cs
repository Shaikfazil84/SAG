using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Common.Interfaces
{
    public interface IMxSDataMigrationProcessor
    {
        void Dispose();

        void Run();

        void Stop();
    }
}
