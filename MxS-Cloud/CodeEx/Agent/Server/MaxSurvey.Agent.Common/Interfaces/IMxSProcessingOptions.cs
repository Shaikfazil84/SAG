using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IMxSProcessingOptions
    {
        bool IsProcessMSA { get; set; }

        bool IsProcessPositionOnly { get; set; }

        bool IsProcessUncertainityOnly { get; set; }

        bool RunASA { get; set; }

        bool UseTieIn { get; set; }

        MxSSurveyProcessCaller ProcessingCaller { get; set; }
    }
}
