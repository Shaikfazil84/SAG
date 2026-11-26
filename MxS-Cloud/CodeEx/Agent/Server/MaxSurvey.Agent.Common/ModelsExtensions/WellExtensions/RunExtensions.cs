using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Common.Models.Surveys;
using MaxSurvey.Agent.Common.ModelsExtensions.SurveysExtensions;
using System.Collections.Generic;
using System;
using System.Linq;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Models.ASA;

namespace MaxSurvey.Agent.Common.Models
{
    public static class RunExtensions
    {

        public static string FormatRunNumber(this Run run, string runNumber)
        {
            string result = runNumber;
            if (string.IsNullOrWhiteSpace(runNumber) || runNumber.Length >= 4)
            {
                return result;
            }
            int realRunNumber;
            if (int.TryParse(runNumber, out realRunNumber))
            {
                result = string.Format("{0:D4}", realRunNumber);
            }
            return result;
        }

        public static TimeSpan? GetAverageTimeSpan(this Run run)
        {
            long averageTicks = 0;
            TimeSpan? averageTimeSpan = null;
            if (run.RawSurveys.Any())
            {
                var ticks = run.RawSurveys.Where(r => r.CorrectedSurvey?.SurveyReturnTime != null).Select(ts => ts.CorrectedSurvey.SurveyReturnTime.Value.Ticks);
                if (ticks.Any())
                {
                    averageTicks = (long)ticks.Average();
                }
                averageTimeSpan = TimeSpan.FromTicks(averageTicks);
            }
            return averageTimeSpan;
        }

        public static List<RawSurvey> GetAllRawSurveys(this Run run)
        {
            List<RawSurvey> allRawSurveys = new List<RawSurvey>(run.RawSurveys);
            allRawSurveys.RemoveAll(r => r.State == MxSState.Deleted);
            return allRawSurveys;
        }

        public static List<ShortSurvey> GetAllShortSurveys(this Run run)
        {
            List<ShortSurvey> allShortSurveys = new List<ShortSurvey>(run.ShortSurveys);
            allShortSurveys.RemoveAll(r => r.State == MxSState.Deleted);
            return allShortSurveys;
        }

        public static List<Solution> GetAllSolutions(this Run run)
        {
            List<Solution> allSolutions = new List<Solution>(run.Solutions);
            allSolutions.RemoveAll(r => r.State == MxSState.Deleted);
            return allSolutions;
        }

        public static List<CorrectedSurvey> GetCorrectedSurveys(this Run run)
        {
            List<CorrectedSurvey> correctedSurveysForAnalysis = run.solutionRawsurveyManager.GetCorrectedSurveys();
            correctedSurveysForAnalysis.RemoveAll(c => c == null || c.State == MxSState.Deleted);
            return correctedSurveysForAnalysis.OrderBy(a => a.Depth).ThenBy(a => a.DateTime).ToList();
        }

        public static Solution FindSolutionForRawSurvey(this Run run, RawSurvey survey)
        {
            return run.solutionRawsurveyManager.FindSolutionForRawSurvey(survey);
        }

        public static Solution FindSolution(this Run run, double depth, MxSSurveyPumpStatus pumpStatus)
        {
            return run.solutionRawsurveyManager.FindSolution(depth, pumpStatus);
        }

        public static Solution CreateSolution(this Run run, List<MaxSurveyRule> defaultMandatoryRules, double depth = MxSConstant.MaximumDepth, MxSPumpStatusFilter pumpStatusFilter = MxSPumpStatusFilter.All)
        {
            return run.solutionRawsurveyManager.CreateSolution(defaultMandatoryRules, depth, pumpStatusFilter);
        }

        public static bool IsIcarusToolType(this Run run)
        {
            return !(run.ToolType == MxSToolTypeOptions.PCD || run.ToolType == MxSToolTypeOptions.NotAvailable);
        }

        public static double GetLatitude(this Run run)
        {
            //this method is used when creating a solution, therefore if the well is not set, it will return 0 for the latitude.
            //then when the well property is set, we need to update the soltions latitude to the latitude of the well.
            return run.Well != null ? run.Well.Latitude : 0;
        }

        public static void AddRawSurvey(this Run run, RawSurvey rawSurvey)
        {
            if (run.solutionRawsurveyManager.AddRawSurvey(rawSurvey))
            {
                rawSurvey.UpdateSolution();
            };
        }

        public static void AddShortSurvey(this Run run, ShortSurvey shortSurvey)
        {
            if (!run.ShortSurveys.Any(s => s.Depth.CompareDouble(shortSurvey.Depth) && s.DateTime == shortSurvey.DateTime))
            {
                shortSurvey.Run = run;
                run.ShortSurveys.Add(shortSurvey);
            }
        }

        public static void AddSolution(this Run run, Solution solution)
        {
            run.solutionRawsurveyManager.AddSolution(solution);
        }

        public static Solution GetSolution(this Run run, Guid solutionId)
        {
            return run.GetAllSolutions().FirstOrDefault(x => x.Id == solutionId);
        }

        public static void AddForeignKey(this Run run, Well well)
        {
            run.WellId = well.Id;
            if (run.RawSurveys.Any() && run.RawSurveys.Count > 0)
            {
                foreach (var rawsurvey in run.RawSurveys)
                {
                    rawsurvey.AddForeignKey(run);
                }
            }
            if (run.Solutions.Any() && run.Solutions.Count > 0)
            {
                foreach (var solution in run.Solutions)
                {
                    solution.AddForeignKey(run);
                }
            }
            if (run.ShortSurveys.Any() && run.ShortSurveys.Count > 0)
            {
                foreach (var shortsurvey in run.ShortSurveys)
                {
                    shortsurvey.AddForeignKey(run);
                }
            }
        }
    }
}
