using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Sperry.MxS.Processor.WorkBench.Interfaces
{
    public interface IWorkBenchSetting
    {
        bool IsDeferProcessing { get; set; }

        Solution InputSolution { get; set; }

        Well CurrentWell { get; set; }

    }
}
