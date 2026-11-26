using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.ModelsExtensions.SurveysExtensions
{
    public static class ShortSurveyExtension
    {
        public static void AddForeignKey(this ShortSurvey shortSurvey, Run run)
        {
            shortSurvey.RunId = run.Id;
        }
    }
}
