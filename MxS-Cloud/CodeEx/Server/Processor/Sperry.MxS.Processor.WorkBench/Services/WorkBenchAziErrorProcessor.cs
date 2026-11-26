using MaxSurvey.Core.Common.Enums;
using Org.BouncyCastle.Tsp;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.AziError;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.WorkBench.AziError;
using Sperry.MxS.Processor.WorkBench.Cazandra;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Services
{
    public class WorkBenchAziErrorProcessor : IWorkBenchAziErrorProcessor
    {
        public IWorkBenchSetting SettingViewModel { get; set; } //Need to remove this and get the value from API
        private ISurveyProcessorService _surveyProcessorService;

        public WorkBenchAziErrorProcessor(ISurveyProcessorService surveyProcessorService)
        {
            _surveyProcessorService = surveyProcessorService;
        }

        public ResultObject<WorkBenchResult> AutoComputeForCorrectedSurvey(WorkBenchCalculationPayload calculationPayload)
        {
            return ProcessAndUpdateState(calculationPayload, true);
        }

        public ResultObject<WorkBenchResult> AutoComputeForPlanSurvey(WorkBenchCalculationPayload calculationPayload)
        {
            return ProcessAndUpdateStateForPlanSurvey(calculationPayload, true);
        }

        private ResultObject<WorkBenchResult> ProcessAndUpdateState(WorkBenchCalculationPayload calculationPayload, bool forInit = false, bool isForcedProcess = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            //if (!isForcedProcess && InputView?.ViewModel != null && InputView.ViewModel.IsDeferProcessing && !forInit)
            //{
            //    return null;
            //}
            if (calculationPayload.CalculationSurvey != null && !(calculationPayload.Solution.AziErrorSurveySource == MxSAziErrorSurveySource.Plan))
            {
                result = ProcessSurvey(calculationPayload, forInit);
                UpdateCalcResultsMsaState(calculationPayload.ReferenceSurveys);
            }
            return result;
        }
        private ResultObject<WorkBenchResult> ProcessAndUpdateStateForPlanSurvey(WorkBenchCalculationPayload calculationPayload, bool forInit = false, bool isForcedProcess = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            result = ProcessPlanSurvey(calculationPayload, forInit);
            return result;
        }

        protected ResultObject<WorkBenchResult> ProcessSurvey(WorkBenchCalculationPayload calculationPayload, bool forInit = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                if (!CheckValidBeforeProcessSurvey(forInit))
                {
                    result.Data = null;
                    return result;
                }
                if (!HandleCalculation(calculationPayload))
                {
                    result.Data = null;
                    return result;
                }
                WorkBenchResultChanged(calculationPayload);
                result.Data = UpdateData(calculationPayload);
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null && ex.InnerException.GetType() != typeof(ArithmeticException))
                    message = string.Format("{0}\n  {1} ", message, ex.InnerException.Message);
                if (ex.InnerException != null) message = string.Format("{0}\n  {1} \r\n {2}\r\n {3}", message, ex.InnerException.Message, ex.InnerException.StackTrace, ex.InnerException.Source);
                result.AddError(message);
                return result;
            }
            return result;
        }

        protected WorkBenchResult UpdateData(WorkBenchCalculationPayload calculationPayload)
        {
            return AssignDatasToView(calculationPayload);
        }

        protected WorkBenchResult AssignDatasToView(WorkBenchCalculationPayload calculationPayload)
        {
            if (calculationPayload.Result == null) return null;
            return SetResult(calculationPayload);
        }

        protected WorkBenchResult SetResult(WorkBenchCalculationPayload calculationPayload)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            if (calculationPayload.Result == null)
                return null;
            workBenchViewModel.InputSurveys = new List<object>(GetUpdatedAziErrorSurveys(calculationPayload));
           // workBenchViewModel.InputSurveys = calculationPayload.ReferenceSurveys.Cast<object>().ToList();
            workBenchViewModel.LCDatas = GetAziErrorLCDataResults(calculationPayload);
            workBenchViewModel.PositionDatas = GetAziErrorPositionDataResults(calculationPayload);
            workBenchViewModel.LCPositionDatas = GetAziErrorLCPositionDataResults(calculationPayload);
            workBenchViewModel.SCDatas = GetAziErrorSCDataResults(calculationPayload);
            workBenchViewModel.SCPositionDatas = GetAziErrorSCPositionDataResults(calculationPayload);
            workBenchViewModel.Service = calculationPayload.ServiceTitle;

            return workBenchViewModel;
        }

        private List<object> GetAziErrorLCDataResults(WorkBenchCalculationPayload calculationPayload)
        {
            return new List<object>(GetWorkBenchResults<AziErrorLCResult, AziErrorLCData>(calculationPayload.Result.AziErrorLCData.OrderBy(o => o.Depth).ToList()));
        }

        private List<object> GetAziErrorSCDataResults(WorkBenchCalculationPayload calculationPayload)
        {
            return new List<object>(GetWorkBenchResults<AziErrorSCResult, AziErrorSCData>(calculationPayload.Result.AziErrorSCData.OrderBy(o => o.Depth).ToList()));
        }

        private List<object> GetAziErrorPositionDataResults(WorkBenchCalculationPayload calculationPayload)
        {
            return new List<object>(GetWorkBenchResults<AziErrorPositionResult, AziErrorPositionData>(calculationPayload.Result.AziErrorPositionData.OrderBy(o => o.Depth).ToList()));
        }

        private List<object> GetAziErrorLCPositionDataResults(WorkBenchCalculationPayload calculationPayload)
        {
            return new List<object>(GetWorkBenchResults<AziErrorLCPositionResult, AziErrorLCPositionData>(calculationPayload.Result.AziErrorLCPositionData.OrderBy(o => o.Depth).ToList()));
        }

        private List<object> GetAziErrorSCPositionDataResults(WorkBenchCalculationPayload calculationPayload)
        {
            return new List<object>(GetWorkBenchResults<AziErrorSCPositionResult, AziErrorSCPositionData>(calculationPayload.Result.AziErrorSCPositionData.OrderBy(o => o.Depth).ToList()));
        }

        protected IList<T1> GetWorkBenchResults<T1, T2>(IList<T2> workBenchDatas) where T1 : IWorkBenchResult<T1, T2>, new()
        {
            var workBenchResults = new List<T1>();
            workBenchDatas.ToList().ForEach
            (workBenchData =>
            {
                var workBenchResult = new T1().BuildWorkBenchResult(workBenchData);
                workBenchResults.Add(workBenchResult);
            });
            return workBenchResults;
        }

        protected virtual bool CheckValidBeforeProcessSurvey(bool forInit)
        {
            return true;
        }

        protected WorkBenchResult UpdateCalcResultsMsaState(IList<CorrectedSurvey> correctedSurveys)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            if (workBenchViewModel == null)
                return null;
            foreach (var correctedSurvey in correctedSurveys)
            {
                if (correctedSurvey.RawSurvey != null)
                {
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, workBenchViewModel.RawDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, workBenchViewModel.SfeDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, workBenchViewModel.TfcDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, workBenchViewModel.TxyDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, workBenchViewModel.DiyDatas);
                }
            }
            return workBenchViewModel;
        }

        private void SetMsaStateToCalcResult(MxSMsaState state, DateTime dateTime, IList<object> results)
        {
            if (results == null || !results.Any())
                return;
            var result = results.Cast<WorkBenchDataModel>().FirstOrDefault(data => Equals(data.DateTime, dateTime));
            if (result == null)
                return;
            result.MsaState = state;
        }

        protected ResultObject<WorkBenchResult> ProcessPlanSurvey(WorkBenchCalculationPayload calculationPayload, bool forInit = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                if (!CheckValidBeforeProcessSurvey(forInit))
                {
                    result.Data = null;
                    return result;
                }
                if (!HandleCalculationForPlanSurvey(calculationPayload))
                {
                    result.Data = null;
                    return result;
                }
                WorkBenchResultChanged(calculationPayload);
                result.Data = UpdateData(calculationPayload);
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (ex.InnerException != null && ex.InnerException.GetType() != typeof(ArithmeticException))
                    message = string.Format("{0}\n  {1} ", message, ex.InnerException.Message);
                if (ex.InnerException != null) message = string.Format("{0}\n  {1} \r\n {2}\r\n {3}", message, ex.InnerException.Message, ex.InnerException.StackTrace, ex.InnerException.Source);
                result.AddError(message);
                return result;
            }
            return result;
        }

        public ResultObject<WorkBenchResult> Initialize(IList<CorrectedSurvey> referenceSurveys, WorkBenchPayload workBenchPayload, CorrectedSurvey correctedSurvey, bool isUpdatedSolution,Well well)
        {
            // TODO: Swaroop - Fixed data mismatch issue in AziError calculations to ensure correct results.
            AziErrorSettings aziErrorSetting = new AziErrorSettings();
            if(workBenchPayload.AziErrorSettings.IsInitialProcess)
            {
                if (workBenchPayload.InputSolution != null)
                {
                    aziErrorSetting.IPMSettingsSelectionChanged(workBenchPayload.InputSolution, well, workBenchPayload.AziErrorSettings.IsTotalDeclinationOption);
                }
            }
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            Solution solution = null;
            CorrectedSurvey calculationSurvey = correctedSurvey != null ? DataModelHelper.DeepClone(correctedSurvey) : null;
            List<CorrectedSurvey> ReferenceSurveys = (List<CorrectedSurvey>)CloneReferenceSurveys(referenceSurveys);
            if (correctedSurvey != null && correctedSurvey.Solution != null && isUpdatedSolution)
            {
                // solution = DataModelHelper.DeepClone(correctedSurvey.Solution);
                solution = workBenchPayload.InputSolution;
                if (solution.Run == null)
                {
                    solution.Run = correctedSurvey.Solution.Run;
                }
                //TODO: Kiran - Nedd to remove this currentwell assignment
                workBenchViewModel.CurrentWell = solution.Run.Well;
                //ToDO: Kiran P - Update code to local variable
                // SettingViewModel.CurrentWell = workBenchViewModel.CurrentWell;
                UpdateInputSurveyMsaStateFromSetting(solution, workBenchPayload.Service, ReferenceSurveys);
            }
            else
            {
                UpdateInputSurveyMsaStateFromSetting(workBenchPayload.Service, ReferenceSurveys);
            }
            WorkBenchCalculationPayload calculationPayload = new WorkBenchCalculationPayload
            {
                CalculationSurvey = calculationSurvey,
                ReferenceSurveys = ReferenceSurveys,
                Solution = workBenchPayload.InputSolution,
                Well = correctedSurvey.GetWell(),
                ServiceTitle = workBenchPayload.ServiceTitle,
                WorkBenchSettingsBase = workBenchPayload.AziErrorSettings
            };
            calculationPayload.Solution.AziErrorSurveySource = workBenchPayload.InputSolution.AziErrorSurveySource;
             if (workBenchPayload.InputSolution.AziErrorSurveySource == MxSAziErrorSurveySource.Plan)
             {
                  return AutoComputeForPlanSurvey(calculationPayload);
             }

            return AutoComputeForCorrectedSurvey(calculationPayload);
        }

        public ResultObject<WorkBenchResult> InitializeForPlanSurvey(IList<CorrectedSurvey> creferenceSurveys, IList<PlanSurvey> referenceSurveys, Well well, PlanSurvey planSurvey, string serviceTitle, string service,Solution InputSolution, bool isUpdatedSolution = true, WorkBenchSettingsBase workBenchSettingsBase = null)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            Solution solution = null;
            List<CorrectedSurvey> ReferenceSurveys = (List<CorrectedSurvey>)CloneReferenceSurveys(creferenceSurveys);
            PlanSurvey calculationPlanSurvey = planSurvey != null ? new CorrectedSurvey(planSurvey) : null;
            IList<CorrectedSurvey> ReferencePlanSurveys = GetCorrectedSurveysFromPlanSurveys(referenceSurveys);

            //// Initialize WorkBenchSettingsBase with proper configuration like old client
            //if (workBenchSettingsBase == null)
            //{
            //    workBenchSettingsBase = new AziErrorSettings();
            //}
            
            //if (planSurvey != null && isUpdatedSolution)
            //{
            //    solution = DataModelHelper.DeepClone(planSurvey.Solution);
            //    workBenchViewModel.CurrentWell = solution.Run.Well;
                
            //    // Configure settings like old client Initialize() method
            //    if (solution != null)
            //    {
            //        // Set default values like old client
            //        solution.UseNominalValuesForAziError = true;
                    
            //        // Call IPMSettingsSelectionChanged to configure parameters like old client
            //        if (workBenchSettingsBase is AziErrorSettings aziErrorSettings)
            //        {
            //            aziErrorSettings.IsTotalDeclinationOption = false; // Default from old client
            //            aziErrorSettings.IPMSettingsSelectionChanged(solution, well);
            //        }
            //    }
            //}
            //else
            //{
            //    UpdateInputSurveyMsaStateFromSetting(service, ReferenceSurveys);
            //}
            
            WorkBenchCalculationPayload calculationPayload = new WorkBenchCalculationPayload
            {
                PlanSurvey = calculationPlanSurvey,
                ReferenceSurveys = ReferenceSurveys,
                Solution = InputSolution,
                Well = well,
                ServiceTitle = serviceTitle,
                WorkBenchSettingsBase = workBenchSettingsBase // Use properly configured settings
            };
            return AutoComputeForPlanSurvey(calculationPayload);
        }
        protected IList<CorrectedSurvey> GetCorrectedSurveysFromPlanSurveys(IList<PlanSurvey> referenceSurveys)
        {
            var correctedSurveys = new List<CorrectedSurvey>();
            foreach (var survey in referenceSurveys)
            {
                var planSurvey = new CorrectedSurvey(survey);
                correctedSurveys.Add(planSurvey);
            }
            return correctedSurveys;
        }

        protected void UpdateInputSurveyMsaStateFromSetting(string service, List<CorrectedSurvey> ReferenceSurveys)
        {
            UpdateInputSurveyMsaStateFromSetting(service, ReferenceSurveys);
        }

        protected void UpdateInputSurveyMsaStateFromSetting(Solution solution, string service, List<CorrectedSurvey> ReferenceSurveys)
        {
            if (service == null)
                return;
            if (solution != null)
            {
                var ignore = new List<RawSurvey>();
                var exclude = new List<RawSurvey>();
                if (service == MxSWorkBenchConstants.IcarusService)
                {
                    ignore = solution.GetSelectedSurveys(solution.IcarusIngoredSurveys).ToList();
                    exclude = solution.GetSelectedSurveys(solution.IcarusExcludedSurveys).ToList();
                }
                else if (service == MxSWorkBenchConstants.CazandraService)
                {
                    ignore = solution.GetSelectedSurveys(solution.CazandraIngoredSurveys).ToList();
                    exclude = solution.GetSelectedSurveys(solution.CazandraExcludedSurveys).ToList();
                }
                else if (service == MxSWorkBenchConstants.AziErrorService)
                {
                    ignore = solution.GetSelectedSurveys(solution.AziErrorIgnoredSurveys).ToList();
                    exclude = solution.GetSelectedSurveys(solution.AziErrorExcludedSurveys).ToList();
                }
                UpdateRefSurveysMsaState(ignore, exclude, ReferenceSurveys);
            }
        }

        private void UpdateRefSurveysMsaState(IList<RawSurvey> ignore, IList<RawSurvey> exclude, List<CorrectedSurvey> ReferenceSurveys)
        {
            for (int i = 0; i < ReferenceSurveys.Count; i++)
            {
                var refSurvey = ReferenceSurveys[i];
                if (exclude.Contains(refSurvey.RawSurvey))
                    refSurvey.MsaState = MxSMsaState.Excluded;
                else if (ignore.Contains(refSurvey.RawSurvey))
                    refSurvey.MsaState = MxSMsaState.Ignored;
                else
                    refSurvey.MsaState = MxSMsaState.Normal;
            }
        }

        protected bool HandleCalculation(WorkBenchCalculationPayload calculationPayload)
        {
            List<CorrectedSurvey> aziErrorSurveys = GetUpdatedAziErrorSurveys(calculationPayload);
            //TODO: Kiran this update is added in calculationPayload
            //UpdateInputValues(aziErrorSurveys);
            calculationPayload.InputSurveys = new List<object>(aziErrorSurveys);
            if (aziErrorSurveys.Count > 0)
            {
                calculationPayload.Result = ComputeFromCorrectedSurvey(aziErrorSurveys[aziErrorSurveys.Count - 1], aziErrorSurveys.Cast<CorrectedSurvey>().ToList(), ComputeAziError, calculationPayload.Solution);
                if (calculationPayload.Result == null)
                    return false;
                else
                    return true;
            }
            else
            {
                return true;
            }
        }

        protected WorkBenchCalculationResult ComputeFromCorrectedSurvey(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> referenceSurveys, ComputeCorrectedMethod computeMethod, Solution solution)
        {
            var reslut = computeMethod(correctedSurvey, referenceSurveys, solution);
            return reslut;
        }

        private void UpdateInputValues(List<CorrectedSurvey> aziErrorSurveys)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            workBenchViewModel.InputSurveys = new List<object>(aziErrorSurveys);
        }

        protected WorkBenchCalculationResult ComputeAziError(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> refSurveys, Solution solution)
        {
            return ProcessWorkbenchResults(correctedSurvey, refSurveys, solution, MxSWorkbenchCalculationType.AziError);
        }

        private List<CorrectedSurvey> GetUpdatedAziErrorSurveys(WorkBenchCalculationPayload calculationPayload)
        {
            List<CorrectedSurvey> aziErrorSurveys = calculationPayload.ReferenceSurveys.ToList();
            if (calculationPayload.Solution.AziErrorSurveySource == MxSAziErrorSurveySource.Plan)
            {
                aziErrorSurveys = GetCorrectedPlanSurveysFromWell(calculationPayload)
                 .OrderBy(survey => survey.Depth)
                 .ToList();
                UpdateSurveyInputs(calculationPayload.Solution, aziErrorSurveys, calculationPayload.Solution.AziErrorSurveySource, (AziErrorSettings)calculationPayload.WorkBenchSettingsBase);
            }
            else if (calculationPayload.Solution.AziErrorSurveySource == MxSAziErrorSurveySource.SurveysPlusPlan)
            {
                UpdateSurveyInputs(calculationPayload.Solution, aziErrorSurveys, MxSAziErrorSurveySource.Surveys, (AziErrorSettings)calculationPayload.WorkBenchSettingsBase);
                List<CorrectedSurvey> planAziErrorSurvey = GetCorrectedPlanSurveysFromWell(calculationPayload);
                planAziErrorSurvey.RemoveAll(survey => survey.Depth < aziErrorSurveys.Last().Depth);
                UpdateSurveyInputs(calculationPayload.Solution, planAziErrorSurvey, MxSAziErrorSurveySource.Plan, (AziErrorSettings)calculationPayload.WorkBenchSettingsBase);
                aziErrorSurveys.AddRange(planAziErrorSurvey);
            }
            else
            {
                UpdateSurveyInputs(calculationPayload.Solution, aziErrorSurveys, calculationPayload.Solution.AziErrorSurveySource, (AziErrorSettings)calculationPayload.WorkBenchSettingsBase);
            }
            return aziErrorSurveys;
        }

        private List<CorrectedSurvey> GetCorrectedPlanSurveysFromWell(WorkBenchCalculationPayload calculationPayload)
        {
            List<CorrectedSurvey> planSurveys = new List<CorrectedSurvey>();
            foreach (Run run in calculationPayload.Well.Runs)
            {
                if (run != null)
                {
                    foreach (Solution sol in run.Solutions)
                    {
                        if (sol != null && sol.State != MxSState.Deleted && sol.PlanSurveys != null && sol.PlanSurveys.Count > 0)
                        {
                            foreach (PlanSurvey planSurvey in sol.PlanSurveys)
                            {

                                CorrectedSurvey corrected = new CorrectedSurvey(planSurvey);

                                corrected.NomGrid = planSurvey.NomGrid;
                                corrected.NomDip = planSurvey.NomDip;
                                corrected.NomDeclination = planSurvey.NomDeclination;
                                corrected.NomBt = planSurvey.NomBt;

                                planSurveys.Add(corrected);
                            }
                        }

                    }
                }
            }
            return planSurveys;
        }

        private void UpdateSurveyInputs(Solution solution, List<CorrectedSurvey> aziSurveyErrors, MxSAziErrorSurveySource source, AziErrorSettings aziErrorSettings)
        {
            UpdateSurveyNominalInputs(solution, aziSurveyErrors, source, aziErrorSettings);
            UpdateSurveyAzInc(solution, aziSurveyErrors, source);
        }

        private void UpdateSurveyAzInc(Solution solution, List<CorrectedSurvey> aziSurveyErrors, MxSAziErrorSurveySource source)
        {

            if ((source == MxSAziErrorSurveySource.Caz1 || source == MxSAziErrorSurveySource.Caz2) && _serviceResults.ContainsKey(source.ToString()))
            {
                UpdateSurveyAzIncWithCazData(solution, aziSurveyErrors);
            }
            else if (source == MxSAziErrorSurveySource.Plan)
            {
                UpdateSurveyAzIncWithPlanData(aziSurveyErrors);
            }
            else
            {
                UpdateSurveyAzIncWithSurveyData(aziSurveyErrors);
            }
        }

        public Dictionary<string, WorkBenchCalculationResult> _serviceResults = new Dictionary<string, WorkBenchCalculationResult>();

        public void WorkBenchResultChanged(WorkBenchCalculationPayload payload)
        {
            if (_serviceResults.ContainsKey(payload.ServiceTitle))
            {
                _serviceResults[payload.ServiceTitle] = payload.Result;
            }
            else
            {
                _serviceResults.Add(payload.ServiceTitle, payload.Result);
            }
        }


        private void UpdateSurveyAzIncWithCazData(Solution solution, List<CorrectedSurvey> aziSurveyErrors)
        {
            WorkBenchCalculationResult cazResult = _serviceResults[solution.AziErrorSurveySource.ToString()];
            List<WorkBenchDataModel> cazSheetData = GetCazSheetBasedOnSettings(solution, cazResult);
            if (cazSheetData != null && cazSheetData.Count >= aziSurveyErrors.Count)
            {
                for (int i = 0; i < aziSurveyErrors.Count; i++)
                {
                    double totalCorrection = GetTotalCorrection(aziSurveyErrors[i]);
                    aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].SolInc.Value;
                    if (solution.AziErrorSelectedAziType == MxSAzimuthTypeEnum.LongCollar)
                    {
                        if (solution.UseMovingAverageForAziError)
                        {
                            aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzLcMAv.Value;
                        }
                        else
                        {
                            aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzLc.Value;
                        }
                    }
                    else
                    {
                        aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzSc.Value;
                    }
                    aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
                }
            }
            else
            {
                for (int i = 0; i < aziSurveyErrors.Count; i++)
                {
                    aziSurveyErrors[i].AziErrorInclination = 0.0;
                    aziSurveyErrors[i].AziErrorAzimuth = 0.0;
                    aziSurveyErrors[i].AziErrorAzimuthMagnetic = 0.0;
                }
            }
        }

        private List<WorkBenchDataModel> GetCazSheetBasedOnSettings(Solution solution, WorkBenchCalculationResult cazResult)
        {
            List<WorkBenchDataModel> cazSheetData = null;
            if (solution.AziErrorCazandraSolution == MxSAziErrorCazandraSolution.Raw)
            {
                cazSheetData = cazResult.CazandraRawData.Cast<WorkBenchDataModel>().ToList();
            }
            else if (solution.AziErrorCazandraSolution == MxSAziErrorCazandraSolution.OSS)
            {
                cazSheetData = cazResult.CazandraDiyData.Cast<WorkBenchDataModel>().ToList();
            }
            else if (solution.AziErrorCazandraSolution == MxSAziErrorCazandraSolution.SFE)
            {
                cazSheetData = cazResult.CazandraSfeData.Cast<WorkBenchDataModel>().ToList();
            }
            else if (solution.AziErrorCazandraSolution == MxSAziErrorCazandraSolution.TFC)
            {
                cazSheetData = cazResult.CazandraTfcData.Cast<WorkBenchDataModel>().ToList();
            }
            else if (solution.AziErrorCazandraSolution == MxSAziErrorCazandraSolution.TransXY)
            {
                cazSheetData = cazResult.CazandraTxyData.Cast<WorkBenchDataModel>().ToList();
            }
            return cazSheetData;
        }

        private void UpdateSurveyAzIncWithPlanData(List<CorrectedSurvey> aziSurveyErrors)
        {
            for (int i = 0; i < aziSurveyErrors.Count; i++)
            {
                double totalCorrection = GetTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].MWDInclination.Value;
                aziSurveyErrors[i].AziErrorAzimuthMagnetic = aziSurveyErrors[i].MWDShortCollar.Value - GetNomialTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
            }
        }

        private void UpdateSurveyAzIncWithSurveyData(List<CorrectedSurvey> aziSurveyErrors)
        {
            for (int i = 0; i < aziSurveyErrors.Count; i++)
            {
                double totalCorrection = GetTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].SolInc.Value;
                aziSurveyErrors[i].AziErrorAzimuthMagnetic = aziSurveyErrors[i].SolAzm.Value - GetNomialTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
            }
        }

        private double GetNomialTotalCorrection(CorrectedSurvey aziSurveyError)
        {
            double totalCorrection = 0.0;
            Well currentWell = aziSurveyError.GetWell();
            if (currentWell != null)
            {
                var magSetting = aziSurveyError.GetMagneticParameters();
                if (currentWell.NorthReference == MxSNorthReference.Grid)
                {
                    totalCorrection = magSetting.Declination - magSetting.GridConvergence;
                }
                else if (currentWell.NorthReference == MxSNorthReference.True)
                {
                    totalCorrection = magSetting.Declination;
                }
                else if (currentWell.NorthReference == MxSNorthReference.Magnetic)
                {
                    totalCorrection = 0.0;
                }
            }
            return totalCorrection;
        }

        private double GetTotalCorrection(CorrectedSurvey aziSurveyError)
        {
            double totalCorrection = 0.0;
            Well currentWell = aziSurveyError.GetWell();
            if (currentWell != null)
            {
                if (currentWell.NorthReference == MxSNorthReference.Grid)
                {
                    totalCorrection = aziSurveyError.AziErrorDecle - aziSurveyError.AziErrorConve;
                }
                else if (currentWell.NorthReference == MxSNorthReference.True)
                {
                    totalCorrection = aziSurveyError.AziErrorDecle;
                }
                else if (currentWell.NorthReference == MxSNorthReference.Magnetic)
                {
                    totalCorrection = 0.0;
                }
            }
            return totalCorrection;
        }

        private void UpdateSurveyNominalInputs(Solution solution, List<CorrectedSurvey> aziSurveyErrors, MxSAziErrorSurveySource source, AziErrorSettings aziErrorSettings)
        {
            foreach (CorrectedSurvey aziSurveyError in aziSurveyErrors)
            {
                UpdateSurveyNominalInputs(solution, aziSurveyError, source, aziErrorSettings);
            }
        }

        private void UpdateSurveyNominalInputs(Solution solution, CorrectedSurvey aziErrorSurvey, MxSAziErrorSurveySource source, WorkBenchSettingsBase workBenchSettingsBase)
        {
            if (!solution.UseNominalValuesForAziError)
            {
                aziErrorSurvey.AziErrorBe = solution.AziErrorBe.Value;
                aziErrorSurvey.AziErrorDecle = solution.AziErrorDecle.Value;
                aziErrorSurvey.AziErrorDipe = solution.AziErrorDipe.Value;
                aziErrorSurvey.AziErrorConve = solution.AziErrorGridConvergence.Value;
            }
            else
            {
                if (source == MxSAziErrorSurveySource.Plan)
                {
                    aziErrorSurvey.AziErrorBe = aziErrorSurvey.NomBt.HasValue ? aziErrorSurvey.NomBt.Value : 0.0;
                    aziErrorSurvey.AziErrorDecle = aziErrorSurvey.NomDeclination.HasValue ? aziErrorSurvey.NomDeclination.Value : 0.0;
                    aziErrorSurvey.AziErrorDipe = aziErrorSurvey.NomDip.HasValue ? aziErrorSurvey.NomDip.Value : 0.0;
                    aziErrorSurvey.AziErrorConve = aziErrorSurvey.NomGrid.HasValue ? aziErrorSurvey.NomGrid.Value : 0.0;
                }
                else
                {
                    var magParameters = aziErrorSurvey.GetMagneticParameters();
                    aziErrorSurvey.AziErrorBe = magParameters.BTotal;
                    aziErrorSurvey.AziErrorDecle = magParameters.Declination;
                    aziErrorSurvey.AziErrorDipe = magParameters.Dip;
                    aziErrorSurvey.AziErrorConve = magParameters.GridConvergence;
                }
            }
            if (workBenchSettingsBase != null && workBenchSettingsBase is AziErrorSettings)
            {
                if (((AziErrorSettings)workBenchSettingsBase).IsTotalDeclinationOption)
                {
                    aziErrorSurvey.AziErrordDecle = solution.AziErrordDecle.Value;
                }
                else
                {
                    aziErrorSurvey.AziErrordDecle = ((AziErrorSettings)workBenchSettingsBase).GetTotalDeclinationError(aziErrorSurvey.AziErrorBe, aziErrorSurvey.AziErrorDipe, solution.AziErrorDBH.Value, solution.AziErrorDEC.Value);
                }
            }
        }

        private double GetTotalDeclinationError(double btotal, double dip, double dbh, double dec)
        {
            double ben = btotal * Math.Cos(dip * Math.PI / 180.0);
            if (Math.Abs(ben) > 0.001)
                return Math.Sqrt(Math.Pow((dbh / ben), 2) + Math.Pow(dec, 2));
            else
                return 0.0;
        }

        protected delegate WorkBenchCalculationResult ComputeCorrectedMethod(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> referenceSurveys, Solution solution);

        private WorkBenchCalculationResult ProcessWorkbenchResults(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> surveys, Solution solution, MxSWorkbenchCalculationType calculationType)
        {
            MxSProcessingOptions options = new MxSProcessingOptions();
            options.IsProcessMSA = true;
            options.RunASA = false;
            options.ProcessingCaller = MxSSurveyProcessCaller.MaxSurveyClientWorkbench;
            SurveyProcessingEssentials processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(correctedSurvey, surveys, options);
            processingEssentials.AssociatedSolution = solution;
            return _surveyProcessorService.ProcessWorkbenchResult(surveys, processingEssentials, calculationType);
        }

        protected IList<CorrectedSurvey> CloneReferenceSurveys(IList<CorrectedSurvey> referenceSurveys)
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

        protected bool HandleCalculationForPlanSurvey(WorkBenchCalculationPayload calculationPayload)
        {

            List<PlanSurvey> planSurveys = new List<PlanSurvey>();

            if (calculationPayload.Solution.AziErrorSurveySource == MxSAziErrorSurveySource.Plan)
            {
                foreach (Run run in calculationPayload.Well.Runs)
                {
                    if (run?.Solutions == null)
                        continue;

                    foreach (Solution sol in run.Solutions)
                    {
                        if (sol != null && sol.State != MxSState.Deleted && sol.PlanSurveys?.Count > 0)
                        {
                            planSurveys.AddRange(sol.PlanSurveys.OrderBy(x => x.Depth));
                        }
                    }
                }

                // ✅ Safely extract or create AziErrorSettings
                AziErrorSettings aziErrorSettings = calculationPayload.WorkBenchSettingsBase as AziErrorSettings
                                                    ?? new AziErrorSettings();

                // ✅ Step 1: Update base inputs
                UpdateSurveyInputsForPlanSurvey(
                    calculationPayload.Solution,
                    planSurveys,
                    calculationPayload.Solution.AziErrorSurveySource,
                    aziErrorSettings,
                    calculationPayload.Well
                );

                // ✅ Step 2: Update nominal inputs for each plan survey
                foreach (PlanSurvey aziSurveyError in planSurveys)
                {
                    UpdateSurveyNominalInputsForplanSurvey(
                        calculationPayload.Solution,
                        aziSurveyError,
                        calculationPayload.Solution.AziErrorSurveySource,
                        aziErrorSettings
                    );
                }
            }


            if (planSurveys.Count > 0)
            {
                calculationPayload.Result = ComputeFromPlanSurvey(planSurveys[planSurveys.Count - 1], planSurveys, ComputeAziErrorForPlanSurvey, calculationPayload.Solution);

                if (calculationPayload.Result == null)
                    return false;
                else
                    return true;
            }
            else
            {
                return true;
            }
        }
        protected WorkBenchCalculationResult ComputeAziErrorForPlanSurvey(PlanSurvey planSurvey, IList<PlanSurvey> refSurveys, Solution solution)
        {
            return ProcessWorkbenchResultsForPlanSurvey(planSurvey, refSurveys, solution, MxSWorkbenchCalculationType.AziError);
        }

        private WorkBenchCalculationResult ProcessWorkbenchResultsForPlanSurvey(PlanSurvey correctedSurvey, IList<PlanSurvey> surveys, Solution solution, MxSWorkbenchCalculationType calculationType)
        {
            MxSProcessingOptions options = new MxSProcessingOptions();
            options.IsProcessMSA = true;
            options.RunASA = false;
            options.ProcessingCaller = MxSSurveyProcessCaller.MaxSurveyClientWorkbench;
            SurveyProcessingEssentials processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentialsforPlanSurvey(correctedSurvey, surveys, options);
            processingEssentials.AssociatedSolution = solution;
            return _surveyProcessorService.ProcessWorkbenchResultForPlanSurvey(surveys, processingEssentials, calculationType);
        }

        private void UpdateSurveyNominalInputsForplanSurvey(Solution solution, PlanSurvey aziErrorSurvey, MxSAziErrorSurveySource source, WorkBenchSettingsBase workBenchSettingsBase)
        {
            if (!solution.UseNominalValuesForAziError)
            {
                aziErrorSurvey.AziErrorBe = solution.AziErrorBe.Value;
                aziErrorSurvey.AziErrorDecle = solution.AziErrorDecle.Value;
                aziErrorSurvey.AziErrorDipe = solution.AziErrorDipe.Value;
                aziErrorSurvey.AziErrorConve = solution.AziErrorGridConvergence.Value;
            }
            else
            {
                if (source == MxSAziErrorSurveySource.Plan)
                {
                    aziErrorSurvey.AziErrorBe = aziErrorSurvey.NomBt.HasValue ? aziErrorSurvey.NomBt.Value : 0.0;
                    aziErrorSurvey.AziErrorDecle = aziErrorSurvey.NomDeclination.HasValue ? aziErrorSurvey.NomDeclination.Value : 0.0;
                    aziErrorSurvey.AziErrorDipe = aziErrorSurvey.NomDip.HasValue ? aziErrorSurvey.NomDip.Value : 0.0;
                    aziErrorSurvey.AziErrorConve = aziErrorSurvey.NomGrid.HasValue ? aziErrorSurvey.NomGrid.Value : 0.0;
                }

            }
            if (workBenchSettingsBase != null && workBenchSettingsBase is AziErrorSettings)
            {
                if (((AziErrorSettings)workBenchSettingsBase).IsTotalDeclinationOption)
                {
                    aziErrorSurvey.AziErrordDecle = solution.AziErrordDecle.Value;
                }
                else
                {
                    aziErrorSurvey.AziErrordDecle = ((AziErrorSettings)workBenchSettingsBase).GetTotalDeclinationError(aziErrorSurvey.AziErrorBe, aziErrorSurvey.AziErrorDipe, solution.AziErrorDBH.Value, solution.AziErrorDEC.Value);
                }
            }
        }

        protected WorkBenchCalculationResult ComputeFromPlanSurvey(PlanSurvey planSurvey, IList<PlanSurvey> referenceSurveys, ComputeCorrectedMethodForPlanSurvey computeMethod, Solution solution)
        {
            var reslut = computeMethod(planSurvey, referenceSurveys, solution);
            return reslut;
        }

        protected delegate WorkBenchCalculationResult ComputeCorrectedMethodForPlanSurvey(PlanSurvey planSurvey, IList<PlanSurvey> referenceSurveys, Solution solution);

        private void UpdateSurveyInputsForPlanSurvey(Solution solution, List<PlanSurvey> aziSurveyErrors, MxSAziErrorSurveySource source, WorkBenchSettingsBase workBenchSettingsBase, Well well)
        {
            UpdateSurveyNominalInputsForPlanSurveys(solution, aziSurveyErrors, source, workBenchSettingsBase);
            UpdateSurveyAzIncWithPlanDataforPlanSurvey(aziSurveyErrors,well);
            UpdateSurveyAzIncForPlanSurvey(solution, aziSurveyErrors, source,well);
        }

        private void UpdateSurveyNominalInputsForPlanSurveys(Solution solution, List<PlanSurvey> aziSurveyErrors, MxSAziErrorSurveySource source, WorkBenchSettingsBase workBenchSettingsBase)
        {
            foreach (PlanSurvey aziSurveyError in aziSurveyErrors)
            {
                UpdateSurveyNominalInputs(solution, aziSurveyError, source, workBenchSettingsBase);
            }
        }

        private void UpdateSurveyAzIncWithPlanDataforPlanSurvey(List<PlanSurvey> aziSurveyErrors,Well well)
        {
            for (int i = 0; i < aziSurveyErrors.Count; i++)
            {
                double totalCorrection = GetTotalCorrectionForPlanSurvey(aziSurveyErrors[i],well);
                aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].MWDInclination.Value;
                aziSurveyErrors[i].AziErrorAzimuthMagnetic = aziSurveyErrors[i].MWDShortCollar.Value - GetNomialTotalCorrectionForPlanSurvey(aziSurveyErrors[i],well);
                aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
            }
        }

        private double GetTotalCorrectionForPlanSurvey(PlanSurvey aziSurveyError, Well well)
        {
            double totalCorrection = 0.0;
            if (well != null)
            {
                if (well.NorthReference == MxSNorthReference.Grid)
                {
                    totalCorrection = aziSurveyError.AziErrorDecle - aziSurveyError.AziErrorConve;
                }
                else if (well.NorthReference == MxSNorthReference.True)
                {
                    totalCorrection = aziSurveyError.AziErrorDecle;
                }
                else if (well.NorthReference == MxSNorthReference.Magnetic)
                {
                    totalCorrection = 0.0;
                }
            }
            return totalCorrection;
        }

        private double GetNomialTotalCorrectionForPlanSurvey(PlanSurvey aziSurveyError, Well well)
        {
            double totalCorrection = 0.0;
            if (well != null)
            {
                //var magSetting = aziSurveyError.GetMagneticParameters();
                if (well.NorthReference == MxSNorthReference.Grid)
                {
                    totalCorrection = well.Declination - well.GridConvergence;
                }
                else if (well.NorthReference == MxSNorthReference.True)
                {
                    totalCorrection = well.Declination;
                }
                else if (well.NorthReference == MxSNorthReference.Magnetic)
                {
                    totalCorrection = 0.0;
                }
            }
            return totalCorrection;
        }

        private void UpdateSurveyAzIncForPlanSurvey(Solution solution, List<PlanSurvey> aziSurveyErrors, MxSAziErrorSurveySource source,Well well)
        {
            if ((source == MxSAziErrorSurveySource.Caz1 ||
                 source == MxSAziErrorSurveySource.Caz2) &&
                _serviceResults.ContainsKey(source.ToString()))
            {
                UpdateSurveyAzIncWithCazDataForPlanSurvey(solution, aziSurveyErrors);
            }
            else if (source == MxSAziErrorSurveySource.Plan)
            {
                UpdateSurveyAzIncWithPlanDataforPlanSurvey(aziSurveyErrors,well);
            }
            else
            {
                UpdateSurveyAzIncWithSurveyDataForPlanSurvey(aziSurveyErrors);
            }
        }

        private void UpdateSurveyAzIncWithCazDataForPlanSurvey(Solution solution, List<PlanSurvey> aziSurveyErrors)
        {
            WorkBenchCalculationResult cazResult = _serviceResults[solution.AziErrorSurveySource.ToString()];
            List<WorkBenchDataModel> cazSheetData = GetCazSheetBasedOnSettings(solution, cazResult);
            if (cazSheetData != null && cazSheetData.Count >= aziSurveyErrors.Count)
            {
                for (int i = 0; i < aziSurveyErrors.Count; i++)
                {
                    double totalCorrection = GetTotalCorrection(aziSurveyErrors[i]);
                    aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].SolInc.Value;
                    if (solution.AziErrorSelectedAziType == MxSAzimuthTypeEnum.LongCollar)
                    {
                        if (solution.UseMovingAverageForAziError)
                        {
                            aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzLcMAv.Value;
                        }
                        else
                        {
                            aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzLc.Value;
                        }
                    }
                    else
                    {
                        aziSurveyErrors[i].AziErrorAzimuthMagnetic = cazSheetData[i].AzSc.Value;
                    }
                    aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
                }
            }
            else
            {
                for (int i = 0; i < aziSurveyErrors.Count; i++)
                {
                    aziSurveyErrors[i].AziErrorInclination = 0.0;
                    aziSurveyErrors[i].AziErrorAzimuth = 0.0;
                    aziSurveyErrors[i].AziErrorAzimuthMagnetic = 0.0;
                }
            }
        }

        private void UpdateSurveyAzIncWithSurveyDataForPlanSurvey(List<PlanSurvey> aziSurveyErrors)
        {
            for (int i = 0; i < aziSurveyErrors.Count; i++)
            {
                double totalCorrection = GetTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].SolInc.Value;
                aziSurveyErrors[i].AziErrorAzimuthMagnetic = aziSurveyErrors[i].SolAzm.Value - GetNomialTotalCorrection(aziSurveyErrors[i]);
                aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].AziErrorAzimuthMagnetic + totalCorrection;
            }
        }
    }
}
