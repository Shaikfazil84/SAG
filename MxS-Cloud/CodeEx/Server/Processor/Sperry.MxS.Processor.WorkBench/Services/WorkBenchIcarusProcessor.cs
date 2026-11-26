using MaxSurvey.Core.SurveyProcessor;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.WorkBench.Cazandra;
using Sperry.MxS.Processor.WorkBench.Icarus;
using Sperry.MxS.Processor.WorkBench.Interfaces;
using Sperry.MxS.Processor.WorkBench.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Services
{
    public class WorkBenchIcarusProcessor : IWorkBenchIcarusProcessor
    {
        private ISurveyProcessorService _surveyProcessorService;

        public WorkBenchIcarusProcessor(ISurveyProcessorService surveyProcessorService)
        {
            _surveyProcessorService = surveyProcessorService;
        }

        public ResultObject<WorkBenchResult> AutoCompute(WorkBenchCalculationPayload calculationPayload)
        {
            return ProcessAndUpdateState(calculationPayload, true);
        }

        private ResultObject<WorkBenchResult> ProcessAndUpdateState(WorkBenchCalculationPayload calculationPayload, bool forInit = false, bool isForcedProcess = false)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            if (calculationPayload.CalculationSurvey != null)
            {
                result = ProcessSurvey(calculationPayload, forInit);
                UpdateCalcResultsMsaState(calculationPayload.ReferenceSurveys, result);
            }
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
                    return result;
                }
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
            WorkBenchResult workBenchResult = new WorkBenchResult();
            if (calculationPayload.Result == null)
                return null;
            workBenchResult.RawDatas = GetIcarusRawResults(calculationPayload);
            workBenchResult.SfeDatas = GetIcarusSfeResults(calculationPayload);
            workBenchResult.TfcDatas = GetIcarusTfcResults(calculationPayload);
            workBenchResult.TxyDatas = GetIcarusTxyResults(calculationPayload);
            workBenchResult.DiyDatas = GetIcarusDiyResults(calculationPayload);
            workBenchResult.Service = "Icarus";
            return workBenchResult;
        }
        private List<object> GetIcarusRawResults(WorkBenchCalculationPayload calculationPayload)
        {
            //Replaced OrderBy(o => o.Depth).ThenBy(o => o.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            var icarusRawResults = GetWorkBenchResults<IcarusRawResult, IcarusRawData>(calculationPayload.Result.IcarusRawData.OrderBy(o => o, new SurveyComparer()).ToList());
            icarusRawResults.Add(new IcarusRawResult());
            icarusRawResults.Add(new IcarusRawResult(calculationPayload.Result.IcarusRawAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true
            });
            icarusRawResults.Add(new IcarusRawResult(calculationPayload.Result.IcarusRawStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            SetRawDataStatus(icarusRawResults.Cast<IcarusRawData>().ToList(),calculationPayload);
            return new List<object>(icarusRawResults.ToList<object>());
        }

        private List<object> GetIcarusDiyResults(WorkBenchCalculationPayload calculationPayload)
        {
            //Replaced OrderBy(o => o.Depth).ThenBy(o => o.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            var icarusDiyResults = GetWorkBenchResults<IcarusDiyResult, IcarusDiyData>(calculationPayload.Result.IcarusDiyData.OrderBy(o => o, new SurveyComparer()).ToList());
            icarusDiyResults.Add(new IcarusDiyResult());
            icarusDiyResults.Add(new IcarusDiyResult(calculationPayload.Result.IcarusDiyAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true
            });
            icarusDiyResults.Add(new IcarusDiyResult(calculationPayload.Result.IcarusDiyStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            SetDiyDataStatus(icarusDiyResults.Cast<IcarusDiyData>().ToList(), calculationPayload);
            return new List<object>(icarusDiyResults.ToList<object>());
        }

        private void SetDiyDataStatus(IList<IcarusDiyData> icarusDiyData, WorkBenchCalculationPayload calculationPayload)
        {
            if (icarusDiyData == null || icarusDiyData.Count == 0)
                return;
            foreach (var diydata in icarusDiyData.Take(icarusDiyData.Count - 3))
            {
                if (diydata.Gt != null && CheckGtotalValueOutOfLimit(diydata.Gt, calculationPayload))
                {
                    diydata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                }
            }
            var GtHightLight = icarusDiyData.Take(icarusDiyData.Count - 3).ToList().Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            foreach (var diydata in icarusDiyData.Skip(icarusDiyData.Count - 2))
            {
                if (diydata.Gt != null && GtHightLight)
                {
                    diydata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                }
            }
        }

        private List<object> GetIcarusTxyResults(WorkBenchCalculationPayload calculationPayload)
        {
            //Replaced OrderBy(o => o.Depth).ThenBy(o => o.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            var icarusTxyResults = GetWorkBenchResults<IcarusTxyResult, IcarusTxyData>(calculationPayload.Result.IcarusTxyData.OrderBy(o => o, new SurveyComparer()).ToList());
            icarusTxyResults.Add(new IcarusTxyResult());
            icarusTxyResults.Add(new IcarusTxyResult(calculationPayload.Result.IcarusTxyAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            icarusTxyResults.Add(new IcarusTxyResult(calculationPayload.Result.IcarusTxyStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            icarusTxyResults.Add(new IcarusTxyResult());
            icarusTxyResults.Add(new IcarusTxyResult(calculationPayload.Result.IcarusTxyAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            icarusTxyResults.Add(new IcarusTxyResult(calculationPayload.Result.IcarusTxyStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            SetTxyStatus(icarusTxyResults.Cast<IcarusTxyData>().ToList(), calculationPayload);
            return new List<object>(icarusTxyResults.ToList<object>());
        }

        private void SetTxyStatus(IList<IcarusTxyData> icarusTxyData, WorkBenchCalculationPayload calculationPayload)
        {
            if (icarusTxyData == null || icarusTxyData.Count == 0)
                return;
            SetTxyDataStatus(icarusTxyData, calculationPayload);
            SetTxyAveStdStatus(icarusTxyData, calculationPayload);
            SetTxyAvexStdxStatus(icarusTxyData, calculationPayload);
        }

        private void SetTxyDataStatus(IList<IcarusTxyData> icarusTxyData, WorkBenchCalculationPayload calculationPayload)
        {
            foreach (var txydata in icarusTxyData.Take(icarusTxyData.Count - 6))
            {
                if (txydata.Gt != null && CheckGtotalValueOutOfLimit(txydata.Gt, calculationPayload))
                    txydata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (CalcHelper.BitGet(txydata.Flag, 1))
                {
                    if (txydata.dGx != null)
                        txydata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (txydata.dGxAcc != null)
                        txydata.dGxAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(txydata.Flag, 2))
                {
                    if (txydata.dGy != null)
                        txydata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (txydata.dGyAcc != null)
                        txydata.dGyAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
            }
        }

        private void SetTxyAvexStdxStatus(IList<IcarusTxyData> icarusTxyData, WorkBenchCalculationPayload calculationPayload)
        {
            var GtHightLight = icarusTxyData.Take(icarusTxyData.Count - 6).ToList().Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusTxyFlag, 2);
            var dGyHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusTxyFlag, 3);
            foreach (var txydata in icarusTxyData.Skip(icarusTxyData.Count - 2))
            {
                if (GtHightLight && txydata.Gt != null)
                    txydata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && txydata.dGx != null)
                    txydata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && txydata.dGy != null)
                    txydata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private void SetTxyAveStdStatus(IList<IcarusTxyData> icarusTxyData, WorkBenchCalculationPayload calculationPayload)
        {
            var sourceDatas = icarusTxyData.Take(icarusTxyData.Count - 6).ToList();
            var GtHightLight = sourceDatas.Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 1));
            var dGyHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 2));
            foreach (var txydata in icarusTxyData.Skip(icarusTxyData.Count - 5).Take(2))
            {
                if (GtHightLight && txydata.Gt != null)
                    txydata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && txydata.dGx != null)
                    txydata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && txydata.dGy != null)
                    txydata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private List<object> GetIcarusTfcResults(WorkBenchCalculationPayload calculationPayload)
        {
            //Replaced OrderBy(o => o.Depth).ThenBy(o => o.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            var icarusTfcResults = GetWorkBenchResults<IcarusTfcResult, IcarusTfcData>(calculationPayload.Result.IcarusTfcData.OrderBy(o => o, new SurveyComparer()).ToList());
            icarusTfcResults.Add(new IcarusTfcResult());
            icarusTfcResults.Add(new IcarusTfcResult(calculationPayload.Result.IcarusTfcAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            icarusTfcResults.Add(new IcarusTfcResult(calculationPayload.Result.IcarusTfcStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            icarusTfcResults.Add(new IcarusTfcResult());
            icarusTfcResults.Add(new IcarusTfcResult(calculationPayload.Result.IcarusTfcAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            icarusTfcResults.Add(new IcarusTfcResult(calculationPayload.Result.IcarusTfcStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            SetTfcStatus(icarusTfcResults.Cast<IcarusTfcData>().ToList(), calculationPayload);
            return new List<object>(icarusTfcResults.ToList<object>());
        }

        private void SetTfcStatus(IList<IcarusTfcData> icarusTfcData, WorkBenchCalculationPayload calculationPayload)
        {
            if (icarusTfcData == null || icarusTfcData.Count == 0)
                return;
            SetTfcDataStatus(icarusTfcData, calculationPayload);
            SetTfcAveStdStatus(icarusTfcData, calculationPayload);
            SetTfcAvexStdxStatus(icarusTfcData, calculationPayload);
        }

        private void SetTfcDataStatus(IList<IcarusTfcData> icarusTfcData, WorkBenchCalculationPayload calculationPayload)
        {
            foreach (var tfcdata in icarusTfcData.Take(icarusTfcData.Count - 6))
            {
                if (tfcdata.Gt != null && CheckGtotalValueOutOfLimit(tfcdata.Gt, calculationPayload))
                    tfcdata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (CalcHelper.BitGet(tfcdata.Flag, 1))
                {
                    if (tfcdata.dGx != null)
                        tfcdata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (tfcdata.dGxAcc != null)
                        tfcdata.dGxAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(tfcdata.Flag, 2))
                {
                    if (tfcdata.dGy != null)
                        tfcdata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (tfcdata.dGyAcc != null)
                        tfcdata.dGyAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(tfcdata.Flag, 3))
                {
                    if (tfcdata.dGz != null)
                        tfcdata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (tfcdata.dGzAcc != null)
                        tfcdata.dGzAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
            }
        }

        private void SetTfcAveStdStatus(IList<IcarusTfcData> icarusTfcData, WorkBenchCalculationPayload calculationPayload)
        {
            var sourceDatas = icarusTfcData.Take(icarusTfcData.Count - 6).ToList();
            var GtHightLight = sourceDatas.Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 1));
            var dGyHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 2));
            var dGzHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 3));
            foreach (var tfcdata in icarusTfcData.Skip(icarusTfcData.Count - 5).Take(2))
            {
                if (GtHightLight && tfcdata.Gt != null)
                    tfcdata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && tfcdata.dGx != null)
                    tfcdata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && tfcdata.dGy != null)
                    tfcdata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGzHighLight && tfcdata.dGz != null)
                    tfcdata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private void SetTfcAvexStdxStatus(IList<IcarusTfcData> icarusTfcData, WorkBenchCalculationPayload calculationPayload)
        {
            var GtHightLight = icarusTfcData.Take(icarusTfcData.Count - 6).ToList().Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusTfcFlag, 2);
            var dGyHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusTfcFlag, 3);
            var dGzHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusTfcFlag, 4);
            foreach (var tfcdata in icarusTfcData.Skip(icarusTfcData.Count - 2))
            {
                if (GtHightLight && tfcdata.Gt != null)
                    tfcdata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && tfcdata.dGx != null)
                    tfcdata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && tfcdata.dGy != null)
                    tfcdata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGzHighLight && tfcdata.dGz != null)
                    tfcdata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private List<object> GetIcarusSfeResults(WorkBenchCalculationPayload calculationPayload)
        {
            //Replaced OrderBy(o => o.Depth).ThenBy(o => o.DateTime) logic with new SurveyComparer interface to make uniform all over the application for PBI - 325884
            var icarusSfeResults = GetWorkBenchResults<IcarusSfeResult, IcarusSfeData>(calculationPayload.Result.IcarusSfeData.OrderBy(o => o, new SurveyComparer()).ToList());
            icarusSfeResults.Add(new IcarusSfeResult());
            icarusSfeResults.Add(new IcarusSfeResult(calculationPayload.Result.IcarusSfeAveData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAll,
                ShowStaticMSAState = true,
                IsMeanAllvalues = true
            });
            icarusSfeResults.Add(new IcarusSfeResult(calculationPayload.Result.IcarusSfeStdData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAll,
                ShowStaticMSAState = true
            });
            icarusSfeResults.Add(new IcarusSfeResult());
            icarusSfeResults.Add(new IcarusSfeResult(calculationPayload.Result.IcarusSfeAvexData)
            {
                MSAStaticState = MxSWorkBenchConstants.MeanAccept,
                ShowStaticMSAState = true
            });
            icarusSfeResults.Add(new IcarusSfeResult(calculationPayload.Result.IcarusSfeStdxData)
            {
                MSAStaticState = MxSWorkBenchConstants.SDAccept,
                ShowStaticMSAState = true
            });
            SetSfeStatus(icarusSfeResults.Cast<IcarusSfeData>().ToList(), calculationPayload);
            return new List<object>(icarusSfeResults.ToList<object>());
        }

        private void SetSfeStatus(IList<IcarusSfeData> icarusSfeData, WorkBenchCalculationPayload calculationPayload)
        {
            if (icarusSfeData == null || icarusSfeData.Count == 0)
                return;
            SetSfeDataStatus(icarusSfeData, calculationPayload);
            SetSfeAveStdStatus(icarusSfeData, calculationPayload);
            SetSfeAvexStdxStatus(icarusSfeData, calculationPayload);
        }

        private void SetSfeDataStatus(IList<IcarusSfeData> icarusSfeData, WorkBenchCalculationPayload calculationPayload)
        {
            foreach (var sfedata in icarusSfeData.Take(icarusSfeData.Count - 6))
            {
                if (sfedata.Gt != null && CheckGtotalValueOutOfLimit(sfedata.Gt, calculationPayload))
                {
                    sfedata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                }
                if (CalcHelper.BitGet(sfedata.Flag, 1))
                {
                    if (sfedata.dGx != null)
                        sfedata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (sfedata.dGxAcc != null)
                        sfedata.dGxAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(sfedata.Flag, 2))
                {
                    if (sfedata.dGy != null)
                        sfedata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (sfedata.dGyAcc != null)
                        sfedata.dGyAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(sfedata.Flag, 3))
                {
                    if (sfedata.dGz != null)
                        sfedata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (sfedata.dGzAcc != null)
                        sfedata.dGzAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(sfedata.Flag, 4))
                {
                    if (sfedata.sGx != null)
                        sfedata.sGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (sfedata.sGxAcc != null)
                        sfedata.sGxAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
                if (CalcHelper.BitGet(sfedata.Flag, 5))
                {
                    if (sfedata.sGy != null)
                        sfedata.sGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                    if (sfedata.sGyAcc != null)
                        sfedata.sGyAccStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                }
            }
        }

        private void SetSfeAveStdStatus(IList<IcarusSfeData> icarusSfeData, WorkBenchCalculationPayload calculationPayload)
        {
            var sourceDatas = icarusSfeData.Take(icarusSfeData.Count - 6).ToList();
            var GtHight = sourceDatas.Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 1));
            var dGyHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 2));
            var dGzHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 3));
            var sGxHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 4));
            var sGyHighLight = sourceDatas.Exists(element => CalcHelper.BitGet(element.Flag, 5));
            foreach (var sfedata in icarusSfeData.Skip(icarusSfeData.Count - 5).Take(2))
            {
                if (GtHight && sfedata.Gt != null)
                    sfedata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && sfedata.dGx != null)
                    sfedata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && sfedata.dGy != null)
                    sfedata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGzHighLight && sfedata.dGz != null)
                    sfedata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (sGxHighLight && sfedata.sGx != null)
                    sfedata.sGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (sGyHighLight && sfedata.sGy != null)
                    sfedata.sGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private void SetSfeAvexStdxStatus(IList<IcarusSfeData> icarusSfeData, WorkBenchCalculationPayload calculationPayload)
        {
            var GtHightLight = icarusSfeData.Take(icarusSfeData.Count - 6).ToList().Exists(element => element.Gt != null && CheckGtotalValueOutOfLimit(element.Gt, calculationPayload));
            var dGxHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusSfeFlag, 2);
            var dGyHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusSfeFlag, 3);
            var dGzHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusSfeFlag, 4);
            var sGxHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusSfeFlag, 5);
            var sGyHighLight = CalcHelper.BitGet(calculationPayload.Result.IcarusSfeFlag, 6);
            foreach (var sfedata in icarusSfeData.Skip(icarusSfeData.Count - 2))
            {
                if (GtHightLight && sfedata.Gt != null)
                    sfedata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                if (dGxHighLight && sfedata.dGx != null)
                    sfedata.dGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGyHighLight && sfedata.dGy != null)
                    sfedata.dGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (dGzHighLight && sfedata.dGz != null)
                    sfedata.dGzStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (sGxHighLight && sfedata.sGx != null)
                    sfedata.sGxStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
                if (sGyHighLight && sfedata.sGy != null)
                    sfedata.sGyStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitGeneral;
            }
        }

        private void SetRawDataStatus(IList<IcarusRawData> icarusRawData, WorkBenchCalculationPayload calculationPayload)
        {
            if (icarusRawData == null || icarusRawData.Count == 0)
                return;
            foreach (var rawdata in icarusRawData.Take(icarusRawData.Count - 3))
            {
                if (rawdata.Gtm != null && CheckGtotalValueOutOfLimit(rawdata.Gtm, calculationPayload))
                {
                    rawdata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                }
                if (rawdata.HsdSpread != null && rawdata.HsdSpread.Value < MxSWorkBenchConstants.HSSpreadLimit)
                {
                    rawdata.HsdSpreadStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitHSSpread;
                }
            }
            var GtHightLight = icarusRawData.Take(icarusRawData.Count - 3).ToList().Exists(element => element.Gtm != null && CheckGtotalValueOutOfLimit(element.Gtm, calculationPayload));
            foreach (var rawdata in icarusRawData.Skip(icarusRawData.Count - 2))
            {
                if (rawdata.Gtm != null && GtHightLight)
                {
                    rawdata.GtStatus = MxSWorkBenchSpecialDataStatus.OutOfLimitRef;
                }
            }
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

        private bool CheckGtotalValueOutOfLimit(double? gtotalValue, WorkBenchCalculationPayload calculationPayload)
        {
            return Math.Abs(gtotalValue.Value - calculationPayload.Solution.TheoreticGravity) > calculationPayload.Well.GtQcLimit;
        }

        protected virtual bool CheckValidBeforeProcessSurvey(bool forInit)
        {
            return true;
        }

        protected ResultObject<WorkBenchResult> UpdateCalcResultsMsaState(IList<CorrectedSurvey> correctedSurveys, ResultObject<WorkBenchResult> result)
        {
            //ResultObject<WorkBenchResult> result;
            // WorkBenchResult result = new WorkBenchResult();
            //if (workBenchResult == null)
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

        public ResultObject<WorkBenchResult> Initialize(IList<CorrectedSurvey> referenceSurveys, WorkBenchPayload workBenchPayload, CorrectedSurvey correctedSurvey, bool isUpdatedSolution)
        {
            WorkBenchResult workBenchResult = new WorkBenchResult();
            Solution solution = null;
            //TODO: Kiran P - Need to remove deepclone if works fine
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
                UpdateSolution(solution, workBenchPayload.ServiceTitle);
                UpdateInputSurveyMsaStateFromSetting(ReferenceSurveys, solution, workBenchPayload.Service);
            }
            else
            {
                UpdateInputSurveyMsaStateFromSetting(workBenchPayload.Service, solution, ReferenceSurveys);
            }
            workBenchResult.InputSurveys = referenceSurveys.ToList<object>();
            WorkBenchCalculationPayload calculationPayload = new WorkBenchCalculationPayload
            {
                CalculationSurvey = calculationSurvey,
                ReferenceSurveys = ReferenceSurveys,
                Solution = workBenchPayload.InputSolution,
                Well = correctedSurvey.GetWell()
            };
            return AutoCompute(calculationPayload);
        }

        protected void UpdateInputSurveyMsaStateFromSetting(string service, Solution solution, List<CorrectedSurvey> ReferenceSurveys)
        {
            UpdateInputSurveyMsaStateFromSetting(ReferenceSurveys, solution, service);
        }

        protected void UpdateInputSurveyMsaStateFromSetting(List<CorrectedSurvey> ReferenceSurveys, Solution solution, string service)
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
                UpdateRefSurveysMsaState(ReferenceSurveys, ignore, exclude);
            }
        }

        private void UpdateRefSurveysMsaState(List<CorrectedSurvey> ReferenceSurveys, IList<RawSurvey> ignore, IList<RawSurvey> exclude)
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
            calculationPayload.Result = ComputeFromCorrectedSurvey(calculationPayload, ComputeIcarus, /*SettingViewModel.InputSolution*/calculationPayload.Solution);
            if (calculationPayload.Result == null)
                return false;
            if (calculationPayload.Result.IcarusDiyData != null && calculationPayload.Result.IcarusDiyData.Any())
            {
                calculationPayload.Result.IcarusDiyData[0].dGy = calculationPayload.Solution.IcarusDGy;
                calculationPayload.Result.IcarusDiyData[0].dGx = calculationPayload.Solution.IcarusDGx;
                calculationPayload.Result.IcarusDiyData[0].dGz = calculationPayload.Solution.IcarusDGz;
                calculationPayload.Result.IcarusDiyData[0].sGx = calculationPayload.Solution.IcarusSFGx;
                calculationPayload.Result.IcarusDiyData[0].sGy = calculationPayload.Solution.IcarusSFGy;
            }
            return true;
        }
        protected WorkBenchCalculationResult ComputeFromCorrectedSurvey(WorkBenchCalculationPayload calculationPayload, ComputeCorrectedMethod computeMethod, Solution solution)
        {
            var reslut = computeMethod(calculationPayload.CalculationSurvey, calculationPayload.ReferenceSurveys, solution);
            return reslut;
        }

        protected delegate WorkBenchCalculationResult ComputeCorrectedMethod(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> referenceSurveys, Solution solution);

        protected WorkBenchCalculationResult ComputeIcarus(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> surveys, Solution solution)
        {
            try
            {
                var icarusRefCorrectedSurvey = GetCorrectedSurveysBySpecificDepth(correctedSurvey, surveys, solution.IcarusExcludedSurveys);
                if (icarusRefCorrectedSurvey.Count < solution.IcarusStationsCount)
                    return null;
                return ProcessWorkbenchResults(correctedSurvey, icarusRefCorrectedSurvey, solution, MxSWorkbenchCalculationType.Ica);
            }
            catch (ArithmeticException ex)
            {
                throw new Exception("Input datas maybe invaild.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Compute Icarus error: ", ex);
            }
        }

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
       
    }
}
