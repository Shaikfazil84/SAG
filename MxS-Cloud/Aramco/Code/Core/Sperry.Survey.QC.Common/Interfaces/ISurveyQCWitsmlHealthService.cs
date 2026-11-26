using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface ISurveyQCWitsmlHealthService
    {
        Task<SurveyQCAPIResult<SurveyQCHelathState>> GetHealthState<T>();
    }
}
