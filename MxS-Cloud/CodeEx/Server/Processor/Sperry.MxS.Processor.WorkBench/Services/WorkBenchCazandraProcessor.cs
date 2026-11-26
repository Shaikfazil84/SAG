using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.WorkBench.Cazandra;
using Sperry.MxS.Processor.WorkBench.Icarus;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Extensions;
using System.Collections.ObjectModel;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Models.Workbench.Settings;

namespace Sperry.MxS.Processor.WorkBench.Services
{
    public class WorkBenchCazandraProcessor : IWorkBenchCazandraProcessor
    {
        private ISurveyProcessorService _surveyProcessorService;
        private IWorkBenchAziErrorProcessor _workBenchAziErrorProcessor;

        public WorkBenchCazandraProcessor( ISurveyProcessorService surveyProcessorService, IWorkBenchAziErrorProcessor workBenchAziErrorProcessor)
        {
            _surveyProcessorService = surveyProcessorService;
            _workBenchAziErrorProcessor = workBenchAziErrorProcessor;
        }

        public ResultObject<WorkBenchResult> AutoCompute(WorkBenchCalculationPayload calculationPayload)
        {
            return ProcessAndUpdateState(calculationPayload, true);
        }

        private ResultObject<WorkBenchResult> ProcessAndUpdateState(WorkBenchCalculationPayload calculationPayload, bool forInit = false, bool isForcedProcess = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            // TODO: Kiran P - Need to find the scenario.
            //if (!isForcedProcess && InputView?.ViewModel != null && InputView.ViewModel.IsDeferProcessing && !forInit)
            //{
            //    return null;
            //}
            if (calculationPayload.CalculationSurvey != null)
            {
                result = ProcessSurvey(calculationPayload, forInit);
                UpdateCalcResultsMsaState(calculationPayload.ReferenceSurveys,result);
            }
            return result;
        }

        protected ResultObject<WorkBenchResult> ProcessSurvey(WorkBenchCalculationPayload calculationPayload, bool forInit = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                if (!CheckValidBeforeProcessSurvey(calculationPayload, forInit))
                {
                    result.Data = null;
                    return result;
                }
                if (!HandleCalculation(calculationPayload))
                {
                    return result;
                }
                _workBenchAziErrorProcessor. WorkBenchResultChanged(calculationPayload);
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
            UpdateDataStatus(calculationPayload);
            return SetResult(calculationPayload);
        }

        protected void UpdateDataStatus(WorkBenchCalculationPayload calculationPayload)
        {
            var parameter = BuildUpdateDataStatusParameter(calculationPayload);
            CazandraDataStatusSetter.UpdateDataStatusAndDecle(parameter);
        }

        public CazandraUpdateDataStatusParameter BuildUpdateDataStatusParameter(WorkBenchCalculationPayload calculationPayload)
        {
            CazandraUpdateDataStatusParameter parameter = new CazandraUpdateDataStatusParameter();
            parameter.input = calculationPayload.ReferenceSurveys.ToList<object>();
            parameter.well = calculationPayload.Well;
            parameter.result = calculationPayload.Result;
            parameter.TheoreticGravity = calculationPayload.Solution.TheoreticGravity;
            calculationPayload.InputSurveys = parameter.input;
            return parameter;
        }

        protected WorkBenchResult SetResult(WorkBenchCalculationPayload calculationPayload)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            if (calculationPayload.Result == null)
                return null;
            UpdateInputDatas(calculationPayload);
            workBenchViewModel.InputSurveys = calculationPayload.InputSurveys;
            workBenchViewModel.RawDatas = GetCazandraRawResults(calculationPayload);
            workBenchViewModel.SfeDatas = GetCazandraSfeResults(calculationPayload);
            workBenchViewModel.TfcDatas = GetCazandraTfcResults(calculationPayload);
            workBenchViewModel.TxyDatas = GetCazandraTxyResults(calculationPayload);
            workBenchViewModel.DiyDatas = GetCazandraDiyResults(calculationPayload);
            workBenchViewModel.Service = calculationPayload.ServiceTitle;
            return workBenchViewModel;
        }

        private void UpdateInputDatas(WorkBenchCalculationPayload calculationPayload)
        {
            if (calculationPayload.Result.CazandraInputData == null) return;

            foreach (var item in calculationPayload.ReferenceSurveys)
            {
                if (item is CazandraSurvey survey)
                {
                    var inputSurvey = FindMatchedSurvey(calculationPayload.Result, survey);

                    if (inputSurvey != null)
                    {
                        survey.Gx = inputSurvey.Gx;
                        survey.Gy = inputSurvey.Gy;
                        survey.Gz = inputSurvey.Gz;
                    }
                    else
                    {
                        if (survey.MsaState != MxSMsaState.Excluded)
                        {
                            survey.Gx = 0;
                            survey.Gy = 0;
                            survey.Gz = 0;
                        }
                    }
                }
            }
        }

