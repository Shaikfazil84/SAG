using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    public  interface IMxSASAHelperService
    {
        List<CorrectedSurvey> SimulateRules(SimulateSurveysPayload simulateData);
    }
}
