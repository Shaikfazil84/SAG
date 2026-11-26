using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Processor.Common.Helpers;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class IcaProcessor
    {
        private IcarusProcessingService _icarusService = new IcarusProcessingService();

        public void BuildEmptyIcarusResult(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (correctedSurvey.Values.FirstOrDefault(item => item.CalculationType == MxSCalculationType.Ica && item.State != MxSState.Deleted) == null)
                correctedSurvey.AddCorrectedSurveyValue(SurveyProcessingHelper.BuildDefaultCorrectedSurveyValue(correctedSurvey, MxSCalculationType.Ica));
            if (processingEssentials.AssociatedSolution != null && WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag))
            {
                correctedSurvey.ErrorMessage += "Can not process corrected survey for Icarus with no MSA." + Environment.NewLine;
                correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
            }  
        }

        public CorrectedSurveyValues ComputeIca(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                var IcarusRefCorrectedSurvey = SurveyProcessingHelper.GetFilteredReferenceSurveys(processingEssentials);
                if (SurveyProcessingHelper.GetSelectedSurveys(processingEssentials.AssociatedRun, processingEssentials.AssociatedSolution, processingEssentials.AssociatedSolution.IcarusExcludedSurveys)
                   .Count(raw => raw.DateTime == correctedSurvey.RawSurvey.DateTime) > 0)
                {
                    //Bug 320406: [Client] main processor > Ica / Caz > excluded survey shows null and solution shows zero (should be processed)
                    //According to Ben, even if selected survey should be included in the array list even it is part of the excluded stations. This logic is repeated
                    //for SandboxPrepare and also in CazandraService
                    IcarusRefCorrectedSurvey.Add(correctedSurvey);
                }

                if (!IcarusRefCorrectedSurvey.Any(survey => survey.DateTime == correctedSurvey.DateTime))
                    return null;
                //Bug 320726: According to Ben Icarus calculation should also error when number of surveys is less than CS
                //Very similar to how caz works
                if (!CheckIcarusStationCount(correctedSurvey, IcarusRefCorrectedSurvey, processingEssentials))
                {
                    if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag))
                        throw new Exception(ErrorMessageConstants.ErrorMessageIcaConsecutiveStation);
                    return null;
                }
                // TODO: Suhail - Removed TypeConverter
                //var refCalcSurveys = IcarusRefCorrectedSurvey.Select(TypeConverter.DynamicMap<Survey>).Cast<Survey>().ToList();
                var refCalcSurveys = IcarusRefCorrectedSurvey.Select(i => i.MapCorrectedSurveyToSurvey()).ToList();
                var icaCorrectedSurveyValues = _icarusService.Calculate(refCalcSurveys, ProcessingParameterBuilder.BuildIcarusParameter(correctedSurvey, processingEssentials));
                if (SurveyProcessingHelper.CheckResults(icaCorrectedSurveyValues))
                    SurveyProcessingHelper.UpdateCazIcaValues(correctedSurvey, icaCorrectedSurveyValues, processingEssentials, MxSCalculationType.Ica);
                return icaCorrectedSurveyValues.FirstOrDefault(value => value.DateTime == correctedSurvey.DateTime);
            }
            catch (Exception ex)
            {
                throw new Exception(ErrorMessageConstants.ErrorMessageIca, ex);
            }
        }

        public WorkBenchCalculationResult WorkBenchCalculate(IList<CorrectedSurvey> surveyForWorkbench, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var icarusSandboxService = new IcarusProcessingService();
            // TODO: Suhail - Removed TypeConverter
            //var refCalcSurveysd = surveyForWorkbench.Select(TypeConverter.DynamicMap<Survey>).Cast<Survey>().ToList();
            var refCalcSurveys = surveyForWorkbench.Select(survey => survey.MapCorrectedSurveyToSurvey()).ToList();
            var correctedCalcSurvey = ProcessingParameterBuilder.BuildIcarusParameter(correctedSurvey, processingEssentials);
            var sandboxCalculationResult = icarusSandboxService.SandboxCalculate(refCalcSurveys, correctedCalcSurvey);
            sandboxCalculationResult = HandleIcarusNullableFields(sandboxCalculationResult);
            WorkbenchAzimuthHelper.UpdateAzimuthInto360Limitation(sandboxCalculationResult);
            return sandboxCalculationResult;
        }

        private WorkBenchCalculationResult HandleIcarusNullableFields(WorkBenchCalculationResult workBenchCalculationResult)
        {
            var result = workBenchCalculationResult;
            LoadRawData(result);
            LoadSfeData(result);
            LoadTfcData(result);
            LoadTxyData(result);
            LoadDiyData(result);
            return result;
        }

        private void LoadRawData(WorkBenchCalculationResult result)
        {
            foreach (var rawData in result.IcarusRawData)
            {
                //if (!ComputationHelper.BitGet(rawData.Flag, 0))
                //{
                //    rawData.Gte = null;
                //    rawData.Gtm = null;
                //}
                //if (!ComputationHelper.BitGet(rawData.Flag, 1))
                //{
                //    rawData.HsdSpread = null;
                //}
                if (rawData.HsdSpread.Value == 0)
                {
                    rawData.HsdSpread = null;
                }
            }
        }

        private void LoadTfcData(WorkBenchCalculationResult result)
        {
            foreach (var data in result.IcarusTfcData)
            {

                if (!modGeneral.BitGet(data.Flag, 0))
                {
                    data.Gt = null;
                }

                if (data.dGx + data.dGy + data.dGz == 0)
                {
                    data.dGx = null;
                    data.dGy = null;
                    data.dGz = null;
                    data.dGxAcc = null;
                    data.dGyAcc = null;
                    data.dGzAcc = null;
                }
                if (IsZeroOrNull(data.dGx) && IsZeroOrNull(data.dGxAcc))
                {
                    data.dGxMax = null;
                    data.dGxMin = null;
                }
                if (IsZeroOrNull(data.dGy) && IsZeroOrNull(data.dGyAcc))
                {
                    data.dGyMax = null;
                    data.dGyMin = null;
                }
            }
        }

        private void LoadTxyData(WorkBenchCalculationResult result)
        {
            foreach (var data in result.IcarusTxyData)
            {
                if (!modGeneral.BitGet(data.Flag, 0))
                {
                    data.Gt = null;
                }

                if (data.dGx + data.dGy == 0)
                {
                    data.dGx = null;
                    data.dGy = null;
                    data.K = null;
                    data.dGxAcc = null;
                    data.dGyAcc = null;
                    data.KAcc = null;
                }

                if (IsZeroOrNull(data.dGx) && IsZeroOrNull(data.dGxAcc))
                {
                    data.dGxMax = null;
                    data.dGxMin = null;
                }
                if (IsZeroOrNull(data.dGy) && IsZeroOrNull(data.dGyAcc))
                {
                    data.dGyMax = null;
                    data.dGyMin = null;
                }
            }
        }

        private void LoadSfeData(WorkBenchCalculationResult result)
        {
            foreach (var data in result.IcarusSfeData)
            {
                if (!modGeneral.BitGet(data.Flag, 0))
                {
                    data.Gt = null;
                }
                if (data.dGx + data.dGy + data.dGz == 0)
                {
                    data.dGx = null;
                    data.dGy = null;
                    data.dGz = null;
                    data.sGx = null;
                    data.sGy = null;
                    data.dGxAcc = null;
                    data.dGyAcc = null;
                    data.dGzAcc = null;
                    data.sGxAcc = null;
                    data.sGyAcc = null;
                }
                if (IsZeroOrNull(data.dGx) && IsZeroOrNull(data.dGxAcc))
                {
                    data.dGxMax = null;
                    data.dGxMin = null;
                }
                if (IsZeroOrNull(data.dGy) && IsZeroOrNull(data.dGyAcc))
                {
                    data.dGyMax = null;
                    data.dGyMin = null;
                }
                if (IsZeroOrNull(data.sGx) && IsZeroOrNull(data.sGxAcc))
                {
                    data.sGxMax = null;
                    data.sGxMin = null;
                }
                if (IsZeroOrNull(data.sGy) && IsZeroOrNull(data.sGyAcc))
                {
                    data.sGyMax = null;
                    data.sGyMin = null;
                }
            }
        }

        private void LoadDiyData(WorkBenchCalculationResult result)
        {
            foreach (var diyData in result.IcarusDiyData)
            {
                diyData.dGx = null;
                diyData.dGy = null;
                diyData.dGz = null;
                diyData.sGx = null;
                diyData.sGy = null;
                if (!modGeneral.BitGet(diyData.Flag, 0))
                {
                    diyData.Gt = null;
                }
            }
        }

        private bool IsZeroOrNull(double? para)
        {
            return para == 0 || para == null;
        }

        private bool CheckIcarusStationCount(CorrectedSurvey correctedSurvey, IList<CorrectedSurvey> IcarusRefCorrectedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            return IcarusRefCorrectedSurvey.Count >= processingEssentials.AssociatedSolution.IcarusStationsCount;
        }
    }
}
