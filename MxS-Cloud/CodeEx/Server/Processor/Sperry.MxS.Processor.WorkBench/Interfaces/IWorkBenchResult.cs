using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Interfaces
{
    public interface IWorkBenchResult<T1, T2>
    {
        T1 BuildWorkBenchResult(T2 cazandraData);
        bool IsShowMSAState { get; set; }
    }
}
