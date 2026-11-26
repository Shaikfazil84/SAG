using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Services
{
    public interface IMxSWellService
    {
        ResultObject SaveSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess);

        ResultObject SaveSurveysWaitingToBeDeleted(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess);

        ResultObject<Well> GetWell(Guid wellId);

        ResultObject<bool> SaveWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client);

        ResultObject<List<WaitObservatoryCorrectedSurvey>> GetSurveysWaitingToBeProcessed();

        ResultObject UpdateSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess);
    }
}
