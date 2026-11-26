using MaxSurvey.Agent.Common.ObsoleteResponses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class InsiteWellSet
    {
        public InsiteWellSet()
        {
            RunSet = new List<InsiteRunSet>();
        }

        public string InsiteWellId { get; set; }

        public List<InsiteRunSet> RunSet { get; set; }

        public static InsiteWellSet Default
        {
            get { return new InsiteWellSet(); }
        }

        public SurveysSubmission GetSurveysToSubmit()
        {
            var result = new SurveysSubmission()
            {
                InsiteWellId = InsiteWellId,
            };

            foreach (var insiteRunSet in RunSet)
            {
                var runToSubmit = new SubmittedRun()
                {
                    RunNumber = insiteRunSet.RunNumber,
                };
                foreach (var insiteSurveySet in insiteRunSet.SurveySet)
                {
                    var raw = insiteSurveySet.Survey;
                    raw.Id = insiteSurveySet.SurveyId;
                    runToSubmit.SurveySet.Add(new SubmittedSurvey()
                    {
                        TransactionId = insiteSurveySet.TransactionId,
                        Survey = raw
                    });
                }
                result.RunSet.Add(runToSubmit);
            }
            return result;
        }
    }
}
