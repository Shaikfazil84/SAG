using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSWaitObservatoryCorrectedSurveyRepository
    {
        bool AddWaitObservatory(WaitObservatoryCorrectedSurvey waitObservatoer);

        bool SaveWaitObservatory();

        List<WaitObservatoryCorrectedSurvey> GetAllWaitObservatoryCorrectedSurveys();

        bool DeleteWaitObservatory(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess);

        bool UpdateWaitObservatory(WaitObservatoryCorrectedSurvey waitObservatoer);
    }

}
