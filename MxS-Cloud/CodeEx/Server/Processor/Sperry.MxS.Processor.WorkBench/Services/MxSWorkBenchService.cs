using Org.BouncyCastle.Asn1.Ocsp;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Services
{
    public class MxSWorkBenchService : IMxSWorkBenchService
    {
        private IWorkBenchIcarusProcessor _workBenchIcarusProcessor;
        private IWorkBenchCazandraProcessor _workBenchCazandraProcessor;
        private IWorkBenchAziErrorProcessor _workBenchAziErrorProcessor;

        public MxSWorkBenchService(IWorkBenchIcarusProcessor workBenchIcarusProcessor, IWorkBenchCazandraProcessor workBenchCazandraProcessor, IWorkBenchAziErrorProcessor workBenchAziErrorProcessor)
        {
            _workBenchIcarusProcessor = workBenchIcarusProcessor;
            _workBenchCazandraProcessor = workBenchCazandraProcessor;
            _workBenchAziErrorProcessor = workBenchAziErrorProcessor;
        }

        public ResultObject<WorkBenchResult> ProcessWorkBenchView(WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            if (workBenchPayload.CorrectedSurveyIds == null || workBenchPayload.CorrectedSurveyIds.Count == 0)
            {
                result.AddError("No survey is selected");
                return result;
            }
            Well well = GZipCompression.DecompressAndDeserialize<Well>(workBenchPayload.CompressedWell);

            List<CorrectedSurvey> surveysToProcess = workBenchPayload.CorrectedSurveys.SelectMany(survey =>
            {
                var matchedSurveys = well.AllCorrectedSurveys.Where(corrected => corrected.Id == survey.Id).ToList();

                if (matchedSurveys.Any())
                {
                    return matchedSurveys
                        .Where(raw => RoundToSecond(survey.DateTime).Equals(RoundToSecond(raw.DateTime))
                                    && raw.Depth.CompareDouble(survey.Depth))
                        .ToList();
                }
                else
                {
                    return matchedSurveys;
                }
            })
              .ToList();

            workBenchPayload.CorrectedSurveys = surveysToProcess;

            //TODO: Kiran P - Need to remove this once the reference loop issue is resolved in angular.
            IList<CorrectedSurvey> correcteSurveys = well.AllCorrectedSurveys.Where(survey => workBenchPayload.CorrectedSurveyIds.Contains(survey.Id)).ToList();//GetCorrectedSurveysFromWell(workBenchPayload.CorrectedSurveys, well);
            //if (workBenchPayload.InputSolutionId != Guid.Empty)
            //{
            //    workBenchPayload.InputSolution = well.AllSolutions.FirstOrDefault(soln => soln.Id == workBenchPayload.InputSolutionId);
            //}
            if (!IsActiveServiceisPlanSurvey())
            {
                IList<CorrectedSurvey> refCorrectedSurveys = GetRefSurveys(correcteSurveys);
                refCorrectedSurveys = refCorrectedSurveys != null ? CloneReferenceSurveys(refCorrectedSurveys) : null;
                if (refCorrectedSurveys != null)
                {
                    refCorrectedSurveys = RemoveReferenceSurveysWithDepthZero(refCorrectedSurveys);
                    if (!CheckNecessaryCorrectedSurveysExisted(refCorrectedSurveys))
                    {
                        result.AddError("Some surveys have no necessary input data. Please process them first.");
                        return result;
                    }
                    return InitNewWorkBenchArea(refCorrectedSurveys, workBenchPayload, true, workBenchPayload.Service, workBenchPayload.ServiceTitle, IsActiveServiceisPlanSurvey());
                }
            }
            else
            {
                var clonedCorrectedSurveys = CloneReferenceSurveys(correcteSurveys);
                clonedCorrectedSurveys.ToList().ForEach(s => { s.Solution.AziErrorSurveySource = MxSAziErrorSurveySource.Plan; });
                return InitNewWorkBenchArea(clonedCorrectedSurveys, workBenchPayload, true, workBenchPayload.Service, workBenchPayload.ServiceTitle, IsActiveServiceisPlanSurvey());
            }
            return null;
        }

        public ResultObject<WorkBenchResult> OpenWorkBenchViewForPlanSurvey(WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            if (workBenchPayload.PlanSurveys == null || workBenchPayload.PlanSurveys.Count == 0)
            {
                result.AddError("No survey is selected");
                return result;
            }
            // Decompress the well
            Well well = GZipCompression.DecompressAndDeserialize<Well>(workBenchPayload.CompressedWell);

            // Find the solution matching InputSolutionId
            Solution matchedSolution = null;
            if (workBenchPayload.InputSolutionId != Guid.Empty)
            {
                //matchedSolution = well.AllSolutions.FirstOrDefault(s => s.Id == workBenchPayload.InputSolutionId);
                //workBenchPayload.InputSolution = matchedSolution;
            }
            IList<CorrectedSurvey> correctedSurveys = GetCorrectedSurveysFromWell(well);
            IList<PlanSurvey> planSurveys = GetPlanSurveysSurveysFromWell(workBenchPayload.PlanSurveys, well);
            if (matchedSolution != null)
            {
                foreach (var plan in planSurveys)
                {
                    plan.Solution = matchedSolution;
                }
            }

            // Assign processed plan surveys back to payload
            workBenchPayload.PlanSurveys = planSurveys;

            workBenchPayload.PlanSurveys.ToList().ForEach(s => { s.Solution.AziErrorSurveySource = MxSAziErrorSurveySource.Plan; });
            if (workBenchPayload.ServiceTitle == MxSWorkBenchConstants.IcarusTitle)
            {
                return InitNewWorkBenchAreaForPlanSurvey(correctedSurveys, workBenchPayload.PlanSurveys, well, true, workBenchPayload.ServiceTitle, workBenchPayload.IcarusSettings, workBenchPayload.InputSolution,workBenchPayload.Service, IsActiveServiceisPlanSurvey());
            }
            else if(workBenchPayload.ServiceTitle == MxSWorkBenchConstants.AziErrorTitle)
            {
                return InitNewWorkBenchAreaForPlanSurvey(correctedSurveys, workBenchPayload.PlanSurveys, well, true, workBenchPayload.ServiceTitle, workBenchPayload.AziErrorSettings, workBenchPayload.InputSolution, workBenchPayload.Service, IsActiveServiceisPlanSurvey());
            }
            else
            {
                //Add else if condition if needed for CAZ1 & CAZ2
                return InitNewWorkBenchAreaForPlanSurvey(correctedSurveys, workBenchPayload.PlanSurveys, well, true, workBenchPayload.ServiceTitle, workBenchPayload.CazandraSettings, workBenchPayload.InputSolution, workBenchPayload.Service, IsActiveServiceisPlanSurvey());
            }

        }

        public ResultObject<WorkBenchResult> ProcessSurveysFromWorkBench(WorkBenchPayload workBenchPayload)
        {
            Well well = GZipCompression.DecompressAndDeserialize<Well>(workBenchPayload.CompressedWell);
            IList<CorrectedSurvey> correctedSurveys = GetCorrectedSurveysFromWell(well);


            List<CorrectedSurvey> surveysToProcess = workBenchPayload.CorrectedSurveys.SelectMany(survey =>
            {
                var matchedSurveys = well.AllCorrectedSurveys.Where(raw => raw.Id == survey.Id).ToList();

                if (matchedSurveys.Any())
                {
                    return matchedSurveys
                        .Where(raw => RoundToSecond(survey.DateTime).Equals(RoundToSecond(raw.DateTime))
                                    && raw.Depth.CompareDouble(survey.Depth))
                        .ToList();
                }
                else
                {
                    return matchedSurveys;
                }
            })
             .ToList();

            //    if (matchedSurveys.Any())
            //    {
            //        return matchedSurveys
            //            .Where(raw => RoundToSecond(survey.DateTime).Equals(RoundToSecond(raw.DateTime))
            //                        && raw.Depth.CompareDouble(survey.Depth))
            //            .ToList();
            //    }
            //    else
            //    {
            //        return matchedSurveys;
            //    }
            //})
            //  .ToList();


            IList<CorrectedSurvey> correcteSurveys = well.AllCorrectedSurveys.Where(survey => workBenchPayload.CorrectedSurveyIds.Contains(survey.Id)).ToList();//GetCorrectedSurveysFromWell(workBenchPayload.CorrectedSurveys, well);
            if (workBenchPayload.InputSolutionId != Guid.Empty)
            {
                //workBenchPayload.InputSolution = well.AllSolutions.FirstOrDefault(soln => soln.Id == workBenchPayload.InputSolutionId);
            }

            IList<PlanSurvey> PlanSurveys = GetPlanSurveysSurveysFromWell(workBenchPayload.PlanSurveys, well) ?? new List<PlanSurvey>();
            PlanSurvey planSurvey = PlanSurveys.Count > 0 ? PlanSurveys.Last() : null;
            correcteSurveys = correcteSurveys.OrderBy(survey => survey, new SurveyComparer()).ToList();
            CorrectedSurvey calcCorrectedSurvey = correcteSurveys.Count > 0 ? correcteSurveys.Last() : null;

            if(workBenchPayload.AziErrorSurveySource == MxSAziErrorSurveySource.Plan)
            {
                if(PlanSurveys.Count == 0)
                {
                    return new ResultObject<WorkBenchResult>(); 
                }
            }
            if (correcteSurveys != null && correcteSurveys.Count > 0)
            {
                var result = InitializeRelateController(correcteSurveys, workBenchPayload, calcCorrectedSurvey, true, well);

                if (result.Data.InputSurveys != null)
                {
                    foreach (var survey in result.Data.InputSurveys)
                    {
                        if (survey is RawSurvey)
                        {
                            RawSurvey rawSurvey = (RawSurvey)survey;
                            rawSurvey.Run = null;
                            rawSurvey.Solution = null;
                            rawSurvey.CorrectedSurvey.RawSurvey = null;
                            rawSurvey.CorrectedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
                        }
                        else if (survey is CorrectedSurvey)
                        {
                            CorrectedSurvey filterdrawSurvey = (CorrectedSurvey)survey;
                            filterdrawSurvey.RawSurvey = null;
                        }
                    }
                }
                return result;
            }
            return new ResultObject<WorkBenchResult>();

        }

        private IList<CorrectedSurvey> GetCorrectedSurveysFromWell(Well well)
        {
            return well.AllCorrectedSurveys.ToList();
        }
        private DateTime RoundToSecond(DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, dt.Day,
                                dt.Hour, dt.Minute, dt.Second);
        }

        private IList<PlanSurvey> GetPlanSurveysSurveysFromWell(IList<PlanSurvey> refPlanSurveys, Well well)
        {
            if (well.AllPlanSurveys == null || refPlanSurveys == null)
            {
                return new List<PlanSurvey>();
            }
            return well.AllPlanSurveys.Join(refPlanSurveys, survey => new { survey.Depth, survey.DateTime }, refSurvey => new { refSurvey.Depth, refSurvey.DateTime }, (survey, refSurvey) => survey).ToList();
        }

        public ResultObject<WorkBenchResult> InitNewWorkBenchAreaForPlanSurvey(IList<CorrectedSurvey> correctedSurveys, IList<PlanSurvey> planSurveys, Well well, bool IsUpdatedSolution, string service, WorkBenchSettingsBase workBenchSettingsBase,Solution InputSolution, string serviceTitle = MxSWorkBenchConstants.IcarusTitle, bool isPlanSurveys = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            PlanSurvey calcPlanSurvey = planSurveys.Count > 0 ? planSurveys.Last() : null;
            result = InitializeRelateControllerForPlanSurvey(correctedSurveys, planSurveys, well, calcPlanSurvey, IsUpdatedSolution, service, serviceTitle,InputSolution, workBenchSettingsBase);
            return result;
        }

        public ResultObject<WorkBenchResult> InitializeRelateControllerForPlanSurvey(IList<CorrectedSurvey> correctedSurveys, IList<PlanSurvey> planSurveyCollection, Well well, PlanSurvey planSurvey, bool IsUpdatedSolution, string serviceTitle, string service,Solution InputSolution, WorkBenchSettingsBase workBenchSettingsBase)
        {
            ResultObject<WorkBenchResult> result;
            result = _workBenchAziErrorProcessor.InitializeForPlanSurvey(correctedSurveys, planSurveyCollection, well, planSurvey, serviceTitle, service, InputSolution, IsUpdatedSolution, workBenchSettingsBase);
            return result;
        }

        private IList<CorrectedSurvey> GetCorrectedSurveysFromWell(IList<CorrectedSurvey> refCorrectedSurveys, Well well)
        {
            return well.AllCorrectedSurveys.Join(refCorrectedSurveys, survey => new { survey.Depth, survey.DateTime }, refSurvey => new { refSurvey.Depth, refSurvey.DateTime }, (survey, refSurvey) => survey).ToList();
        }

        protected IList<CorrectedSurvey> GetRefSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            ResultObject<List<CorrectedSurvey>> result = new ResultObject<List<CorrectedSurvey>>();
            if (correctedSurveys.Count == 0)
            {
                return correctedSurveys;
            }
            IList<CorrectedSurvey> referenceSurveys = null;
            if (correctedSurveys.Count == 1)
            {
                CorrectedSurvey calcSurvey = correctedSurveys.FirstOrDefault();
                if (calcSurvey.Solution != null)
                {
                    referenceSurveys = calcSurvey.Solution.Run.GetCorrectedSurveys().Where(survey => survey.Depth <= calcSurvey.Depth).ToList();
                    if (referenceSurveys != null && !referenceSurveys.Contains(calcSurvey))
                    {
                        referenceSurveys.Add(calcSurvey);
                    }
                }
                else
                {
                    var msg = "Unable to launch workbench since surveys have no corresponding solution.";
                    result.AddError(msg);
                }
            }
            else
            {
                var lastSurvey = correctedSurveys.OrderBy(survey => survey, new SurveyComparer()).Last();
                referenceSurveys = correctedSurveys.Where(survey => survey.RawSurvey.Run.RunNumber == lastSurvey.RawSurvey.Run.RunNumber).ToList();
            }
            return referenceSurveys;
        }

        private IList<CorrectedSurvey> CloneReferenceSurveys(IList<CorrectedSurvey> referenceSurveys)
        {
            CorrectedSurvey correctedSurvey = referenceSurveys.FirstOrDefault();
            if (correctedSurvey != null && correctedSurvey.Run != null && correctedSurvey.Run.Well != null)
            {
                Well clonedWell = new Well(correctedSurvey.Run.Well, true);
                Run clonedRun = new Run();
                List<Guid> rawSurveyIds = referenceSurveys.Where(r => r.RawSurvey != null).Select(s => s.RawSurvey.Id).ToList();
                clonedRun.CloneForWorkbench(correctedSurvey.Run, rawSurveyIds);
                clonedWell.AddRun(clonedRun);
                return clonedRun.GetCorrectedSurveys();
            }
            return new List<CorrectedSurvey>();
        }

        private IList<CorrectedSurvey> RemoveReferenceSurveysWithDepthZero(IList<CorrectedSurvey> correctedSurveys)
        {
            //Replaced OrderBy(survey => survey.Depth).ThenBy(survey => survey.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            return correctedSurveys.Where(item => !item.Depth.CompareDouble(0)).OrderBy(p => p, new SurveyComparer()).ToList();
        }

        private bool CheckNecessaryCorrectedSurveysExisted(IList<CorrectedSurvey> correctedSurveys)
        {
            var solution = correctedSurveys?.LastOrDefault()?.FindSolution();
            if (solution == null)
            {
                return false;
            }
            foreach (var survey in correctedSurveys)
            {
                if (!(survey.SurveyStatus == MxSSurveyStatus.Processed || survey.SurveyStatus == MxSSurveyStatus.BackCorrected))
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsActiveServiceisPlanSurvey()
        {
            //ToDO: Kiran P - Related to PlanSurvey
            // return _activeService != null && _activeService.ActiveView != null &&_activeService.ActiveView.GetType().Name == MxSWorkBenchConstants.PlanSurveysViewName;
            return false;
        }

        private ResultObject<WorkBenchResult> InitNewWorkBenchArea(IList<CorrectedSurvey> correctedSurveys, WorkBenchPayload workBenchPayload, bool IsUpdatedSolution, string Service, string serviceTitle = MxSWorkBenchConstants.IcarusTitle, bool isPlanSurveys = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            correctedSurveys = correctedSurveys.OrderBy(survey => survey, new SurveyComparer()).ToList();
            CorrectedSurvey calcCorrectedSurvey = correctedSurveys.Count > 0 ? correctedSurveys.Last() : null;
            
            // Get the well from the workbench payload
            Well well = GZipCompression.DecompressAndDeserialize<Well>(workBenchPayload.CompressedWell);
            
            result = InitializeRelateController(correctedSurveys, workBenchPayload, calcCorrectedSurvey, IsUpdatedSolution, well);
            //if (!IsActiveServiceisPlanSurvey() && workBenchPayload.ServiceTitle != "AziError" && correctedSurveys.Count < MxSWorkBenchConstants.MinimumSurveysCount)
            //{
            //    string info = string.Format(MxSWorkBenchConstants.MessageIfSurveyLessThanFive, MxSWorkBenchConstants.MinimumSurveysCount);
            //    result.AddError(info);
            //}
            //else
            //{
            //    foreach (var survey in correctedSurveys)
            //    {
            //        survey.Dispose();
            //    }
            //    correctedSurveys.Clear();
            //}
            return result;
        }

        public ResultObject<WorkBenchResult> InitializeRelateController(IList<CorrectedSurvey> correctedSurveyCollection, WorkBenchPayload workBenchPayload, CorrectedSurvey correctedSurvey, bool IsUpdatedSolution, Well well)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            if (!IsActiveServiceisPlanSurvey())
            {
                switch (workBenchPayload.ServiceTitle)
                {
                    case MxSWorkBenchConstants.IcarusTitle:
                        result = _workBenchIcarusProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution);
                        break;
                    case MxSWorkBenchConstants.Cazandra1Title:
                        result = _workBenchCazandraProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution);
                        break;
                    case MxSWorkBenchConstants.Cazandra2Title:
                        result = _workBenchCazandraProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution);
                        break;
                    case MxSWorkBenchConstants.AziErrorTitle:
                        if (workBenchPayload.InputSolution.AziErrorSurveySource == MxSAziErrorSurveySource.Caz1)
                        {
                            workBenchPayload.ServiceTitle = "Caz1";
                            result = _workBenchCazandraProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution);
                        }
                        if (workBenchPayload.InputSolution.AziErrorSurveySource == MxSAziErrorSurveySource.Caz2)
                        {
                            workBenchPayload.ServiceTitle = "Caz2";
                            result = _workBenchCazandraProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution);
                        }
                        workBenchPayload.ServiceTitle = "AziError";
                        result = _workBenchAziErrorProcessor.Initialize(correctedSurveyCollection, workBenchPayload, correctedSurvey, IsUpdatedSolution,well);
                        break;
                    default:
                        break;
                }
            }
            if (result.Data.InputSurveys != null)
            {
                foreach (var survey in result.Data.InputSurveys)
                {
                    if (survey is RawSurvey)
                    {
                        RawSurvey rawSurvey = (RawSurvey)survey;
                        rawSurvey.Run = null;
                        rawSurvey.Solution = null;
                        rawSurvey.CorrectedSurvey.RawSurvey = null;
                        rawSurvey.CorrectedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
                    }
                    else if (survey is CorrectedSurvey)
                    {
                        CorrectedSurvey filterdCorrectedSurvey = (CorrectedSurvey)survey;
                        filterdCorrectedSurvey.RawSurvey = null;

                    }
                }
            }

            return result;
        }

    }
}