        private CazandraInputData FindMatchedSurvey(WorkBenchCalculationResult result, CazandraSurvey survey)
        {
            CazandraInputData found;
            if (result.CazandraInputData.Count(input => input.Time == survey.DateTime) > 0)
            {
                found = result.CazandraInputData.FirstOrDefault(input => input.Time == survey.DateTime && input.Depth.CompareDouble(survey.Depth));
                if (found == null)
                {
                    found = result.CazandraInputData.FirstOrDefault(input => input.Depth.Equals(survey.Depth));
                }
            }
            else
            {
                found = result.CazandraInputData.FirstOrDefault(input => input.Depth.Equals(survey.Depth));
            }
            return found;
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

        protected bool CheckValidBeforeProcessSurvey(WorkBenchCalculationPayload calculationPayload,bool forInit)
        {
            if (calculationPayload.ReferenceSurveys.Count < calculationPayload.Solution.ConsecutiveStation && calculationPayload.ReferenceSurveys.Count > MxSWorkBenchConstants.MinimumSurveysCount)
            {
                if (!forInit)
                {
                    string info = string.Format(MxSWorkBenchConstants.MSACalculationMessage, calculationPayload.Solution.ConsecutiveStation);
                }
                return false;
            }
            return true;
        }

        protected ResultObject<WorkBenchResult> UpdateCalcResultsMsaState(IList<CorrectedSurvey> correctedSurveys, ResultObject<WorkBenchResult> result)
        {
            //WorkBenchResult workBenchViewModel = new WorkBenchResult();
            //if (workBenchViewModel == null)
            //    return null;
            if (result.Data == null)
            {
                result.Data = new WorkBenchResult();
            }
            foreach (var correctedSurvey in correctedSurveys)
            {
                if (correctedSurvey.RawSurvey != null)
                {
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, result.Data.RawDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, result.Data.SfeDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, result.Data.TfcDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, result.Data.TxyDatas);
                    SetMsaStateToCalcResult(correctedSurvey.MsaState, correctedSurvey.RawSurvey.DateTime, result.Data.DiyDatas);
                }
            }
            return result;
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

      
        public ResultObject<WorkBenchResult> Initialize(IList<CorrectedSurvey> referenceSurveys, WorkBenchPayload workBenchPayload,CorrectedSurvey correctedSurvey, bool isUpdatedSolution)
        {
            WorkBenchResult workBenchViewModel = new WorkBenchResult();
            Solution solution = null;
            CorrectedSurvey calculationSurvey = correctedSurvey != null ? DataModelHelper.DeepClone(correctedSurvey) : null;
            List<CorrectedSurvey> ReferenceSurveys = (List<CorrectedSurvey>)CloneReferenceSurveys(referenceSurveys);
            IList<CorrectedSurvey> originalReferenceSurveys = (List<CorrectedSurvey>)CloneReferenceSurveys(referenceSurveys);
            if (correctedSurvey != null && correctedSurvey.Solution != null && isUpdatedSolution)
            {
                //solution = DataModelHelper.DeepClone(correctedSurvey.Solution);
                solution = workBenchPayload.InputSolution;
                if(solution.Run == null)
                {
                    solution.Run = correctedSurvey.Solution.Run;
                }

                //UpdateSolution(solution, workBenchPayload.ServiceTitle);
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
                OriginalReferenceSurveys = originalReferenceSurveys,
                Solution = workBenchPayload.InputSolution,
                Well = correctedSurvey.GetWell(),
                ServiceTitle=workBenchPayload.ServiceTitle,
                WorkBenchSettingsBase = workBenchPayload.CazandraSettings
            };
            return AutoCompute(calculationPayload);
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
            ApplyDeltaValues(calculationPayload, true);
            calculationPayload.Result = ComputeFromCorrectedSurvey(calculationPayload.CalculationSurvey, calculationPayload.ReferenceSurveys, ComputeCazandra, calculationPayload.Solution);
            if (calculationPayload.Result == null)
                return false;
            if (calculationPayload.Result != null && calculationPayload.Result.CazandraDiyData.Any())
            {
                calculationPayload.Result.CazandraDiyData[0].dBx = calculationPayload.Solution.DBx;
                calculationPayload.Result.CazandraDiyData[0].dBy = calculationPayload.Solution.DBy;
                calculationPayload.Result.CazandraDiyData[0].dBz = calculationPayload.Solution.DBz;
                calculationPayload.Result.CazandraDiyData[0].Sx = calculationPayload.Solution.SFBx;
                calculationPayload.Result.CazandraDiyData[0].Sy = calculationPayload.Solution.SFBy;
            }
            return true;
        }

        protected WorkBenchCalculationResult ComputeCazandra(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> surveys, Solution solution)
        {
            try
            {
                //Replaced OrderBy(survey => survey.Depth).ThenBy(survey => survey.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
                surveys = surveys.OrderBy(item => item, new SurveyComparer()).ToList();
                var cazRefCorrectedSurvey = GetCorrectedSurveysBySpecificDepth(correctedSurvey, surveys, solution.CazandraExcludedSurveys);
                if (cazRefCorrectedSurvey.Count < solution.ConsecutiveStation)
                    return null;
                return ProcessWorkbenchResults(correctedSurvey, cazRefCorrectedSurvey, solution, MxSWorkbenchCalculationType.Caz);
            }
            catch (ArithmeticException ex)
            {
                throw new Exception("Input datas maybe invaild.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Compute Cazandra error: ", ex);
            }
        }

        protected WorkBenchCalculationResult ComputeFromCorrectedSurvey(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> referenceSurveys, ComputeCorrectedMethod computeMethod, Solution solution)
        {
            var reslut = computeMethod(correctedSurvey, referenceSurveys, solution);
            return reslut;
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

        private List<CorrectedSurvey> GetCorrectedSurveysBySpecificDepth(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> surveys, string surveyIdentificationsRecord)
        {
            var refSurveys = new List<CorrectedSurvey>();
            if (correctedSurvey != null && correctedSurvey.Solution != null)
            {
                for (int i = 0; i < surveys.Count; i++)
                {
                    if (surveys[i].Depth <= correctedSurvey.Depth)
                    {
                        refSurveys.Add(surveys[i]);
                    }
                }
                if (string.IsNullOrEmpty(surveyIdentificationsRecord))
                    return refSurveys;
                var surveyIdentifications = correctedSurvey.Solution.GetSelectedSurveyIdentifications(surveyIdentificationsRecord);
                return refSurveys.Where(rawSurvey => !surveyIdentifications.Contains(rawSurvey.DateTime.ToString(MxSConstants.SurveyIndicationFormat))).ToList();
            }
            return refSurveys;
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

        public void UpdateSolution(Solution solution, string serviceTitle)
        {
            if (serviceTitle == MxSWorkBenchConstants.Cazandra1Title)
                solution.IcarusSolution = MxSIcarusSolution.RAW;
            else
                solution.IcarusSolution = MxSIcarusSolution.Trans;
        }

        private List<object> GetCazandraRawResults(WorkBenchCalculationPayload calculationPayload)
        {
            var cazandraRawResults = GetWorkBenchResults<CazandraRawResult, CazandraRawData>(calculationPayload.Result.CazandraRawData.OrderBy(o => o.Depth).ThenBy(o => o.DateTime).ToList());
            cazandraRawResults.Add(new CazandraRawResult());
            cazandraRawResults.Add(new CazandraRawResult(calculationPayload.Result.CazandraRawAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true
            });
            cazandraRawResults.Add(new CazandraRawResult(calculationPayload.Result.CazandraRawStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            return new List<object>(cazandraRawResults.ToList<object>());
        }

        private List<object> GetCazandraSfeResults(WorkBenchCalculationPayload calculationPayload)
        {
            var cazandraSfeResults = GetWorkBenchResults<CazandraSfeResult, CazandraSfeData>(calculationPayload.Result.CazandraSfeData.OrderBy(o => o.Depth).ThenBy(o => o.DateTime).ToList());
            cazandraSfeResults.Add(new CazandraSfeResult());
            cazandraSfeResults.Add(new CazandraSfeResult(calculationPayload.Result.CazandraSfeAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            cazandraSfeResults.Add(new CazandraSfeResult(calculationPayload.Result.CazandraSfeStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByItemFlag(cazandraSfeResults);
            cazandraSfeResults.Add(new CazandraSfeResult());
            cazandraSfeResults.Add(new CazandraSfeResult(calculationPayload.Result.CazandraSfeAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            cazandraSfeResults.Add(new CazandraSfeResult(calculationPayload.Result.CazandraSfeStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByGeneralFlag(cazandraSfeResults, calculationPayload.Result.CazandraSfeFlag);
            return new List<object>(cazandraSfeResults.ToList<object>());
        }

        private List<object> GetCazandraTfcResults(WorkBenchCalculationPayload calculationPayload)
        {
            var cazandraTfcResults = GetWorkBenchResults<CazandraTfcResult, CazandraTfcData>(calculationPayload.Result.CazandraTfcData.OrderBy(o => o.Depth).ThenBy(o => o.DateTime).ToList());
            cazandraTfcResults.Add(new CazandraTfcResult());
            cazandraTfcResults.Add(new CazandraTfcResult(calculationPayload.Result.CazandraTfcAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            cazandraTfcResults.Add(new CazandraTfcResult(calculationPayload.Result.CazandraTfcStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByItemFlag(cazandraTfcResults);
            cazandraTfcResults.Add(new CazandraTfcResult());
            cazandraTfcResults.Add(new CazandraTfcResult(calculationPayload.Result.CazandraTfcAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            cazandraTfcResults.Add(new CazandraTfcResult(calculationPayload.Result.CazandraTfcStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByGeneralFlag(cazandraTfcResults, calculationPayload.Result.CazandraTfcFlag);
            return new List<object>(cazandraTfcResults.ToList<object>());
        }

        private List<object> GetCazandraTxyResults(WorkBenchCalculationPayload calculationPayload)
        {
            var cazandraTxyResults = GetWorkBenchResults<CazandraTxyResult, CazandraTxyData>(calculationPayload.Result.CazandraTxyData.OrderBy(o => o.Depth).ThenBy(o => o.DateTime).ToList());
            cazandraTxyResults.Add(new CazandraTxyResult());
            cazandraTxyResults.Add(new CazandraTxyResult(calculationPayload.Result.CazandraTxyAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            cazandraTxyResults.Add(new CazandraTxyResult(calculationPayload.Result.CazandraTxyStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByItemFlag(cazandraTxyResults);
            cazandraTxyResults.Add(new CazandraTxyResult());
            cazandraTxyResults.Add(new CazandraTxyResult(calculationPayload.Result.CazandraTxyAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            cazandraTxyResults.Add(new CazandraTxyResult(calculationPayload.Result.CazandraTxyStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            CazandraDataStatusSetter.UpdatedBxdBySxSyOfStatisticsDataByGeneralFlag(cazandraTxyResults, calculationPayload.Result.CazandraTxyFlag);
            return new List<object>(cazandraTxyResults.ToList<object>());
        }

        private List<object> GetCazandraDiyResults(WorkBenchCalculationPayload calculationPayload)
        {
            var cazandraDiyResults = GetWorkBenchResults<CazandraDiyResult, CazandraDiyData>(calculationPayload.Result.CazandraDiyData.OrderBy(o => o.Depth).ThenBy(o => o.DateTime).ToList());
            cazandraDiyResults.Add(new CazandraDiyResult());
            cazandraDiyResults.Add(new CazandraDiyResult(calculationPayload.Result.CazandraDiyAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true
            });
            cazandraDiyResults.Add(new CazandraDiyResult(calculationPayload.Result.CazandraDiyStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            return new List<object>(cazandraDiyResults.ToList<object>());
        }

        private void ApplyDeltaValues(WorkBenchCalculationPayload calculationPayload, bool needUpdateInputSurveys = false)
        {
            if (calculationPayload.ReferenceSurveys == null || !calculationPayload.ReferenceSurveys.Any()) return;
            List<CazandraSurvey> inputeSurveys = null;
         
            CazandraSettings cazandraSettings = (CazandraSettings)calculationPayload.WorkBenchSettingsBase;
            for (int i = 0; i < calculationPayload.ReferenceSurveys.Count; i++)
            {
                for (int j = 0; j < calculationPayload.ReferenceSurveys[i].Values.Count; j++)
                {
                     calculationPayload.ReferenceSurveys[i].Values[j].Dip = calculationPayload.OriginalReferenceSurveys[i].Values[j].Dip + cazandraSettings.DeltaDip;
                     calculationPayload.ReferenceSurveys[i].Values[j].BTotal = calculationPayload.OriginalReferenceSurveys[i].Values[j].BTotal + cazandraSettings.DeltaBe;
                    if (needUpdateInputSurveys)
                    {
                        //inputeSurveys[i].Values[j].Dip = calculationPayload.OriginalReferenceSurveys[i].Values[j].Dip + cazandraSettings.DeltaDip;
                        //inputeSurveys[i].Values[j].BTotal = calculationPayload.OriginalReferenceSurveys[i].Values[j].BTotal + cazandraSettings.DeltaBe;
                        //inputeSurveys[i].NotifyDeltaChanges();
                        calculationPayload.ReferenceSurveys[i].Values[j].Dip = calculationPayload.OriginalReferenceSurveys[i].Values[j].Dip + cazandraSettings.DeltaDip;
                        calculationPayload.ReferenceSurveys[i].Values[j].BTotal = calculationPayload.OriginalReferenceSurveys[i].Values[j].BTotal + cazandraSettings.DeltaBe;
                    }
                }
                if (needUpdateInputSurveys)
                {
                     calculationPayload.ReferenceSurveys[i].NomDip = calculationPayload.OriginalReferenceSurveys[i].NomDip + cazandraSettings.DeltaDip;
                     calculationPayload.ReferenceSurveys[i].NomBt = calculationPayload.OriginalReferenceSurveys[i].NomBt + cazandraSettings.DeltaBe;
                }
            }
        }
    }
}
