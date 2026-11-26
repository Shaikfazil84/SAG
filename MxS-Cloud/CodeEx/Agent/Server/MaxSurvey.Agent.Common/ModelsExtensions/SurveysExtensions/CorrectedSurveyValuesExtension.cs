using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.ModelsExtensions.SurveysExtensions
{
    public static class CorrectedSurveyValuesExtension
    {
        public static void AddForeignKey(this CorrectedSurveyValues surveyValues, CorrectedSurvey survey)
        {
            surveyValues.CorrectedSurveyId = survey.Id;
        }
    }
}
