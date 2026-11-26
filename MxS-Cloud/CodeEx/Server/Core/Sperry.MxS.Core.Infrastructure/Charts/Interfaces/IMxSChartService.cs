using Sperry.MxS.Core.Common.Models.Chart;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.Charts.Interfaces
{
    public interface IMxSChartService
    {
        List<MxSChart> GetChartData(List<CorrectedSurvey> surveys);
    }
}
